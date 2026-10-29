using System.Data;
using System.Text.Json;
using Dapper;
using MySql.Data.MySqlClient;
using MiApp.Models.Models.DocumentProcessing.Core;
using MiApp.Models.Models.DocumentProcessing.Ocr;
using MiApp.Models.Models.DocumentProcessing.Office;
using MiApp.Models.Models.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud;
using MiApp.Repository.DataAccess;
using MiApp.Repository.Repositorio.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud;
using MiApp.Services.Service.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud;
using Xunit;

namespace TramiteDiasVencimiento.Tests;

public sealed class StorageProcessingDispatchIdentityTests
{
    [Fact]
    public void FailureBeforeEnqueue_RequiresExplicitFailureContext()
    {
        Assert.Throws<StorageProcessingException>(()=>StorageProcessingIntentStateMachine.Validate("ready","failed",new()));
        StorageProcessingIntentStateMachine.Validate("ready","failed",new(FailureDetected:true));
        Assert.True(StorageProcessingDispatcher.IsTransient(new TimeoutException("not a public diagnostic")));
        Assert.False(StorageProcessingDispatcher.IsTransient(new InvalidOperationException("unknown error")));
        Assert.Equal("STORAGE_PROCESSING_DISPATCH_FAILED",StorageProcessingDispatcher.Code(new InvalidOperationException("secret raw message")));
    }

    [Fact]
    public void FileKey_UsesCanonicalExtractionAndWholeFileDescriptor_NotDatabaseIds()
    {
        var intent = new StorageProcessingIntent { ManifestId = 1, CanonicalIdentity = "canonical-extraction" };
        var file = new StorageProcessingManifestFile { Id = 1, ManifestId = 1, Ordinal = 0, LogicalFileId = "one.pdf", FileHash = new('a', 64), SizeBytes = 10 };
        var key = StorageProcessingDispatchIdentity.ForFile(intent, file);
        file.Id = 99;
        Assert.Equal(key, StorageProcessingDispatchIdentity.ForFile(intent, file));
        file.FileHash = new('b', 64);
        Assert.NotEqual(key, StorageProcessingDispatchIdentity.ForFile(intent, file));
        file.ManifestId = 2;
        Assert.Throws<StorageProcessingException>(() => StorageProcessingDispatchIdentity.ForFile(intent, file));
    }
}

public sealed class StorageProcessingDispatchRepositoryTests
{
    [StorageProcessingMySqlFact]
    public async Task IndependentConnections_ClaimOneOwnerAndOneProfileSlot()
    {
        await using var db = await DispatchDb.Create();
        var first = await db.Admit(1); var second = await db.Admit(2);
        var claims = await Task.WhenAll(db.Repository.ClaimAsync(first.Identity, first.Row.Id, first.Row.Revision, db.Policy, "one", 60, 1),
            db.NewRepository().ClaimAsync(first.Identity, first.Row.Id, first.Row.Revision, db.Policy, "two", 60, 1));
        var owner = Assert.Single(claims.Where(c => c is not null))!;
        Assert.Null(await db.NewRepository().ClaimAsync(second.Identity, second.Row.Id, second.Row.Revision, db.Policy, "three", 60, 1));
        Assert.True(await db.Repository.ReleaseAsync(owner));
        Assert.NotNull(await db.NewRepository().ClaimAsync(second.Identity, second.Row.Id, second.Row.Revision, db.Policy, "three", 60, 1));
    }

