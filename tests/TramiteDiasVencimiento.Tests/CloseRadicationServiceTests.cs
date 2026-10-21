using System.Text.Json;
using Microsoft.Extensions.Logging;
using MiApp.DTOs.DTOs.Radicacion.Terminar;
using MiApp.Models.Models.Radicacion.Terminar;
using MiApp.Repository.Repositorio.Radicacion.Terminar;
using MiApp.Services.Service.Radicacion.Terminar;
using Moq;
using Xunit;

namespace TramiteDiasVencimiento.Tests;

public sealed class CloseRadicationServiceTests
{
    [Theory]
    [InlineData(null, "1.0", true)]
    [InlineData("", "1.0", true)]
    [InlineData("key", "2.0", true)]
    [InlineData("key", "1.0", false)]
    public async Task InvalidRequestsNeverReachPersistence(string? key, string version, bool confirmed)
    {
        var repo = new Mock<ICloseRadicationRepository>(MockBehavior.Strict);
        var service = new CloseRadicationService(repo.Object, new CaptureLogger());
        var response = await service.CloseAsync(1,1,"da",key,new() { PolicyVersion=version, Confirmed=confirmed },"request:422","127.0.0.1",default);
        Assert.False(response.success); Assert.Equal("RADICATION_CLOSE_INVALID_REQUEST",response.message);
        repo.VerifyNoOtherCalls();
    }

    [Fact]
    public async Task KnownCauseAndSecondaryRollbackRemainInternal_ResponseAndLogAreSafeAndCorrelated()
    {
        var secret = "password=secret-value SELECT sensitive C:\\private\\file" + new string('x',5000);
        var cause = new InvalidOperationException(secret);
        var failure = new CloseRadicationException(CloseRadicationFailureKind.Unexpected,"audit","DATABASE_OPERATION_FAILED",cause)
        { RollbackFailure = new InvalidOperationException(secret) };
        var repo = new Mock<ICloseRadicationRepository>();
        repo.Setup(x=>x.CloseAsync(It.IsAny<CloseRadicationCommand>(),It.IsAny<Func<RadicationCompletionPolicyRecord,bool>>(),It.IsAny<CancellationToken>())).ThrowsAsync(failure);
        var logger = new CaptureLogger();
        var response = await new CloseRadicationService(repo.Object,logger).CloseAsync(1,1,"da","private-key",
            new() { PolicyVersion="1.0",Confirmed=true },"request:422","127.0.0.1",default);
        Assert.Same(cause,failure.InnerException);
        Assert.Equal("request:422",response.meta!.RequestId);
        Assert.Equal("audit",response.meta.Metadata!["Stage"]);
        Assert.Equal("DATABASE_OPERATION_FAILED",response.meta.Metadata["TechnicalCode"]);
        Assert.Equal(true,response.meta.Metadata["RollbackFailed"]);
        var serialized=JsonSerializer.Serialize(response);
        Assert.DoesNotContain("secret-value",serialized); Assert.DoesNotContain("C:\\",serialized);
        Assert.DoesNotContain("private-key",serialized);
        var log=Assert.Single(logger.Messages);
        Assert.Contains("request:422",log); Assert.Contains("DATABASE_OPERATION_FAILED",log);
        Assert.DoesNotContain("secret-value",log); Assert.DoesNotContain("private-key",log);
    }

    private sealed class CaptureLogger : ILogger<CloseRadicationService>
    {
        public List<string> Messages { get; } = [];
        public IDisposable? BeginScope<TState>(TState state) where TState:notnull => null;
        public bool IsEnabled(LogLevel level)=>true;
        public void Log<TState>(LogLevel level,EventId id,TState state,Exception? ex,Func<TState,Exception?,string> formatter)
        { Assert.Null(ex); Messages.Add(formatter(state,ex)); }
    }
}
