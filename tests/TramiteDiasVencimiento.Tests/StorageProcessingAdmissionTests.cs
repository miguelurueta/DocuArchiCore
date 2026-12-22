using System.Data;
using System.Security.Cryptography;
using System.Text.Json;
using Dapper;
using Microsoft.Extensions.Logging.Abstractions;
using Microsoft.Extensions.Options;
using MiApp.Models.Models.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud;
using MiApp.Models.Models.GestorDocumental.AlmacenamientoDocumental.Core;
using MiApp.Models.Models.GestorDocumental.AlmacenamientoDocumental.Identity;
using MiApp.Models.Models.GestorDocumental.AlmacenamientoDocumental.Compensation;
using MiApp.Models.Models.GestorDocumental.AlmacenamientoDocumental.Exceptions;
using MiApp.Models.Models.GestorDocumental.AlmacenamientoDocumental.Input;
using MiApp.Models.Models.GestorDocumental.AlmacenamientoDocumental.Metadata;
using MiApp.Models.Models.GestorDocumental.AlmacenamientoDocumental.Validation;
using MiApp.Models.Models.GestorDocumental.AlmacenamientoDocumental.DiskQuota;
using MiApp.Models.Models.GestorDocumental.AlmacenamientoDocumental.Enums;
using MiApp.Repository.Repositorio.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud;
using MiApp.Repository.DataAccess;
using MiApp.Repository.Repositorio.DataAccess;
using MiApp.Repository.Repositorio.DocumentProcessing.Ocr.Configuration;
using MiApp.Repository.Repositorio.GestorDocumental.AlmacenamientoDocumental.StorageRoute;
using MiApp.Services.Service.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud;
using MiApp.Services.Service.GestorDocumental.AlmacenamientoDocumental.Builders;
using MiApp.Services.Service.GestorDocumental.AlmacenamientoDocumental.Physical;
using MiApp.Services.Service.GestorDocumental.AlmacenamientoDocumental;
using MiApp.Services.Service.GestorDocumental.AlmacenamientoDocumental.Validation;
using MiApp.Services.Service.GestorDocumental.AlmacenamientoDocumental.Metadata;
using MiApp.Services.Service.GestorDocumental.AlmacenamientoDocumental.Identity;
using MiApp.Services.Service.GestorDocumental.AlmacenamientoDocumental.Transaction;
using MiApp.Services.Service.GestorDocumental.AlmacenamientoDocumental.Compensation;
using MiApp.Services.Service.GestorDocumental.AlmacenamientoDocumental.CabinetIndexProviders;
using Moq;
using MySql.Data.MySqlClient;
using Xunit;

namespace TramiteDiasVencimiento.Tests;

public sealed class StorageProcessingAdmissionTests
{
    internal const string Hash = "aaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaa";
    internal static StorageProcessingIdentity Identity(long id = 7) => new(new("da", "scope-a"), "G", id);
    internal static StorageProcessingAdmission Admission(long id = 7) => new() {
        Identity = Identity(id), StorageOperationId = "store-" + id,
        Snapshot = new(2, new(true, false, "p", Hash, null, null, 1, 0), "G/1/1", "7.xml", [new(0, "7.pdf", Hash, 10)])
    };
    internal static StorageContext Context() => new() {
        DefaultDbAlias = "da", Usuario = "tester", UsuarioId = 1, RequestId = "scrum451-request", NombreGabinete = "G",
        RutaTemporalId = "temp", NombreDocumento = "document.pdf", ArchivosTemporales = []
    };

    [Fact]
    public async Task DisabledIntegration_DoesNotAccessPolicyPersistenceFilesOrOcr()
    {
        var policy = new Mock<IStorageProcessingPolicyRepository>(MockBehavior.Strict);
        var service = Build(new(), policy.Object);
        var context = Context();
        await service.PrepareAsync(context, new() { Identity = new() { IdAlmacen = 7 } });
        await service.EnlistAsync(context, Mock.Of<IDbConnection>(), Mock.Of<IDbTransaction>());
        Assert.Null(context.ProcessingAdmission);
        Assert.Equal(0, (await service.ReconcileAsync("da")).Confirmed);
        await service.RevalidateAfterMutationAsync("da","G",7,"disabled");
        policy.VerifyNoOtherCalls();
    }

