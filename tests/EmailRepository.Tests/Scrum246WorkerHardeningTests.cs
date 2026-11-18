using System.Reflection;
using System.Diagnostics;
using System.Diagnostics.Metrics;
using System.Text.Json;
using Azure.Messaging.ServiceBus;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Diagnostics.HealthChecks;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Configuration;
using DocuArchi.Api.Infrastructure.DependencyInjection;
using Microsoft.Extensions.Logging.Abstractions;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using MiApp.DTOs.DTOs.Email.Queue;
using MiApp.DTOs.DTOs.Utilidades;
using MiApp.Models.Models.Email;
using MiApp.Repository.Repositorio.Email;
using MiApp.Services.Service.Email;
using MiApp.Services.Service.Email.Queue;
using Moq;
using Xunit;

public sealed class Scrum246WorkerHardeningTests
{
    private readonly Mock<IRepositorioCorreo> repo = new(MockBehavior.Strict);
    private readonly Mock<IEmailProvider> provider = new(MockBehavior.Strict);
    private readonly Mock<IEmailProviderResolver> resolver = new(MockBehavior.Strict);
    private readonly EmailQueueOptions options = new() { MaxRetries = 3 };
    private static EmailQueueMessageV1 Envelope() => new() { IdEmailOutbox = 42, MessageId = "m", CorrelationId = "c", ProveedorEnvio = "TEST" };
    private ProcesadorMensajeCorreo Handler() => new(repo.Object, resolver.Object, Options.Create(options));
    private RaEmailOutbox Row(string state = "PUBLICADO", int attempt = 0)
    {
        var row = new RaEmailOutbox { IdEmailOutbox = 42, MessageId = "m", CorrelationId = "c", ProveedorEnvio = "TEST", EstadoEnvio = state, Intento = attempt, FromEmail = "persisted@example.com", TextBody = "persisted" };
        repo.Setup(r => r.ObtenerOutboxPorIdAsync(42, "test", It.IsAny<CancellationToken>())).ReturnsAsync(new AppResponses<RaEmailOutbox?> { success = true, data = row });
        return row;
    }
    private void Writes(bool success = true) => repo.Setup(r => r.ActualizarEstadoOutboxCondicionalAsync(It.IsAny<RaEmailOutbox>(), It.IsAny<string>(), It.IsAny<int>(), "test", It.IsAny<CancellationToken>()))
        .ReturnsAsync(new AppResponses<bool> { success = success, data = success });

    [Theory]
    [InlineData(false, false, "outbox_read_failed")]
    [InlineData(true, false, "outbox_not_found")]
    [InlineData(false, true, "outbox_read_failed")]
    public async Task MissingAndUnavailableOutboxHaveDistinctBoundedOutcomes(bool success, bool throws, string code)
    {
        var setup = repo.Setup(r => r.ObtenerOutboxPorIdAsync(42, "test", It.IsAny<CancellationToken>()));
        if (throws) setup.ThrowsAsync(new Exception("password=CANARY; SELECT secret; C:\\private"));
        else setup.ReturnsAsync(new AppResponses<RaEmailOutbox?> { success = success });
        var first = await Handler().ProcesarAsync(Envelope(), 1, "test", default);
        var last = await Handler().ProcesarAsync(Envelope(), 3, "test", default);
        Assert.Equal(code, first.Codigo); Assert.False(first.EnviarDlq);
        Assert.Equal(code, last.Codigo); Assert.True(last.EnviarDlq);
        resolver.VerifyNoOtherCalls(); provider.VerifyNoOtherCalls();
    }

    [Theory]
    [InlineData(0)] [InlineData(1)] [InlineData(3)]
    public async Task PersistedBudgetCannotResetWithFreshDeliveryCount(int max)
    {
        options.MaxRetries = max;
        Row("REINTENTO", Math.Max(1, max)); Writes();
        var result = await Handler().ProcesarAsync(Envelope(), 1, "test", default);
        Assert.True(result.EnviarDlq); Assert.Equal("retry_budget_exhausted", result.Codigo);
        resolver.VerifyNoOtherCalls(); provider.VerifyNoOtherCalls();
    }

    [Fact]
    public async Task ExhaustionNeedsDurableFailure()
    {
        Row("REINTENTO", 3); Writes(false);
        Assert.False((await Handler().ProcesarAsync(Envelope(), 1, "test", default)).EnviarDlq);
        resolver.VerifyNoOtherCalls();
    }

