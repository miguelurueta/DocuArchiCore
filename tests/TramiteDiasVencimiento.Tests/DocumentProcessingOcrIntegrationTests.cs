using MiApp.Models.Models.DocumentProcessing.Core;
using MiApp.Models.Models.GestorDocumental.AlmacenamientoDocumental.Physical;
using MiApp.Models.Models.GestorDocumental.Documentos.ReemplazoPdf;
using MiApp.Repository.Repositorio.DocumentProcessing.Core;
using MiApp.Repository.Repositorio.GestorDocumental.AlmacenamientoDocumental.StorageRoute;
using MiApp.Repository.Repositorio.GestorDocumental.Documentos.ReemplazoPdf;
using MiApp.Services.Service.DocumentProcessing.Core;
using MiApp.Services.Service.DocumentProcessing.Ocr.Workers;
using MiApp.Services.Service.GestionCorrespondencia.GestionRespuesta.AgentContext.ContextoHistorico.DocumentExtraction.Ocr;
using MiApp.Services.Service.GestorDocumental.AlmacenamientoDocumental.Physical;
using Microsoft.Extensions.Logging.Abstractions;
using Microsoft.Extensions.Options;
using Xunit;

namespace TramiteDiasVencimiento.Tests;

public sealed class DocumentProcessingOcrIntegrationTests
{
    [Fact]
    public async Task CreateJob_PhysicalPdf_CreaDocprocJobYEncolaOcr()
    {
        var file = Path.Combine(Path.GetTempPath(), $"docproc-{Guid.NewGuid():N}.pdf");
        await File.WriteAllTextAsync(file, "%PDF-1.4 test");
        var repository = new InMemoryDocumentProcessingRepository();
        var adapter = new FakeOcrAdapter(9001, DocumentProcessingStatuses.Queued);
        var service = BuildService(repository, adapter);

        var result = await service.CreateJobAsync(new DocumentProcessingCreateRequest
        {
            Source = DocumentProcessingSources.PhysicalPath,
            FilePath = file,
            StableSourceId = "physical:test.pdf",
            DefaultDbAlias = "DA",
            Usuario = "tester",
            RequestedOutput = new[] { "plain_text", "quality_report" }
        });

        Assert.True(result.Accepted);
        Assert.Equal(DocumentProcessingProcessors.Ocr, result.ProcessorType);
        Assert.Equal(DocumentProcessingStatuses.Queued, result.Status);
        Assert.Single(repository.Jobs);
        Assert.Equal(DocumentProcessingProcessors.Ocr, repository.Jobs[0].ProcessorType);
        Assert.Equal(9001, repository.Jobs[0].ProcessorJobId);
        Assert.Equal(file, adapter.LastRequest?.InputFilePath);
    }

    [Fact]
    public async Task CreateJob_PhysicalImage_RouteaAOcr()
    {
        var file = Path.Combine(Path.GetTempPath(), $"docproc-{Guid.NewGuid():N}.png");
        await File.WriteAllTextAsync(file, "fake image");
        var repository = new InMemoryDocumentProcessingRepository();
        var service = BuildService(repository, new FakeOcrAdapter(9002, DocumentProcessingStatuses.Queued));

        var result = await service.CreateJobAsync(new DocumentProcessingCreateRequest
        {
            Source = DocumentProcessingSources.PhysicalPath,
            FilePath = file,
            DefaultDbAlias = "DA",
            Usuario = "tester"
        });

        Assert.Equal(DocumentProcessingProcessors.Ocr, result.ProcessorType);
        Assert.Equal(9002, repository.Jobs[0].ProcessorJobId);
    }

    [Fact]
    public async Task CreateJob_SyncPequeno_EjecutaWorker()
    {
        var file = Path.Combine(Path.GetTempPath(), $"docproc-{Guid.NewGuid():N}.pdf");
        await File.WriteAllTextAsync(file, "%PDF-1.4 small");
        var repository = new InMemoryDocumentProcessingRepository();
        var worker = new FakeOcrWorker();
        var service = BuildService(
            repository,
            new FakeOcrAdapter(9004, DocumentProcessingStatuses.Queued),
            worker,
            options: new RespuestaHistoricalOcrOptions
            {
                SyncExecution = new OcrSyncExecutionOptions
                {
                    AllowSynchronousExecution = true,
                    MaxSyncFileBytes = 1024
                }
            });

        var result = await service.CreateJobAsync(new DocumentProcessingCreateRequest
        {
            Source = DocumentProcessingSources.PhysicalPath,
            FilePath = file,
            DefaultDbAlias = "DA",
            Usuario = "tester",
            Metadata = new Dictionary<string, string>
            {
                ["executionMode"] = "sync"
            }
        });

        Assert.Equal(DocumentProcessingStatuses.Ready, result.Status);
        Assert.Equal(1, worker.ExecuteJobCount);
    }

