using System.Globalization;
using DocuArchi.Api.Infrastructure.DependencyInjection;
using MiApp.Models.Models.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud;
using MiApp.Models.Models.DocumentProcessing.Ocr;
using MiApp.Models.Models.GestorDocumental.AlmacenamientoDocumental.Physical;
using MiApp.Repository.DataAccess;
using MiApp.Repository.Repositorio.DataAccess;
using MiApp.Repository.Repositorio.GestorDocumental.AlmacenamientoDocumental.StorageRoute;
using MiApp.Repository.Repositorio.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud;
using MiApp.Services.Service.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;
using Moq;
using Xunit;

namespace TramiteDiasVencimiento.Tests;

public sealed class StorageProcessingDomainTests
{
    private const string HashA = "aaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaa";
    private static StorageProcessingIdentity Identity(string scope = "A", string cabinet = "G") => new(new("da", scope), cabinet, 7);
    private static (OcrProfileConfig, OcrEngineConfig) Profile() => (new() { ProfileKey = "p", IsActive = true, EngineConfigId = 3, MaxFileBytes = 500, MaxPages = 10 }, new() { Id = 3, IsActive = true, EngineKey = "e", Provider = "local", Languages = "spa" });

    [Fact]
    public void CanonicalIdentity_UsesIndependentReferenceVectorAndSeparatesScopes()
    {
        // Reference computed independently with Python struct.pack('>I', byte-length) and hashlib.sha256.
        Assert.Equal("491bc665e784a577dfe9da32ac51623026addc0477c5595a1182d592c20e32ea", StorageProcessingCanonicalIdentity.Document(Identity()).Digest);
        Assert.NotEqual(StorageProcessingCanonicalIdentity.Document(Identity()).Digest, StorageProcessingCanonicalIdentity.Document(Identity("B")).Digest);
        Assert.NotEqual(StorageProcessingCanonicalIdentity.Document(Identity()).Digest, StorageProcessingCanonicalIdentity.Document(Identity(cabinet: "H")).Digest);
        Assert.NotEqual(StorageProcessingCanonicalIdentity.Encode("v1", "a|b", "c"), StorageProcessingCanonicalIdentity.Encode("v1", "a", "b|c"));
        Assert.NotEqual(StorageProcessingCanonicalIdentity.Encode("v1", (string?)null), StorageProcessingCanonicalIdentity.Encode("v1", ""));
        Assert.Equal(StorageProcessingCanonicalIdentity.Encode("v1", "é"), StorageProcessingCanonicalIdentity.Encode("v1", "e\u0301"));
        Assert.Throws<StorageProcessingException>(() => StorageProcessingCanonicalIdentity.RequireEquivalent(new(HashA, "AQ=="), new(HashA, "Ag==")));
    }

    [Fact]
    public void Manifest_IsCompleteOrderedAndRejectsDuplicateOrInvalidInput()
    {
        StorageProcessingFile first = new(0, "f1", HashA, 100), second = new(1, "f2", new string('b', 64), 200);
        var manifest = StorageProcessingManifestVersion.Compute([first, second]);
        Assert.Equal(manifest.Content, StorageProcessingManifestVersion.Compute([second, first]).Content);
        Assert.NotEqual(manifest.Content, StorageProcessingManifestVersion.Compute([first]).Content);
        Assert.NotEqual(manifest.Content, StorageProcessingManifestVersion.Compute([first, second with { SizeBytes = 201 }]).Content);
        Assert.NotEqual(manifest.Content, StorageProcessingManifestVersion.Compute([first, second with { FileHash = new string('c',64) }]).Content);
        Assert.Throws<StorageProcessingException>(() => StorageProcessingManifestVersion.Compute([]));
        Assert.Throws<StorageProcessingException>(() => StorageProcessingManifestVersion.Compute([first, first]));
        Assert.Throws<StorageProcessingException>(() => StorageProcessingManifestVersion.Compute([first, second with { LogicalFileId = "f1" }]));
        Assert.Throws<StorageProcessingException>(() => StorageProcessingManifestVersion.Compute([first with { Ordinal = -1 }]));
        Assert.Throws<StorageProcessingException>(() => StorageProcessingManifestVersion.Compute([first with { FileHash = "invalid" }]));
    }