    [Fact]
    public async Task UnknownProviderIsPermanentAndNotAnUncertainSend()
    {
        var row = Row(); Writes();
        resolver.Setup(r => r.Resolve("TEST")).Throws(new InvalidOperationException("password=CANARY"));
        var result = await Handler().ProcesarAsync(Envelope(), 1, "test", default);
        Assert.True(result.EnviarDlq); Assert.Equal("FALLIDO", row.EstadoEnvio);
        Assert.Equal("EMAIL_PROVIDER_UNAVAILABLE", row.ErrorCode);
    }

    [Fact]
    public async Task BlockedCertimailIsPermanentAndRecordDeconstructionIsCompatible()
    {
        var result = await new CertimailEmailProvider().SendAsync(new RaEmailOutbox(), default);
        var (success, providerId, error, message) = result;
        Assert.False(success); Assert.Null(providerId); Assert.True(result.PermanentFailure);
        Assert.Equal("CERTIMAIL_INTEGRATION_BLOCKED", error); Assert.NotNull(message);
        var legacy = new EmailProviderResult(false, null, "legacy", "rejected");
        Assert.False(legacy.PermanentFailure);
    }

    [Fact]
    public async Task ExhaustedRecoveryPersistsFailureAndNeverRepublishes()
    {
        var row = Row("REINTENTO", 3); row.CreatedAt = DateTime.UtcNow.AddHours(-1);
        repo.Setup(r => r.ObtenerOutboxPendientePublicacionAsync(50, "test", It.IsAny<CancellationToken>())).ReturnsAsync(new AppResponses<List<RaEmailOutbox>> { success = true, data = [row] });
        Writes();
        var queue = new Mock<IServicioColaCorreo>(MockBehavior.Strict);
        var service = new EmailOutboxRecoveryService(repo.Object, queue.Object, Options.Create(options), NullLogger<EmailOutboxRecoveryService>.Instance, Options.Create(new EmailDispatchOptions { DefaultDbAlias = "test" }));
        Assert.Equal(0, await service.RecuperarAsync("test", default));
        repo.Verify(r => r.ActualizarEstadoOutboxCondicionalAsync(It.Is<RaEmailOutbox>(o => o.EstadoEnvio == "FALLIDO" && o.Intento == 3), "REINTENTO", 3, "test", It.IsAny<CancellationToken>()), Times.Once);
        queue.VerifyNoOtherCalls();
    }

    [Fact]
    public void LegacyConcurrencyDoesNotEnableRealPrefetch()
    {
        var value = new EmailQueueOptions { PrefetchCount = 7 };
        Assert.Equal(7, value.EffectiveMaxConcurrentCalls); Assert.Equal(0, value.EffectivePrefetchCount);
        value.MaxConcurrentCalls = 2; value.BrokerPrefetchCount = 11;
        Assert.Equal(2, value.EffectiveMaxConcurrentCalls); Assert.Equal(11, value.EffectivePrefetchCount);
        value.HandlerTimeoutSeconds = 181;
        Assert.False(value.IsValid());
    }

    [Theory]
    [InlineData("message")]
    [InlineData("correlation")]
    [InlineData("provider")]
    public async Task EnvelopeMismatchNeverSends(string field)
    {
        var row = Row();
        if (field == "message") row.MessageId = "other";
        if (field == "correlation") row.CorrelationId = "other";
        if (field == "provider") row.ProveedorEnvio = "other";
        Assert.True((await Handler().ProcesarAsync(Envelope(), 1, "test", default)).EnviarDlq);
        resolver.VerifyNoOtherCalls();
    }

    [Fact]
    public async Task HealthIsPassiveAndDoesNotLeakRepositoryException()
    {
        var state = new EmailWorkerStatus(); state.SetRunning(true);
        options.UseAzureServiceBus = true; options.QueueName = "test"; options.ConnectionString = "test"; options.RetryDelaySeconds = 0;
        repo.Setup(r => r.ObtenerProveedorAsync("AZURE_ACS", "test", It.IsAny<CancellationToken>())).ThrowsAsync(new Exception("password=CANARY; SELECT secret"));
        var check = new EmailWorkerHealthCheck(repo.Object, Options.Create(options), Options.Create(new EmailDispatchOptions { DefaultDbAlias = "test" }), state);
        var result = await check.CheckHealthAsync(new HealthCheckContext());
        Assert.Equal(HealthStatus.Unhealthy, result.Status); Assert.Equal("EMAIL_REPOSITORY_UNAVAILABLE", result.Description);
        Assert.Null(result.Exception);
        repo.Verify(r => r.ObtenerProveedorAsync("AZURE_ACS", "test", It.IsAny<CancellationToken>()), Times.Once);
        repo.VerifyNoOtherCalls();
    }

