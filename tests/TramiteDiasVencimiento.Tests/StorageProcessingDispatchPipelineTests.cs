using System.Data;
using System.IO.Compression;
using System.Text.Json;
using Dapper;
using MySql.Data.MySqlClient;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;
using Moq;
using Xunit;
using DocuArchi.Api.Infrastructure.DependencyInjection;
using MiApp.Models.Models.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud;
using MiApp.Models.Models.GestorDocumental.AlmacenamientoDocumental.Physical;
using MiApp.Repository.DataAccess;
using MiApp.Repository.Repositorio.DataAccess;
using MiApp.Repository.Repositorio.DocumentProcessing.Core;
using MiApp.Repository.Repositorio.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud;
using MiApp.Repository.Repositorio.DocumentProcessing.Ocr.Configuration;
using MiApp.Repository.Repositorio.GestorDocumental.AlmacenamientoDocumental.StorageRoute;
using MiApp.Services.Service.DocumentProcessing.Core;
using MiApp.Services.Service.DocumentProcessing.Ocr.Workers;
using MiApp.Services.Service.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud;
using MiApp.Services.Service.GestionCorrespondencia.GestionRespuesta.AgentContext.ContextoHistorico.DocumentExtraction.Ocr;
using MiApp.Services.Service.GestorDocumental.AlmacenamientoDocumental.Builders;
using MiApp.Repository.Repositorio.GestorDocumental.Documentos.ReemplazoPdf;
using MiApp.Models.Models.GestorDocumental.Documentos.ReemplazoPdf;
using MiApp.Services.Service.GestorDocumental.AlmacenamientoDocumental.Physical;
using static TramiteDiasVencimiento.Tests.StorageProcessingDispatchRepositoryTests;

namespace TramiteDiasVencimiento.Tests;

public sealed class StorageProcessingDispatchNativeFactAttribute : FactAttribute
{
    public StorageProcessingDispatchNativeFactAttribute()
    {
        if (string.IsNullOrWhiteSpace(Environment.GetEnvironmentVariable("SCRUM450_TEST_ADMIN_CONNECTION")))
            Skip = "Requires isolated local MySQL and explicitly installed native OCR tools.";
        else if (!File.Exists(Tesseract) || !File.Exists(OcrMyPdf) || !File.Exists(Ghostscript))
            Skip = "Native OCR tools are unavailable; this is not a successful provider validation.";
    }
    internal const string Tesseract = @"C:\Program Files\Tesseract-OCR\tesseract.exe";
    internal const string OcrMyPdf = @"C:\Python314\Scripts\ocrmypdf.exe";
    internal const string Ghostscript = @"C:\Program Files\gs\gs10.07.1\bin\gswin64c.exe";
}

public sealed class StorageProcessingDispatchPipelineTests
{
    [StorageProcessingDispatchNativeFact]
    public async Task ScannedPdfAndNumberedDocx_RealWorkers_RepairProjectionAndReadCurrentFragments()
        => await RunPipeline(scanned: true);

    [StorageProcessingDispatchNativeFact]
    public async Task TextualPdfAndNumberedDocx_RealWorkers_UseJobSnapshotAndPreserveOriginalBytes()
        => await RunPipeline(scanned: false);