    [Fact]
    public async Task CreateJob_SyncGrande_QuedaEnColaYNoBloquea()
    {
        var file = Path.Combine(Path.GetTempPath(), $"docproc-{Guid.NewGuid():N}.pdf");
        await File.WriteAllBytesAsync(file, new byte[2048]);
        var repository = new InMemoryDocumentProcessingRepository();
        var worker = new FakeOcrWorker();
        var service = BuildService(
            repository,
            new FakeOcrAdapter(9005, DocumentProcessingStatuses.Queued),
            worker,
            options: new RespuestaHistoricalOcrOptions
            {
                SyncExecution = new OcrSyncExecutionOptions
                {
                    AllowSynchronousExecution = true,
                    MaxSyncFileBytes = 1024
                }
            });

        var result = await service.CreateJobAsync(new DocumentProcessingCreateRequest
        {
            Source = DocumentProcessingSources.PhysicalPath,
            FilePath = file,
            DefaultDbAlias = "DA",
            Usuario = "tester",
            Metadata = new Dictionary<string, string>
            {
                ["executionMode"] = "sync"
            }
        });

        Assert.True(result.Accepted);
        Assert.Equal(DocumentProcessingStatuses.Queued, result.Status);
        Assert.Equal(0, worker.ExecuteJobCount);
        Assert.Contains(repository.Events, e => e.EventType == "docproc_ocr_sync_bypassed"
            && e.Message == "file_too_large_for_sync");
    }

    [Fact]
    public async Task CreateJob_OfficeDocx_EncolaOfficeSinInvocarOcr()
    {
        var file = Path.Combine(Path.GetTempPath(), $"docproc-{Guid.NewGuid():N}.docx");
        await File.WriteAllTextAsync(file, "office text");
        var repository = new InMemoryDocumentProcessingRepository();
        var adapter = new FakeOcrAdapter(9003, DocumentProcessingStatuses.Queued);
        var officeAdapter = new FakeOfficeAdapter(9901, DocumentProcessingStatuses.Queued);
        var service = BuildService(repository, adapter, officeAdapter: officeAdapter);

        var result = await service.CreateJobAsync(new DocumentProcessingCreateRequest
        {
            Source = DocumentProcessingSources.PhysicalPath,
            FilePath = file,
            DefaultDbAlias = "DA",
            Usuario = "tester"
        });

        Assert.True(result.Accepted);
        Assert.Equal(DocumentProcessingProcessors.Office, result.ProcessorType);
        Assert.Equal(DocumentProcessingStatuses.Queued, result.Status);
        Assert.Null(adapter.LastRequest);
        Assert.NotNull(officeAdapter.LastRequest);
        Assert.Empty(officeAdapter.LastRequest!.RequestedOutput);
        Assert.Equal(9901, repository.Jobs[0].ProcessorJobId);
    }

    [Fact]
    public async Task CreateJob_Office_PropagaRequestedOutput()
    {
        var file = Path.Combine(Path.GetTempPath(), $"docproc-{Guid.NewGuid():N}.docx");
        await File.WriteAllTextAsync(file, "office text");
        var repository = new InMemoryDocumentProcessingRepository();
        var ocrAdapter = new FakeOcrAdapter(9003, DocumentProcessingStatuses.Queued);
        var officeAdapter = new FakeOfficeAdapter(9901, DocumentProcessingStatuses.Queued);
        var service = BuildService(repository, ocrAdapter, officeAdapter: officeAdapter);

        var result = await service.CreateJobAsync(new DocumentProcessingCreateRequest
        {
            Source = DocumentProcessingSources.PhysicalPath,
            FilePath = file,
            StableSourceId = "physical:test.docx",
            DefaultDbAlias = "DA",
            Usuario = "tester",
            RequestedOutput = new[] { "text", "manifest" }
        });

        Assert.True(result.Accepted);
        Assert.NotNull(officeAdapter.LastRequest);
        Assert.Equal(new[] { "text", "manifest" }, officeAdapter.LastRequest!.RequestedOutput);
    }

