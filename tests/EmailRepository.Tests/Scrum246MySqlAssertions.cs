using System.Reflection;
using Microsoft.Extensions.Options;
using MiApp.DTOs.DTOs.Email.Queue;
using MiApp.DTOs.DTOs.Utilidades;
using MiApp.Models.Models.Email;
using MiApp.Repository.Repositorio.Email;
using MiApp.Services.Service.Email;
using MiApp.Services.Service.Email.Queue;
using Moq;
using Xunit;

internal static class Scrum246MySqlAssertions
{
    public static async Task VerifyAsync(Func<RepositorioCorreo> repositoryFactory)
    {
        var row = new RaEmailOutbox { MessageId = "scrum246-cas", CorrelationId = "scrum246-shared-correlation", CodigoProceso = "TEST", IdempotencyKey = "scrum246-cas", FromEmail = "sender@example.com", ToEmails = "[]", Subject = "CAS isolated fixture", EstadoEnvio = "EN_COLA" };
        var saved = await repositoryFactory().RegistrarDespachoAtomicoAsync(row,
            new() { MessageId = row.MessageId, CorrelationId = row.CorrelationId, CodigoProceso = "TEST", IdempotencyKey = row.IdempotencyKey },
            new() { MessageId = row.MessageId, CorrelationId = row.CorrelationId, CodigoProceso = "TEST", EstadoEnvio = "EN_COLA" }, "email");
        Assert.True(saved.success);
        var gate = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
        var count = 0;
        async Task ReadBarrier() { if (Interlocked.Increment(ref count) == 2) gate.TrySetResult(); await gate.Task.WaitAsync(TimeSpan.FromSeconds(10)); }
        IRepositorioCorreo SynchronizedRepository()
        {
            var proxy = DispatchProxy.Create<IRepositorioCorreo, Scrum246ReadBarrierRepository>();
            var state = (Scrum246ReadBarrierRepository)proxy;
            state.Repository = repositoryFactory(); state.AfterRead = ReadBarrier;
            return proxy;
        }
        var provider = new Mock<IEmailProvider>(MockBehavior.Strict);
        provider.Setup(p => p.SendAsync(It.IsAny<RaEmailOutbox>(), It.IsAny<CancellationToken>())).ReturnsAsync(new EmailProviderResult(true, "scrum246-accepted"));
        var resolver = new Mock<IEmailProviderResolver>(); resolver.Setup(r => r.Resolve("AZURE_ACS")).Returns(provider.Object);
        var message = new EmailQueueMessageV1 { IdEmailOutbox = saved.data, MessageId = row.MessageId, CorrelationId = row.CorrelationId, ProveedorEnvio = "AZURE_ACS" };
        var options = Options.Create(new EmailQueueOptions { MaxRetries = 3 });
        var first = new ProcesadorMensajeCorreo(SynchronizedRepository(), resolver.Object, options);
        var second = new ProcesadorMensajeCorreo(SynchronizedRepository(), resolver.Object, options);
        var outcomes = await Task.WhenAll(first.ProcesarAsync(message, 1, "email", default), second.ProcesarAsync(message, 1, "email", default));
        Assert.Single(outcomes, r => r.Confirmar);
        Assert.Single(outcomes, r => r.Codigo == "outbox_claim_lost");
        provider.Verify(p => p.SendAsync(It.IsAny<RaEmailOutbox>(), It.IsAny<CancellationToken>()), Times.Once);
        var final = await repositoryFactory().ObtenerOutboxPorIdAsync(saved.data, "email");
        Assert.True(final.success); Assert.Equal("ENVIADO", final.data!.EstadoEnvio); Assert.Equal(1, final.data.Intento);
        var replay = new ProcesadorMensajeCorreo(repositoryFactory(), resolver.Object, options);
        Assert.True((await replay.ProcesarAsync(message, 2, "email", default)).Confirmar);
        provider.Verify(p => p.SendAsync(It.IsAny<RaEmailOutbox>(), It.IsAny<CancellationToken>()), Times.Once);
    }
}

// Only synchronizes completed reads; every repository/Dapper/CAS operation uses disposable MySQL.
public class Scrum246ReadBarrierRepository : DispatchProxy
{
    public IRepositorioCorreo Repository { get; set; } = null!;
    public Func<Task> AfterRead { get; set; } = null!;
    protected override object? Invoke(MethodInfo? method, object?[]? arguments)
    {
        var result = method!.Invoke(Repository, arguments);
        return method.Name == nameof(IRepositorioCorreo.ObtenerOutboxPorIdAsync)
            ? ReadAsync((Task<AppResponses<RaEmailOutbox?>>)result!) : result;
    }
    private async Task<AppResponses<RaEmailOutbox?>> ReadAsync(Task<AppResponses<RaEmailOutbox?>> task)
    { var response = await task; await AfterRead(); return response; }
}