    private static async Task RunPipeline(bool scanned)
    {
        await using var db = await DispatchDb.Create(native: true);
        using var disk = new OwnedFiles();
        const string cabinet = "ra_test_documents";
        await db.Execute("CREATE TABLE ra_test_documents (ID BIGINT NOT NULL PRIMARY KEY) ENGINE=InnoDB");
        await db.Execute("INSERT INTO ra_test_documents(ID) VALUES(1)");
        var directory = Path.Combine(disk.Root, "G1", "00001"); Directory.CreateDirectory(directory);
        var pdfPath = Path.Combine(directory, "DIG00000001.pdf");
        if (scanned) File.Copy(FindFixture("scrum451-ocr-scanned.pdf"), pdfPath);
        else {
            using var pdf = new iText.Kernel.Pdf.PdfDocument(new iText.Kernel.Pdf.PdfWriter(pdfPath));
            using var document = new iText.Layout.Document(pdf);
            document.Add(new iText.Layout.Element.Paragraph("SCRUM 452 durable extraction verification. This document contains readable textual evidence for the processing pipeline."));
        }
        var officePath = Path.Combine(directory, "DIG00000001.0000");
        using (var zip = ZipFile.Open(officePath, ZipArchiveMode.Create)) {
            using var writer = new StreamWriter(zip.CreateEntry("word/document.xml").Open());
            writer.Write("<w:document xmlns:w=\"http://schemas.openxmlformats.org/wordprocessingml/2006/main\"><w:body><w:p><w:r><w:t>SCRUM 452 real Office shared extraction with a numbered companion.</w:t></w:r></w:p></w:body></w:document>");
        }
        await File.WriteAllTextAsync(Path.Combine(directory,"FXL00000001.xml"),"<document />");
        var files = new[] { await Describe(0,"DIG00000001.pdf",pdfPath,default),
            await Describe(1,"DIG00000001.0000",officePath,default) };
        var identity = new StorageProcessingIdentity(db.Scope,cabinet,1);
        var snapshot = new StorageProcessingAdmissionSnapshot(2,db.Policy,"G1/00001","FXL00000001.xml",files);
        var intent = await db.Intents.RegisterAsync(identity,"pipeline","extract","p",db.Policy.ProfileVersion!,"storage-files-v1",JsonSerializer.Serialize(snapshot),"scrum452-native");
        var manifest = await new StorageProcessingManifestRepository(db.Store).RegisterAsync(identity,StorageProcessingManifestVersion.Compute(files),"native-proof");
        intent = await db.Intents.MaterializeAsync(identity,intent.Id,intent.Revision,manifest.Id,db.Policy);

        var config = new ConfigurationBuilder().AddInMemoryCollection(new Dictionary<string,string?> {
            ["DocumentProcessing:StorageIntegration:Enabled"]="true",
            ["DocumentProcessing:StorageIntegration:BaseScopes:da"]=db.Scope.ScopeKey,
            ["DocumentProcessing:StorageIntegration:Dispatch:Enabled"]="true",
            ["RespuestaHistoricalContext:DocumentExtraction:Ocr:Enabled"]="true",
            ["RespuestaHistoricalContext:DocumentExtraction:Ocr:TesseractExecutablePath"]=StorageProcessingDispatchNativeFactAttribute.Tesseract,
            ["RespuestaHistoricalContext:DocumentExtraction:Ocr:OcrMyPdfExecutablePath"]=StorageProcessingDispatchNativeFactAttribute.OcrMyPdf,
            ["RespuestaHistoricalContext:DocumentExtraction:Ocr:GhostscriptExecutablePath"]=StorageProcessingDispatchNativeFactAttribute.Ghostscript,
            // These deliberately unusable GLOBAL settings prove the per-job
            // profile is applied without mutating other callers' options.
            ["RespuestaHistoricalContext:DocumentExtraction:Ocr:Languages"]="zzz",
            ["RespuestaHistoricalContext:DocumentExtraction:Ocr:MinTextLength"]="999999",
            ["RespuestaHistoricalContext:DocumentExtraction:Ocr:ArtifactsRootPath"]=Path.Combine(disk.Root,"native"),
            ["RespuestaHistoricalContext:DocumentExtraction:Ocr:ArtifactStorage:RootPath"]=Path.Combine(disk.Root,"ocr"),
            ["RespuestaHistoricalContext:DocumentExtraction:Ocr:KeepArtifactsOnFailure"]="false",
            ["RespuestaHistoricalContext:DocumentExtraction:Office:ArtifactStorage:RootPath"]=Path.Combine(disk.Root,"office")
        }).Build();
        var services = new ServiceCollection(); services.AddLogging();
        services.AddSingleton<IConfiguration>(config);
        services.AddSingleton<IDbConnectionFactory>(new Factory(db.Connection));
        services.AddScoped<IDapperCrudEngine,DapperCrudEngine>();
        services.AddRespuestaHistoricalContext(config); services.AddDocumentProcessing(config);
        var routes = new Mock<IStorageRouteRepository>();
        var route = new StorageRouteModel { NombreGabinete=cabinet,RutaAlmacenamiento=disk.Root };
        routes.Setup(x=>x.GetRouteAsync(cabinet,"da")).ReturnsAsync(route);
        routes.Setup(x=>x.GetRoutesAsync(cabinet,"da")).ReturnsAsync(new[]{route});
        services.AddSingleton(routes.Object);
        var locations=new Mock<IReemplazoPdfDocumentLocationRepository>();
        locations.Setup(x=>x.GetLocationByIdAsync(cabinet,1,"da")).ReturnsAsync(new StorageDocumentLocationModel{IdAlmacen=1,Disco=1,Carpeta=1});
        services.AddSingleton(locations.Object);
        var folders=new Mock<IStorageFolderLegacyPolicy>();
        folders.Setup(x=>x.ResolveFolder(disk.Root,cabinet,1,1)).Returns(new StorageFolderResult{RutaFinal=directory});
        services.AddSingleton(folders.Object);
        services.AddSingleton(Mock.Of<IStoragePlanBuilder>());
        services.AddSingleton(Mock.Of<MiApp.Services.Service.GestorDocumental.AlmacenamientoDocumental.TemporaryUpload.IStorageLargeUploadService>());
        services.AddSingleton(Mock.Of<MiApp.Services.Service.GestorDocumental.AlmacenamientoDocumental.TemporaryUpload.IStorageUploadPathResolver>());
        await using var provider = services.BuildServiceProvider(new ServiceProviderOptions{ValidateScopes=true});

        async Task Tick() { await using var scope=provider.CreateAsyncScope(); await scope.ServiceProvider.GetRequiredService<IStorageProcessingDispatcher>().RunPageAsync("da"); }
        await Tick();
        Assert.Equal(1,await db.Scalar("SELECT COUNT(*) FROM ra_ocr_job"));
        Assert.Equal(0,await db.Scalar("SELECT COUNT(*) FROM ra_office_job"));
        await Tick(); // Polling/replay cannot enqueue twice.
        Assert.Equal(1,await db.Scalar("SELECT COUNT(*) FROM ra_ocr_job"));
        if (scanned) {
            await db.Execute("UPDATE ra_ocr_job SET status='failed',attempt_count=1,error_code='CTX_HIST_OCR_TIMEOUT',finished_at=UTC_TIMESTAMP()");
            await Tick();
            Assert.Equal(1,await db.Scalar("SELECT COUNT(*) FROM ra_docproc_storage_dispatch WHERE status='retry_waiting'"));
            Assert.Equal(1,await db.Scalar("SELECT COUNT(*) FROM ra_docproc_storage_intent WHERE next_attempt_at>UTC_TIMESTAMP()"));
            await Tick();
            Assert.Equal(1,await db.Scalar("SELECT COUNT(*) FROM ra_ocr_job WHERE status='failed'"));
            await db.Execute("UPDATE ra_docproc_storage_intent SET next_attempt_at=DATE_SUB(UTC_TIMESTAMP(),INTERVAL 1 SECOND)");
            await Tick();
            Assert.Equal(1,await db.Scalar("SELECT COUNT(*) FROM ra_ocr_job WHERE status='retry_pending'"));
            Assert.Equal(1,await db.Scalar("SELECT COUNT(*) FROM ra_ocr_job"));
        }
        await using (var scope=provider.CreateAsyncScope()) {
            var result=await scope.ServiceProvider.GetRequiredService<IOcrJobWorker>().ExecuteNextAsync("da","native-proof");
            Assert.True(result.FinalStatus=="ready",result.ErrorCode ?? result.FinalStatus);
            var reflections=Enumerable.Range(0,3).Select(_=>scope.ServiceProvider.GetRequiredService<IOcrArtifactReflectionService>()
                .ReflectAsync(1,result.OcrJobId,"da","native-proof"));
            await Task.WhenAll(reflections);
            Assert.Equal(1,await db.Scalar("SELECT COUNT(*) FROM ra_docproc_artifact WHERE artifact_type='plain_text'"));
        }
        // Simulate a committed child result whose parent projection was lost.
        await db.Execute("UPDATE ra_docproc_job SET status='queued',finished_at=NULL WHERE processor_type='OCR'");
        await Tick();
        Assert.Equal(1,await db.Scalar("SELECT COUNT(*) FROM ra_office_job"));
        await using (var scope=provider.CreateAsyncScope()) {
            var result=await scope.ServiceProvider.GetRequiredService<IDocumentProcessingOfficeWorkerCoordinator>().ExecuteNextAsync("da","native-proof");
            Assert.True(result.FinalStatus=="ready",result.ErrorCode ?? result.FinalStatus);
        }
        await Tick();
        Assert.Equal("completed",(await db.Intents.GetAsync(identity,intent.Id))!.Status);
        Assert.Equal(2,await db.Scalar("SELECT COUNT(*) FROM ra_docproc_job"));
        await Tick(); Assert.Equal(2,await db.Scalar("SELECT COUNT(*) FROM ra_docproc_storage_dispatch"));
        await using (var scope=provider.CreateAsyncScope()) {
            var resultService=scope.ServiceProvider.GetRequiredService<IStorageProcessingResultService>();
            var aggregate=await resultService.InspectDocumentAsync(identity,intent.Id);
            Assert.Equal("ready",aggregate.Availability); Assert.Equal(2,aggregate.TotalFiles); Assert.Equal(2,aggregate.ReadyFiles);
            var preparation=scope.ServiceProvider.GetRequiredService<IStorageProcessingBackfillPreparation>();
            Assert.True((await preparation.PrepareAsync(db.Scope,new StorageProcessingBackfill{Cabinet=cabinet,OperationKey="proof"},1)).Skip);
            var manifestFiles=await db.Repository.FilePageAsync(identity,intent.Id,0,10);
            foreach(var file in manifestFiles) {
                var page=await resultService.ReadChunksAsync(identity,intent.Id,file.Id,1,20);
                Assert.Equal("ready",page.Availability); Assert.NotEmpty(page.Fragments);
                Assert.All(page.Fragments,f=>Assert.False(string.IsNullOrWhiteSpace(f.Text)));
                var replay=await resultService.ReadChunksAsync(identity,intent.Id,file.Id,1,20);
                Assert.Equal(page.Fragments.Select(f=>f.ReferenceKey),replay.Fragments.Select(f=>f.ReferenceKey));
            }
            Assert.Equal("zzz",scope.ServiceProvider.GetRequiredService<IOptions<RespuestaHistoricalOcrOptions>>().Value.Languages);
            Assert.Equal(files[0],await Describe(0,files[0].LogicalFileId,pdfPath,default));
            Assert.Equal(files[1],await Describe(1,files[1].LogicalFileId,officePath,default));
            using var connection=new MySqlConnection(db.Connection);
            var artifactPath=await connection.ExecuteScalarAsync<string>("SELECT artifact_path FROM ra_office_artifact WHERE artifact_type='plain_text' LIMIT 1");
            File.Delete(artifactPath!);
            var missing=await resultService.ReadChunksAsync(identity,intent.Id,manifestFiles[1].Id,1,20);
            Assert.Equal("partial",missing.Availability);Assert.Empty(missing.Fragments);
            Assert.Equal("partial",(await resultService.InspectDocumentAsync(identity,intent.Id)).Availability);
            // A replaced physical set must never expose the former text.
            await File.WriteAllTextAsync(pdfPath,"changed bytes");
            var obsolete=await resultService.ReadChunksAsync(identity,intent.Id,manifestFiles[0].Id,1,20);
            Assert.Equal("obsolete",obsolete.Availability);Assert.Empty(obsolete.Fragments);
        }
    }