    [Theory]
    [InlineData("docm")]
    [InlineData("dotx")]
    [InlineData("dotm")]
    [InlineData("xlsm")]
    [InlineData("rtf")]
    [InlineData("csv")]
    [InlineData("tsv")]
    public async Task CreateJob_OfficeScrum314Extensions_EncolaOfficeSinInvocarOcr(string extension)
    {
        var file = Path.Combine(Path.GetTempPath(), $"docproc-{Guid.NewGuid():N}.{extension}");
        await File.WriteAllTextAsync(file, "office text");
        var repository = new InMemoryDocumentProcessingRepository();
        var ocrAdapter = new FakeOcrAdapter(9003, DocumentProcessingStatuses.Queued);
        var officeAdapter = new FakeOfficeAdapter(9902, DocumentProcessingStatuses.Queued);
        var service = BuildService(repository, ocrAdapter, officeAdapter: officeAdapter);

        var result = await service.CreateJobAsync(new DocumentProcessingCreateRequest
        {
            Source = DocumentProcessingSources.PhysicalPath,
            FilePath = file,
            DefaultDbAlias = "DA",
            Usuario = "tester"
        });

        Assert.True(result.Accepted);
        Assert.Equal(DocumentProcessingProcessors.Office, result.ProcessorType);
        Assert.Null(ocrAdapter.LastRequest);
        Assert.NotNull(officeAdapter.LastRequest);
    }

    [Fact]
    public async Task StoredDocument_SinResolverConfigurado_FallaControlado()
    {
        var resolver = new StoredDocumentProcessingSourceResolver(new NotConfiguredStoredDocumentResolver());

        var result = await resolver.ResolveAsync(new DocumentProcessingCreateRequest
        {
            Source = DocumentProcessingSources.StoredDocument,
            StoredDocument = new StoredDocumentReference
            {
                Gabinete = "CORRESPO",
                IdDocumento = 9706,
                Alias = "DA"
            },
            DefaultDbAlias = "DA",
            UsuarioId = 141
        });

        Assert.False(result.Success);
        Assert.Equal("DOCPROC_STORED_RESOLVER_NOT_CONFIGURED", result.ErrorCode);
    }

    [Fact]
    public async Task StoredDocument_ConResolverConfigurado_ResuelveRutaFisicaSegura()
    {
        var root = Path.Combine(Path.GetTempPath(), $"docproc-root-{Guid.NewGuid():N}");
        var folder = Path.Combine(root, "CORRESPO1", "00002");
        Directory.CreateDirectory(folder);
        var file = Path.Combine(folder, "DIG00009706.docx");
        await File.WriteAllTextAsync(file, "office text");

        var resolver = new StoredDocumentDocumentProcessingResolver(
            new FakeStoredDocumentLocationRepository(),
            new FakeStorageRouteRepository(root),
            new StorageFolderLegacyPolicy(),
            new StoragePathResolver());

        var result = await resolver.ResolveAsync(new StoredDocumentReference
        {
            Gabinete = "CORRESPO",
            IdDocumento = 9706,
            Alias = "DA"
        }, "DA", 141);

        Assert.True(result.Success);
        Assert.Equal(DocumentProcessingSources.StoredDocument, result.SourceType);
        Assert.Equal(file, result.InputFilePath);
        Assert.Equal(".docx", result.FileExtension);
    }

    [Theory]
    [InlineData("ready", "ready")]
    [InlineData("low_quality", "low_quality")]
    [InlineData("failed", "failed")]
    [InlineData("queued", "queued")]
    [InlineData("processing", "processing")]
    [InlineData("retry_pending", "retry_pending")]
    [InlineData("cancelled", "cancelled")]
    [InlineData("unexpected", "failed")]
    public void OcrProcessorStatusMapper_MapeaEstadosEsperados(string ocrStatus, string expected)
    {
        Assert.Equal(expected, OcrProcessorStatusMapper.ToDocumentProcessingStatus(ocrStatus));
    }

    [Fact]
    public async Task OcrWorkerCoordinator_Ready_ActualizaDocprocYReflejaArtefactos()
    {
        var repository = new InMemoryDocumentProcessingRepository();
        repository.Jobs.Add(new DocumentProcessingJob
        {
            Id = 10,
            ProcessorType = DocumentProcessingProcessors.Ocr,
            ProcessorJobId = 77,
            Status = DocumentProcessingStatuses.Queued
        });
        var reflection = new FakeOcrArtifactReflectionService();
        var coordinator = new DocumentProcessingOcrWorkerCoordinator(
            new FakeOcrWorker { NextOcrJobId = 77 },
            repository,
            reflection,
            NullLogger<DocumentProcessingOcrWorkerCoordinator>.Instance);

        var result = await coordinator.ExecuteNextAsync("DA", "ocr-worker");

        Assert.True(result.Success);
        Assert.Equal(10, result.DocprocJobId);
        Assert.Equal(77, result.OcrJobId);
        Assert.Equal(DocumentProcessingStatuses.Ready, repository.Jobs[0].Status);
        Assert.Equal(1, reflection.CallCount);
        Assert.Contains(repository.Events, e => e.EventType == "docproc_ocr_worker_completed");
    }