    [Fact]
    public async Task DisabledCabinetPolicy_DoesNotRequireOcrConfigurationOrComputeFiles()
    {
        var policy=new Mock<IStorageProcessingPolicyRepository>(MockBehavior.Strict);
        policy.Setup(x=>x.GetAsync(Identity().Scope,"",default)).ReturnsAsync((StorageProcessingPolicy?)null);
        policy.Setup(x=>x.GetAsync(Identity().Scope,"G",default)).ReturnsAsync(new StorageProcessingPolicy { ScopeKey="scope-a",Cabinet="G",Mode="disabled" });
        var identities=new Mock<IStorageProcessingIdentityResolver>();identities.Setup(x=>x.ResolveAsync("da","G",7,default)).ReturnsAsync(Identity());
        var service=Build(new(){Enabled=true},policy.Object,identity:identities.Object);
        var context=Context();await service.PrepareAsync(context,new(){Identity=new(){IdAlmacen=7}});
        Assert.Null(context.ProcessingAdmission);
        policy.Verify(x=>x.GetAsync(Identity().Scope,"G",default),Times.Once());
    }

    [Theory]
    [InlineData("../escape", "7.xml", "7.pdf")]
    [InlineData("G/1", "../7.xml", "7.pdf")]
    [InlineData("G/1", "7.xml", "C:\\private\\7.pdf")]
    [InlineData("G/1", "7.xml", "7.pdf:stream")]
    public void RecoveryEnvelope_RejectsUnsafeRelativeLocations(string directory, string xml, string file)
    {
        var snapshot = Admission().Snapshot with { RelativeDirectory = directory, RequiredXml = xml, Files = [new(0, file, Hash, 10)] };
        Assert.Throws<StorageProcessingException>(() => StorageProcessingPhysicalManifest.Validate(snapshot));
    }

    [Theory]
    [InlineData("missing_second")]
    [InlineData("partial_temporary")]
    [InlineData("changed_hash")]
    [InlineData("missing_xml")]
    [InlineData("extra_companion")]
    [InlineData("complete")]
    [InlineData("complete_five")]
    [InlineData("extra_companion_five")]
    [InlineData("missing_second_five")]
    [InlineData("partial_temporary_five")]
    [InlineData("changed_hash_five")]
    [InlineData("missing_xml_five")]
    public async Task RealFileSet_ConfirmsOnlyCompleteUnchangedFiles(string situation)
    {
        var fiveDigits = situation.EndsWith("_five", StringComparison.Ordinal);
        situation = situation.Replace("_five", "", StringComparison.Ordinal);
        var companion = fiveDigits ? "7.00000" : "7.0000";
        var root = Path.Combine(Path.GetTempPath(), "scrum451-files-" + Guid.NewGuid().ToString("N"));
        var directory = Path.Combine(root, "G", "1");
        Directory.CreateDirectory(directory);
        try {
            var one = new byte[] { 1, 2, 3 }; var two = new byte[] { 4, 5, 6 };
            await File.WriteAllBytesAsync(Path.Combine(directory, "7.pdf"), one);
            if (situation != "missing_second") await File.WriteAllBytesAsync(Path.Combine(directory, companion), two);
            if (situation == "partial_temporary") await File.WriteAllTextAsync(Path.Combine(directory, companion + ".tmp"), "partial");
            if (situation == "extra_companion") await File.WriteAllBytesAsync(Path.Combine(directory, fiveDigits ? "7.00001" : "7.0001"), two);
            if (situation == "changed_hash") await File.WriteAllBytesAsync(Path.Combine(directory, "7.pdf"), two);
            if (situation != "missing_xml") await File.WriteAllTextAsync(Path.Combine(directory, "7.xml"), "<document />");
            var snapshot = Admission().Snapshot with { RelativeDirectory = "G/1", Files = [
                new(0, "7.pdf", Convert.ToHexStringLower(SHA256.HashData(one)), 3),
                new(1, companion, Convert.ToHexStringLower(SHA256.HashData(two)), 3)] };
            if (situation == "complete") {
                var manifest = await StorageProcessingPhysicalManifest.VerifyAsync(snapshot, root, new StoragePathResolver());
                Assert.Equal(2, manifest.Files.Count);
                Assert.Equal(manifest, await StorageProcessingPhysicalManifest.VerifyAsync(snapshot, root, new StoragePathResolver()), new ManifestComparer());
            } else await Assert.ThrowsAsync<StorageProcessingException>(() => StorageProcessingPhysicalManifest.VerifyAsync(snapshot, root, new StoragePathResolver()));
        }
        finally { Directory.Delete(root, true); }
    }