    private static async Task<StorageProcessingFile> Describe(int ordinal,string name,string path,CancellationToken token)
    {
        await using var input=File.OpenRead(path);
        var hash=Convert.ToHexStringLower(await System.Security.Cryptography.SHA256.HashDataAsync(input,token));
        return new(ordinal,name,hash,(ulong)input.Length);
    }

    private static string FindFixture(string name)
    {
        for(var directory=new DirectoryInfo(AppContext.BaseDirectory);directory is not null;directory=directory.Parent) {
            var path=Path.Combine(directory.FullName,"Tools","e2e-agent","fixtures","files",name);
            if(File.Exists(path))return path;
        }
        throw new FileNotFoundException("SCRUM452_TEST_FIXTURE_REQUIRED");
    }
    private sealed class Factory(string connection) : IDbConnectionFactory
    {
        public string ProviderBsd()=>"mysql";
        public IEnumerable<string> GetAvailableAliases()=>["da"];
        public IDbConnection GetOpenConnection(string? alias=null){var c=new MySqlConnection(connection);c.Open();return c;}
        public async Task<IDbConnection> GetOpenConnectionAsync(string? alias=null){var c=new MySqlConnection(connection);await c.OpenAsync();return c;}
    }
    private sealed class OwnedFiles : IDisposable
    {
        public string Root {get;}=Path.Combine(Path.GetTempPath(),"scrum452-pipeline-"+Guid.NewGuid().ToString("N"));
        public OwnedFiles()=>Directory.CreateDirectory(Root);
        public void Dispose(){
            var parent=Path.GetFullPath(Path.GetTempPath()).TrimEnd(Path.DirectorySeparatorChar)+Path.DirectorySeparatorChar;
            if(!Path.GetFullPath(Root).StartsWith(parent,StringComparison.OrdinalIgnoreCase)||!Path.GetFileName(Root).StartsWith("scrum452-pipeline-",StringComparison.Ordinal))throw new InvalidOperationException("OWNED_TEST_DIRECTORY_REQUIRED");
            if(Directory.Exists(Root))Directory.Delete(Root,true);
        }
    }
}
