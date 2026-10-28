using System.Security.Cryptography;
using Dapper;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging.Abstractions;
using Microsoft.Extensions.Options;
using MiApp.Models.Models.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud;
using MiApp.Models.Models.DocumentProcessing.Ocr;
using MiApp.Models.Models.GestorDocumental.AlmacenamientoDocumental.Compensation;
using MiApp.Models.Models.GestorDocumental.AlmacenamientoDocumental.Physical;
using MiApp.Models.Models.GestorDocumental.Common.Audit;
using MiApp.Repository.Repositorio.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud;
using MiApp.Repository.Repositorio.DocumentProcessing.Ocr.Configuration;
using MiApp.Repository.Repositorio.GestorDocumental.AlmacenamientoDocumental.StorageRoute;
using MiApp.Repository.Repositorio.GestorDocumental.Common.Audit;
using MiApp.Services.Service.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud;
using MiApp.Services.Service.GestorDocumental.AlmacenamientoDocumental.Builders;
using MiApp.Services.Service.GestorDocumental.AlmacenamientoDocumental.Physical;
using MiApp.Services.Service.GestorDocumental.AlmacenamientoDocumental.TemporaryUpload;
using MiApp.Services.Service.GestorDocumental.Documentos.ReemplazoPdf;
using Moq;
using MySql.Data.MySqlClient;
using Xunit;

namespace TramiteDiasVencimiento.Tests;

[Collection("StorageProcessingMySqlSerial")]
public sealed class StorageProcessingRecoveryMySqlTests(StorageProcessingMySqlFixture fixture) : IClassFixture<StorageProcessingMySqlFixture>
{
    [StorageProcessingMySqlFact]
    public async Task PartialRealWriterFailure_FreshServiceRecoversOnlyAfterEveryFileAndOwnXmlExist()
    {
        using var state = await State.Create(fixture.ConnectionString);
        var plan = new StorageFilePlanModel { StorageRoot=state.Root, RutaFinal=state.Folder,
            NombreArchivoPrincipal="7.pdf", NombreXml="7.xml", SegundoNombreDocumental="recovery", ArchivosOrigen=[state.FirstSource,state.SecondSource] };
        var writer = new StorageFileWriter(new StoragePathResolver(),NullLogger<StorageFileWriter>.Instance);
        await Assert.ThrowsAnyAsync<Exception>(()=>writer.CopyAsync(plan,new StorageCompensationPlan(),"scrum451-partial"));
        Assert.True(File.Exists(Path.Combine(state.Folder,"7.pdf")));
        Assert.False(File.Exists(Path.Combine(state.Folder,"7.0000")));
        await File.WriteAllTextAsync(Path.Combine(state.Folder,"7.xml"),"<document/>");

        // Connections and service instances from the request have been disposed.
        Assert.Equal(0,(await state.Service().ReconcileAsync("da")).Confirmed);
        Assert.Equal("waiting_physical_confirmation",(await state.Repository().LatestAsync(state.Identity))!.Status);
        Assert.Equal(0,await state.Count("ra_docproc_storage_manifest"));
        await File.WriteAllTextAsync(Path.Combine(state.Folder,"7.0000"),"second");
        Assert.Equal(1,(await state.Service().ReconcileAsync("da")).Confirmed);
        var confirmed=(await state.Repository().LatestAsync(state.Identity))!;
        Assert.Equal("ready",confirmed.Status);
        Assert.NotNull(confirmed.ManifestId);
        Assert.Equal(2,await state.Count("ra_docproc_storage_manifest_file"));
        Assert.Equal(0,(await state.Service().ReconcileAsync("da")).Confirmed);
        Assert.Equal(1,await state.Count("ra_docproc_storage_manifest"));
        Assert.Equal(0,await state.Count("ra_docproc_job"));
    }