    [StorageProcessingMySqlFact]
    public async Task ExpiredOwner_CannotRenewReleaseOrCreateAfterTakeover()
    {
        await using var db = await DispatchDb.Create(); var item = await db.Admit(1);
        var old = (await db.Repository.ClaimAsync(item.Identity, item.Row.Id, item.Row.Revision, db.Policy, "old", 60, 1))!;
        await db.Execute("UPDATE ra_docproc_storage_intent SET lease_until=DATE_SUB(UTC_TIMESTAMP(),INTERVAL 1 SECOND) WHERE id=@id", new { id = item.Row.Id });
        var current = (await db.NewRepository().ClaimAsync(item.Identity, item.Row.Id, old.Revision, db.Policy, "current", 60, 1))!;
        Assert.NotNull(current);
        Assert.False(await db.Repository.RenewAsync(old, 60));
        Assert.False(await db.Repository.ReleaseAsync(old));
        var file = (await db.Repository.FilePageAsync(item.Identity, item.Row.Id, 0, 10))[0];
        await Assert.ThrowsAnyAsync<Exception>(() => db.Repository.CreateAsync(old, file, db.Parent(item, file), db.Child(file), null));
        Assert.Equal(0, await db.Scalar("SELECT COUNT(*) FROM ra_docproc_storage_dispatch"));
        Assert.True(await db.Repository.RenewAsync(current, 60));
        Assert.Equal(1, await db.Scalar("SELECT COUNT(*) FROM ra_docproc_storage_dispatch_attempt WHERE status='expired'"));
    }

    [StorageProcessingMySqlFact]
    public async Task ParentInsertFailure_RollsBackChildAndReservation_ThenReplayReusesCommittedPair()
    {
        await using var db = await DispatchDb.Create(); var item = await db.Admit(1);
        var claim = (await db.Repository.ClaimAsync(item.Identity, item.Row.Id, item.Row.Revision, db.Policy, "worker", 60, 1))!;
        var files = await db.Repository.FilePageAsync(item.Identity, item.Row.Id, 0, 10);
        var invalid = db.Parent(item, files[0]); invalid.InputFilePath = null!;
        await Assert.ThrowsAnyAsync<Exception>(() => db.Repository.CreateAsync(claim, files[0], invalid, db.Child(files[0]), null));
        Assert.Equal(0, await db.Scalar("SELECT COUNT(*) FROM ra_ocr_job"));
        Assert.Equal(0, await db.Scalar("SELECT COUNT(*) FROM ra_docproc_job"));
        var created = await db.Repository.CreateAsync(claim, files[0], db.Parent(item, files[0]), db.Child(files[0]), null);
        var replay = await db.NewRepository().CreateAsync(claim, files[0], db.Parent(item, files[0]), db.Child(files[0]), null);
        Assert.Equal(created.Id, replay.Id); Assert.Equal(created.DocprocJobId, replay.DocprocJobId); Assert.Equal(created.OcrJobId, replay.OcrJobId);
        Assert.Equal(1, await db.Scalar("SELECT COUNT(*) FROM ra_ocr_job"));
        Assert.Equal(1, await db.Scalar("SELECT COUNT(*) FROM ra_docproc_job"));
        await Assert.ThrowsAnyAsync<Exception>(() => db.Repository.CreateAsync(claim, files[1], db.Parent(item, files[1]), db.Child(files[1]), null));
        Assert.Equal(1, await db.Scalar("SELECT COUNT(*) FROM ra_docproc_storage_dispatch"));
    }