    [Theory]
    [InlineData(null, null, false)]
    [InlineData("disabled", "inherit", false)]
    [InlineData("enabled", "inherit", true)]
    [InlineData("enabled", "disabled", false)]
    [InlineData("disabled", "enabled", true)]
    [InlineData("enabled", "enabled", true)]
    [InlineData(null, "enabled", true)]
    public void Policy_DefaultInheritanceAndOverride(string? baseMode, string? cabinetMode, bool expected)
    {
        var (profile, engine) = Profile();
        StorageProcessingPolicy? Base() => baseMode is null ? null : new() { ScopeKey = "A", Mode = baseMode, Cabinet = "", ProfileKey = "p", MaxBytes = 400, Revision = 2 };
        StorageProcessingPolicy? Cabinet() => cabinetMode is null ? null : new() { ScopeKey = "A", Mode = cabinetMode, Cabinet = "G", ProfileKey = "p", MaxPages = 5, Revision = 3 };
        var effective = new StorageProcessingPolicyResolver().Resolve(Base(), Cabinet(), profile, engine);
        Assert.Equal(expected, effective.Enabled);
        Assert.Equal(expected, effective.CanDispatch);
        if (expected) { Assert.Equal(baseMode is null ? 500UL : 400UL, effective.MaxBytes); Assert.Equal(cabinetMode is null ? 10 : 5, effective.MaxPages); Assert.NotNull(effective.ProfileVersion); }
    }

    [Fact]
    public void Policy_PauseDoesNotCancelRunningWorkAndLimitsCannotExceedProfile()
    {
        var (profile, engine) = Profile();
        var policy = new StorageProcessingPolicy { ScopeKey = "A", Cabinet = "", Mode = "enabled", ProfileKey = "p", Paused = true, MaxBytes = 999, MaxPages = 99 };
        var resolver = new StorageProcessingPolicyResolver();
        var paused = resolver.Resolve(policy, null, profile, engine);
        Assert.True(paused.Enabled); Assert.False(paused.CanDispatch);
        Assert.Equal(500UL, paused.MaxBytes); Assert.Equal(10, paused.MaxPages);
        Assert.True(StorageProcessingPolicyResolver.ShouldPausePending("ready", paused));
        Assert.False(StorageProcessingPolicyResolver.ShouldPausePending("dispatched", paused));
        policy.Paused = false;
        Assert.True(resolver.Resolve(policy, null, profile, engine).CanDispatch);
        profile.IsActive = false;
        Assert.Throws<StorageProcessingException>(() => resolver.Resolve(policy, null, profile, engine));
    }

    [Fact]
    public void ExtractionIdentity_ChangesWithProfileAndExtractorButNotRequestOrUser()
    {
        var a = StorageProcessingCanonicalIdentity.Intent(Identity(), HashA, "extract", "p", HashA, "extractor-v1");
        Assert.Equal(a, StorageProcessingCanonicalIdentity.Intent(Identity(), HashA, "extract", "p", HashA, "extractor-v1"));
        Assert.NotEqual(a, StorageProcessingCanonicalIdentity.Intent(Identity(), HashA, "extract", "p", new string('b',64), "extractor-v1"));
        Assert.NotEqual(a, StorageProcessingCanonicalIdentity.Intent(Identity(), HashA, "extract", "p", HashA, "extractor-v2"));
        var (profile, engine) = Profile();
        var version = StorageProcessingCanonicalIdentity.ProfileVersion(profile, engine, 100, 2);
        profile.Deskew = true;
        Assert.NotEqual(version, StorageProcessingCanonicalIdentity.ProfileVersion(profile, engine, 100, 2));
        Assert.Equal("{\"a\":1,\"b\":2}", StorageProcessingCanonicalIdentity.CanonicalJson("{\"b\":2.0,\"a\":1}"));
        Assert.Throws<StorageProcessingException>(() => StorageProcessingCanonicalIdentity.CanonicalJson("{\"a\":1,\"a\":2}"));
    }

    public static IEnumerable<object[]> StatePairs()
    {
        foreach (var from in StorageProcessingIntentStateMachine.States)
            foreach (var to in StorageProcessingIntentStateMachine.States) yield return [from, to];
    }
    [Theory]
    [MemberData(nameof(StatePairs))]
    public void StateMatrix_IsExhaustive(string from, string to)
    {
        var allowed = new Dictionary<string, string[]> {
            ["waiting_physical_confirmation"] = ["ready","paused","failed","cancelled","obsolete"],
            ["ready"] = ["paused","dispatched","cancelled","obsolete"], ["paused"] = ["ready","cancelled","obsolete"],
            ["dispatched"] = ["completed","failed","obsolete","cancelled"], ["failed"] = ["ready","paused","cancelled","obsolete"],
            ["completed"] = ["obsolete"], ["cancelled"] = [], ["obsolete"] = []
        };
        var context = new StorageProcessingTransitionContext(true, true, to != "paused", true, true, true, true, true, true);
        if (allowed[from].Contains(to)) StorageProcessingIntentStateMachine.Validate(from, to, context);
        else Assert.Throws<StorageProcessingException>(() => StorageProcessingIntentStateMachine.Validate(from, to, context));
    }
    [Fact]
    public void StateMachine_RequiresPhysicalConfirmationAndRealCompletion()
    {
        Assert.Throws<StorageProcessingException>(() => StorageProcessingIntentStateMachine.Validate("waiting_physical_confirmation", "ready", new()));
        Assert.Throws<StorageProcessingException>(() => StorageProcessingIntentStateMachine.Validate("dispatched", "completed", new()));
        Assert.Throws<StorageProcessingException>(() => StorageProcessingIntentStateMachine.Validate("failed", "ready", new(true, true, true)));
        Assert.Throws<StorageProcessingException>(() => StorageProcessingIntentStateMachine.Validate("dispatched", "cancelled", new()));
    }

