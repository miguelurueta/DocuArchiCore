using System.Reflection;
using System.Text.Json;
using Azure.Messaging.ServiceBus;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging.Abstractions;
using Microsoft.Extensions.Options;
using MiApp.DTOs.DTOs.Email.Queue;
using MiApp.DTOs.DTOs.Utilidades;
using MiApp.Models.Models.Email;
using MiApp.Repository.Repositorio.Email;
using MiApp.Services.Service.Email;
using MiApp.Services.Service.Email.Queue;
using Moq;
using Xunit;

/// <summary>Local SDK doubles, not a claim of remote lock expiry or renewal.</summary>
public sealed class Scrum246LockLossTests
{
    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public async Task LostSettlementLockPreservesDurableOutcomeAndRedeliveryNeverResends(bool accepted)
    {
        var persisted = new RaEmailOutbox {
            IdEmailOutbox = 42, MessageId = "lock-message", CorrelationId = "lock-correlation",
            ProveedorEnvio = "TEST", EstadoEnvio = "PUBLICADO", Intento = 0
        };
        static RaEmailOutbox Copy(RaEmailOutbox row) => JsonSerializer.Deserialize<RaEmailOutbox>(JsonSerializer.Serialize(row))!;
        var repository = new Mock<IRepositorioCorreo>(MockBehavior.Strict);
        repository.Setup(r => r.ObtenerOutboxPorIdAsync(42, "test", It.IsAny<CancellationToken>()))
            .ReturnsAsync(() => new AppResponses<RaEmailOutbox?> { success = true, data = Copy(persisted) });
        repository.Setup(r => r.ActualizarEstadoOutboxCondicionalAsync(It.IsAny<RaEmailOutbox>(), It.IsAny<string>(), It.IsAny<int>(), "test", It.IsAny<CancellationToken>()))
            .ReturnsAsync((RaEmailOutbox update, string expectedState, int expectedAttempt, string alias, CancellationToken ct) => {
                var won = persisted.EstadoEnvio == expectedState && persisted.Intento == expectedAttempt;
                if (won) persisted = Copy(update);
                return new AppResponses<bool> { success = true, data = won };
            });
        var provider = new Mock<IEmailProvider>(MockBehavior.Strict);
        var send = provider.Setup(p => p.SendAsync(It.IsAny<RaEmailOutbox>(), It.IsAny<CancellationToken>()));
        if (accepted) send.ReturnsAsync(new EmailProviderResult(true, "provider-accepted"));
        else send.ThrowsAsync(new TimeoutException("CANARY_SECRET provider outcome unknown"));
        var resolver = new Mock<IEmailProviderResolver>(); resolver.Setup(r => r.Resolve("TEST")).Returns(provider.Object);
        var options = Options.Create(new EmailQueueOptions {
            UseAzureServiceBus = true, QueueName = "synthetic", ConnectionString = "synthetic",
            MaxRetries = 3, RetryDelaySeconds = 0
        });
        await using var services = new ServiceCollection()
            .AddScoped<IProcesadorMensajeCorreo>(_ => new ProcesadorMensajeCorreo(repository.Object, resolver.Object, options))
            .BuildServiceProvider();
        var client = new Mock<ServiceBusClient>();
        client.Setup(c => c.CreateProcessor("synthetic", It.IsAny<ServiceBusProcessorOptions>()))
            .Returns(new Mock<ServiceBusProcessor>().Object);
        await using var consumer = new AzureServiceBusEmailConsumer(options, services.GetRequiredService<IServiceScopeFactory>(),
            NullLogger<AzureServiceBusEmailConsumer>.Instance, Options.Create(new EmailDispatchOptions { DefaultDbAlias = "test" }), client.Object);
        var lost = new Mock<ServiceBusReceiver>();
        var lockLost = new ServiceBusException("Synthetic lock expiry", ServiceBusFailureReason.MessageLockLost);
        if (accepted)
            lost.Setup(r => r.CompleteMessageAsync(It.IsAny<ServiceBusReceivedMessage>(), It.IsAny<CancellationToken>()))
                .Callback(() => Assert.Equal("ENVIADO", persisted.EstadoEnvio)).ThrowsAsync(lockLost);
        else
            lost.Setup(r => r.DeadLetterMessageAsync(It.IsAny<ServiceBusReceivedMessage>(), It.IsAny<string>(), It.IsAny<string>(), It.IsAny<CancellationToken>()))
                .Callback(() => Assert.Equal("ENVIO_INCIERTO", persisted.EstadoEnvio)).ThrowsAsync(lockLost);

        var error = await Assert.ThrowsAsync<ServiceBusException>(() => Deliver(consumer, lost.Object, 1));
        Assert.Equal(ServiceBusFailureReason.MessageLockLost, error.Reason);
        Assert.Single(lost.Invocations);
        Assert.Equal(accepted ? "ENVIADO" : "ENVIO_INCIERTO", persisted.EstadoEnvio);
        Assert.Equal(1, persisted.Intento);
        if (accepted) Assert.Equal("provider-accepted", persisted.ProviderMessageId);
        Assert.DoesNotContain("CANARY_SECRET", persisted.ErrorMessage ?? "");

        var redelivery = new Mock<ServiceBusReceiver>();
        await Deliver(consumer, redelivery.Object, 2);
        Assert.Single(redelivery.Invocations);
        Assert.Equal(accepted ? nameof(ServiceBusReceiver.CompleteMessageAsync) : nameof(ServiceBusReceiver.DeadLetterMessageAsync),
            redelivery.Invocations[0].Method.Name);
        provider.Verify(p => p.SendAsync(It.IsAny<RaEmailOutbox>(), It.IsAny<CancellationToken>()), Times.Once);
    }

    private static Task Deliver(AzureServiceBusEmailConsumer consumer, ServiceBusReceiver receiver, int delivery)
    {
        var envelope = new EmailQueueMessageV1 { IdEmailOutbox = 42, MessageId = "lock-message", CorrelationId = "lock-correlation", ProveedorEnvio = "TEST" };
        var message = ServiceBusModelFactory.ServiceBusReceivedMessage(
            body: BinaryData.FromString(JsonSerializer.Serialize(envelope)), messageId: envelope.MessageId,
            correlationId: envelope.CorrelationId, deliveryCount: delivery);
        var callback = typeof(AzureServiceBusEmailConsumer).GetMethod("ProcessMessageAsync", BindingFlags.Instance | BindingFlags.NonPublic)!;
        return (Task)callback.Invoke(consumer, [new ProcessMessageEventArgs(message, receiver, default)])!;
    }
}