    private sealed class ManifestComparer : IEqualityComparer<StorageProcessingManifestDescriptor>
    {
        public bool Equals(StorageProcessingManifestDescriptor? x, StorageProcessingManifestDescriptor? y) => x?.Content == y?.Content;
        public int GetHashCode(StorageProcessingManifestDescriptor obj) => obj.Content.GetHashCode();
    }
    internal static StorageProcessingAdmissionService Build(StorageProcessingOptions options, IStorageProcessingPolicyRepository? policy = null,
        IStorageProcessingIntentRepository? intents = null, IStorageProcessingIdentityResolver? identity = null) => new(
        Options.Create(options), identity ?? Mock.Of<IStorageProcessingIdentityResolver>(MockBehavior.Strict),
        policy ?? Mock.Of<IStorageProcessingPolicyRepository>(MockBehavior.Strict), new StorageProcessingPolicyResolver(),
        Mock.Of<IOcrConfigurationRepository>(MockBehavior.Strict), intents ?? Mock.Of<IStorageProcessingIntentRepository>(MockBehavior.Strict),
        Mock.Of<IStorageProcessingManifestRepository>(MockBehavior.Strict), Mock.Of<IStoragePlanBuilder>(MockBehavior.Strict),
        Mock.Of<IStorageRouteRepository>(MockBehavior.Strict), new StoragePathResolver(), NullLogger<StorageProcessingAdmissionService>.Instance);

