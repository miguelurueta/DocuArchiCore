using DocuArchi.Api.Infrastructure.DependencyInjection;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;
using MiApp.DTOs.DTOs.Email.Queue;
using MiApp.DTOs.DTOs.Utilidades;
using MiApp.Models.Models.Email;
using MiApp.Repository.Repositorio.Email;
using MiApp.Services.Service.Email;
using MiApp.Services.Service.Email.Queue;
using Moq;
using Xunit;

public sealed class EmailConsumerSafetyTests
{
    private readonly Mock<IRepositorioCorreo> repo = new(MockBehavior.Strict);
    private readonly Mock<IEmailProvider> provider = new(MockBehavior.Strict);
    private readonly Mock<IEmailProviderResolver> resolver = new(MockBehavior.Strict);
    private static EmailQueueMessageV1 Message() => new() { IdEmailOutbox = 42, MessageId = "m", CorrelationId = "c", ProveedorEnvio = "TEST" };
    private ProcesadorMensajeCorreo Handler() => new(repo.Object, resolver.Object, Options.Create(new EmailQueueOptions { MaxRetries = 2 }));
    private void Outbox(string state = "PUBLICADO")
    {
        repo.Setup(r => r.ObtenerOutboxPorIdAsync(42, "test", It.IsAny<CancellationToken>()))
            .ReturnsAsync(new AppResponses<RaEmailOutbox?> { success = true, data = new() {
                IdEmailOutbox = 42, MessageId = "m", CorrelationId = "c", ProveedorEnvio = "TEST", EstadoEnvio = state } });
    }
    private void Provider(bool success = true)
    {
        resolver.Setup(r => r.Resolve("TEST")).Returns(provider.Object);
        provider.Setup(p => p.SendAsync(It.IsAny<RaEmailOutbox>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(new EmailProviderResult(success, success ? "provider-id" : null));
    }
    [Theory]
    [InlineData(0)] [InlineData(2147483648L)]
    public async Task InvalidReferenceIsDeadLetteredWithoutReadingDatabase(long id)
    {
        var message = Message(); message.IdEmailOutbox = id;
        Assert.True((await Handler().ProcesarAsync(message, 1, "test", default)).EnviarDlq);
        repo.VerifyNoOtherCalls();
    }
    [Fact]
    public async Task AlreadySentDeliveryIsAcknowledgedWithoutCallingProvider()
    {
        Outbox("ENVIADO");
        Assert.True((await Handler().ProcesarAsync(Message(), 1, "test", default)).Confirmar);
        provider.VerifyNoOtherCalls(); resolver.VerifyNoOtherCalls();
    }
    [Theory]
    [InlineData("ENVIANDO", false)] [InlineData("ENVIO_INCIERTO", true)] [InlineData("CANCELADO", true)]
    public async Task InFlightOrUncertainMessagesAreNotSentAgain(string state, bool dlq)
    {
        Outbox(state);
        var result = await Handler().ProcesarAsync(Message(), 1, "test", default);
        Assert.False(result.Confirmar); Assert.Equal(dlq, result.EnviarDlq);
        provider.VerifyNoOtherCalls();
    }
    [Fact]
    public async Task FailedClaimPreventsProviderCall()
    {
        Outbox();
        repo.Setup(r => r.ActualizarEstadoOutboxCondicionalAsync(It.IsAny<RaEmailOutbox>(), "PUBLICADO", 0, "test", It.IsAny<CancellationToken>()))
            .ReturnsAsync(new AppResponses<bool> { success = true, data = false });
        Assert.False((await Handler().ProcesarAsync(Message(), 1, "test", default)).Confirmar);
        provider.VerifyNoOtherCalls();
    }
    [Theory]
    [InlineData(true)] [InlineData(false)]
    public async Task AcknowledgmentRequiresConfirmedSentState(bool persisted)
    {
        Outbox(); Provider();
        repo.Setup(r => r.ActualizarEstadoOutboxCondicionalAsync(It.IsAny<RaEmailOutbox>(), "PUBLICADO", 0, "test", It.IsAny<CancellationToken>()))
            .ReturnsAsync(new AppResponses<bool> { success = true, data = true });
        repo.Setup(r => r.ActualizarEstadoOutboxCondicionalAsync(It.IsAny<RaEmailOutbox>(), "ENVIANDO", 1, "test", It.IsAny<CancellationToken>()))
            .ReturnsAsync(new AppResponses<bool> { success = true, data = persisted });
        var result = await Handler().ProcesarAsync(Message(), 1, "test", default);
        Assert.Equal(persisted, result.Confirmar);
        provider.Verify(p => p.SendAsync(It.IsAny<RaEmailOutbox>(), It.IsAny<CancellationToken>()), Times.Once);
    }
    [Theory]
    [InlineData(1, false)] [InlineData(2, true)]
    public async Task RejectedProviderRetriesThenDeadLettersOnlyAfterPersistingFailure(int delivery, bool dlq)
    {
        Outbox(); Provider(false);
        repo.Setup(r => r.ActualizarEstadoOutboxCondicionalAsync(It.IsAny<RaEmailOutbox>(), It.IsAny<string>(), It.IsAny<int>(), "test", It.IsAny<CancellationToken>()))
            .ReturnsAsync(new AppResponses<bool> { success = true, data = true });
        var result = await Handler().ProcesarAsync(Message(), delivery, "test", default);
        Assert.False(result.Confirmar); Assert.Equal(dlq, result.EnviarDlq);
    }
    [Fact]
    public void RepeatedModuleRegistrationKeepsBothProvidersOnce()
    {
        var services = new ServiceCollection(); services.AddLogging();
        services.AddEmailDispatchEngine(new ConfigurationBuilder().Build());
        services.AddEmailDispatchEngine(new ConfigurationBuilder().Build());
        using var container = services.BuildServiceProvider();
        using var scope = container.CreateScope();
        var providers = scope.ServiceProvider.GetServices<IEmailProvider>().ToArray();
        Assert.Equal(2, providers.Length);
        var actual = scope.ServiceProvider.GetRequiredService<IEmailProviderResolver>();
        Assert.IsType<AzureCommunicationServicesEmailProvider>(actual.Resolve("AZURE_ACS"));
        Assert.IsType<CertimailEmailProvider>(actual.Resolve("CERTIMAIL"));
    }
}