    [Fact]
    public async Task IdentityResolver_UsesConfiguredBaseAndCanonicalMetadataWithoutUser()
    {
        var connections = new Mock<IDbConnectionFactory>();
        connections.Setup(x => x.GetAvailableAliases()).Returns(["da"]);
        var routes = new Mock<IStorageRouteRepository>();
        routes.Setup(x => x.GetRoutesAsync("g", "da")).ReturnsAsync([new StorageRouteModel { NombreGabinete = "G" }]);
        var resolver = new StorageProcessingIdentityResolver(connections.Object, routes.Object,
            Options.Create(new StorageProcessingOptions { BaseScopes = new() { ["da"] = "stable-base" } }));
        var identity = await resolver.ResolveAsync("DA", "g", 7);
        Assert.Equal(new(new("da", "stable-base"), "G", 7), identity);
        Assert.Equal(identity, await resolver.ResolveAsync("DA", "g", 7));
        await Assert.ThrowsAsync<StorageProcessingException>(() => resolver.ResolveAsync("unknown", "g", 7));
        await Assert.ThrowsAsync<StorageProcessingException>(() => resolver.ResolveAsync("da", "g;DROP", 7));
        var missing = new StorageProcessingIdentityResolver(connections.Object, routes.Object, Options.Create(new StorageProcessingOptions()));
        await Assert.ThrowsAsync<StorageProcessingException>(() => missing.ResolveAsync("da", "g", 7));
        routes.Setup(x => x.GetRoutesAsync("g", "da")).ReturnsAsync([new StorageRouteModel { NombreGabinete = "G" }, new StorageRouteModel { NombreGabinete = "g" }]);
        await Assert.ThrowsAsync<StorageProcessingException>(() => resolver.ResolveAsync("da", "g", 7));
    }

    [Fact]
    public void Composition_RegistersScopedInternalModuleWithoutAdditionalWorker()
    {
        var services = new ServiceCollection();
        var connection = new Mock<IDbConnectionFactory>();
        var config = new ConfigurationBuilder().AddInMemoryCollection(new Dictionary<string,string?> {
            ["DocumentProcessing:StorageIntegration:BaseScopes:da"] = "stable-base"
        }).Build();
        services.AddLogging();
        services.AddSingleton<IConfiguration>(config);
        services.AddSingleton(connection.Object);
        services.AddScoped<IDapperCrudEngine, DapperCrudEngine>();
        services.AddDocumentProcessing(config);
        services.AddScoped<MiApp.Services.Service.GestorDocumental.AlmacenamientoDocumental.Builders.IStoragePlanBuilder>(
            _ => Mock.Of<MiApp.Services.Service.GestorDocumental.AlmacenamientoDocumental.Builders.IStoragePlanBuilder>());
        using var provider = services.BuildServiceProvider(new ServiceProviderOptions { ValidateScopes = true });
        using var scope = provider.CreateScope();
        Assert.Throws<InvalidOperationException>(() => provider.GetRequiredService<IStorageProcessingAdmissionService>());
        Assert.NotNull(scope.ServiceProvider.GetRequiredService<IStorageProcessingAdmissionService>());
        Assert.NotNull(scope.ServiceProvider.GetRequiredService<IStorageProcessingIdentityResolver>());
        Assert.NotNull(scope.ServiceProvider.GetRequiredService<IStorageProcessingPolicyResolver>());
        Assert.NotNull(scope.ServiceProvider.GetRequiredService<IStorageProcessingPolicyRepository>());
        Assert.NotNull(scope.ServiceProvider.GetRequiredService<IStorageProcessingIntentRepository>());
        Assert.NotNull(scope.ServiceProvider.GetRequiredService<IStorageProcessingManifestRepository>());
        Assert.NotNull(scope.ServiceProvider.GetRequiredService<IStorageProcessingExtractionLinkRepository>());
        var registrations = services.Where(x => x.ServiceType.Namespace?.Contains("IntegracionAlmacenamientoContextoSolicitud") == true && x.ServiceType != typeof(IOptions<StorageProcessingOptions>));
        Assert.All(registrations, r => Assert.Equal(ServiceLifetime.Scoped, r.Lifetime));
        Assert.DoesNotContain(services, r => r.ImplementationType?.Name.Contains("StorageProcessingWorker") == true);
    }
}