    [Fact]
    public async Task FailedRepositoryResultWithoutProviderException_IsPropagatedWithoutInventingACause()
    {
        var factory=new Mock<IDbConnectionFactory>();factory.Setup(x=>x.GetAvailableAliases()).Returns(["da"]);factory.Setup(x=>x.ProviderBsd()).Returns("mysql");
        var connection=new Mock<IDbConnection>();connection.SetupGet(x=>x.State).Returns(ConnectionState.Open);
        var transaction=new Mock<IDbTransaction>();transaction.SetupGet(x=>x.Connection).Returns(connection.Object);
        var engine=new Mock<IDapperCrudEngine>();engine.As<IDapperCrudTransactionalEngine>();
        engine.Setup(x=>x.GetAllBeginTransAsync<StorageProcessingIntent>(It.IsAny<QueryOptions>(),connection.Object,transaction.Object,false))
            .ReturnsAsync(new QueryResult<StorageProcessingIntent>{Success=false});
        var store=new StorageProcessingStore(factory.Object,engine.Object);
        var error=await Assert.ThrowsAsync<StorageProcessingException>(()=>store.Enlist(Identity().Scope,connection.Object,transaction.Object,
            session=>session.Rows<StorageProcessingIntent>("intent",new())));
        Assert.Equal("STORAGE_PROCESSING_DATABASE_FAILED",error.Code);Assert.Null(error.InnerException);
        Assert.Null(MiApp.Services.Service.GestorDocumental.AlmacenamientoDocumental.Errors.StorageErrorResponseFactory.KnownCause(error).Code);
        transaction.Verify(x=>x.Commit(),Times.Never());transaction.Verify(x=>x.Rollback(),Times.Never());
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public async Task CurrentRead_RejectsUnlinkedOldJobAndInvalidatesDeletedDocument(bool linked)
    {
        var identity=new Mock<IStorageProcessingIdentityResolver>();identity.Setup(x=>x.ResolveAsync("da","G",7,default)).ReturnsAsync(Identity());
        var intents=new Mock<IStorageProcessingIntentRepository>();
        intents.Setup(x=>x.LatestAsync(Identity(),default)).ReturnsAsync(new StorageProcessingIntent{Id=3,Status="completed",Revision=4});
        intents.Setup(x=>x.IsJobLinkedAsync(Identity(),3,99,default)).ReturnsAsync(linked);
        intents.Setup(x=>x.DocumentExistsAsync(Identity(),default)).ReturnsAsync(false);
        var service=Build(new(){Enabled=true},intents:intents.Object,identity:identity.Object);
        Assert.False(await service.IsCurrentAsync("da","G",7,99));
        intents.Verify(x=>x.TransitionAsync(Identity(),3,4,"completed","obsolete",It.Is<StorageProcessingTransitionContext>(c=>c.VersionReplaced),null,null,null,default),linked?Times.Once():Times.Never());
    }

    [Fact]
    public async Task PostMutationObservation_UnavailablePersistenceDoesNotChangeCommittedMutationOutcome()
    {
        var identity=new Mock<IStorageProcessingIdentityResolver>();
        identity.Setup(x=>x.ResolveAsync("da","G",7,default)).ThrowsAsync(new InvalidOperationException("unavailable"));
        var intents=new Mock<IStorageProcessingIntentRepository>(MockBehavior.Strict);
        var service=Build(new(){Enabled=true},intents:intents.Object,identity:identity.Object);
        await service.RevalidateAfterMutationAsync("da","G",7,"committed-mutation");
        intents.VerifyNoOtherCalls();
    }

    [Fact]
    public async Task RecoveryPage_AdvancesPastIncompleteFirstPageInsteadOfStarvingLaterRows()
    {
        var repository = new Mock<IStorageProcessingIntentRepository>();
        repository.Setup(r => r.PendingPageAsync(new("da", "scope-a"), 0, 1, default))
            .ReturnsAsync([new() { Id = 11, Cabinet = "G", DocumentId = 7 }]);
        var service = Build(new() { Enabled = true, ReconciliationBatchSize = 1, BaseScopes = new() { ["da"] = "scope-a" } }, intents: repository.Object);
        var page = await service.ReconcileAsync("da");
        Assert.Equal(0, page.Confirmed); Assert.Equal(11, page.NextCursor);
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public async Task PhysicalCompensation_PreservesPrimaryAndRetainsBytesIfCancellationIsUnavailable(bool cancellationUnavailable)
    {
        var primary = new StoragePhysicalException("primary-controlled");
        var plans = new Mock<IStoragePlanBuilder>();
        plans.Setup(p=>p.BuildFilePlanAsync(It.IsAny<StorageContext>(),It.IsAny<StorageTransactionResult>())).ThrowsAsync(primary);
        var compensation = new Mock<IStorageCompensationManager>();
        compensation.Setup(c=>c.ExecuteAsync(It.IsAny<StorageCompensationPlan>(), It.IsAny<string>())).ThrowsAsync(new InvalidOperationException("secondary-private"));
        var admission = new Mock<IStorageProcessingAdmissionService>();
        if(cancellationUnavailable) admission.Setup(a=>a.CancelAsync(It.IsAny<StorageContext>(),default)).ThrowsAsync(new InvalidOperationException("unavailable"));
        var physical = new StoragePhysicalPhaseExecutor(plans.Object, Mock.Of<IStorageXmlBuilder>(), Mock.Of<IStorageFileWriter>(), Mock.Of<IStorageXmlWriter>(), compensation.Object,
            NullLogger<StoragePhysicalPhaseExecutor>.Instance, processingAdmission: admission.Object);
        var actual = await Assert.ThrowsAsync<StoragePhysicalException>(()=>physical.ExecuteAsync(Context(), new() { IdentityReservation=new() { Identity=new() { IdAlmacen=7 } } }));
        Assert.Same(primary, actual);
        compensation.Verify(c=>c.ExecuteAsync(It.IsAny<StorageCompensationPlan>(),It.IsAny<string>()),cancellationUnavailable?Times.Never():Times.Once());
        Assert.True(actual.Data.Contains(cancellationUnavailable?"StorageProcessingCancellationBlocked":"StoragePhysicalCompensationSecondary"));
    }

    [Fact]
    public async Task ConfirmationFailure_AfterSuccessfulPhysicalStorageDoesNotRollBackDocumentOrChangeSuccess()
    {
        var context=Context();context.Command=new() {NombreGabinete="G",RutaTemporalId="temp",NombreDocumento="document.pdf",RequestId=context.RequestId,StorageDocumentos=[new(){IdDocumento="1",ArchivoTemporalId="one",NumeroPaginas=1}]};
        var validation=new Mock<IStorageValidationPipeline>();validation.Setup(x=>x.ValidateAsync(context)).ReturnsAsync(new StorageValidationResult{IsValid=true});
        var metadata=new Mock<IStorageDocumentMetadataAnalyzer>();metadata.Setup(x=>x.AnalyzeAsync(context,It.IsAny<IReadOnlyList<string>>())).ReturnsAsync(new StorageDocumentPhysicalMetadata{NumeroPaginas=1});
        var paths=new Mock<IStoragePathResolver>();paths.Setup(x=>x.GetTemporaryFilePath("temp","one")).Returns("one");
        var reserved=new StorageIdentityReservationResult{Identity=new(){IdAlmacen=7,Disco=1,Carpeta=1}};
        var identity=new Mock<IStorageIdentityReservationCoordinator>();identity.Setup(x=>x.ReserveAsync(context)).ReturnsAsync(reserved);
        var transaction=new Mock<IStorageTransactionCoordinator>();transaction.Setup(x=>x.ExecuteAsync(context,reserved)).ReturnsAsync(new StorageTransactionResult{IdentityReservation=reserved,Success=true});
        var physical=new Mock<IStoragePhysicalPhaseExecutor>();physical.Setup(x=>x.ExecuteAsync(context,It.IsAny<StorageTransactionResult>())).ReturnsAsync(new StoragePhysicalStatusModel{RequestId=context.RequestId,IdAlmacen=7,Estado=StorageDocumentState.Completed});
        var compensation=new Mock<IStorageDbCompensationService>(MockBehavior.Strict);
        var admission=new Mock<IStorageProcessingAdmissionService>();admission.Setup(x=>x.ConfirmAsync(context,default)).ThrowsAsync(new InvalidOperationException("provider unavailable"));
        var orchestrator=new DocumentStorageOrchestrator(NullLogger<DocumentStorageOrchestrator>.Instance,validation.Object,metadata.Object,paths.Object,Mock.Of<ICabinetIndexResolutionPoint>(),identity.Object,transaction.Object,physical.Object,compensation.Object,admission.Object);
        var result=await orchestrator.ExecuteAsync(context);
        Assert.Equal(7,result.IdAlmacen);Assert.Equal(StorageDocumentState.Completed,result.Estado);
        compensation.VerifyNoOtherCalls();
    }
}

[CollectionDefinition("StorageProcessingMySqlSerial", DisableParallelization = true)]
public sealed class StorageProcessingMySqlSerialCollection;

[Collection("StorageProcessingMySqlSerial")]
public sealed class StorageProcessingAdmissionMySqlTests(StorageProcessingMySqlFixture fixture) : IClassFixture<StorageProcessingMySqlFixture>
{
    [StorageProcessingMySqlFact]
    public async Task AtomicCancellation_WinsAgainstConcurrentMaterializationAndRetainsHistoricalManifest()
    {
        var store=StorageProcessingMySqlFixture.Store(fixture.ConnectionString);
        var repository=new StorageProcessingIntentRepository(store);
        var admission=StorageProcessingAdmissionTests.Admission(Random.Shared.NextInt64(1,1000000000));
        using var connection=new MySqlConnection(fixture.ConnectionString); await connection.OpenAsync();
        StorageProcessingIntent row;
        using(var transaction=connection.BeginTransaction()) {
            row=await repository.RegisterEnlistedAsync(admission,"scrum451-race",connection,transaction);transaction.Commit();
        }
        var manifest=await new StorageProcessingManifestRepository(store).RegisterAsync(admission.Identity,
            StorageProcessingManifestVersion.Compute(admission.Snapshot.Files),"confirmed");
        var materialize=Task.Run(async()=> {
            try {await repository.MaterializeAsync(admission.Identity,row.Id,row.Revision,manifest.Id,admission.Snapshot.Policy);}
            catch(MiApp.Repository.Repositorio.DataAccess.DatabaseOperationDiagnosticException) { }
        });
        var cancel=Task.Run(async()=> Assert.True(await repository.CancelAtomicAsync(admission.Identity,row.Id)));
        await Task.WhenAll(materialize,cancel);
        var current=await repository.GetAsync(admission.Identity,row.Id);
        Assert.Equal("cancelled",current!.Status);
        Assert.False(await repository.IsJobLinkedAsync(admission.Identity,row.Id,1));
        Assert.Equal(1,await connection.ExecuteScalarAsync<int>("SELECT COUNT(*) FROM ra_docproc_storage_manifest WHERE id=@Id",new {manifest.Id}));
    }
    [StorageProcessingMySqlFact]
    public async Task EnlistedAdmission_SharesCallerTransactionAndRollbackLeavesNeitherDocumentNorIntent()
    {
        var admission = StorageProcessingAdmissionTests.Admission(Random.Shared.NextInt64(1, 1000000000));
        var store = StorageProcessingMySqlFixture.Store(fixture.ConnectionString);
        var repository = new StorageProcessingIntentRepository(store);
        using var connection = new MySqlConnection(fixture.ConnectionString); await connection.OpenAsync();
        await connection.ExecuteAsync("CREATE TABLE IF NOT EXISTS G (ID BIGINT PRIMARY KEY) ENGINE=InnoDB");
        using (var transaction = connection.BeginTransaction()) {
            await connection.ExecuteAsync("INSERT INTO G(ID) VALUES(@Id)", new { Id = admission.Identity.DocumentId }, transaction);
            var row = await repository.RegisterEnlistedAsync(admission, "scrum451-request", connection, transaction);
            Assert.True(row.Id > 0);
            Assert.Equal(1, await connection.ExecuteScalarAsync<int>("SELECT COUNT(*) FROM ra_docproc_storage_intent WHERE id=@Id", new { row.Id }, transaction));
            transaction.Rollback();
        }
        Assert.Equal(ConnectionState.Open, connection.State);
        Assert.Null(await repository.LatestAsync(admission.Identity));
        Assert.Equal(0, await connection.ExecuteScalarAsync<int>("SELECT COUNT(*) FROM G WHERE ID=@Id", new { Id = admission.Identity.DocumentId }));
    }

    [StorageProcessingMySqlFact]
    public async Task CommittedAdmission_IsRecoverableIdempotentAndCursorPagesRemainScoped()
    {
        var repository = new StorageProcessingIntentRepository(StorageProcessingMySqlFixture.Store(fixture.ConnectionString));
        var firstId = Random.Shared.NextInt64(1, 1000000000);
        using var connection = new MySqlConnection(fixture.ConnectionString); await connection.OpenAsync();
        var ids = new List<long>();
        for (var i = 0; i < 5; i++) {
            var admission = StorageProcessingAdmissionTests.Admission(firstId + i);
            using var transaction = connection.BeginTransaction();
            var first = await repository.RegisterEnlistedAsync(admission, "scrum451-request", connection, transaction);
            var duplicate = await repository.RegisterEnlistedAsync(admission, "scrum451-request", connection, transaction);
            Assert.Equal(first.Id, duplicate.Id); ids.Add(first.Id); transaction.Commit();
        }
        long cursor = 0; var visited = new HashSet<long>();
        while (true) {
            var page = await repository.PendingPageAsync(new("da", "scope-a"), cursor, 2);
            if (page.Count == 0) break;
            foreach (var row in page) {
                visited.Add(row.Id);
                var snapshot = JsonSerializer.Deserialize<StorageProcessingAdmissionSnapshot>(row.PolicySnapshot)!;
                Assert.Equal(2, snapshot.Version); Assert.Single(snapshot.Files);
                Assert.True(await repository.CancelPendingAsync(StorageProcessingAdmissionTests.Identity(row.DocumentId), row.Id, row.Revision));
            }
            cursor = page[^1].Id;
        }
        Assert.All(ids, id => Assert.Contains(id, visited));
        Assert.Empty(await repository.PendingPageAsync(new("da", "other-scope"), 0, 2));
    }
}