    [StorageProcessingMySqlFact]
    public async Task DisabledPolicy_PausesPending_ButCanReconcileAlreadyDispatchedWithoutCreatingNextFile()
    {
        await using var db = await DispatchDb.Create(); var running = await db.Admit(1); var pending = await db.Admit(2);
        var claim = (await db.Repository.ClaimAsync(running.Identity, running.Row.Id, running.Row.Revision, db.Policy, "worker", 60, 1))!;
        var files = await db.Repository.FilePageAsync(running.Identity, running.Row.Id, 0, 10);
        var dispatch = await db.Repository.CreateAsync(claim, files[0], db.Parent(running, files[0]), db.Child(files[0]), null);
        Assert.True(await db.Repository.ReleaseAsync(claim));
        var basis = (await db.PolicyRepository.GetAsync(db.Scope, ""))!; basis.Mode = "disabled";
        basis = await db.PolicyRepository.SaveAsync(db.Scope, basis, basis.Revision, 1, "disable");
        var disabled = new StorageProcessingPolicyResolver().Resolve(basis, null, null, null);
        Assert.Null(await db.Repository.ClaimAsync(pending.Identity, pending.Row.Id, pending.Row.Revision, disabled, "blocked", 60, 1));
        Assert.Equal("paused", (await db.Intents.GetAsync(pending.Identity, pending.Row.Id))!.Status);
        var latest = (await db.Intents.GetAsync(running.Identity, running.Row.Id))!;
        var reconcile = (await db.Repository.ClaimAsync(running.Identity, latest.Id, latest.Revision, disabled, "reconcile", 60, 1))!;
        Assert.NotNull(reconcile);
        await Assert.ThrowsAnyAsync<Exception>(() => db.Repository.CreateAsync(reconcile, files[1], db.Parent(running, files[1]), db.Child(files[1]), null));
        Assert.Equal(dispatch.DocprocJobId, (await db.Repository.GetAsync(running.Identity, latest.Id, files[0].Id))!.DocprocJobId);
    }

    [StorageProcessingMySqlFact]
    public async Task PagedSelector_UsesCursorAndDoesNotCrossLogicalBase()
    {
        await using var db = await DispatchDb.Create(); var one = await db.Admit(1); var two = await db.Admit(2);
        var page = await db.Repository.PageAsync(db.Scope, 0, 1);
        Assert.Equal(one.Row.Id, Assert.Single(page).Id);
        var claim = (await db.Repository.ClaimAsync(one.Identity, one.Row.Id, one.Row.Revision, db.Policy, "active", 60, 1))!;
        Assert.Equal(two.Row.Id, Assert.Single(await db.Repository.PageAsync(db.Scope, page[0].Id, 1)).Id);
        Assert.Empty(await db.Repository.PageAsync(new("da", "different-base"), 0, 10));
        await Assert.ThrowsAnyAsync<Exception>(() => db.Repository.FilePageAsync(new(new("da", "different-base"), "G", 1), one.Row.Id, 0, 10));
        Assert.True(await db.Repository.ReleaseAsync(claim));
    }