    [StorageProcessingMySqlFact]
    public async Task OwnXmlMissing_BlocksConfirmation_AndRepeatedRecoveryDoesNotDuplicate()
    {
        using var state=await State.Create(fixture.ConnectionString);
        await state.CompleteFiles(xml:false);
        Assert.Equal(0,(await state.Service().ReconcileAsync("da")).Confirmed);
        Assert.Null((await state.Repository().LatestAsync(state.Identity))!.ManifestId);
        await File.WriteAllTextAsync(Path.Combine(state.Folder,"7.xml"),"<document/>");
        Assert.Equal(1,(await state.Service().ReconcileAsync("da")).Confirmed);
        // An expediente index XML is derived and deliberately absent.
        Assert.Equal(0,(await state.Service().ReconcileAsync("da")).Confirmed);
        Assert.Equal(1,await state.Count("ra_docproc_storage_manifest"));
    }

    [StorageProcessingMySqlFact]
    public async Task PhysicalMutationAndDeletion_InvalidateRealPersistedVersionAndKeepItsHistory()
    {
        using var state=await State.Create(fixture.ConnectionString);
        await state.CompleteFiles();
        Assert.Equal(1,(await state.Service().ReconcileAsync("da")).Confirmed);
        var ready=(await state.Repository().LatestAsync(state.Identity))!;
        var job=await state.Link(ready);
        Assert.True(await state.Service().IsCurrentAsync("da","G",state.Identity.DocumentId,job));
        await state.Service().RevalidateAfterMutationAsync("da","G",state.Identity.DocumentId,"unchanged");
        Assert.Equal("ready",(await state.Repository().LatestAsync(state.Identity))!.Status);

        var replacement=Path.Combine(state.Root,"replacement.pdf");
        await File.WriteAllTextAsync(replacement,"different");
        var uploads=new Mock<IStorageUploadPathResolver>();uploads.Setup(x=>x.GetTempRoot()).Returns(Path.Combine(state.Root,"backups"));
        var executor=new ReemplazoPdfStorageReplacementExecutor(uploads.Object,Mock.Of<ILogDocuarchiRepository>(),NullLogger<ReemplazoPdfStorageReplacementExecutor>.Instance,state.Service());
        await executor.ExecuteAsync(new(){TargetFile=Path.Combine(state.Folder,"7.pdf"),ReplacementPdfPath=replacement,NombreGabinete="G",IdDocumento=state.Identity.DocumentId,RequestId="replaced",DefaultDbAlias="da",BuildLogEntry=_=>new LogDocuarchiEntryModel()});
        Assert.Equal("obsolete",(await state.Repository().LatestAsync(state.Identity))!.Status);
        Assert.False(await state.Service().IsCurrentAsync("da","G",state.Identity.DocumentId,job));
        Assert.Equal(1,await state.Count("ra_docproc_storage_manifest"));
        Assert.Equal(1,await state.Count("ra_docproc_storage_extraction_link"));

        // A fresh admission, followed by document deletion, cannot resurrect old text.
        await state.CompleteFiles();
        await File.WriteAllTextAsync(Path.Combine(state.Folder,"7.pdf"),"new-first");
        state.Snapshot=state.Snapshot with {Files=[new(0,"7.pdf",Convert.ToHexStringLower(SHA256.HashData("new-first"u8)),9),state.Snapshot.Files[1]]};
        var second=await state.Register("replacement");
        Assert.Equal(1,(await state.Service().ReconcileAsync("da")).Confirmed);
        using var connection=new MySqlConnection(state.Connection);
        await connection.ExecuteAsync("DELETE FROM G WHERE ID=@Id",new {Id=state.Identity.DocumentId});
        await state.Service().RevalidateAfterMutationAsync("da","G",state.Identity.DocumentId,"deleted");
        Assert.Equal("obsolete",(await state.Repository().GetAsync(state.Identity,second.Id))!.Status);
        Assert.False(await state.Service().IsCurrentAsync("da","G",state.Identity.DocumentId,job));
        Assert.Equal(2,await state.Count("ra_docproc_storage_manifest"));
    }