    private static DocumentProcessingService BuildService(
        InMemoryDocumentProcessingRepository repository,
        FakeOcrAdapter adapter,
        FakeOcrWorker? worker = null,
        FakeOfficeAdapter? officeAdapter = null,
        RespuestaHistoricalOcrOptions? options = null)
    {
        return new DocumentProcessingService(
            repository,
            new IDocumentProcessingSourceResolver[]
            {
                new PhysicalPathDocumentProcessingSourceResolver()
            },
            adapter,
            officeAdapter ?? new FakeOfficeAdapter(0, DocumentProcessingStatuses.Failed),
            worker ?? new FakeOcrWorker(),
            new FakeOcrArtifactReflectionService(),
            Options.Create(options ?? new RespuestaHistoricalOcrOptions()),
            NullLogger<DocumentProcessingService>.Instance);
    }

    private sealed class FakeOfficeAdapter : IOfficeDocumentProcessorAdapter
    {
        private readonly long _officeJobId;
        private readonly string _status;

        public FakeOfficeAdapter(long officeJobId, string status)
        {
            _officeJobId = officeJobId;
            _status = status;
        }

        public OfficeProcessorAdapterRequest? LastRequest { get; private set; }

        public Task<OfficeProcessorAdapterResult> ProcessAsync(
            OfficeProcessorAdapterRequest request,
            CancellationToken cancellationToken = default)
        {
            LastRequest = request;
            return Task.FromResult(new OfficeProcessorAdapterResult
            {
                DocprocJobId = request.DocprocJobId,
                OfficeJobId = _officeJobId,
                Status = _status
            });
        }
    }

    private sealed class FakeOcrAdapter : IOcrDocumentProcessorAdapter
    {
        private readonly long _ocrJobId;
        private readonly string _status;

        public FakeOcrAdapter(long ocrJobId, string status)
        {
            _ocrJobId = ocrJobId;
            _status = status;
        }

        public OcrProcessorAdapterRequest? LastRequest { get; private set; }

        public Task<OcrProcessorAdapterResult> ProcessAsync(
            OcrProcessorAdapterRequest request,
            CancellationToken cancellationToken = default)
        {
            LastRequest = request;
            return Task.FromResult(new OcrProcessorAdapterResult
            {
                DocprocJobId = request.DocprocJobId,
                OcrJobId = _ocrJobId,
                Status = _status
            });
        }
    }

    private sealed class FakeOcrWorker : IOcrJobWorker
    {
        public int ExecuteJobCount { get; private set; }
        public long NextOcrJobId { get; set; } = 1;

        public Task<OcrWorkerExecutionResult> ExecuteNextAsync(
            string defaultDbAlias,
            string usuario,
            CancellationToken cancellationToken = default)
        {
            return Task.FromResult(new OcrWorkerExecutionResult
            {
                OcrJobId = NextOcrJobId,
                FinalStatus = OcrJobStatuses.Ready,
                TextLength = 120
            });
        }

        public Task<OcrWorkerExecutionResult> ExecuteJobAsync(
            long ocrJobId,
            string defaultDbAlias,
            string usuario,
            CancellationToken cancellationToken = default)
        {
            ExecuteJobCount++;
            return Task.FromResult(new OcrWorkerExecutionResult
            {
                OcrJobId = ocrJobId,
                FinalStatus = OcrJobStatuses.Ready,
                TextLength = 120
            });
        }
    }

    private sealed class FakeOcrArtifactReflectionService : IOcrArtifactReflectionService
    {
        public int CallCount { get; private set; }

        public Task<IReadOnlyList<OcrArtifactReflectionResult>> ReflectAsync(
            long docprocJobId,
            long ocrJobId,
            string defaultDbAlias,
            string usuario,
            CancellationToken cancellationToken = default)
        {
            CallCount++;
            return Task.FromResult<IReadOnlyList<OcrArtifactReflectionResult>>(new[]
            {
                new OcrArtifactReflectionResult
                {
                    Success = true,
                    DocprocArtifactId = 1
                }
            });
        }
    }

