using MiApp.Models.Models.DocumentProcessing.Core;
using MiApp.Models.Models.DocumentProcessing.Ocr;
using MiApp.Repository.Repositorio.DocumentProcessing.Core;
using MiApp.Repository.Repositorio.DocumentProcessing.Ocr.Configuration;
using MiApp.Services.Service.DocumentProcessing.Core;
using MiApp.Services.Service.DocumentProcessing.Ocr.Artifacts;
using MiApp.Services.Service.GestionCorrespondencia.GestionRespuesta.AgentContext.ContextoHistorico.DocumentExtraction.Ocr;
using Microsoft.Extensions.Logging.Abstractions;
using Microsoft.Extensions.Options;
using Xunit;

namespace TramiteDiasVencimiento.Tests;

public sealed class DocumentProcessingOcrTextReadServiceTests : IDisposable
{
    private readonly string _tempRoot = Path.Combine(Path.GetTempPath(), "docproc-ocr-read-" + Guid.NewGuid().ToString("N"));

    public DocumentProcessingOcrTextReadServiceTests()
    {
        Directory.CreateDirectory(_tempRoot);
    }

    [Fact]
    public async Task GetFullTextAsync_LeePlainTextDesdeRutaPortable()
    {
        var content = "texto OCR canonico";
        var relativePath = Path.Combine("OCR", "2026", "06", "30", "DOCUMENT_PROCESSING", "0000000077", "plain_text.txt");
        var fullPath = Path.Combine(_tempRoot, relativePath);
        Directory.CreateDirectory(Path.GetDirectoryName(fullPath)!);
        await File.WriteAllTextAsync(fullPath, content);
        var service = BuildService(out var documents, out var artifacts, out _);
        documents.Jobs.Add(BuildJob());
        artifacts.Artifacts.Add(BuildArtifact(relativePath));

        var result = await service.GetFullTextAsync(new DocumentProcessingOcrTextRequest
        {
            DocprocJobId = 10,
            DefaultDbAlias = "DA"
        });

        Assert.True(result.Success);
        Assert.Equal(content, result.Text);
        Assert.Equal(content.Length, result.TextLength);
        Assert.Equal("plain_text", result.Source);
        Assert.Equal(relativePath.Replace('\\', '/'), result.Artifact?.RelativePath);
    }

    [Fact]
    public async Task GetFullTextAsync_SinPlainText_RetornaErrorControlado()
    {
        var service = BuildService(out var documents, out _, out _);
        documents.Jobs.Add(BuildJob());

        var result = await service.GetFullTextAsync(new DocumentProcessingOcrTextRequest
        {
            DocprocJobId = 10,
            DefaultDbAlias = "DA"
        });

        Assert.False(result.Success);
        Assert.Equal("DOCPROC_OCR_PLAIN_TEXT_NOT_FOUND", result.ErrorCode);
    }

    [Fact]
    public async Task GetFullTextAsync_RelativePathEscape_RetornaErrorControlado()
    {
        var service = BuildService(out var documents, out var artifacts, out _);
        documents.Jobs.Add(BuildJob());
        artifacts.Artifacts.Add(BuildArtifact("../escape/plain_text.txt"));

        var result = await service.GetFullTextAsync(new DocumentProcessingOcrTextRequest
        {
            DocprocJobId = 10,
            DefaultDbAlias = "DA"
        });

        Assert.False(result.Success);
        Assert.Equal("DOCPROC_OCR_ARTIFACT_PATH_INVALID", result.ErrorCode);
    }

    [Fact]
    public async Task GetChunksAsync_PaginaOrdenadaPorChunkIndex()
    {
        var service = BuildService(out var documents, out _, out var chunks);
        documents.Jobs.Add(BuildJob());
        chunks.Chunks.AddRange(new[]
        {
            BuildChunk(77, 2, "C", 2, 3),
            BuildChunk(77, 0, "A", 0, 1),
            BuildChunk(77, 1, "B", 1, 2)
        });

        var result = await service.GetChunksAsync(new DocumentProcessingOcrChunkPageRequest
        {
            DocprocJobId = 10,
            Page = 1,
            PageSize = 2,
            DefaultDbAlias = "DA"
        });

        Assert.True(result.Success);
        Assert.Equal(3, result.TotalRecords);
        Assert.Equal(2, result.TotalPages);
        Assert.Equal(new[] { 0, 1 }, result.Chunks.Select(x => x.ChunkIndex).ToArray());
    }

