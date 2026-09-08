using MiApp.Models.Models.DocumentProcessing.Ocr;
using MiApp.Repository.Repositorio.DocumentProcessing.Ocr.Configuration;
using MiApp.Services.Service.DocumentProcessing.Ocr.Workers;
using Microsoft.Extensions.Logging.Abstractions;
using Xunit;

namespace TramiteDiasVencimiento.Tests;

public sealed class OcrWorkerServicesTests
{
    [Fact]
    public async Task QueueService_CreateQueuedJobAsync_RegistraJobQueued()
    {
        var repository = new InMemoryOcrJobRepository();
        var service = new OcrJobQueueService(repository, NullLogger<OcrJobQueueService>.Instance);

        var result = await service.CreateQueuedJobAsync(new CreateOcrQueueJobRequest
        {
            OperationId = "op-1",
            StableSourceId = "src-1",
            InputFilePath = @"D:\secure\input.pdf",
            Provider = "OcrMyPdfLocal",
            SelectedConfigJson = "{\"ProfileKey\":\"default-pdf\"}",
            DefaultDbAlias = "DA",
            Usuario = "tester"
        });

        Assert.NotNull(result);
        Assert.Equal(OcrJobStatuses.Queued, result.Status);
        Assert.Equal("default-pdf", result.ProfileKey);
        Assert.Single(repository.Jobs);
    }

    [Fact]
    public async Task Worker_ProcesaQueuedYFinalizaReady()
    {
        var repository = new InMemoryOcrJobRepository();
        repository.Jobs.Add(BuildJob(1, OcrJobStatuses.Queued));
        var worker = new OcrJobWorker(
            repository,
            new FakeProcessor(OcrJobStatuses.Ready),
            NullLogger<OcrJobWorker>.Instance);

        var result = await worker.ExecuteNextAsync("DA", "tester");

        Assert.Equal(OcrJobStatuses.Ready, result.FinalStatus);
        Assert.Equal(OcrJobStatuses.Ready, repository.Jobs[0].Status);
        Assert.Equal(1, repository.Jobs[0].AttemptCount);
        Assert.NotNull(repository.Jobs[0].StartedAt);
        Assert.NotNull(repository.Jobs[0].FinishedAt);
    }

    [Fact]
    public async Task Worker_FalloControlado_DejaFailedConError()
    {
        var repository = new InMemoryOcrJobRepository();
        repository.Jobs.Add(BuildJob(2, OcrJobStatuses.RetryPending));
        var worker = new OcrJobWorker(
            repository,
            new FakeProcessor(OcrJobStatuses.Failed, "OCR_ENGINE_TIMEOUT"),
            NullLogger<OcrJobWorker>.Instance);

        var result = await worker.ExecuteNextAsync("DA", "tester");

        Assert.Equal(OcrJobStatuses.Failed, result.FinalStatus);
        Assert.Equal(OcrJobStatuses.Failed, repository.Jobs[0].Status);
        Assert.Equal("OCR_ENGINE_TIMEOUT", repository.Jobs[0].ErrorCode);
    }

    [Fact]
    public async Task Worker_NoReprocesaReadySinRetryExplicito()
    {
        var repository = new InMemoryOcrJobRepository();
        repository.Jobs.Add(BuildJob(3, OcrJobStatuses.Ready));
        var worker = new OcrJobWorker(
            repository,
            new FakeProcessor(OcrJobStatuses.Ready),
            NullLogger<OcrJobWorker>.Instance);

        var result = await worker.ExecuteNextAsync("DA", "tester");

        Assert.Equal("no_job", result.FinalStatus);
        Assert.Equal(OcrJobStatuses.Ready, repository.Jobs[0].Status);
        Assert.Equal(0, repository.Jobs[0].AttemptCount);
    }

    [Fact]
    public async Task QueueService_RetryReady_RequiereForceRetryReady()
    {
        var repository = new InMemoryOcrJobRepository();
        repository.Jobs.Add(BuildJob(4, OcrJobStatuses.Ready));
        var service = new OcrJobQueueService(repository, NullLogger<OcrJobQueueService>.Instance);

        var rejected = await service.RetryAsync(new OcrRetryRequest
        {
            OcrJobId = 4,
            Reason = "reproceso solicitado",
            RequestedBy = "operador",
            DefaultDbAlias = "DA"
        });
        var accepted = await service.RetryAsync(new OcrRetryRequest
        {
            OcrJobId = 4,
            Reason = "reproceso autorizado",
            ForceRetryReady = true,
            RequestedBy = "operador",
            DefaultDbAlias = "DA"
        });

        Assert.False(rejected);
        Assert.True(accepted);
        Assert.Equal(OcrJobStatuses.RetryPending, repository.Jobs[0].Status);
    }

