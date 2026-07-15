using MiApp.DTOs.DTOs.DocumentProcessing.Office;
using MiApp.Models.Models.DocumentProcessing.Office;
using MiApp.Repository.Repositorio.DocumentProcessing.Office.Configuration;
using MiApp.Services.Service.DocumentProcessing.Office.Configuration;
using MiApp.Services.Service.DocumentProcessing.Office.Extraction;
using MiApp.Services.Service.DocumentProcessing.Office.Workers;
using Microsoft.Extensions.Logging.Abstractions;
using Xunit;

namespace TramiteDiasVencimiento.Tests;

public sealed class OfficeWorkerServicesTests
{
    [Fact]
    public async Task Worker_Queued_ProcesaReady()
    {
        var repository = new InMemoryOfficeJobRepository();
        repository.Jobs.Add(new OfficeJob
        {
            Id = 1,
            OperationId = "op-1",
            StableSourceId = "src-1",
            InputFilePath = @"C:\temp\demo.docx",
            Provider = "OpenXml",
            Status = OfficeJobStatuses.Queued,
            CreatedAt = DateTime.UtcNow
        });
        var worker = new OfficeJobWorker(
            repository,
            new StaticOfficeJobProcessor(OfficeJobStatuses.Ready),
            NullLogger<OfficeJobWorker>.Instance);

        var result = await worker.ExecuteNextAsync(new OfficeWorkerExecutionRequest
        {
            DefaultDbAlias = "DA",
            Usuario = "tester"
        });

        Assert.Equal(1, result.PickedCount);
        Assert.Equal(1, result.CompletedCount);
        Assert.Equal(OfficeJobStatuses.Ready, result.FinalStatus);
        Assert.Equal(OfficeJobStatuses.Processing, repository.StartedStatus);
    }

    [Fact]
    public async Task QueueService_RetryYCancel_RespetaEstadosPermitidos()
    {
        var repository = new InMemoryOfficeJobRepository();
        repository.Jobs.Add(new OfficeJob { Id = 1, Status = OfficeJobStatuses.Failed, CreatedAt = DateTime.UtcNow });
        repository.Jobs.Add(new OfficeJob { Id = 2, Status = OfficeJobStatuses.Queued, CreatedAt = DateTime.UtcNow });
        var service = new OfficeJobQueueService(
            new UnusedOfficeConfigurationResolver(),
            repository,
            NullLogger<OfficeJobQueueService>.Instance);

        var retry = await service.ScheduleRetryAsync(new OfficeRetryRequest
        {
            OfficeJobId = 1,
            Reason = "retry manual",
            RequestedBy = "tester",
            DefaultDbAlias = "DA"
        });
        var cancel = await service.CancelAsync(new OfficeCancelRequest
        {
            OfficeJobId = 2,
            Reason = "cancel manual",
            RequestedBy = "tester",
            DefaultDbAlias = "DA"
        });

        Assert.True(retry.Success);
        Assert.Equal(OfficeJobStatuses.RetryPending, repository.Jobs[0].Status);
        Assert.True(cancel.Success);
        Assert.Equal(OfficeJobStatuses.Cancelled, repository.Jobs[1].Status);
    }

    [Fact]
    public async Task QueueAsync_CuandoSoloPideTexto_DesactivaConversionDelSnapshot()
    {
        var repository = new InMemoryOfficeJobRepository();
        var service = new OfficeJobQueueService(
            new StaticOfficeConfigurationResolver("pdfa"),
            repository,
            NullLogger<OfficeJobQueueService>.Instance);

        var result = await service.QueueAsync(new OfficeQueueJobRequest
        {
            OperationId = "op-text-only",
            StableSourceId = "src-docx",
            InputFilePath = @"C:\temp\demo.docx",
            FileExtension = "docx",
            RequestedOutput = new[] { "text", "manifest" },
            DefaultDbAlias = "DA",
            Usuario = "tester"
        });

        Assert.True(result.Success);
        Assert.Single(repository.Jobs);
        Assert.Contains("\"outputDocumentMode\":\"none\"", repository.Jobs[0].SelectedConfigJson);
    }

    [Fact]
    public async Task QueueAsync_CuandoPidePdfa_ConservaConversionDelPerfil()
    {
        var repository = new InMemoryOfficeJobRepository();
        var service = new OfficeJobQueueService(
            new StaticOfficeConfigurationResolver("pdfa"),
            repository,
            NullLogger<OfficeJobQueueService>.Instance);

        var result = await service.QueueAsync(new OfficeQueueJobRequest
        {
            OperationId = "op-pdfa",
            StableSourceId = "src-docx",
            InputFilePath = @"C:\temp\demo.docx",
            FileExtension = "docx",
            RequestedOutput = new[] { "text", "pdfa" },
            DefaultDbAlias = "DA",
            Usuario = "tester"
        });

        Assert.True(result.Success);
        Assert.Single(repository.Jobs);
        Assert.Contains("\"outputDocumentMode\":\"pdfa\"", repository.Jobs[0].SelectedConfigJson);
    }

