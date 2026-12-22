using System.Security.Cryptography;
using System.Text.Json;
using Microsoft.Extensions.Logging.Abstractions;
using Microsoft.Extensions.Options;
using Moq;
using Xunit;
using MiApp.Models.Models.DocumentProcessing.Core;
using MiApp.Models.Models.DocumentProcessing.Ocr;
using MiApp.Models.Models.DocumentProcessing.Office;
using MiApp.Models.Models.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud;
using MiApp.Models.Models.GestorDocumental.AlmacenamientoDocumental.Physical;
using MiApp.Repository.Repositorio.DocumentProcessing.Core;
using MiApp.Repository.Repositorio.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud;
using MiApp.Repository.Repositorio.DocumentProcessing.Ocr.Configuration;
using MiApp.Repository.Repositorio.DocumentProcessing.Office.Configuration;
using MiApp.Repository.Repositorio.GestorDocumental.AlmacenamientoDocumental.StorageRoute;
using MiApp.Services.Service.DocumentProcessing.Core;
using MiApp.Services.Service.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud;
using MiApp.Services.Service.DocumentProcessing.Ocr.Artifacts;
using MiApp.Services.Service.DocumentProcessing.Ocr.Configuration;
using MiApp.Services.Service.DocumentProcessing.Ocr.Workers;
using MiApp.Services.Service.DocumentProcessing.Office.Configuration;
using MiApp.Services.Service.GestionCorrespondencia.GestionRespuesta.AgentContext.ContextoHistorico.DocumentExtraction.Ocr;
using MiApp.Services.Service.GestionCorrespondencia.GestionRespuesta.AgentContext.ContextoHistorico.DocumentExtraction.Office;
using MiApp.Services.Service.GestorDocumental.AlmacenamientoDocumental.Physical;

namespace TramiteDiasVencimiento.Tests;

public sealed class StorageProcessingDispatchServiceTests
{
    [Fact]
    public async Task PureFileInspection_PreservesProcessorCause_WithoutPublishingLinksOrRewritingParent()
    {
        using var files = new SourceFiles();
        var dispatches = new Mock<IStorageProcessingDispatchRepository>(MockBehavior.Strict);
        dispatches.Setup(x => x.GetAsync(files.Claim.Identity, files.Claim.Intent.Id, files.Secondary.Id, It.IsAny<CancellationToken>()))
            .ReturnsAsync(new StorageProcessingDispatch { DocprocJobId = 17, OcrJobId = 18, ProcessorType = "OCR" });
        var jobs = new Mock<IDocumentProcessingRepository>(MockBehavior.Strict);
        jobs.Setup(x => x.GetJobAsync(17, "da")).ReturnsAsync(new DocumentProcessingJob { Id = 17, StoredAlias = "da", StoredGabinete = "G", StoredIdDocumento = 1, Status = "processing" });
        var children = new Mock<IOcrJobRepository>(MockBehavior.Strict);
        children.Setup(x => x.GetByIdAsync(18, "da")).ReturnsAsync(new OcrJob { Id = 18, Status = "failed", ErrorCode = "OCR_TIMEOUT", ErrorMessage = "private-sentinel" });
        var links = new Mock<IStorageProcessingExtractionLinkRepository>(MockBehavior.Strict);
        var result = new StorageProcessingResultService(dispatches.Object, Mock.Of<IStorageProcessingIntentRepository>(), links.Object, jobs.Object,
            children.Object, Mock.Of<IOfficeJobRepository>(), Mock.Of<IOcrArtifactRepository>(), Mock.Of<IOfficeArtifactRepository>(),
            Mock.Of<IOcrArtifactReflectionService>(), Mock.Of<IOfficeArtifactReflectionService>(), Mock.Of<IDocumentProcessingOcrTextReadService>(),
            Mock.Of<IStorageProcessingResultRepository>(), Mock.Of<IStorageProcessingAdmissionService>(), Mock.Of<IStorageProcessingFileSourceResolver>(),
            new StoragePathResolver(), Options.Create(new RespuestaHistoricalOcrOptions()), Options.Create(new RespuestaHistoricalOfficeExtractionOptions()));
        var inspected = await result.InspectFileAsync(files.Claim, files.Secondary, false);
        Assert.Equal("failed", inspected.Availability); Assert.Equal("OCR_TIMEOUT", inspected.ProcessorErrorCode);
        Assert.Equal("STORAGE_PROCESSING_EXTRACTION_FAILED", inspected.ErrorCode);
        Assert.DoesNotContain("private-sentinel", JsonSerializer.Serialize(inspected));
        links.VerifyNoOtherCalls(); jobs.Verify(x => x.GetJobAsync(17, "da"), Times.Once); jobs.VerifyNoOtherCalls();
    }

