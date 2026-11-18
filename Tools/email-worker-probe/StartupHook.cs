using System.Diagnostics;
using System.Security.Cryptography;
using System.Text.Json;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Diagnostics.HealthChecks;
using Microsoft.Extensions.Hosting;

// Operator-only probe. Set DOTNET_STARTUP_HOOKS only on the observed API process.
// It neither changes DI registrations nor publishes an endpoint or sends messages.
public static class StartupHook
{
    private static readonly List<IDisposable> Subscriptions = [];
    public static void Initialize() => Subscriptions.Add(DiagnosticListener.AllListeners.Subscribe(new Listeners()));
    private sealed class Listeners : IObserver<DiagnosticListener>
    {
        public void OnNext(DiagnosticListener listener)
        {
            if (listener.Name == "Microsoft.Extensions.Hosting") Subscriptions.Add(listener.Subscribe(new Events()));
        }
        public void OnCompleted() { }
        public void OnError(Exception error) { }
    }
    private sealed class Events : IObserver<KeyValuePair<string, object?>>
    {
        private int started;
        public void OnNext(KeyValuePair<string, object?> value)
        {
            if (value.Key == "HostBuilt" && value.Value is IHost host && Interlocked.Exchange(ref started, 1) == 0)
                _ = Task.Run(() => Observe(host));
        }
        public void OnCompleted() { }
        public void OnError(Exception error) { }
    }
    private static async Task Observe(IHost host)
    {
        var path = Environment.GetEnvironmentVariable("DOCUARCHI_WORKER_PROBE_REPORT");
        if (string.IsNullOrWhiteSpace(path) || !Path.IsPathFullyQualified(path)) return;
        var samples = 0;
        try
        {
            var config = host.Services.GetRequiredService<IConfiguration>();
            var lifetime = host.Services.GetRequiredService<IHostApplicationLifetime>();
            var type = Type.GetType("MiApp.Services.Service.Email.Queue.EmailWorkerStatus, MiApp.Services", throwOnError: true)!;
            var status = host.Services.GetRequiredService(type);
            var hosted = host.Services.GetServices<IHostedService>().ToArray();
            var worker = hosted.Where(h => h.GetType().Name == "EmailDispatchWorkerHostedService").ToArray();
            var recovery = hosted.Where(h => h.GetType().Name == "EmailOutboxRecoveryWorker").ToArray();
            await using var sourceScope = host.Services.CreateAsyncScope();
            var sourceType = Type.GetType("MiApp.Services.Service.Email.Attachments.IEmailAttachmentSource, MiApp.Services", throwOnError: true)!;
            var sourceDenied = sourceScope.ServiceProvider.GetRequiredService(sourceType).GetType().Name == "DeniedEmailAttachmentSource";
            for (var i = 0; i < 90 && !lifetime.ApplicationStopping.IsCancellationRequested; i++)
            {
                var running = type.GetProperty("IsRunning")!.GetValue(status) is true;
                var started = lifetime.ApplicationStarted.IsCancellationRequested;
                var recoveryRunning = recovery.Length == 1 && recovery[0] is BackgroundService bg
                    && bg.ExecuteTask is { IsCompleted: false };
                var healthy = false;
                if (running && started)
                {
                    using var deadline = new CancellationTokenSource(TimeSpan.FromSeconds(7));
                    var health = await host.Services.GetRequiredService<HealthCheckService>()
                        .CheckHealthAsync(check => check.Name == "email-worker", deadline.Token);
                    healthy = health.Entries.TryGetValue("email-worker", out var entry) && entry.Status == HealthStatus.Healthy;
                }
                if (running && started && healthy && recoveryRunning) samples++;
                var result = new
                {
                    checkedAtUtc = DateTime.UtcNow, processId = Environment.ProcessId,
                    applicationStarted = started, workerRunning = running, repositoryHealthVerified = healthy,
                    workerInstances = worker.Length, recoveryInstances = recovery.Length,
                    recoveryTaskRunning = recoveryRunning, healthySamples = samples,
                    dispatchAlias = config["EmailDispatch:DefaultDbAlias"],
                    brokerEnabled = config.GetValue<bool>("EmailDispatch:Broker:UseAzureServiceBus"),
                    attachmentsEnabled = config.GetValue<bool>("EmailDispatch:Attachments:Enabled"),
                    businessDocumentSourceDenied = sourceDenied,
                    servicesBinarySha256 = Convert.ToHexStringLower(SHA256.HashData(File.ReadAllBytes(type.Assembly.Location))),
                    readOnlyObservation = true
                };
                await File.WriteAllTextAsync(path + ".tmp", JsonSerializer.Serialize(result, new JsonSerializerOptions { WriteIndented = true }));
                File.Move(path + ".tmp", path, overwrite: true);
                await Task.Delay(1000);
            }
        }
        catch (Exception error)
        {
            await File.WriteAllTextAsync(path, JsonSerializer.Serialize(new { probeFailed = true, errorType = error.GetType().Name }));
        }
    }
}