    [Fact]
    public async Task OperationalReport_AgrupaEstadosErroresProveedorYChunks()
    {
        var repository = new InMemoryOfficeJobRepository();
        repository.Jobs.Add(new OfficeJob
        {
            Id = 1,
            OperationId = "op-ready",
            StableSourceId = "src-ready",
            InputFilePath = @"C:\temp\a.docx",
            Provider = "OpenXml",
            Status = OfficeJobStatuses.Ready,
            CreatedAt = DateTime.UtcNow,
            StartedAt = DateTime.UtcNow.AddMilliseconds(-100),
            FinishedAt = DateTime.UtcNow
        });
        repository.Jobs.Add(new OfficeJob
        {
            Id = 2,
            OperationId = "op-failed",
            StableSourceId = "src-failed",
            InputFilePath = @"C:\temp\b.doc",
            Provider = "LibreOffice",
            Status = OfficeJobStatuses.ConverterUnavailable,
            ErrorCode = OfficeErrorCodes.ConverterUnavailable,
            ErrorMessage = "LibreOffice no disponible.",
            CreatedAt = DateTime.UtcNow
        });
        var chunks = new InMemoryOfficeTextChunkRepository();
        chunks.Counts[1] = 3;
        var service = new OfficeOperationalReportService(repository, chunks);

        var report = await service.GetReportAsync(new OfficeOperationalReportRequest
        {
            DefaultDbAlias = "DA"
        });

        Assert.Equal(2, report.Total);
        Assert.Equal(1, report.StatusSummary.Ready);
        Assert.Equal(1, report.StatusSummary.ConverterUnavailable);
        Assert.Contains(report.ErrorsByCode, x => x.ErrorCode == OfficeErrorCodes.ConverterUnavailable && x.Count == 1);
        Assert.Contains(report.ByProvider, x => x.Provider == "OpenXml" && x.Count == 1);
        Assert.Contains(report.ByExtension, x => x.Extension == "docx" && x.Count == 1);
        Assert.Equal(3, report.TextChunkCount);
    }

    private sealed class StaticOfficeJobProcessor : IOfficeJobProcessor
    {
        private readonly string _status;

        public StaticOfficeJobProcessor(string status)
        {
            _status = status;
        }

        public Task<OfficeWorkerExecutionResult> ProcessAsync(
            OfficeJobProcessorRequest request,
            CancellationToken cancellationToken = default)
        {
            return Task.FromResult(new OfficeWorkerExecutionResult
            {
                OfficeJobId = request.OfficeJobId,
                PickedCount = 1,
                CompletedCount = _status == OfficeJobStatuses.Ready ? 1 : 0,
                FailedCount = _status == OfficeJobStatuses.Ready ? 0 : 1,
                FinalStatus = _status,
                Items = new[]
                {
                    new OfficeJobStatusItem
                    {
                        OfficeJobId = request.OfficeJobId,
                        Status = _status
                    }
                }
            });
        }
    }

    private sealed class UnusedOfficeConfigurationResolver : MiApp.Services.Service.DocumentProcessing.Office.Configuration.IOfficeConfigurationResolver
    {
        public Task<MiApp.DTOs.DTOs.DocumentProcessing.Office.ResolveOfficeConfigurationResponseDto> ResolveAsync(
            MiApp.DTOs.DTOs.DocumentProcessing.Office.ResolveOfficeConfigurationRequestDto request,
            CancellationToken cancellationToken = default)
        {
            return Task.FromResult(new MiApp.DTOs.DTOs.DocumentProcessing.Office.ResolveOfficeConfigurationResponseDto());
        }

        public Task<MiApp.DTOs.DTOs.DocumentProcessing.Office.CreateOfficeJobResponseDto> CreatePreparedJobAsync(
            MiApp.DTOs.DTOs.DocumentProcessing.Office.CreateOfficeJobRequestDto request,
            string usuario,
            CancellationToken cancellationToken = default)
        {
            return Task.FromResult(new MiApp.DTOs.DTOs.DocumentProcessing.Office.CreateOfficeJobResponseDto());
        }
    }

    private sealed class StaticOfficeConfigurationResolver : IOfficeConfigurationResolver
    {
        private readonly string _outputDocumentMode;

        public StaticOfficeConfigurationResolver(string outputDocumentMode)
        {
            _outputDocumentMode = outputDocumentMode;
        }

        public Task<ResolveOfficeConfigurationResponseDto> ResolveAsync(
            ResolveOfficeConfigurationRequestDto request,
            CancellationToken cancellationToken = default)
        {
            return Task.FromResult(new ResolveOfficeConfigurationResponseDto
            {
                Success = true,
                Provider = "OpenXmlDirect",
                ProfileKey = "test-profile",
                Snapshot = new OfficeConfigurationSnapshotDto
                {
                    Provider = "OpenXmlDirect",
                    ProfileKey = "test-profile",
                    FileExtensions = ".docx",
                    EnableTextExtraction = true,
                    OutputDocumentMode = _outputDocumentMode,
                    ArtifactPolicy = "default"
                }
            });
        }