    [Fact]
    public async Task BackfillAdministration_RequiresExistingPermissionBeforeResolvingAnyBaseOrCabinet()
    {
        var actor=new Mock<MiApp.Services.Service.Seguridad.Autorizacion.CurrentClaim.ICurrentUserService>(MockBehavior.Strict);
        actor.Setup(x=>x.HasPermission(PermisosAdministrativosProcesamientoAlmacenamiento.Operar)).Returns(false);
        var identities=new Mock<IStorageProcessingIdentityResolver>(MockBehavior.Strict);
        var service=new StorageProcessingBackfillService(actor.Object,identities.Object,Options.Create(new StorageProcessingOptions()),
            Options.Create(new StorageProcessingDispatchOptions()),new Mock<IStorageProcessingPolicyRepository>(MockBehavior.Strict).Object,
            new Mock<IStorageProcessingBackfillRepository>(MockBehavior.Strict).Object,new Mock<IStorageProcessingBackfillPreparation>(MockBehavior.Strict).Object,
            NullLogger<StorageProcessingBackfillService>.Instance);
        await Assert.ThrowsAsync<System.Security.SecurityException>(()=>service.StartAsync("G","key",10,"request"));
        identities.VerifyNoOtherCalls();
    }

    [Theory]
    [InlineData(".0000")]
    [InlineData(".00000")]
    public async Task NumberedFiles_UseVerifiedSharedCopy_AndChangesNeverOverwriteThatCopyOrOriginal(string extension)
    {
        using var files = new SourceFiles(extension);
        var service = files.Resolver();
        await service.VerifySetAsync(files.Claim);
        var resolved = await service.ResolveAsync(files.Claim, files.Secondary);
        Assert.Equal("tif", resolved.FileExtension);
        Assert.Contains(".docproc-input", resolved.InputFilePath);
        Assert.NotEqual(files.SecondaryPath, resolved.InputFilePath);
        Assert.Equal(await File.ReadAllBytesAsync(files.SecondaryPath), await File.ReadAllBytesAsync(resolved.InputFilePath));
        await File.WriteAllBytesAsync(files.SecondaryPath, [1,2,3]);
        var changed = await Assert.ThrowsAsync<StorageProcessingException>(() => service.VerifySetAsync(files.Claim));
        Assert.Equal("STORAGE_PROCESSING_PHYSICAL_CHANGED", changed.Code);
        Assert.Equal(files.Bytes, await File.ReadAllBytesAsync(resolved.InputFilePath));
        await File.WriteAllBytesAsync(files.SecondaryPath, files.Bytes);
        await File.WriteAllBytesAsync(resolved.InputFilePath, [7,8,9]);
        var cacheChanged = await Assert.ThrowsAsync<StorageProcessingException>(() => service.ResolveAsync(files.Claim, files.Secondary));
        Assert.Equal("STORAGE_PROCESSING_INPUT_CACHE_CHANGED", cacheChanged.Code);
        Assert.Equal(files.Bytes, await File.ReadAllBytesAsync(files.SecondaryPath));
        Assert.Equal(new byte[] {7,8,9}, await File.ReadAllBytesAsync(resolved.InputFilePath));
    }