    [Fact]
    public async Task DisabledHealthDoesNotReadRepository()
    {
        var check = new EmailWorkerHealthCheck(repo.Object, Options.Create(options), Options.Create(new EmailDispatchOptions()), new EmailWorkerStatus());
        Assert.Equal(HealthStatus.Healthy, (await check.CheckHealthAsync(new HealthCheckContext())).Status);
        repo.VerifyNoOtherCalls();
    }

    [Theory]
    [InlineData(false)] [InlineData(true)]
    public async Task CallbackScopeIsDisposedAfterFailureOrCancellation(bool cancelled)
    {
        ScopedHandler? instance = null;
        await using var services = new ServiceCollection().AddScoped<IProcesadorMensajeCorreo>(_ => instance = new ScopedHandler(() =>
            cancelled ? Task.FromException(new OperationCanceledException()) : Task.FromException(new Exception("CANARY_SECRET")))).BuildServiceProvider();
        await using var consumer = Consumer(services, Client().Object);
        await Invoke(consumer, new Mock<ServiceBusReceiver>().Object);
        Assert.True(instance!.Disposed);
    }

    [Fact]
    public async Task CancellationDisposesScopeAndDoesNotSettle()
    {
        using var cts = new CancellationTokenSource();
        ScopedHandler? instance = null;
        await using var services = new ServiceCollection().AddScoped<IProcesadorMensajeCorreo>(_ => instance = new ScopedHandler(() =>
        { cts.Cancel(); return Task.FromCanceled(cts.Token); })).BuildServiceProvider();
        await using var consumer = Consumer(services, Client().Object);
        var receiver = new Mock<ServiceBusReceiver>();
        await Assert.ThrowsAnyAsync<OperationCanceledException>(() => Invoke(consumer, receiver.Object, cts.Token));
        Assert.True(instance!.Disposed); receiver.VerifyNoOtherCalls();
    }

    [Fact]
    public async Task ShutdownUsesBoundedIndependentTokenAndClearsHealth()
    {
        var started = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
        var processor = new Mock<ServiceBusProcessor>();
        processor.Setup(p => p.StartProcessingAsync(It.IsAny<CancellationToken>())).Callback(() => started.TrySetResult()).Returns(Task.CompletedTask);
        CancellationToken stopToken = default;
        processor.Setup(p => p.StopProcessingAsync(It.IsAny<CancellationToken>())).Callback<CancellationToken>(ct => stopToken = ct).Returns(Task.CompletedTask);
        var client = new Mock<ServiceBusClient>(); client.Setup(c => c.CreateProcessor(It.IsAny<string>(), It.IsAny<ServiceBusProcessorOptions>())).Returns(processor.Object);
        await using var services = new ServiceCollection().BuildServiceProvider();
        var status = new EmailWorkerStatus();
        await using var consumer = new AzureServiceBusEmailConsumer(Options.Create(new EmailQueueOptions { UseAzureServiceBus = true, QueueName = "test", ConnectionString = "test", MaxRetries = 3, RetryDelaySeconds = 0 }), services.GetRequiredService<IServiceScopeFactory>(), NullLogger<AzureServiceBusEmailConsumer>.Instance, Options.Create(new EmailDispatchOptions { DefaultDbAlias = "test" }), client.Object, status);
        using var cts = new CancellationTokenSource();
        var consuming = consumer.ConsumirAsync(cts.Token); await started.Task;
        Assert.True(status.IsRunning);
        cts.Cancel(); await consuming;
        Assert.False(status.IsRunning); Assert.True(stopToken.CanBeCanceled); Assert.False(stopToken.IsCancellationRequested);
    }