    [StorageProcessingMySqlFact]
    public async Task Backfill_CheckpointAndAdmissionsCommitTogether_AndSurviveCrashWithExpiredOwner()
    {
        await using var db=await DispatchDb.Create();
        const string cabinet="ra_test_backfill_docs";
        await db.Execute("CREATE TABLE ra_test_backfill_docs (ID BIGINT NOT NULL PRIMARY KEY) ENGINE=InnoDB");
        await db.Execute("INSERT INTO ra_test_backfill_docs(ID) VALUES(1),(2),(3)");
        var identity=new StorageProcessingIdentity(db.Scope,cabinet,1);
        IStorageProcessingBackfillRepository Repository()=>new StorageProcessingBackfillRepository(StorageProcessingMySqlFixture.Store(db.Connection),
            new StorageProcessingIntentRepository(StorageProcessingMySqlFixture.Store(db.Connection)));
        // Enlist uses the supplied connection/transaction even when the
        // collaborating repository was constructed with another Store instance.
        var repository=Repository();
        var operation=await repository.StartAsync(identity,"backfill-key",2,7,"request");
        Assert.Equal(operation.Id,(await Repository().StartAsync(identity,"backfill-key",2,9,"replay")).Id);
        await Assert.ThrowsAnyAsync<Exception>(()=>repository.StartAsync(identity,"backfill-key",1,7,"different-payload"));
        var claim=(await repository.ClaimAsync(db.Scope,operation.Id,operation.Revision,"first",60))!;
        Assert.Equal(new long[]{1,2},await repository.DocumentPageAsync(db.Scope,claim));
        StorageProcessingAdmission Admission(long id,string targetCabinet=cabinet)=>new(){
            Identity=new(db.Scope,targetCabinet,id),StorageOperationId="backfill:"+operation.OperationKey+":"+id,
            Snapshot=new(2,db.Policy,"legacy/00001","doc.xml",[new(0,"doc.pdf",new('a',64),1)])
        };
        await Assert.ThrowsAnyAsync<Exception>(()=>repository.ApplyPageAsync(db.Scope,claim,
            [new(1,Admission(1)),new(2,Admission(2,"wrong_cabinet"))]));
        Assert.Equal(0,await db.Scalar("SELECT COUNT(*) FROM ra_docproc_storage_intent"));
        Assert.Equal(0,(await Repository().GetAsync(db.Scope,cabinet,operation.Id))!.LastDocumentId);
        Assert.True(await repository.ApplyPageAsync(db.Scope,claim,[new(1,Admission(1)),new(2,Admission(2))]));
        var persisted=(await Repository().GetAsync(db.Scope,cabinet,operation.Id))!;
        Assert.Equal(2,persisted.LastDocumentId);Assert.Equal(2,persisted.ProcessedCount);
        var interrupted=(await Repository().ClaimAsync(db.Scope,persisted.Id,persisted.Revision,"interrupted",60))!;
        Assert.Equal(new long[]{3},await repository.DocumentPageAsync(db.Scope,interrupted));
        await db.Execute("UPDATE ra_docproc_storage_backfill SET lease_until=DATE_SUB(UTC_TIMESTAMP(),INTERVAL 1 SECOND) WHERE id=@id",new{id=operation.Id});
        var recovered=(await Repository().ClaimAsync(db.Scope,operation.Id,interrupted.Revision,"recovered",60))!;
        Assert.False(await repository.ApplyPageAsync(db.Scope,interrupted,[new(3,Admission(3))]));
        Assert.True(await Repository().ApplyPageAsync(db.Scope,recovered,[new(3,Admission(3))]));
        var final=(await Repository().GetAsync(db.Scope,cabinet,operation.Id))!;
        Assert.Equal("completed",final.Status);Assert.Equal(3,final.LastDocumentId);Assert.Equal(3,final.ProcessedCount);
        Assert.Equal(3,await db.Scalar("SELECT COUNT(*) FROM ra_docproc_storage_intent WHERE status='waiting_physical_confirmation'"));
        Assert.Equal(0,await db.Scalar("SELECT COUNT(*) FROM ra_docproc_job"));
        Assert.Null(await Repository().GetAsync(new("da","another-base"),cabinet,operation.Id));
    }

    [StorageProcessingMySqlFact]
    public async Task InactiveEngine_PreservesQueuedChildAndOnlyBlocksNewFiles()
    {
        await using var db=await DispatchDb.Create();var item=await db.Admit(1);
        var claim=(await db.Repository.ClaimAsync(item.Identity,item.Row.Id,item.Row.Revision,db.Policy,"first",60,1))!;
        var files=await db.Repository.FilePageAsync(item.Identity,item.Row.Id,0,10);
        await db.Repository.CreateAsync(claim,files[0],db.Parent(item,files[0]),db.Child(files[0]),null);
        Assert.True(await db.Repository.ReleaseAsync(claim));
        await db.Execute("UPDATE ra_ocr_engine_config SET is_active=0 WHERE id=1000");
        var row=(await db.Intents.GetAsync(item.Identity,item.Row.Id))!;
        var reconcile=(await db.Repository.ClaimAsync(item.Identity,row.Id,row.Revision,db.Policy,"reconcile",60,1))!;
        Assert.NotNull(reconcile);Assert.False(reconcile.CanCreateJobs);
        await Assert.ThrowsAnyAsync<Exception>(()=>db.Repository.CreateAsync(reconcile,files[1],db.Parent(item,files[1]),db.Child(files[1]),null));
        Assert.Equal(1,await db.Scalar("SELECT COUNT(*) FROM ra_ocr_job WHERE status='queued'"));
    }

