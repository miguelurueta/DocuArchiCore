using System.Text.Json;
using MiApp.DTOs.DTOs.Email.Queue;
using MiApp.Services.Service.Email.Queue;
using Microsoft.Extensions.Logging.Abstractions;
using Moq;
using Xunit;

public sealed class EmailQueueSenderContractTests
{
    [Fact]
    public async Task V1RoundtripPreservesOutboxPointerWithoutSenderDuplication()
    {
        var message = new EmailQueueMessageV1 { IdEmailOutbox = 25, MessageId = "message", CorrelationId = "correlation" };
        var json = JsonSerializer.Serialize(message);
        Assert.DoesNotContain("FromEmail", json);
        var roundtrip = JsonSerializer.Deserialize<EmailQueueMessageV1>(json)!;
        var bus = new Mock<IMessageBus>(MockBehavior.Strict);
        bus.Setup(b => b.PublishAsync(It.Is<EmailQueueMessageV1>(m => m.IdEmailOutbox == 25 && m.MessageId == "message" && m.CorrelationId == "correlation"), It.IsAny<CancellationToken>())).Returns(Task.CompletedTask);
        await new ServicioColaCorreo(bus.Object, NullLogger<ServicioColaCorreo>.Instance).PublicarAsync(roundtrip, default);
        bus.VerifyAll();
    }
    [Theory]
    [InlineData(0, "message", "correlation")]
    [InlineData(-1, "message", "correlation")]
    [InlineData(1, "", "correlation")]
    [InlineData(1, "message", "")]
    public async Task RejectsInvalidEnvelopeBeforePublishing(long id, string message, string correlation)
    {
        var bus = new Mock<IMessageBus>(MockBehavior.Strict);
        var queue = new ServicioColaCorreo(bus.Object, NullLogger<ServicioColaCorreo>.Instance);
        await Assert.ThrowsAsync<ArgumentException>(() => queue.PublicarAsync(new() { IdEmailOutbox = id, MessageId = message, CorrelationId = correlation }, default));
        bus.VerifyNoOtherCalls();
    }
}