    [Fact]
    public async Task StageMetricsUseOnlyStageAndOutcomeDimensions()
    {
        var observed = new System.Collections.Concurrent.ConcurrentBag<KeyValuePair<string, object?>[]>();
        using var listener = new MeterListener();
        listener.InstrumentPublished = (instrument, current) => { if (instrument.Meter.Name == "MiApp.Email.Worker.Stages") current.EnableMeasurementEvents(instrument); };
        listener.SetMeasurementEventCallback<double>((instrument, value, tags, state) => observed.Add(tags.ToArray()));
        listener.Start();
        Row(); Writes(); resolver.Setup(r => r.Resolve("TEST")).Returns(provider.Object);
        provider.Setup(p => p.SendAsync(It.IsAny<RaEmailOutbox>(), It.IsAny<CancellationToken>())).ReturnsAsync(new EmailProviderResult(true, "accepted"));
        Assert.True((await Handler().ProcesarAsync(Envelope(), 1, "test", default)).Confirmar);
        Assert.Contains(observed, tags => tags.Any(t => t.Key == "stage" && Equals(t.Value, "provider")));
        Assert.All(observed, tags => Assert.All(tags, t => Assert.Contains(t.Key, new[] { "stage", "outcome" })));
    }

    [Fact]
    public async Task HostedConsumerFailuresDoNotLogRawSecrets()
    {
        var logger = new SafeLogCollector();
        await using var services = new ServiceCollection().AddScoped<IConsumidorMensajes, ThrowingConsumer>().BuildServiceProvider();
        using var worker = new EmailDispatchWorkerHostedService(services.GetRequiredService<IServiceScopeFactory>(), logger);
        await worker.StartAsync(default);
        try { await logger.Seen.Task.WaitAsync(TimeSpan.FromSeconds(5)); }
        finally { await worker.StopAsync(default); }
        Assert.Contains("EMAIL_CONSUMER_RESTART_REQUIRED", logger.Text);
        Assert.DoesNotContain("CANARY", logger.Text);
        Assert.DoesNotContain("SELECT", logger.Text);
    }

    [Fact]
    public void RepeatedRegistrationKeepsOneWorkerHealthCheckAndNoDisabledHostedConsumer()
    {
        var services = new ServiceCollection(); services.AddLogging();
        var configuration = new ConfigurationBuilder().Build();
        services.AddEmailDispatchEngine(configuration); services.AddEmailDispatchEngine(configuration);
        using var container = services.BuildServiceProvider();
        var registrations = container.GetRequiredService<IOptions<HealthCheckServiceOptions>>().Value.Registrations;
        Assert.Single(registrations, x => x.Name == "email-worker");
        Assert.DoesNotContain(services, d => d.ServiceType == typeof(IHostedService) && d.ImplementationType == typeof(EmailDispatchWorkerHostedService));
    }

    [Fact]
    public async Task DeliveryCeilingDoesNotOverrideFailedRequiredStateWrite()
    {
        var handler = new Mock<IProcesadorMensajeCorreo>();
        handler.Setup(h => h.ProcesarAsync(It.IsAny<EmailQueueMessageV1>(), 3, "test", It.IsAny<CancellationToken>())).ReturnsAsync(new ResultadoMensajeCorreo(false, false, "sent_state_not_persisted"));
        await using var services = new ServiceCollection().AddScoped(_ => handler.Object).BuildServiceProvider();
        await using var consumer = Consumer(services, Client().Object);
        var receiver = new Mock<ServiceBusReceiver>();
        await Invoke(consumer, receiver.Object, delivery: 3);
        Assert.Single(receiver.Invocations);
        Assert.Equal(nameof(ServiceBusReceiver.AbandonMessageAsync), receiver.Invocations[0].Method.Name);
    }