    private sealed class FakeStoredDocumentLocationRepository : IReemplazoPdfDocumentLocationRepository
    {
        public Task<StorageDocumentLocationModel?> GetLocationByIdAsync(
            string nombreGabinete,
            long idDocumento,
            string defaultDbAlias)
        {
            return Task.FromResult<StorageDocumentLocationModel?>(new StorageDocumentLocationModel
            {
                IdAlmacen = idDocumento,
                Disco = 1,
                Carpeta = 2,
                Paginas = 1
            });
        }
    }

    private sealed class FakeStorageRouteRepository : IStorageRouteRepository
    {
        private readonly string _root;

        public FakeStorageRouteRepository(string root)
        {
            _root = root;
        }

        public Task<StorageRouteModel?> GetRouteAsync(string nombreGabinete, string defaultDbAlias)
        {
            return Task.FromResult<StorageRouteModel?>(BuildRoute(nombreGabinete));
        }

        public Task<IReadOnlyList<StorageRouteModel>> GetRoutesAsync(string nombreGabinete, string defaultDbAlias)
        {
            return Task.FromResult<IReadOnlyList<StorageRouteModel>>(new[] { BuildRoute(nombreGabinete) });
        }

        private StorageRouteModel BuildRoute(string nombreGabinete)
        {
            return new StorageRouteModel
            {
                NombreGabinete = nombreGabinete,
                RutaAlmacenamiento = _root,
                OrdenRuta = 1,
                IdRuta = 1
            };
        }
    }

    private sealed class InMemoryDocumentProcessingRepository : IDocumentProcessingRepository
    {
        public List<DocumentProcessingJob> Jobs { get; } = new();
        public List<DocumentProcessingArtifact> Artifacts { get; } = new();
        public List<DocumentProcessingEvent> Events { get; } = new();

        public Task<long> CreateJobAsync(DocumentProcessingJob job, string defaultDbAlias, string usuario)
        {
            job.Id = Jobs.Count + 1;
            Jobs.Add(job);
            return Task.FromResult(job.Id);
        }

        public Task<DocumentProcessingJob?> GetJobAsync(long jobId, string defaultDbAlias)
        {
            return Task.FromResult(Jobs.FirstOrDefault(x => x.Id == jobId));
        }

        public Task<DocumentProcessingJob?> GetJobByProcessorAsync(string processorType, long processorJobId, string defaultDbAlias)
        {
            return Task.FromResult(Jobs.FirstOrDefault(x => x.ProcessorType == processorType
                && x.ProcessorJobId == processorJobId));
        }

        public Task<bool> AttachProcessorAsync(long jobId, string processorType, long? processorJobId, string status, string defaultDbAlias, string usuario)
        {
            var job = Jobs.Single(x => x.Id == jobId);
            job.ProcessorType = processorType;
            job.ProcessorJobId = processorJobId;
            job.Status = status;
            return Task.FromResult(true);
        }

        public Task<bool> CompleteJobAsync(DocumentProcessingJob job, string defaultDbAlias, string usuario)
        {
            var existing = Jobs.Single(x => x.Id == job.Id);
            existing.Status = job.Status;
            existing.ProcessorType = job.ProcessorType;
            existing.ProcessorJobId = job.ProcessorJobId;
            existing.FinishedAt = job.FinishedAt;
            return Task.FromResult(true);
        }

        public Task<bool> FailJobAsync(long jobId, string status, string errorCode, string errorMessage, string defaultDbAlias, string usuario)
        {
            var job = Jobs.Single(x => x.Id == jobId);
            job.Status = status;
            job.ErrorCode = errorCode;
            job.ErrorMessage = errorMessage;
            return Task.FromResult(true);
        }

        public Task<long> CreateArtifactAsync(DocumentProcessingArtifact artifact, string defaultDbAlias, string usuario)
        {
            artifact.Id = Artifacts.Count + 1;
            Artifacts.Add(artifact);
            return Task.FromResult(artifact.Id);
        }

        public Task<IReadOnlyList<DocumentProcessingArtifact>> ListArtifactsAsync(long jobId, string defaultDbAlias)
        {
            return Task.FromResult<IReadOnlyList<DocumentProcessingArtifact>>(Artifacts.Where(x => x.DocprocJobId == jobId).ToList());
        }

        public Task<long> CreateEventAsync(DocumentProcessingEvent documentEvent, string defaultDbAlias, string usuario)
        {
            documentEvent.Id = Events.Count + 1;
            Events.Add(documentEvent);
            return Task.FromResult(documentEvent.Id);
        }
    }
}