    [Fact]
    public async Task QueueService_Cancel_SoloCancelaQueuedORetryPending()
    {
        var repository = new InMemoryOcrJobRepository();
        repository.Jobs.Add(BuildJob(5, OcrJobStatuses.Queued));
        repository.Jobs.Add(BuildJob(6, OcrJobStatuses.Processing));
        var service = new OcrJobQueueService(repository, NullLogger<OcrJobQueueService>.Instance);

        var queuedCancelled = await service.CancelAsync(new OcrCancelRequest
        {
            OcrJobId = 5,
            Reason = "usuario cancela",
            RequestedBy = "operador",
            DefaultDbAlias = "DA"
        });
        var processingCancelled = await service.CancelAsync(new OcrCancelRequest
        {
            OcrJobId = 6,
            Reason = "usuario cancela",
            RequestedBy = "operador",
            DefaultDbAlias = "DA"
        });

        Assert.True(queuedCancelled);
        Assert.False(processingCancelled);
        Assert.Equal(OcrJobStatuses.Cancelled, repository.Jobs[0].Status);
        Assert.Equal(OcrJobStatuses.Processing, repository.Jobs[1].Status);
    }

    [Fact]
    public async Task OperationalReport_AgrupaEstadosErroresProveedorPerfilYDuracion()
    {
        var repository = new InMemoryOcrJobRepository();
        repository.Jobs.Add(BuildJob(7, OcrJobStatuses.Ready, provider: "OcrMyPdfLocal", profileKey: "pdf", size: 60 * 1024 * 1024, started: -10, finished: -9));
        repository.Jobs.Add(BuildJob(8, OcrJobStatuses.Failed, provider: "TesseractLocal", profileKey: "image", errorCode: "OCR_FAIL"));
        repository.Jobs.Add(BuildJob(9, OcrJobStatuses.RetryPending, provider: "TesseractLocal", profileKey: "image", errorCode: "OCR_FAIL"));
        var reportService = new OcrOperationalReportService(repository);

        var report = await reportService.GetReportAsync(new OcrOperationalReportRequest
        {
            DefaultDbAlias = "DA",
            DateFrom = DateTime.UtcNow.AddDays(-1),
            DateTo = DateTime.UtcNow.AddDays(1)
        });

        Assert.Equal(3, report.Total);
        Assert.Equal(1, report.StatusSummary.Ready);
        Assert.Equal(1, report.StatusSummary.Failed);
        Assert.Equal(1, report.StatusSummary.RetryPending);
        Assert.Equal(1, report.LargeDocuments);
        Assert.Contains(report.ErrorsByCode, e => e.ErrorCode == "OCR_FAIL" && e.Count == 2);
        Assert.Contains(report.ByProvider, p => p.Provider == "TesseractLocal" && p.Count == 2);
        Assert.Contains(report.ByProfile, p => p.ProfileKey == "image" && p.Count == 2);
        Assert.NotNull(report.AverageDurationMs);
    }

    private static OcrJob BuildJob(
        long id,
        string status,
        string provider = "OcrMyPdfLocal",
        string profileKey = "default",
        string? errorCode = null,
        ulong? size = null,
        int? started = null,
        int? finished = null)
    {
        var now = DateTime.UtcNow;
        return new OcrJob
        {
            Id = id,
            OperationId = $"op-{id}",
            StableSourceId = $"src-{id}",
            InputFilePath = @"D:\secure\input.pdf",
            InputFileSizeBytes = size,
            Provider = provider,
            Status = status,
            AttemptCount = 0,
            ErrorCode = errorCode,
            ErrorMessage = errorCode == null ? null : "Fallo controlado",
            SelectedConfigJson = $"{{\"ProfileKey\":\"{profileKey}\"}}",
            StartedAt = started.HasValue ? now.AddMinutes(started.Value) : null,
            FinishedAt = finished.HasValue ? now.AddMinutes(finished.Value) : null,
            CreatedAt = now.AddMinutes(-30)
        };
    }

    private sealed class FakeProcessor : IOcrJobProcessor
    {
        private readonly string _finalStatus;
        private readonly string? _errorCode;

        public FakeProcessor(string finalStatus, string? errorCode = null)
        {
            _finalStatus = finalStatus;
            _errorCode = errorCode;
        }

        public Task<OcrWorkerExecutionResult> ProcessAsync(
            OcrWorkerExecutionRequest request,
            CancellationToken cancellationToken = default)
        {
            return Task.FromResult(new OcrWorkerExecutionResult
            {
                OcrJobId = request.OcrJobId,
                FinalStatus = _finalStatus,
                MeanConfidence = _finalStatus == OcrJobStatuses.Ready ? 98.5m : null,
                TextLength = _finalStatus == OcrJobStatuses.Ready ? 1200 : null,
                PageCount = 2,
                ErrorCode = _errorCode,
                ErrorMessage = _errorCode == null ? null : "Fallo controlado",
                Duration = TimeSpan.FromMilliseconds(250),
                ArtifactIds = _finalStatus == OcrJobStatuses.Ready ? new long[] { 10, 11 } : Array.Empty<long>()
            });
        }
    }

    private sealed class InMemoryOcrJobRepository : IOcrJobRepository
    {
        public List<OcrJob> Jobs { get; } = new();

        public Task<long> CreatePreparedJobAsync(OcrJob job, string defaultDbAlias, string usuario)
        {
            job.Id = Jobs.Count + 1;
            job.Status = OcrJobStatuses.Queued;
            Jobs.Add(job);
            return Task.FromResult(job.Id);
        }