    [Theory]
    [InlineData(false)] [InlineData(true)]
    public async Task ProviderExceptionOrTimeoutIsQuarantinedWithoutResend(bool timeout)
    {
        var row = Row(); Writes(); resolver.Setup(r => r.Resolve("TEST")).Returns(provider.Object);
        provider.Setup(p => p.SendAsync(It.IsAny<RaEmailOutbox>(), It.IsAny<CancellationToken>()))
            .ThrowsAsync(timeout ? new TimeoutException("CANARY") : new InvalidOperationException("CANARY"));
        Assert.False((await Handler().ProcesarAsync(Envelope(), 1, "test", default)).Confirmar);
        Assert.Equal("ENVIO_INCIERTO", row.EstadoEnvio);
        Assert.True((await Handler().ProcesarAsync(Envelope(), 2, "test", default)).EnviarDlq);
        provider.Verify(p => p.SendAsync(It.IsAny<RaEmailOutbox>(), It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task SharedCorrelationDoesNotDeduplicateDifferentMessages()
    {
        Row(); Writes();
        repo.Setup(r => r.ObtenerOutboxPorIdAsync(43, "test", It.IsAny<CancellationToken>())).ReturnsAsync(new AppResponses<RaEmailOutbox?> {
            success = true, data = new() { IdEmailOutbox = 43, MessageId = "m2", CorrelationId = "c", ProveedorEnvio = "TEST", EstadoEnvio = "PUBLICADO" } });
        resolver.Setup(r => r.Resolve("TEST")).Returns(provider.Object);
        provider.Setup(p => p.SendAsync(It.IsAny<RaEmailOutbox>(), It.IsAny<CancellationToken>())).ReturnsAsync(new EmailProviderResult(true, "accepted"));
        var second = Envelope(); second.IdEmailOutbox = 43; second.MessageId = "m2";
        Assert.All(await Task.WhenAll(Handler().ProcesarAsync(Envelope(), 1, "test", default), Handler().ProcesarAsync(second, 1, "test", default)), result => Assert.True(result.Confirmar));
        provider.Verify(p => p.SendAsync(It.IsAny<RaEmailOutbox>(), It.IsAny<CancellationToken>()), Times.Exactly(2));
    }

    [Theory]
    [InlineData(false, false)] [InlineData(false, true)] [InlineData(true, false)] [InlineData(true, true)]
    public void BrokerAndDispatchFlagsDoNotDuplicateHostedConsumers(bool broker, bool dispatch)
    {
        var configuration = new ConfigurationBuilder().AddInMemoryCollection(new Dictionary<string, string?> {
            ["EmailDispatch:Broker:UseAzureServiceBus"] = broker.ToString(), ["EmailDispatch:EnableDispatchService"] = dispatch.ToString() }).Build();
        var services = new ServiceCollection(); services.AddLogging();
        services.AddEmailDispatchEngine(configuration); services.AddEmailDispatchEngine(configuration);
        Assert.Equal(broker ? 1 : 0, services.Count(d => d.ServiceType == typeof(IHostedService) && d.ImplementationType == typeof(EmailDispatchWorkerHostedService)));
        Assert.Single(services, d => d.ServiceType == typeof(IConsumidorMensajes));
    }

    [Fact]
    public void InvalidHandlerWindowIsRejectedByRegisteredOptionsValidation()
    {
        var configuration = new ConfigurationBuilder().AddInMemoryCollection(new Dictionary<string, string?> { ["EmailDispatch:Broker:HandlerTimeoutSeconds"] = "0" }).Build();
        var services = new ServiceCollection(); services.AddLogging(); services.AddEmailDispatchEngine(configuration);
        using var container = services.BuildServiceProvider();
        Assert.Throws<OptionsValidationException>(() => container.GetRequiredService<IOptions<EmailQueueOptions>>().Value);
    }

    [Theory]
    [InlineData("complete")]
    [InlineData("deadletter")]
    [InlineData("retry")]
    public async Task SettlementFailureNeverCausesASecondSettlement(string action)
    {
        var receiver = new Mock<ServiceBusReceiver>();
        receiver.Setup(r => r.CompleteMessageAsync(It.IsAny<ServiceBusReceivedMessage>(), It.IsAny<CancellationToken>())).ThrowsAsync(new InvalidOperationException("ack failed"));
        receiver.Setup(r => r.DeadLetterMessageAsync(It.IsAny<ServiceBusReceivedMessage>(), It.IsAny<string>(), It.IsAny<string>(), It.IsAny<CancellationToken>())).ThrowsAsync(new InvalidOperationException("dlq failed"));
        receiver.Setup(r => r.AbandonMessageAsync(It.IsAny<ServiceBusReceivedMessage>(), It.IsAny<IDictionary<string, object>>(), It.IsAny<CancellationToken>())).ThrowsAsync(new InvalidOperationException("abandon failed"));
        var handler = new Mock<IProcesadorMensajeCorreo>();
        handler.Setup(h => h.ProcesarAsync(It.IsAny<EmailQueueMessageV1>(), 1, "test", It.IsAny<CancellationToken>())).ReturnsAsync(new ResultadoMensajeCorreo(action == "complete", action == "deadletter", "controlled"));
        await using var services = new ServiceCollection().AddScoped(_ => handler.Object).BuildServiceProvider();
        var client = Client();
        await using var consumer = Consumer(services, client.Object);
        await Assert.ThrowsAsync<InvalidOperationException>(() => Invoke(consumer, receiver.Object));
        Assert.Single(receiver.Invocations);
    }

    [Fact]
    public async Task ConcurrentCallbacksHaveDifferentScopesAndDisposeThem()
    {
        var started = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
        var release = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
        var instances = new List<ScopedHandler>();
        await using var services = new ServiceCollection().AddScoped<IProcesadorMensajeCorreo>(_ => {
            var value = new ScopedHandler(async () => {
                lock (instances) { if (instances.Count == 2) started.TrySetResult(); }
                await release.Task;
            });
            lock (instances) instances.Add(value);
            return value;
        }).BuildServiceProvider();
        await using var consumer = Consumer(services, Client().Object);
        var receiver = new Mock<ServiceBusReceiver>();
        var first = Invoke(consumer, receiver.Object); var second = Invoke(consumer, receiver.Object);
        try { await started.Task.WaitAsync(TimeSpan.FromSeconds(5)); Assert.Equal(2, instances.Count); Assert.NotSame(instances[0], instances[1]); }
        finally { release.TrySetResult(); await Task.WhenAll(first, second); }
        Assert.All(instances, i => Assert.True(i.Disposed));
    }

    private static Mock<ServiceBusClient> Client()
    {
        var client = new Mock<ServiceBusClient>();
        client.Setup(c => c.CreateProcessor(It.IsAny<string>(), It.IsAny<ServiceBusProcessorOptions>())).Returns(new Mock<ServiceBusProcessor>().Object);
        return client;
    }
    private static AzureServiceBusEmailConsumer Consumer(ServiceProvider services, ServiceBusClient client) => new(
        Options.Create(new EmailQueueOptions { UseAzureServiceBus = true, ConnectionString = "test", QueueName = "test", MaxRetries = 3, RetryDelaySeconds = 0 }),
        services.GetRequiredService<IServiceScopeFactory>(), NullLogger<AzureServiceBusEmailConsumer>.Instance,
        Options.Create(new EmailDispatchOptions { DefaultDbAlias = "test" }), client);
    private static Task Invoke(AzureServiceBusEmailConsumer consumer, ServiceBusReceiver receiver, CancellationToken ct = default, int delivery = 1)
    {
        var message = ServiceBusModelFactory.ServiceBusReceivedMessage(body: BinaryData.FromString(JsonSerializer.Serialize(Envelope())), messageId: "m", correlationId: "c", deliveryCount: delivery);
        return (Task)typeof(AzureServiceBusEmailConsumer).GetMethod("ProcessMessageAsync", BindingFlags.NonPublic | BindingFlags.Instance)!.Invoke(consumer, [new ProcessMessageEventArgs(message, receiver, ct)])!;
    }
    private sealed class ScopedHandler(Func<Task> work) : IProcesadorMensajeCorreo, IAsyncDisposable
    {
        public bool Disposed { get; private set; }
        public async Task<ResultadoMensajeCorreo> ProcesarAsync(EmailQueueMessageV1 message, int delivery, string alias, CancellationToken ct) { await work(); return new(true, false, "sent"); }
        public ValueTask DisposeAsync() { Disposed = true; return ValueTask.CompletedTask; }
    }
    private sealed class ThrowingConsumer : IConsumidorMensajes
    { public Task ConsumirAsync(CancellationToken ct) => Task.FromException(new Exception("CANARY password=secret; SELECT sensitive; C:\\private")); }
    private sealed class SafeLogCollector : ILogger<EmailDispatchWorkerHostedService>
    {
        public TaskCompletionSource Seen { get; } = new(TaskCreationOptions.RunContinuationsAsynchronously);
        public string Text { get; private set; } = "";
        public IDisposable? BeginScope<TState>(TState state) where TState : notnull => null;
        public bool IsEnabled(LogLevel level) => true;
        public void Log<TState>(LogLevel level, EventId id, TState state, Exception? exception, Func<TState, Exception?, string> format)
        { Text += format(state, exception) + exception?.ToString(); Seen.TrySetResult(); }
    }
}