    [StorageProcessingMySqlFact]
    public async Task CancellationAndFreshRecoveryRace_NeverLeavesCancelledContentReady()
    {
        using var state=await State.Create(fixture.ConnectionString);
        await state.CompleteFiles();
        var pending=(await state.Repository().LatestAsync(state.Identity))!;
        var cancel=state.Repository().CancelAtomicAsync(state.Identity,pending.Id);
        var recovery=state.Service().ReconcileAsync("da");
        await Task.WhenAll(cancel,recovery);
        Assert.True(await cancel);
        Assert.Equal("cancelled",(await state.Repository().GetAsync(state.Identity,pending.Id))!.Status);
        Assert.Equal(0,(await state.Service().ReconcileAsync("da")).Confirmed);
        Assert.Equal(0,await state.Count("ra_docproc_job"));
    }

    private sealed class State : IDisposable
    {
        public required string Connection {get;init;}
        public string Root {get;}=Path.Combine(Path.GetTempPath(),"scrum451-recovery-"+Guid.NewGuid().ToString("N"));
        public string Folder=>Path.Combine(Root,"G","1");
        public string FirstSource=>Path.Combine(Root,"source.pdf");
        public string SecondSource=>Path.Combine(Root,"not-yet-copied.pdf");
        public required StorageProcessingIdentity Identity {get;init;}
        public required StorageProcessingAdmissionSnapshot Snapshot {get;set;}
        public StorageProcessingIntentRepository Repository()=>new(StorageProcessingMySqlFixture.Store(Connection));
        public static async Task<State> Create(string connection)
        {
            var profile=new OcrProfileConfig {Id=1,ProfileKey="p",EngineConfigId=1,SourceKind="pdf",IsActive=true};
            var engine=new OcrEngineConfig {Id=1,IsActive=true};
            var policy=new StorageProcessingEffectivePolicy(true,false,"p",StorageProcessingCanonicalIdentity.ProfileVersion(profile,engine,null,null),null,null,1,0);
            StorageProcessingFile File(int ordinal,string name,string text)=>new(ordinal,name,Convert.ToHexStringLower(SHA256.HashData(System.Text.Encoding.UTF8.GetBytes(text))),(ulong)text.Length);
            var state=new State {Connection=connection,Identity=new(new("da","scope-"+Guid.NewGuid().ToString("N")),"G",Random.Shared.NextInt64(1,1000000000)),Snapshot=new(2,policy,"G/1","7.xml",[File(0,"7.pdf","first"),File(1,"7.0000","second")])};
            Directory.CreateDirectory(state.Folder);
            await System.IO.File.WriteAllTextAsync(state.FirstSource,"first");
            using var c=new MySqlConnection(connection);await c.OpenAsync();
            await c.ExecuteAsync("CREATE TABLE IF NOT EXISTS G(ID BIGINT PRIMARY KEY) ENGINE=InnoDB");
            await c.ExecuteAsync("INSERT INTO G(ID) VALUES(@Id)",new {Id=state.Identity.DocumentId});
            await new StorageProcessingPolicyRepository(StorageProcessingMySqlFixture.Store(connection)).SaveAsync(state.Identity.Scope,new(){ScopeKey=state.Identity.Scope.ScopeKey,Mode="enabled",ProfileKey="p"},0,1,"recovery-policy");
            await state.Register("initial");return state;
        }
        public async Task<StorageProcessingIntent> Register(string operation)
        {
            using var c=new MySqlConnection(Connection);await c.OpenAsync();using var tx=c.BeginTransaction();
            var row=await Repository().RegisterEnlistedAsync(new(){Identity=Identity,Snapshot=Snapshot,StorageOperationId=operation},"recovery-request",c,tx);tx.Commit();return row;
        }
        public StorageProcessingAdmissionService Service()
        {
            var store=StorageProcessingMySqlFixture.Store(Connection);
            var identities=new Mock<IStorageProcessingIdentityResolver>();
            identities.Setup(x=>x.ResolveAsync("da","G",Identity.DocumentId,default)).ReturnsAsync(Identity);
            var configs=new Mock<IOcrConfigurationRepository>();
            configs.Setup(x=>x.GetActiveProfileAsync("da","pdf","pdf","p")).ReturnsAsync(new OcrProfileConfig {Id=1,ProfileKey="p",EngineConfigId=1,SourceKind="pdf",IsActive=true});
            configs.Setup(x=>x.GetActiveEngineAsync("da",1)).ReturnsAsync(new OcrEngineConfig {Id=1,IsActive=true});
            var routes=new Mock<IStorageRouteRepository>();routes.Setup(x=>x.GetRouteAsync("G","da")).ReturnsAsync(new StorageRouteModel {NombreGabinete="G",RutaAlmacenamiento=Root});
            return new(Options.Create(new StorageProcessingOptions {Enabled=true,BaseScopes=new(){["da"]=Identity.Scope.ScopeKey}}),identities.Object,new StorageProcessingPolicyRepository(store),new StorageProcessingPolicyResolver(),configs.Object,Repository(),new StorageProcessingManifestRepository(store),Mock.Of<IStoragePlanBuilder>(MockBehavior.Strict),routes.Object,new StoragePathResolver(),NullLogger<StorageProcessingAdmissionService>.Instance);
        }
        public async Task CompleteFiles(bool xml=true)
        {
            await File.WriteAllTextAsync(Path.Combine(Folder,"7.pdf"),"first");
            await File.WriteAllTextAsync(Path.Combine(Folder,"7.0000"),"second");
            if(xml)await File.WriteAllTextAsync(Path.Combine(Folder,"7.xml"),"<document/>");
        }
        public async Task<long> Link(StorageProcessingIntent intent)
        {
            using var c=new MySqlConnection(Connection);await c.OpenAsync();
            var file=await c.ExecuteScalarAsync<long>("SELECT id FROM ra_docproc_storage_manifest_file WHERE manifest_id=@Id ORDER BY id LIMIT 1",new{Id=intent.ManifestId});
            var job=await c.ExecuteScalarAsync<long>("INSERT INTO ra_docproc_job(stored_alias,stored_gabinete,stored_id_documento) VALUES('da','G',@Id);SELECT LAST_INSERT_ID()",new{Id=Identity.DocumentId});
            var config=new ConfigurationBuilder().AddInMemoryCollection(new Dictionary<string,string?>{["DocumentProcessing:StorageIntegration:BaseScopes:da"]=Identity.Scope.ScopeKey}).Build();
            await new StorageProcessingExtractionLinkRepository(StorageProcessingMySqlFixture.Store(Connection),config).LinkAsync(Identity,intent.Id,file,job,null);return job;
        }
        public async Task<int> Count(string table)
        {
            using var c=new MySqlConnection(Connection);
            if(table=="ra_docproc_job")return await c.ExecuteScalarAsync<int>("SELECT COUNT(*) FROM ra_docproc_job WHERE stored_id_documento=@Id",new{Id=Identity.DocumentId});
            if(table=="ra_docproc_storage_manifest_file")return await c.ExecuteScalarAsync<int>("SELECT COUNT(*) FROM ra_docproc_storage_manifest_file f JOIN ra_docproc_storage_manifest m ON m.id=f.manifest_id WHERE m.scope_key=@Scope",new{Scope=Identity.Scope.ScopeKey});
            if(table=="ra_docproc_storage_extraction_link")return await c.ExecuteScalarAsync<int>("SELECT COUNT(*) FROM ra_docproc_storage_extraction_link l JOIN ra_docproc_storage_intent i ON i.id=l.intent_id WHERE i.scope_key=@Scope",new{Scope=Identity.Scope.ScopeKey});
            if(table!="ra_docproc_storage_manifest")throw new InvalidOperationException();
            return await c.ExecuteScalarAsync<int>("SELECT COUNT(*) FROM ra_docproc_storage_manifest WHERE scope_key=@Scope",new{Scope=Identity.Scope.ScopeKey});
        }
        public void Dispose(){if(Directory.Exists(Root))Directory.Delete(Root,true);}
    }
}
