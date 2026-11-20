using System.Collections.Concurrent;
using System.Diagnostics;
using Azure;
using Azure.Communication.Email;
using DocuArchi.Api.Infrastructure.DependencyInjection;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Diagnostics.HealthChecks;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Logging.Abstractions;
using Microsoft.Extensions.Options;
using MiApp.Models.Models.Email;
using MiApp.Services.Service.Email;
using MiApp.Services.Service.Email.Attachments;
using MiApp.Services.Service.Email.Providers.Azure;
using MiApp.Services.Service.Email.Queue;
using Moq;
using Xunit;

public sealed class Scrum247AzureProviderTests
{
    private static RaEmailOutbox Outbox() => new()
    {
        MessageId = Guid.NewGuid().ToString("N"), CorrelationId = Guid.NewGuid().ToString("N"),
        FromEmail = "company@example.invalid", ToEmails = "[\"recipient@example.invalid\"]",
        Subject = "Synthetic", TextBody = "Synthetic body", CreatedBy = "42"
    };

    private static (AzureCommunicationServicesEmailProvider Provider, Mock<EmailClient> Client) Adapter(
        EmailAcsOptions? options = null, ILogger<AzureCommunicationServicesEmailProvider>? logger = null)
    {
        var client = new Mock<EmailClient>(MockBehavior.Strict);
        var operation = new Mock<EmailSendOperation>(); operation.SetupGet(o => o.Id).Returns("synthetic-operation");
        client.Setup(c => c.SendAsync(WaitUntil.Started, It.IsAny<EmailMessage>(), It.IsAny<CancellationToken>())).ReturnsAsync(operation.Object);
        return (new(Options.Create(options ?? new EmailAcsOptions { ConnectionString = "synthetic-config-not-used" }),
            logger ?? NullLogger<AzureCommunicationServicesEmailProvider>.Instance, client.Object), client);
    }

    [Theory]
    [InlineData("trace", "EMAIL_PROVIDER_TRACE_INVALID")]
    [InlineData("correlation", "EMAIL_PROVIDER_TRACE_INVALID")]
    [InlineData("subject", "EMAIL_PROVIDER_CONTENT_INVALID")]
    [InlineData("header", "EMAIL_PROVIDER_CONTENT_INVALID")]
    [InlineData("body", "EMAIL_PROVIDER_CONTENT_INVALID")]
    [InlineData("provider", "EMAIL_PROVIDER_TYPE_UNSUPPORTED")]
    [InlineData("type", "EMAIL_PROVIDER_TYPE_UNSUPPORTED")]
    [InlineData("certificate", "EMAIL_PROVIDER_TYPE_UNSUPPORTED")]
    public async Task InvalidPersistedContentIsRejectedBeforeSdk(string defect, string expected)
    {
        var fixture = Adapter(); var row = Outbox();
        switch (defect)
        {
            case "trace": row.MessageId = ""; break;
            case "correlation": row.CorrelationId = ""; break;
            case "subject": row.Subject = " "; break;
            case "header": row.Subject = "Header\r\nInjected: value"; break;
            case "body": row.TextBody = ""; break;
            case "provider": row.ProveedorEnvio = "CERTIMAIL"; break;
            case "type": row.TipoEnvio = "CERTIFICADO"; break;
            case "certificate": row.RequiereCertificado = 1; break;
        }
        var result = await fixture.Provider.SendAsync(row, default);
        Assert.False(result.Success); Assert.True(result.PermanentFailure); Assert.Equal(expected, result.ErrorCode);
        fixture.Client.Verify(c => c.SendAsync(It.IsAny<WaitUntil>(), It.IsAny<EmailMessage>(), It.IsAny<CancellationToken>()), Times.Never);
    }