        public Task<CreateOfficeJobResponseDto> CreatePreparedJobAsync(
            CreateOfficeJobRequestDto request,
            string usuario,
            CancellationToken cancellationToken = default)
        {
            return Task.FromResult(new CreateOfficeJobResponseDto());
        }
    }

    private sealed class InMemoryOfficeJobRepository : IOfficeJobRepository
    {
        public List<OfficeJob> Jobs { get; } = new();
        public string? StartedStatus { get; private set; }

        public Task<long> CreatePreparedJobAsync(OfficeJob job, string defaultDbAlias, string usuario) => CreateQueuedJobAsync(job, defaultDbAlias, usuario);

        public Task<long> CreateQueuedJobAsync(OfficeJob job, string defaultDbAlias, string usuario)
        {
            job.Id = Jobs.Count + 1;
            Jobs.Add(job);
            return Task.FromResult(job.Id);
        }

        public Task<IReadOnlyList<OfficeJob>> ListPendingAsync(string defaultDbAlias, int maxBatchSize)
        {
            return Task.FromResult<IReadOnlyList<OfficeJob>>(Jobs
                .Where(x => x.Status is OfficeJobStatuses.Queued or OfficeJobStatuses.RetryPending)
                .Take(maxBatchSize)
                .ToList());
        }

        public Task<OfficeJob?> GetByIdAsync(long officeJobId, string defaultDbAlias)
        {
            return Task.FromResult(Jobs.FirstOrDefault(x => x.Id == officeJobId));
        }

        public Task<bool> TryStartAsync(OfficeJob job, string defaultDbAlias, string usuario)
        {
            var current = Jobs.FirstOrDefault(x => x.Id == job.Id);
            if (current == null || current.Status is not (OfficeJobStatuses.Queued or OfficeJobStatuses.RetryPending))
            {
                return Task.FromResult(false);
            }

            current.Status = OfficeJobStatuses.Processing;
            StartedStatus = current.Status;
            return Task.FromResult(true);
        }

        public Task<bool> CompleteAsync(OfficeJob job, string defaultDbAlias, string usuario)
        {
            var current = Jobs.FirstOrDefault(x => x.Id == job.Id);
            if (current != null)
            {
                current.Status = job.Status;
            }

            return Task.FromResult(current != null);
        }

        public Task<bool> FailAsync(OfficeJob job, string defaultDbAlias, string usuario)
        {
            var current = Jobs.FirstOrDefault(x => x.Id == job.Id);
            if (current != null)
            {
                current.Status = job.Status;
                current.ErrorCode = job.ErrorCode;
                current.ErrorMessage = job.ErrorMessage;
            }

            return Task.FromResult(current != null);
        }

        public Task<bool> ScheduleRetryAsync(long officeJobId, string reason, bool forceRetryReady, string defaultDbAlias, string usuario)
        {
            var current = Jobs.FirstOrDefault(x => x.Id == officeJobId);
            if (current == null || current.Status != OfficeJobStatuses.Failed)
            {
                return Task.FromResult(false);
            }

            current.Status = OfficeJobStatuses.RetryPending;
            current.ErrorMessage = reason;
            return Task.FromResult(true);
        }

        public Task<bool> CancelAsync(long officeJobId, string reason, string defaultDbAlias, string usuario)
        {
            var current = Jobs.FirstOrDefault(x => x.Id == officeJobId);
            if (current == null || current.Status is not (OfficeJobStatuses.Queued or OfficeJobStatuses.RetryPending))
            {
                return Task.FromResult(false);
            }

            current.Status = OfficeJobStatuses.Cancelled;
            current.ErrorMessage = reason;
            return Task.FromResult(true);
        }

        public Task<IReadOnlyList<OfficeJob>> QueryOperationalAsync(
            string defaultDbAlias,
            DateTime? dateFrom = null,
            DateTime? dateTo = null,
            string? status = null,
            string? provider = null,
            string? errorCode = null,
            string? operationId = null,
            string? stableSourceId = null)
        {
            return Task.FromResult<IReadOnlyList<OfficeJob>>(Jobs.ToList());
        }
    }

    private sealed class InMemoryOfficeTextChunkRepository : IOfficeTextChunkRepository
    {
        public Dictionary<long, int> Counts { get; } = new();

        public Task<IReadOnlyList<long>> CreateManyAsync(IReadOnlyList<OfficeTextChunk> chunks, string defaultDbAlias, string usuario)
        {
            return Task.FromResult<IReadOnlyList<long>>(Array.Empty<long>());
        }

        public Task<IReadOnlyList<OfficeTextChunk>> ListByOfficeJobAsync(long officeJobId, string defaultDbAlias)
        {
            return Task.FromResult<IReadOnlyList<OfficeTextChunk>>(Array.Empty<OfficeTextChunk>());
        }

        public Task<int> CountByOfficeJobAsync(long officeJobId, string defaultDbAlias)
        {
            return Task.FromResult(Counts.TryGetValue(officeJobId, out var count) ? count : 0);
        }
    }
}