    [StorageProcessingMySqlFact]
    public async Task RetryHistory_UsesDatabaseClock_AndPollingOrShutdownDoesNotConsumeFailureBudget()
    {
        await using var db=await DispatchDb.Create();var item=await db.Admit(1);
        var claim=(await db.Repository.ClaimAsync(item.Identity,item.Row.Id,item.Row.Revision,db.Policy,"first",60,1))!;
        Assert.True(await db.Repository.ReleaseAsync(claim,errorCode:"STORAGE_PROCESSING_TIMEOUT",retryAfterSeconds:30));
        Assert.Equal(1,await db.Repository.ConsecutiveFailuresAsync(item.Identity,item.Row.Id,5));
        Assert.Empty(await db.Repository.PageAsync(db.Scope,0,10));
        Assert.Equal(1,await db.Scalar("SELECT COUNT(*) FROM ra_docproc_storage_intent WHERE next_attempt_at>UTC_TIMESTAMP()"));
        await db.Execute("UPDATE ra_docproc_storage_intent SET next_attempt_at=DATE_SUB(UTC_TIMESTAMP(),INTERVAL 1 SECOND)");
        var row=(await db.Intents.GetAsync(item.Identity,item.Row.Id))!;
        claim=(await db.Repository.ClaimAsync(item.Identity,row.Id,row.Revision,db.Policy,"second",60,1))!;
        Assert.True(await db.Repository.ReleaseAsync(claim));
        Assert.Equal(0,await db.Repository.ConsecutiveFailuresAsync(item.Identity,row.Id,5));
        row=(await db.Intents.GetAsync(item.Identity,row.Id))!;
        claim=(await db.Repository.ClaimAsync(item.Identity,row.Id,row.Revision,db.Policy,"shutdown",60,1))!;
        Assert.True(await db.Repository.ReleaseAsync(claim,errorCode:"STORAGE_PROCESSING_SHUTDOWN"));
        Assert.Equal(0,await db.Repository.ConsecutiveFailuresAsync(item.Identity,row.Id,5));
        Assert.Equal(1,await db.Scalar("SELECT COUNT(*) FROM ra_docproc_storage_dispatch_attempt WHERE status='cancelled'"));
    }

    [StorageProcessingMySqlFact]
    public async Task Reactivation_OnlyReleasesExistingIntent_AndDoesNotCreateBackfill()
    {
        await using var db=await DispatchDb.Create();var item=await db.Admit(1);
        var basis=(await db.PolicyRepository.GetAsync(db.Scope,""))!;basis.Paused=true;
        basis=await db.PolicyRepository.SaveAsync(db.Scope,basis,basis.Revision,1,"pause");
        var profile=await db.Store.Transaction(db.Scope,async s=>(await s.Rows<OcrProfileConfig>("ra_ocr_profile_config",new(){["id"]=1000},limit:1)).Single());
        var engine=await db.Store.Transaction(db.Scope,async s=>(await s.Rows<OcrEngineConfig>("ra_ocr_engine_config",new(){["id"]=1000},limit:1)).Single());
        var resolver=new StorageProcessingPolicyResolver();
        Assert.Null(await db.Repository.ClaimAsync(item.Identity,item.Row.Id,item.Row.Revision,resolver.Resolve(basis,null,profile,engine),"paused",60,1));
        basis.Paused=false;basis=await db.PolicyRepository.SaveAsync(db.Scope,basis,basis.Revision,1,"resume");
        var row=(await db.Intents.GetAsync(item.Identity,item.Row.Id))!;
        var claim=await db.Repository.ClaimAsync(item.Identity,row.Id,row.Revision,resolver.Resolve(basis,null,profile,engine),"resume",60,1);
        Assert.NotNull(claim);Assert.True(claim.CanCreateJobs);
        Assert.Equal(0,await db.Scalar("SELECT COUNT(*) FROM ra_docproc_storage_backfill"));
        Assert.Equal(0,await db.Scalar("SELECT COUNT(*) FROM ra_docproc_job"));
    }