    [Theory]
    [InlineData(0, 10, 10)] [InlineData(301, 10, 10)] [InlineData(30, 0, 10)] [InlineData(30, 10, 501)]
    public async Task InvalidLocalLimitsNeverInvokeSdk(int timeout, int body, int subject)
    {
        var fixture = Adapter(new EmailAcsOptions { ConnectionString = "synthetic-config-not-used",
            TimeoutSeconds = timeout, MaxBodyLength = body, MaxSubjectLength = subject });
        Assert.Equal("EMAIL_PROVIDER_CONFIGURATION_INVALID", (await fixture.Provider.SendAsync(Outbox(), default)).ErrorCode);
        fixture.Client.VerifyNoOtherCalls();
    }

    [Fact]
    public void MappingPreservesEachBodyBoundaryRecipientsAndAttachmentBytes()
    {
        var row = Outbox(); row.Subject = "12345"; row.HtmlBody = "12345"; row.TextBody = "ABCDE";
        row.CcEmails = "[{\"Email\":\"cc@example.invalid\"}]"; row.BccEmails = "[{\"email\":\"bcc@example.invalid\"}]";
        var mapper = new AzureCommunicationEmailMapper();
        var options = new EmailAcsOptions { MaxBodyLength = 5, MaxSubjectLength = 5, SenderAddress = "global@example.invalid" };
        Assert.True(mapper.IntentarPrepararMensaje(row, [new("document.pdf", "application/pdf", [1, 2, 3])], options, out var message, out var code));
        Assert.Null(code); Assert.Equal(row.FromEmail, message!.SenderAddress);
        Assert.Equal("cc@example.invalid", Assert.Single(message.Recipients.CC).Address);
        Assert.Equal("bcc@example.invalid", Assert.Single(message.Recipients.BCC).Address);
        Assert.Equal(row.HtmlBody, message.Content.Html); Assert.Equal(row.TextBody, message.Content.PlainText);
        Assert.Equal(new byte[] { 1, 2, 3 }, Assert.Single(message.Attachments).Content.ToArray());
        row.HtmlBody += "!";
        Assert.False(mapper.IntentarPrepararMensaje(row, [], options, out message, out code));
        Assert.Null(message); Assert.Equal("EMAIL_PROVIDER_CONTENT_INVALID", code);
    }

