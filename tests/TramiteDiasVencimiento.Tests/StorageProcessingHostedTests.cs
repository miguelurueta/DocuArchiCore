using System.Collections.Concurrent;
using DocuArchi.Api.Infrastructure.HostedServices;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging.Abstractions;
using Microsoft.Extensions.Options;
using MiApp.Models.Models.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud;
using MiApp.Services.Service.DocumentProcessing.Core;
using MiApp.Services.Service.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud;
using Moq;
using Xunit;

namespace TramiteDiasVencimiento.Tests;

public sealed class StorageProcessingHostedTests
{
    [Fact]
    public async Task ExistingHost_ReconcilesOnePagePerTickWithCursorAndFreshScope()
    {
        var cursors=new ConcurrentQueue<long>();var complete=new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
        var scopes=0;
        var services=new ServiceCollection();
        services.AddScoped<IStorageProcessingAdmissionService>(_=> {
            Interlocked.Increment(ref scopes);
            var admission=new Mock<IStorageProcessingAdmissionService>();
            admission.Setup(x=>x.ReconcileAsync("da",It.IsAny<long>(),It.IsAny<CancellationToken>()))
                .ReturnsAsync((string alias,long cursor,CancellationToken token)=> {
                    cursors.Enqueue(cursor);if(cursors.Count>=2)complete.TrySetResult();
                    return new StorageProcessingRecoveryPage(0,cursor==0?10:0);
                });return admission.Object;
        });
        services.AddScoped<IDocumentProcessingOcrWorkerCoordinator>(_=> {
            var coordinator=new Mock<IDocumentProcessingOcrWorkerCoordinator>();
            coordinator.Setup(x=>x.ExecuteNextAsync("da","ocr-worker",It.IsAny<CancellationToken>()))
                .ReturnsAsync(new DocumentProcessingOcrWorkerCoordinatorResult{FinalStatus="no_job"});return coordinator.Object;
        });
        using var provider=services.BuildServiceProvider(new ServiceProviderOptions{ValidateScopes=true});
        using var host=new OcrWorkerHostedService(provider.GetRequiredService<IServiceScopeFactory>(),
            Options.Create(new DocumentProcessingOcrWorkerOptions{Enabled=true,DefaultDbAlias="da",PollIntervalSeconds=1}),NullLogger<OcrWorkerHostedService>.Instance);
        await host.StartAsync(default);
        try {await complete.Task.WaitAsync(TimeSpan.FromSeconds(5));}
        finally {await host.StopAsync(default);}
        Assert.Equal(new long[]{0,10},cursors.Take(2));Assert.True(scopes>=2);
        Assert.Throws<InvalidOperationException>(()=>provider.GetRequiredService<IStorageProcessingAdmissionService>());
    }
    [Fact]
    public async Task DisabledHost_DoesNotResolveOrRunRecovery()
    {
        var services=new ServiceCollection();
        services.AddScoped<IStorageProcessingAdmissionService>(_=>throw new InvalidOperationException("Must not resolve"));
        using var provider=services.BuildServiceProvider(new ServiceProviderOptions{ValidateScopes=true});
        using var host=new OcrWorkerHostedService(provider.GetRequiredService<IServiceScopeFactory>(),Options.Create(new DocumentProcessingOcrWorkerOptions()),NullLogger<OcrWorkerHostedService>.Instance);
        await host.StartAsync(default);await host.StopAsync(default);
    }
}
