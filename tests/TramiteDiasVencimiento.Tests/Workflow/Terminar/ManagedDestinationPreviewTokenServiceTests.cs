using Microsoft.AspNetCore.DataProtection;
using Microsoft.Extensions.Options;
using MiApp.Models.Models.Workflow.Terminar;
using MiApp.Services.Service.Workflow.Terminar;
using Xunit;

namespace TramiteDiasVencimiento.Tests.Workflow.Terminar;

public sealed class ManagedDestinationPreviewTokenServiceTests : IDisposable
{
    private readonly string _keyDirectory = Path.Combine(
        Path.GetTempPath(), $"scrum-418-token-{Guid.NewGuid():N}");

    [Fact]
    public void IssueAndValidate_RoundTripsAuthenticatedContext()
    {
        var service = CreateService();

        var token = service.Issue(ReadyResolution());
        var result = service.Validate(token);

        Assert.True(result.IsValid);
        Assert.Equal(501, result.Payload!.TaskId);
        Assert.Equal(17, result.Payload.TokenVersion);
        Assert.Equal(41, result.Payload.TemplateId);
        Assert.Equal(new string('A', 64), result.Payload.Fingerprint);
    }

    [Theory]
    [InlineData("altered")]
    [InlineData("truncated")]
    public void Validate_RejectsModifiedTokens(string mutation)
    {
        var service = CreateService();
        var token = service.Issue(ReadyResolution());
        var changed = mutation == "truncated"
            ? token[..(token.Length / 2)]
            : token[..^1] + (token[^1] == 'A' ? 'B' : 'A');

        Assert.False(service.Validate(changed).IsValid);
    }

    [Fact]
    public void Validate_RejectsAnotherPurposeOrSchemaVersion()
    {
        var token = CreateService().Issue(ReadyResolution());

        Assert.False(CreateService(purpose: "another-purpose").Validate(token).IsValid);
        Assert.False(CreateService(schemaVersion: 2).Validate(token).IsValid);
    }

    [Fact]
    public void Token_IsPortableAcrossProvidersUsingTheSamePersistentKeyRing()
    {
        var issuer = CreateService();
        var validator = CreateService();

        Assert.True(validator.Validate(issuer.Issue(ReadyResolution())).IsValid);
    }

    [Fact]
    public void Constructor_FailsClosedWithoutSharedKeyRingConfirmation()
    {
        Directory.CreateDirectory(_keyDirectory);
        var options = Options.Create(new ManagedDestinationPreviewTokenOptions
        {
            SchemaVersion = 1,
            Purpose = "scrum-418-managed-preview",
            TimeToLive = TimeSpan.FromMinutes(5),
            SharedKeyRingConfirmed = false
        });

        Assert.Throws<OptionsValidationException>(() => new ManagedDestinationPreviewTokenService(
            DataProtectionProvider.Create(new DirectoryInfo(_keyDirectory)), options));
    }

    [Fact]
    public void Validate_RejectsExpiredPayloadAgainstCurrentClock()
    {
        var token = CreateService().Issue(ReadyResolution());
        var future = new FixedTimeProvider(DateTimeOffset.UtcNow.AddMinutes(10));

        Assert.False(CreateService(timeProvider: future).Validate(token).IsValid);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(29)]
    [InlineData(901)]
    public void Constructor_RejectsTtlOutsideAllowedRange(int seconds)
    {
        Assert.Throws<OptionsValidationException>(() => CreateService(ttl: TimeSpan.FromSeconds(seconds)));
    }

    private ManagedDestinationPreviewTokenService CreateService(
        int schemaVersion = 1,
        string purpose = "scrum-418-managed-preview",
        TimeSpan? ttl = null,
        TimeProvider? timeProvider = null)
    {
        Directory.CreateDirectory(_keyDirectory);
        return new ManagedDestinationPreviewTokenService(
            DataProtectionProvider.Create(new DirectoryInfo(_keyDirectory)),
            Options.Create(new ManagedDestinationPreviewTokenOptions
            {
                SchemaVersion = schemaVersion,
                Purpose = purpose,
                TimeToLive = ttl ?? TimeSpan.FromMinutes(5),
                SharedKeyRingConfirmed = true
            }),
            timeProvider);
    }

    private static WorkflowManagedDestinationResolution ReadyResolution() => new()
    {
        Status = WorkflowManagedDestinationStatus.Ready,
        RadicacionStateId = 801,
        TaskId = 501,
        TokenVersion = 17,
        ManagementActorId = 71,
        WorkflowActorId = 91,
        RouteId = 22,
        SourceActivityId = 33,
        ResponseId = 601,
        TemplateId = 41,
        InternalResponsibleId = 81,
        DestinationWorkflowUserId = 92,
        DestinationWorkflowGroupId = 12,
        DestinationActivityId = 44,
        DestinationLabel = "Destino - Gestión",
        PolicyVersion = "1.0",
        Fingerprint = new string('A', 64),
        SuccessorPlan = new ManagedDestinationSuccessorPlan(22, 44, 92, 12)
    };

    public void Dispose()
    {
        if (Directory.Exists(_keyDirectory)) Directory.Delete(_keyDirectory, recursive: true);
    }

    private sealed class FixedTimeProvider(DateTimeOffset utcNow) : TimeProvider
    {
        public override DateTimeOffset GetUtcNow() => utcNow;
    }
}