    [Fact]
    public async Task TypedStoragePath_DelegatesToAsyncFactory_WithoutInvokingLegacySyncWorker()
    {
        using var files = new SourceFiles();
        var factory = new Mock<IStorageProcessingJobFactory>(MockBehavior.Strict);
        factory.Setup(x => x.CreateAsync(files.Claim, files.Secondary, It.IsAny<CancellationToken>())).ReturnsAsync(new DocumentProcessingJobAccepted { JobId=17, Status="queued", Accepted=true });
        var ocrWorker = new Mock<IOcrJobWorker>(MockBehavior.Strict);
        var service = new DocumentProcessingService(Mock.Of<IDocumentProcessingRepository>(), [], Mock.Of<IOcrDocumentProcessorAdapter>(),
            Mock.Of<IOfficeDocumentProcessorAdapter>(), ocrWorker.Object, Mock.Of<IOcrArtifactReflectionService>(),
            Options.Create(new RespuestaHistoricalOcrOptions()), NullLogger<DocumentProcessingService>.Instance, factory.Object);
        Assert.True((await service.CreateStorageJobAsync(files.Claim, files.Secondary)).Accepted);
        ocrWorker.VerifyNoOtherCalls();
        factory.VerifyAll();
    }

    [Fact]
    public async Task UnsupportedFile_UsesExistingRoutingWithoutForcingOcrOrOffice()
    {
        using var files = new SourceFiles();
        var dispatches = new Mock<IStorageProcessingDispatchRepository>(MockBehavior.Strict);
        dispatches.Setup(x=>x.GetAsync(files.Claim.Identity,files.Claim.Intent.Id,files.Secondary.Id,It.IsAny<CancellationToken>())).ReturnsAsync((StorageProcessingDispatch?)null);
        DocumentProcessingJob? captured = null;
        dispatches.Setup(x=>x.CreateAsync(files.Claim,files.Secondary,It.IsAny<DocumentProcessingJob>(),null,null,It.IsAny<CancellationToken>()))
            .Callback<StorageProcessingClaim,StorageProcessingManifestFile,DocumentProcessingJob,OcrJob?,OfficeJob?,CancellationToken>((_,_,parent,_,_,_)=>captured=parent)
            .ReturnsAsync(new StorageProcessingDispatch { DocprocJobId=17, ProcessorType="unsupported", Status="unsupported" });
        var sources = new Mock<IStorageProcessingFileSourceResolver>(MockBehavior.Strict);
        sources.Setup(x=>x.ResolveAsync(files.Claim,files.Secondary,It.IsAny<CancellationToken>())).ReturnsAsync(new DocumentProcessingSourceResolution {
            Success=true,FileExtension="unknown",InputFilePath="server-controlled",InputFileHash=files.Secondary.FileHash,FileSizeBytes=files.Secondary.SizeBytes,StableSourceId="test"
        });
        var jobs = new Mock<IDocumentProcessingRepository>(MockBehavior.Strict);
        jobs.Setup(x=>x.GetJobAsync(17,"da")).ReturnsAsync(()=>captured);
        var ocr = new Mock<IOcrConfigurationResolver>(MockBehavior.Strict);
        var office = new Mock<IOfficeConfigurationResolver>(MockBehavior.Strict);
        var factory = new StorageProcessingJobFactory(dispatches.Object,sources.Object,jobs.Object,ocr.Object,office.Object);
        var accepted=await factory.CreateAsync(files.Claim,files.Secondary);
        Assert.False(accepted.Accepted); Assert.Equal("UNSUPPORTED",accepted.ProcessorType);
        Assert.Equal("async",JsonDocument.Parse(captured!.MetadataJson!).RootElement.GetProperty("executionMode").GetString());
        ocr.VerifyNoOtherCalls();office.VerifyNoOtherCalls();
    }