    [Theory]
    [InlineData(400)] [InlineData(401)] [InlineData(403)] [InlineData(429)] [InlineData(503)]
    public async Task RemoteExceptionIdentityAndHttpStatusArePreservedWithoutRetries(int status)
    {
        var fixture = Adapter(); var error = new RequestFailedException(status, "SYNTHETIC_SECRET_NOT_FOR_LOGGING");
        fixture.Client.Setup(c => c.SendAsync(WaitUntil.Started, It.IsAny<EmailMessage>(), It.IsAny<CancellationToken>())).ThrowsAsync(error);
        var actual = await Assert.ThrowsAsync<RequestFailedException>(() => fixture.Provider.SendAsync(Outbox(), default));
        Assert.Same(error, actual); Assert.Equal(status, actual.Status);
        fixture.Client.Verify(c => c.SendAsync(WaitUntil.Started, It.IsAny<EmailMessage>(), It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task LinkedTimeoutCancelsTheSingleSdkCallWithoutCancellingItsCaller()
    {
        var fixture = Adapter(new EmailAcsOptions { ConnectionString = "synthetic-config-not-used", TimeoutSeconds = 1 });
        using var caller = new CancellationTokenSource();
        CancellationToken received = default;
        fixture.Client.Setup(c => c.SendAsync(WaitUntil.Started, It.IsAny<EmailMessage>(), It.IsAny<CancellationToken>()))
            .Returns(async (WaitUntil _, EmailMessage _, CancellationToken ct) =>
            { received = ct; await Task.Delay(Timeout.Infinite, ct); throw new InvalidOperationException("unreachable"); });
        await Assert.ThrowsAnyAsync<OperationCanceledException>(() => fixture.Provider.SendAsync(Outbox(), caller.Token));
        Assert.NotEqual(caller.Token, received); Assert.True(received.IsCancellationRequested); Assert.False(caller.IsCancellationRequested);
        fixture.Client.Verify(c => c.SendAsync(WaitUntil.Started, It.IsAny<EmailMessage>(), It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task CallerCancellationStopsBeforeSdkInvocation()
    {
        var fixture = Adapter(); using var cancellation = new CancellationTokenSource(); cancellation.Cancel();
        await Assert.ThrowsAnyAsync<OperationCanceledException>(() => fixture.Provider.SendAsync(Outbox(), cancellation.Token));
        fixture.Client.VerifyNoOtherCalls();
    }

    [Fact]
    public async Task MissingAcceptedOperationIdRemainsAnUnknownOutcome()
    {
        var fixture = Adapter(); var operation = new Mock<EmailSendOperation>(); operation.SetupGet(o => o.Id).Returns("");
        fixture.Client.Setup(c => c.SendAsync(WaitUntil.Started, It.IsAny<EmailMessage>(), It.IsAny<CancellationToken>())).ReturnsAsync(operation.Object);
        await Assert.ThrowsAsync<InvalidOperationException>(() => fixture.Provider.SendAsync(Outbox(), default));
        fixture.Client.Verify(c => c.SendAsync(WaitUntil.Started, It.IsAny<EmailMessage>(), It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task ActivityAndLogsExposeControlledMetadataWithoutRawErrorOrBody()
    {
        const string canary = "SYNTHETIC_SECRET_NOT_FOR_LOGGING";
        var activities = new ConcurrentBag<Activity>();
        using var listener = new ActivityListener { ShouldListenTo = s => s.Name == "MiApp.Email.Azure",
            Sample = (ref ActivityCreationOptions<ActivityContext> _) => ActivitySamplingResult.AllDataAndRecorded,
            ActivityStopped = activities.Add };
        ActivitySource.AddActivityListener(listener);
        var logs = new CapturedLog(); var fixture = Adapter(logger: logs); var row = Outbox(); row.TextBody = canary;
        fixture.Client.Setup(c => c.SendAsync(WaitUntil.Started, It.IsAny<EmailMessage>(), It.IsAny<CancellationToken>()))
            .ThrowsAsync(new RequestFailedException(503, canary));
        await Assert.ThrowsAsync<RequestFailedException>(() => fixture.Provider.SendAsync(row, default));
        var activity = Assert.Single(activities, a => a.GetTagItem("email.message_id")?.ToString() == row.MessageId);
        Assert.Equal(ActivityStatusCode.Error, activity.Status); Assert.Equal("AzureEmailProvider.Send", activity.OperationName);
        Assert.Equal(503, activity.GetTagItem("http.response.status_code"));
        Assert.Equal(row.CorrelationId, activity.GetTagItem("email.correlation_id"));
        var output = logs.Text + string.Join(";", activity.TagObjects.Select(t => t.Key + "=" + t.Value));
        Assert.DoesNotContain(canary, output); Assert.Contains("durationMs=", logs.Text); Assert.Contains("requestId=", logs.Text);
        Assert.All(logs.Errors, error => Assert.Null(error));
    }

    [Theory]
    [InlineData(false, false, HealthStatus.Healthy)]
    [InlineData(true, false, HealthStatus.Unhealthy)]
    [InlineData(true, true, HealthStatus.Degraded)]
    public async Task PassiveHealthDistinguishesDisabledInvalidAndRemoteNotChecked(bool enabled, bool configured, HealthStatus expected)
    {
        var check = new AzureCommunicationHealthCheck(Options.Create(new EmailAcsOptions {
            ConnectionString = configured ? "synthetic-config-not-used" : null }), Options.Create(new EmailQueueOptions { UseAzureServiceBus = enabled }));
        var result = await check.CheckHealthAsync(new HealthCheckContext()); Assert.Equal(expected, result.Status);
        Assert.DoesNotContain("synthetic-config", result.Description!);
        if (configured) Assert.Contains("remote connectivity not checked", result.Description!);
    }

    [Fact]
    public async Task ModularDiUsesTheRegisteredMapperAndRetainsPublishedConstructor()
    {
        Assert.NotNull(typeof(AzureCommunicationServicesEmailProvider).GetConstructor([
            typeof(IOptions<EmailAcsOptions>), typeof(ILogger<AzureCommunicationServicesEmailProvider>), typeof(EmailClient)]));
        var mapper = new Mock<IAzureCommunicationEmailMapper>(MockBehavior.Strict);
        EmailMessage? message = null; string? code = "EMAIL_PROVIDER_TEST_REJECTED";
        mapper.Setup(m => m.IntentarPrepararMensaje(It.IsAny<RaEmailOutbox>(), It.IsAny<IReadOnlyList<EmailAttachmentContent>>(),
            It.IsAny<EmailAcsOptions>(), out message, out code)).Returns(false);
        var services = new ServiceCollection(); services.AddLogging(); services.AddSingleton(mapper.Object);
        var config = new ConfigurationBuilder().AddInMemoryCollection(new Dictionary<string, string?> {
            ["EmailDispatch:AzureAcs:ConnectionString"] = "synthetic-config-not-used" }).Build();
        services.AddEmailDispatchEngine(config);
        services.AddEmailDispatchEngine(config);
        using var provider = services.BuildServiceProvider(); using var scope = provider.CreateScope();
        var azure = Assert.Single(scope.ServiceProvider.GetServices<IEmailProvider>().OfType<AzureCommunicationServicesEmailProvider>());
        Assert.Equal(code, (await azure.SendAsync(Outbox(), default)).ErrorCode);
        mapper.Verify(m => m.IntentarPrepararMensaje(It.IsAny<RaEmailOutbox>(), It.IsAny<IReadOnlyList<EmailAttachmentContent>>(),
            It.IsAny<EmailAcsOptions>(), out message, out code), Times.Once);
        Assert.Single(provider.GetRequiredService<IOptions<HealthCheckServiceOptions>>().Value.Registrations, r => r.Name == "azure-email");
    }

    [Fact]
    public async Task ParallelSendsDoNotShareMutableMessageContent()
    {
        var fixture = Adapter();
        var sent = new ConcurrentBag<(string Subject, string? Body)>();
        var operation = new Mock<EmailSendOperation>(); operation.SetupGet(o => o.Id).Returns("synthetic-operation");
        fixture.Client.Setup(c => c.SendAsync(WaitUntil.Started, It.IsAny<EmailMessage>(), It.IsAny<CancellationToken>()))
            .Callback<WaitUntil, EmailMessage, CancellationToken>((_, message, _) => sent.Add((message.Content.Subject, message.Content.PlainText)))
            .ReturnsAsync(operation.Object);
        var results = await Task.WhenAll(Enumerable.Range(0, 20).Select(index => Task.Run(async () =>
        {
            var row = Outbox(); row.Subject = row.TextBody = "message-" + index;
            return await fixture.Provider.SendAsync(row, default);
        })));
        Assert.All(results, result => Assert.True(result.Success)); Assert.Equal(20, sent.Count);
        Assert.Equal(20, sent.Select(value => value.Subject).Distinct().Count());
        Assert.All(sent, value => Assert.Equal(value.Subject, value.Body));
    }

    private sealed class CapturedLog : ILogger<AzureCommunicationServicesEmailProvider>
    {
        public string Text = "";
        public List<Exception?> Errors { get; } = [];
        public IDisposable? BeginScope<TState>(TState state) where TState : notnull => null;
        public bool IsEnabled(LogLevel level) => true;
        public void Log<TState>(LogLevel level, EventId eventId, TState state, Exception? exception, Func<TState, Exception?, string> formatter)
        { Text += formatter(state, exception); Errors.Add(exception); }
    }
}