    [StorageProcessingMySqlFact]
    public async Task OfficeParentChildAndReservation_RollBackTogether_AndReplayKeepsSameChild()
    {
        await using var db=await DispatchDb.Create();var item=await db.Admit(1);
        var claim=(await db.Repository.ClaimAsync(item.Identity,item.Row.Id,item.Row.Revision,db.Policy,"office",60,1))!;
        var file=(await db.Repository.FilePageAsync(item.Identity,item.Row.Id,0,10))[0];
        OfficeJob Child()=>new(){OperationId="test-office",StableSourceId="test-office",InputFilePath="isolated",InputFileHash=file.FileHash,
            InputFileSizeBytes=file.SizeBytes,ProfileConfigId=1,Provider="OpenXmlDirect",Status="queued",CreatedAt=DateTime.UtcNow};
        var parent=db.Parent(item,file);parent.ProcessorType="OFFICE";parent.InputFilePath=null!;
        await Assert.ThrowsAnyAsync<Exception>(()=>db.Repository.CreateAsync(claim,file,parent,null,Child()));
        Assert.Equal(0,await db.Scalar("SELECT COUNT(*) FROM ra_office_job"));
        Assert.Equal(0,await db.Scalar("SELECT COUNT(*) FROM ra_docproc_job"));
        parent.InputFilePath="isolated";
        var first=await db.Repository.CreateAsync(claim,file,parent,null,Child());
        var replay=await db.NewRepository().CreateAsync(claim,file,parent,null,Child());
        Assert.Equal(first.DocprocJobId,replay.DocprocJobId);Assert.Equal(first.OfficeJobId,replay.OfficeJobId);
        Assert.Equal(1,await db.Scalar("SELECT COUNT(*) FROM ra_office_job"));
    }

    [StorageProcessingMySqlFact]
    public async Task TimeoutChild_RetriesSameJobOnlyAfterDueDate_WithBudgetAndFencing()
    {
        await using var db=await DispatchDb.Create();var item=await db.Admit(1);
        var claim=(await db.Repository.ClaimAsync(item.Identity,item.Row.Id,item.Row.Revision,db.Policy,"timeout",60,1))!;
        var file=(await db.Repository.FilePageAsync(item.Identity,item.Row.Id,0,10))[0];
        var dispatch=await db.Repository.CreateAsync(claim,file,db.Parent(item,file),db.Child(file),null);
        await db.Execute("UPDATE ra_ocr_job SET status='failed',attempt_count=1,error_code='CTX_HIST_OCR_TIMEOUT'");
        Assert.Equal("waiting",(await db.Repository.RetryFailedChildAsync(claim,file.Id,2,30)).State);
        Assert.Equal("waiting",(await db.Repository.RetryFailedChildAsync(claim,file.Id,2,30)).State);
        Assert.Equal(1,await db.Scalar("SELECT COUNT(*) FROM ra_ocr_job WHERE status='failed'"));
        Assert.True(await db.Repository.ReleaseAsync(claim,retryAfterSeconds:2));
        await db.Execute("UPDATE ra_docproc_storage_intent SET next_attempt_at=DATE_SUB(UTC_TIMESTAMP(),INTERVAL 1 SECOND)");
        var row=(await db.Intents.GetAsync(item.Identity,item.Row.Id))!;
        var next=(await db.Repository.ClaimAsync(item.Identity,row.Id,row.Revision,db.Policy,"retry",60,1))!;
        await Assert.ThrowsAnyAsync<Exception>(()=>db.Repository.RetryFailedChildAsync(claim,file.Id,2,30));
        Assert.Equal("retry_pending",(await db.Repository.RetryFailedChildAsync(next,file.Id,2,30)).State);
        Assert.Equal(1,await db.Scalar("SELECT COUNT(*) FROM ra_ocr_job"));
        Assert.Equal(dispatch.OcrJobId,(await db.Repository.GetAsync(item.Identity,row.Id,file.Id))!.OcrJobId);
        await db.Execute("UPDATE ra_ocr_job SET status='failed',attempt_count=2,error_code='CTX_HIST_OCR_TIMEOUT'");
        Assert.Equal("not_retryable",(await db.Repository.RetryFailedChildAsync(next,file.Id,2,30)).State);
    }