    [Fact]
    public async Task OfficeReferences_KeepUnknownPageNull_AndMissingArtifactMakesResultPartial()
    {
        using var files = new SourceFiles();
        var textPath=Path.Combine(files.Root,"text.txt"); await File.WriteAllTextAsync(textPath,"available text");
        var parent=new DocumentProcessingJob { Id=17,StoredAlias="da",StoredGabinete="G",StoredIdDocumento=1,ProcessorType="OFFICE",ProcessorJobId=18,Status="ready" };
        var dispatch=new StorageProcessingDispatch { IntentId=files.Claim.Intent.Id,ManifestFileId=files.Secondary.Id,DocprocJobId=17,OfficeJobId=18,ProcessorType="office",DispatchKey=new('a',64) };
        var dispatches=new Mock<IStorageProcessingDispatchRepository>(MockBehavior.Strict);
        dispatches.Setup(x=>x.GetAsync(files.Claim.Identity,files.Claim.Intent.Id,files.Secondary.Id,It.IsAny<CancellationToken>())).ReturnsAsync(dispatch);
        dispatches.Setup(x=>x.FilePageAsync(files.Claim.Identity,files.Claim.Intent.Id,files.Secondary.Id-1,1,It.IsAny<CancellationToken>())).ReturnsAsync(new[]{files.Secondary});
        var intents=new Mock<IStorageProcessingIntentRepository>();
        intents.Setup(x=>x.GetAsync(files.Claim.Identity,files.Claim.Intent.Id,It.IsAny<CancellationToken>())).ReturnsAsync(files.Claim.Intent);
        var jobs=new Mock<IDocumentProcessingRepository>(MockBehavior.Strict);jobs.Setup(x=>x.GetJobAsync(17,"da")).ReturnsAsync(parent);
        var officeJobs=new Mock<IOfficeJobRepository>();officeJobs.Setup(x=>x.GetByIdAsync(18,"da")).ReturnsAsync(new OfficeJob{Id=18,Status="ready",TextLength=14});
        var artifacts=new Mock<IOfficeArtifactRepository>();artifacts.Setup(x=>x.ListByJobAsync(18,"da")).ReturnsAsync(new[]{new OfficeArtifact{Id=19,OfficeJobId=18,ArtifactType="plain_text",RelativePath="text.txt",ArtifactPath=textPath}});
        var admission=new Mock<IStorageProcessingAdmissionService>();admission.Setup(x=>x.IsCurrentAsync("da","G",1,17,It.IsAny<CancellationToken>())).ReturnsAsync(true);
        var sources=new Mock<IStorageProcessingFileSourceResolver>();sources.Setup(x=>x.VerifySetAsync(It.IsAny<StorageProcessingClaim>(),It.IsAny<CancellationToken>())).Returns(Task.CompletedTask);
        var resultRepo=new Mock<IStorageProcessingResultRepository>();resultRepo.Setup(x=>x.OfficePageAsync(files.Claim.Identity,files.Claim.Intent.Id,files.Secondary.Id,1,20,It.IsAny<CancellationToken>()))
            .ReturnsAsync(new[]{new OfficeTextChunk{Id=23,OfficeJobId=18,ArtifactId=19,ChunkIndex=42,ChunkText="available text",PageNumber=null}});
        var result=new StorageProcessingResultService(dispatches.Object,intents.Object,new Mock<IStorageProcessingExtractionLinkRepository>(MockBehavior.Strict).Object,jobs.Object,
            Mock.Of<IOcrJobRepository>(),officeJobs.Object,Mock.Of<IOcrArtifactRepository>(),artifacts.Object,Mock.Of<IOcrArtifactReflectionService>(),Mock.Of<IOfficeArtifactReflectionService>(),
            Mock.Of<IDocumentProcessingOcrTextReadService>(),resultRepo.Object,admission.Object,sources.Object,new StoragePathResolver(),Options.Create(new RespuestaHistoricalOcrOptions()),
            Options.Create(new RespuestaHistoricalOfficeExtractionOptions{ArtifactsRoot=files.Root}));
        var page=await result.ReadChunksAsync(files.Claim.Identity,files.Claim.Intent.Id,files.Secondary.Id,1,20);
        var fragment=Assert.Single(page.Fragments);Assert.Equal(42,fragment.Sequence);Assert.Null(fragment.PageNumber);Assert.Equal(19,fragment.ArtifactId);
        File.Delete(textPath);
        var missing=await result.ReadChunksAsync(files.Claim.Identity,files.Claim.Intent.Id,files.Secondary.Id,1,20);
        Assert.Equal("partial",missing.Availability);Assert.Empty(missing.Fragments);
    }