        public Task<long> CreateQueuedJobAsync(OcrJob job, string defaultDbAlias, string usuario)
        {
            job.Id = Jobs.Count + 1;
            job.Status = OcrJobStatuses.Queued;
            Jobs.Add(job);
            return Task.FromResult(job.Id);
        }

        public Task<IReadOnlyList<OcrJob>> ListPendingAsync(string defaultDbAlias, int maxBatchSize)
        {
            return Task.FromResult<IReadOnlyList<OcrJob>>(Jobs
                .Where(j => j.Status is OcrJobStatuses.Queued or OcrJobStatuses.RetryPending)
                .OrderBy(j => j.CreatedAt)
                .ThenBy(j => j.Id)
                .Take(maxBatchSize)
                .ToList());
        }

        public Task<OcrJob?> GetByIdAsync(long ocrJobId, string defaultDbAlias)
        {
            return Task.FromResult(Jobs.FirstOrDefault(j => j.Id == ocrJobId));
        }

        public Task<bool> TryStartAsync(OcrJob job, string defaultDbAlias, string usuario)
        {
            var current = Jobs.FirstOrDefault(j => j.Id == job.Id
                && (j.Status == OcrJobStatuses.Queued || j.Status == OcrJobStatuses.RetryPending));
            if (current == null)
            {
                return Task.FromResult(false);
            }

            current.Status = OcrJobStatuses.Processing;
            current.AttemptCount++;
            current.StartedAt = DateTime.UtcNow;
            return Task.FromResult(true);
        }

        public Task<bool> CompleteAsync(OcrJob job, string defaultDbAlias, string usuario)
        {
            var current = Jobs.FirstOrDefault(j => j.Id == job.Id && j.Status == OcrJobStatuses.Processing);
            if (current == null)
            {
                return Task.FromResult(false);
            }

            current.Status = job.Status;
            current.MeanConfidence = job.MeanConfidence;
            current.TextLength = job.TextLength;
            current.PageCount = job.PageCount;
            current.FinishedAt = job.FinishedAt;
            return Task.FromResult(true);
        }

        public Task<bool> FailAsync(OcrJob job, string defaultDbAlias, string usuario)
        {
            var current = Jobs.FirstOrDefault(j => j.Id == job.Id && j.Status == OcrJobStatuses.Processing);
            if (current == null)
            {
                return Task.FromResult(false);
            }

            current.Status = job.Status;
            current.ErrorCode = job.ErrorCode;
            current.ErrorMessage = job.ErrorMessage;
            current.FinishedAt = job.FinishedAt;
            return Task.FromResult(true);
        }

        public Task<bool> ScheduleRetryAsync(long ocrJobId, string reason, bool forceRetryReady, string defaultDbAlias, string usuario)
        {
            var current = Jobs.FirstOrDefault(j => j.Id == ocrJobId);
            if (current == null)
            {
                return Task.FromResult(false);
            }

            var canRetry = current.Status is OcrJobStatuses.Failed or OcrJobStatuses.LowQuality
                || (forceRetryReady && current.Status == OcrJobStatuses.Ready);
            if (!canRetry)
            {
                return Task.FromResult(false);
            }

            current.Status = OcrJobStatuses.RetryPending;
            current.ErrorCode = "OCR_RETRY_REQUESTED";
            current.ErrorMessage = reason;
            return Task.FromResult(true);
        }

        public Task<bool> CancelAsync(long ocrJobId, string reason, string defaultDbAlias, string usuario)
        {
            var current = Jobs.FirstOrDefault(j => j.Id == ocrJobId);
            if (current == null || current.Status is not (OcrJobStatuses.Queued or OcrJobStatuses.RetryPending))
            {
                return Task.FromResult(false);
            }

            current.Status = OcrJobStatuses.Cancelled;
            current.ErrorCode = "OCR_JOB_CANCELLED";
            current.ErrorMessage = reason;
            return Task.FromResult(true);
        }

        public Task<IReadOnlyList<OcrJob>> QueryOperationalAsync(
            string defaultDbAlias,
            DateTime? dateFrom,
            DateTime? dateTo,
            string? status,
            string? provider,
            string? profileKey,
            string? errorCode,
            string? operationId,
            string? stableSourceId)
        {
            IEnumerable<OcrJob> query = Jobs;
            if (dateFrom.HasValue)
            {
                query = query.Where(j => j.CreatedAt >= dateFrom.Value);
            }

            if (dateTo.HasValue)
            {
                query = query.Where(j => j.CreatedAt <= dateTo.Value);
            }

            if (!string.IsNullOrWhiteSpace(status))
            {
                query = query.Where(j => j.Status == status);
            }

            if (!string.IsNullOrWhiteSpace(provider))
            {
                query = query.Where(j => j.Provider == provider);
            }

            if (!string.IsNullOrWhiteSpace(errorCode))
            {
                query = query.Where(j => j.ErrorCode == errorCode);
            }

            return Task.FromResult<IReadOnlyList<OcrJob>>(query.ToList());
        }
    }
}