    [Theory]
    [InlineData(0, 10, "DOCPROC_OCR_CHUNK_PAGE_INVALID")]
    [InlineData(1, 201, "DOCPROC_OCR_CHUNK_PAGE_SIZE_INVALID")]
    public async Task GetChunksAsync_ValidaPaginaYTamano(int page, int pageSize, string expectedCode)
    {
        var service = BuildService(out var documents, out _, out _);
        documents.Jobs.Add(BuildJob());

        var result = await service.GetChunksAsync(new DocumentProcessingOcrChunkPageRequest
        {
            DocprocJobId = 10,
            Page = page,
            PageSize = pageSize,
            DefaultDbAlias = "DA"
        });

        Assert.False(result.Success);
        Assert.Equal(expectedCode, result.ErrorCode);
    }

    [Fact]
    public async Task ReconstructTextFromChunksAsync_ReconstruyeSinDuplicarOverlap()
    {
        var service = BuildService(out var documents, out _, out var chunks);
        documents.Jobs.Add(BuildJob());
        chunks.Chunks.AddRange(new[]
        {
            BuildChunk(77, 0, "0123456789", 0, 10),
            BuildChunk(77, 1, "89ABCDE", 8, 15)
        });

        var result = await service.ReconstructTextFromChunksAsync(new DocumentProcessingOcrTextRequest
        {
            DocprocJobId = 10,
            DefaultDbAlias = "DA"
        });

        Assert.True(result.Success);
        Assert.Equal("0123456789ABCDE", result.Text);
        Assert.Equal("chunks_fallback", result.Source);
        Assert.Equal("DOCPROC_OCR_CANONICAL_SOURCE_PLAIN_TEXT", result.WarningCode);
    }

    [Fact]
    public async Task ReconstructTextFromChunksAsync_DetectaHuecoDeIndice()
    {
        var service = BuildService(out var documents, out _, out var chunks);
        documents.Jobs.Add(BuildJob());
        chunks.Chunks.AddRange(new[]
        {
            BuildChunk(77, 0, "A", 0, 1),
            BuildChunk(77, 2, "C", 1, 2)
        });

        var result = await service.ReconstructTextFromChunksAsync(new DocumentProcessingOcrTextRequest
        {
            DocprocJobId = 10,
            DefaultDbAlias = "DA"
        });

        Assert.False(result.Success);
        Assert.Equal("DOCPROC_OCR_CHUNK_INDEX_GAP", result.ErrorCode);
    }

    public void Dispose()
    {
        if (Directory.Exists(_tempRoot))
        {
            Directory.Delete(_tempRoot, recursive: true);
        }
    }

    private DocumentProcessingOcrTextReadService BuildService(
        out InMemoryDocumentProcessingRepository documents,
        out InMemoryOcrArtifactRepository artifacts,
        out InMemoryOcrTextChunkRepository chunks)
    {
        documents = new InMemoryDocumentProcessingRepository();
        artifacts = new InMemoryOcrArtifactRepository();
        chunks = new InMemoryOcrTextChunkRepository();
        return new DocumentProcessingOcrTextReadService(
            documents,
            artifacts,
            chunks,
            Options.Create(new RespuestaHistoricalOcrOptions
            {
                ArtifactStorage = new OcrArtifactStorageOptions
                {
                    RootPath = _tempRoot,
                    Provider = "FileSystem",
                    RootKey = "OCR_ARTIFACTS",
                    RelativeBasePath = "OCR"
                }
            }),
            NullLogger<DocumentProcessingOcrTextReadService>.Instance);
    }

    private static DocumentProcessingJob BuildJob()
    {
        return new DocumentProcessingJob
        {
            Id = 10,
            ProcessorType = DocumentProcessingProcessors.Ocr,
            ProcessorJobId = 77,
            Status = DocumentProcessingStatuses.Ready
        };
    }

    private static OcrArtifact BuildArtifact(string relativePath)
    {
        return new OcrArtifact
        {
            Id = 1,
            OcrJobId = 77,
            ArtifactType = OcrArtifactTypes.PlainText,
            StorageProvider = "FileSystem",
            StorageRootKey = "OCR_ARTIFACTS",
            RelativePath = relativePath.Replace('\\', '/'),
            ArtifactHash = "hash",
            MimeType = "text/plain",
            CreatedAt = DateTime.UtcNow
        };
    }