    private sealed class SourceFiles : IDisposable
    {
        public string Root { get; }=Path.Combine(Path.GetTempPath(),"scrum452-source-"+Guid.NewGuid().ToString("N"));
        public byte[] Bytes { get; }=[0x49,0x49,0x2a,0,1,2,3,4,5];
        private readonly string extension;
        private string SecondaryName => "DIG00000001" + extension;
        public string SecondaryPath => Path.Combine(Root,"G1","00001",SecondaryName);
        public StorageProcessingClaim Claim { get; }
        public StorageProcessingManifestFile Secondary { get; }
        public SourceFiles(string extension = ".0000")
        {
            this.extension = extension;
            var folder=Path.Combine(Root,"G1","00001");Directory.CreateDirectory(folder);
            File.WriteAllBytes(Path.Combine(folder,"DIG00000001.tif"),Bytes);File.WriteAllBytes(SecondaryPath,Bytes);File.WriteAllText(Path.Combine(folder,"FXL00000001.xml"),"<document />");
            var hash=Convert.ToHexStringLower(SHA256.HashData(Bytes));
            var descriptor=StorageProcessingManifestVersion.Compute([new(0,"DIG00000001.tif",hash,(ulong)Bytes.Length),new(1,SecondaryName,hash,(ulong)Bytes.Length)]);
            var policy=new StorageProcessingEffectivePolicy(true,false,"p",new('a',64),null,null,1,0);
            var snapshot=new StorageProcessingAdmissionSnapshot(2,policy,"G1/00001","FXL00000001.xml",descriptor.Files);
            var intent=new StorageProcessingIntent{Id=1,ManifestId=1,ScopeKey="test",Cabinet="G",DocumentId=1,ContentVersion=descriptor.Content.Digest,
                PolicySnapshot=JsonSerializer.Serialize(snapshot),CanonicalIdentity="canonical",ProfileKey="p",ProfileVersion=policy.ProfileVersion!,Status="dispatched",Revision=2,RequestId="test"};
            Claim=new(new(new("da","test"),"G",1),intent,policy,"worker",2,1,1);
            Secondary=new(){Id=2,ManifestId=1,Ordinal=1,LogicalFileId=SecondaryName,FileHash=hash,SizeBytes=(ulong)Bytes.Length};
        }
        public StorageProcessingFileSourceResolver Resolver()
        {
            var routes=new Mock<IStorageRouteRepository>();routes.Setup(x=>x.GetRouteAsync("G","da")).ReturnsAsync(new StorageRouteModel{NombreGabinete="G",RutaAlmacenamiento=Root});
            return new(routes.Object,new StoragePathResolver());
        }
        public void Dispose()
        {
            var expectedParent=Path.GetFullPath(Path.GetTempPath()).TrimEnd(Path.DirectorySeparatorChar)+Path.DirectorySeparatorChar;
            if (!Path.GetFullPath(Root).StartsWith(expectedParent,StringComparison.OrdinalIgnoreCase) || !Path.GetFileName(Root).StartsWith("scrum452-source-",StringComparison.Ordinal))
                throw new InvalidOperationException("OWNED_TEST_DIRECTORY_REQUIRED");
            if(Directory.Exists(Root))Directory.Delete(Root,true);
        }
    }
}