    internal sealed record Admitted(StorageProcessingIdentity Identity, StorageProcessingIntent Row);

    internal sealed class DispatchDb : IAsyncDisposable
    {
        private readonly string admin;
        private readonly string database;
        public string Connection { get; }
        public StorageProcessingScope Scope { get; } = new("da", "dispatch-test");
        public StorageProcessingEffectivePolicy Policy { get; private set; } = null!;
        public StorageProcessingStore Store { get; }
        public IStorageProcessingDispatchRepository Repository { get; }
        public IStorageProcessingIntentRepository Intents { get; }
        public IStorageProcessingPolicyRepository PolicyRepository { get; }
        private DispatchDb(string admin, string database, string connection)
        {
            this.admin = admin; this.database = database; Connection = connection;
            Store = StorageProcessingMySqlFixture.Store(connection);
            Repository = new StorageProcessingDispatchRepository(Store);
            Intents = new StorageProcessingIntentRepository(Store); PolicyRepository = new StorageProcessingPolicyRepository(Store);
        }
        public IStorageProcessingDispatchRepository NewRepository() => new StorageProcessingDispatchRepository(StorageProcessingMySqlFixture.Store(Connection));
        public static async Task<DispatchDb> Create(bool native = false)
        {
            var configured = Environment.GetEnvironmentVariable("SCRUM450_TEST_ADMIN_CONNECTION") ?? throw new InvalidOperationException("LOCAL_TEST_CONNECTION_REQUIRED");
            var builder = new MySqlConnectionStringBuilder(System.Text.RegularExpressions.Regex.Replace(configured, "(?i)sslmode\\s*=\\s*none", "sslmode=Disabled")) {
                Database = "", ConnectionTimeout = 5, Pooling = false, SslMode = MySqlSslMode.Disabled
            };
            if (builder.Server is not ("localhost" or "127.0.0.1" or "::1" or ".")) throw new InvalidOperationException("LOCAL_SERVER_ONLY");
            var admin = builder.ConnectionString; var name = "scrum452_worker_" + Guid.NewGuid().ToString("N");
            using (var c = new MySqlConnection(admin)) { await c.OpenAsync(); await c.ExecuteAsync("CREATE DATABASE `" + name + "` CHARACTER SET utf8 COLLATE utf8_bin"); }
            builder.Database = name;
            var db = new DispatchDb(admin, name, builder.ConnectionString);
            try {
                foreach (var script in new[] {
                    "Docs/Architecture/ServicioDocumentProcessing/Sql/01-create-ra-docproc-mysql51.sql",
                    "Docs/Architecture/SevicioOCR/Sql/01-create-ra-ocr-mysql51.sql",
                    "Docs/Architecture/ServicioOfficeExtraction/Sql/01-create-ra-office-mysql51.sql",
                    "Docs/DocumentProcessing/IntegracionAlmacenamientoContextoSolicitud/Core/SCRUM-450-politica-identidad-persistencia/Sql/01-up-mysql51.sql",
                    "Docs/DocumentProcessing/IntegracionAlmacenamientoContextoSolicitud/Core/SCRUM-452-worker-extraccion-compartida/Sql/01-up-mysql51.sql" }) {
                    var text = string.Join("\n", (await File.ReadAllLinesAsync(Path.Combine(AppContext.BaseDirectory, script))).Where(line => !line.TrimStart().StartsWith("--")));
                    foreach (var statement in text.Split(';').Where(s => !string.IsNullOrWhiteSpace(s))) await db.Execute(statement);
                }
                await db.Execute("INSERT INTO ra_ocr_engine_config(id,engine_key,provider,display_name,max_parallel_jobs,created_at) VALUES(1000,'dispatch-test','tesseract','test',1,UTC_TIMESTAMP())");
                await db.Execute("INSERT INTO ra_ocr_profile_config(id,profile_key,engine_config_id,source_kind,file_extensions,created_at) VALUES(1000,'p',1000,'pdf','pdf',UTC_TIMESTAMP())");
                if (native) {
                    await db.Execute("UPDATE ra_ocr_engine_config SET provider='OcrMyPdfLocal',languages='eng',timeout_seconds=90 WHERE id=1000");
                    await db.Execute("UPDATE ra_ocr_profile_config SET source_kind='generic',file_extensions='*',force_ocr=1,redo_ocr=0,skip_text=0,deskew=0,optimize_level=0,min_text_length=10,min_mean_confidence=0 WHERE id=1000");
                }
                var basis = await db.PolicyRepository.SaveAsync(db.Scope, new() { ScopeKey = db.Scope.ScopeKey, Cabinet = "", Mode = "enabled", ProfileKey = "p" }, 0, 1, "setup");
                var profile = await db.Store.Transaction(db.Scope, async s => (await s.Rows<OcrProfileConfig>("ra_ocr_profile_config", new() { ["id"] = 1000 }, limit: 1)).Single());
                var engine = await db.Store.Transaction(db.Scope, async s => (await s.Rows<OcrEngineConfig>("ra_ocr_engine_config", new() { ["id"] = 1000 }, limit: 1)).Single());
                db.Policy = new StorageProcessingPolicyResolver().Resolve(basis, null, profile, engine);
                return db;
            }
            catch { await db.DisposeAsync(); throw; }
        }
        public async Task<Admitted> Admit(long documentId)
        {
            var identity = new StorageProcessingIdentity(Scope, "G", documentId);
            var row = await Intents.RegisterAsync(identity, Guid.NewGuid().ToString("N"), "extract", "p", Policy.ProfileVersion!, "v1", "{}", "test");
            var descriptor = StorageProcessingManifestVersion.Compute([new(0, "first.pdf", new('a', 64), 1), new(1, "second.pdf", new('b', 64), 2)]);
            var manifest = await new StorageProcessingManifestRepository(Store).RegisterAsync(identity, descriptor, "confirmed");
            row = await Intents.MaterializeAsync(identity, row.Id, row.Revision, manifest.Id, Policy);
            return new(identity, row);
        }
        public DocumentProcessingJob Parent(Admitted item, StorageProcessingManifestFile file) => new() {
            OperationId = "test", SourceType = "stored-document", StoredAlias = Scope.Alias, StoredGabinete = item.Identity.Cabinet,
            StoredIdDocumento = item.Identity.DocumentId, StableSourceId = "test:" + file.Id, InputFilePath = "isolated-placeholder",
            InputFileHash = file.FileHash, InputFileSizeBytes = file.SizeBytes, FileExtension = "pdf", ProcessorType = "OCR", Status = "queued", CreatedAt = DateTime.UtcNow
        };
        public OcrJob Child(StorageProcessingManifestFile file) => new() {
            OperationId = "test", StableSourceId = "test:" + file.Id, InputFilePath = "isolated-placeholder", InputFileHash = file.FileHash,
            InputFileSizeBytes = file.SizeBytes, ProfileConfigId = 1000, Provider = "tesseract", Status = "queued", CreatedAt = DateTime.UtcNow
        };
        public async Task Execute(string sql, object? args = null) { using var c = new MySqlConnection(Connection); await c.OpenAsync(); await c.ExecuteAsync(sql, args); }
        public async Task<long> Scalar(string sql) { using var c = new MySqlConnection(Connection); await c.OpenAsync(); return await c.ExecuteScalarAsync<long>(sql); }
        public async ValueTask DisposeAsync()
        {
            if (!System.Text.RegularExpressions.Regex.IsMatch(database, "\\Ascrum452_worker_[a-f0-9]{32}\\z")) throw new InvalidOperationException("OWNED_DATABASE_REQUIRED");
            using var c = new MySqlConnection(admin); await c.OpenAsync(); await c.ExecuteAsync("DROP DATABASE `" + database + "`");
        }
    }
}