    private static OcrTextChunk BuildChunk(long ocrJobId, int index, string text, int charStart, int charEnd)
    {
        return new OcrTextChunk
        {
            Id = index + 1,
            OcrJobId = ocrJobId,
            ArtifactId = 1,
            ChunkIndex = index,
            ChunkText = text,
            CharStart = charStart,
            CharEnd = charEnd,
            CreatedAt = DateTime.UtcNow
        };
    }

    private sealed class InMemoryDocumentProcessingRepository : IDocumentProcessingRepository
    {
        public List<DocumentProcessingJob> Jobs { get; } = new();

        public Task<long> CreateJobAsync(DocumentProcessingJob job, string defaultDbAlias, string usuario)
        {
            throw new NotSupportedException();
        }

        public Task<DocumentProcessingJob?> GetJobAsync(long jobId, string defaultDbAlias)
        {
            return Task.FromResult(Jobs.FirstOrDefault(x => x.Id == jobId));
        }

        public Task<DocumentProcessingJob?> GetJobByProcessorAsync(string processorType, long processorJobId, string defaultDbAlias)
        {
            return Task.FromResult(Jobs.FirstOrDefault(x => x.ProcessorType == processorType && x.ProcessorJobId == processorJobId));
        }

        public Task<bool> AttachProcessorAsync(long jobId, string processorType, long? processorJobId, string status, string defaultDbAlias, string usuario)
        {
            throw new NotSupportedException();
        }

        public Task<bool> CompleteJobAsync(DocumentProcessingJob job, string defaultDbAlias, string usuario)
        {
            throw new NotSupportedException();
        }

        public Task<bool> FailJobAsync(long jobId, string status, string errorCode, string errorMessage, string defaultDbAlias, string usuario)
        {
            throw new NotSupportedException();
        }

        public Task<long> CreateArtifactAsync(DocumentProcessingArtifact artifact, string defaultDbAlias, string usuario)
        {
            throw new NotSupportedException();
        }

        public Task<IReadOnlyList<DocumentProcessingArtifact>> ListArtifactsAsync(long jobId, string defaultDbAlias)
        {
            throw new NotSupportedException();
        }

        public Task<long> CreateEventAsync(DocumentProcessingEvent documentEvent, string defaultDbAlias, string usuario)
        {
            throw new NotSupportedException();
        }
    }

    private sealed class InMemoryOcrArtifactRepository : IOcrArtifactRepository
    {
        public List<OcrArtifact> Artifacts { get; } = new();

        public Task<long> CreateArtifactAsync(OcrArtifact artifact, string defaultDbAlias, string usuario)
        {
            throw new NotSupportedException();
        }

        public Task<IReadOnlyList<OcrArtifact>> ListByJobAsync(long ocrJobId, string defaultDbAlias)
        {
            return Task.FromResult<IReadOnlyList<OcrArtifact>>(Artifacts.Where(x => x.OcrJobId == ocrJobId).ToList());
        }
    }

    private sealed class InMemoryOcrTextChunkRepository : IOcrTextChunkRepository
    {
        public List<OcrTextChunk> Chunks { get; } = new();

        public Task<IReadOnlyList<long>> CreateManyAsync(IReadOnlyList<OcrTextChunk> chunks, string defaultDbAlias, string usuario)
        {
            throw new NotSupportedException();
        }

        public Task<IReadOnlyList<OcrTextChunk>> ListByOcrJobAsync(long ocrJobId, string defaultDbAlias)
        {
            return Task.FromResult<IReadOnlyList<OcrTextChunk>>(Chunks.Where(x => x.OcrJobId == ocrJobId).ToList());
        }

        public Task<int> CountByOcrJobAsync(long ocrJobId, string defaultDbAlias)
        {
            return Task.FromResult(Chunks.Count(x => x.OcrJobId == ocrJobId));
        }

        public Task<IReadOnlyList<OcrTextChunk>> ListPageByOcrJobAsync(
            long ocrJobId,
            int page,
            int pageSize,
            string defaultDbAlias)
        {
            var rows = Chunks
                .Where(x => x.OcrJobId == ocrJobId)
                .OrderBy(x => x.ChunkIndex)
                .ThenBy(x => x.Id)
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToList();

            return Task.FromResult<IReadOnlyList<OcrTextChunk>>(rows);
        }
    }
}
