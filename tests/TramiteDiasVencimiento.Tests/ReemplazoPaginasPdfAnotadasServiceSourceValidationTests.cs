using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using iText.Kernel.Pdf;
using Microsoft.Extensions.Logging;
using MiApp.DTOs.DTOs.Errors;
using MiApp.DTOs.DTOs.GestorDocumental.Documentos.FirmaElectronica;
using MiApp.DTOs.DTOs.GestorDocumental.Documentos.ReemplazoPdf;
using MiApp.DTOs.DTOs.Utilidades;
using MiApp.Models.Models.GestorDocumental.AlmacenamientoDocumental.Physical;
using MiApp.Models.Models.GestorDocumental.Common.Audit;
using MiApp.Models.Models.GestorDocumental.Documentos.ReemplazoPdf;
using MiApp.Repository.Repositorio.GestorDocumental.AlmacenamientoDocumental.StorageRoute;
using MiApp.Repository.Repositorio.GestorDocumental.Common.Audit;
using MiApp.Repository.Repositorio.GestorDocumental.Documentos.ReemplazoPdf;
using MiApp.Services.Service.GestorDocumental.AlmacenamientoDocumental.Physical;
using MiApp.Services.Service.GestorDocumental.AlmacenamientoDocumental.TemporaryUpload;
using MiApp.Services.Service.GestorDocumental.Documentos.FirmaElectronica;
using MiApp.Services.Service.GestorDocumental.Documentos.PdfTools;
using MiApp.Services.Service.GestorDocumental.Documentos.ReemplazoPdf;
using Moq;
using Xunit;
using PdfPageSize = iText.Kernel.Geom.PageSize;

namespace TramiteDiasVencimiento.Tests
{
    public sealed class ReemplazoPaginasPdfAnotadasServiceSourceValidationTests : IDisposable
    {
        private readonly string _root = Path.Combine(Path.GetTempPath(), "scrum-249-source-validation-" + Guid.NewGuid().ToString("N"));
        private readonly string _storageRoot;
        private readonly string _finalFolder;
        private readonly string _tempRoot;

        public ReemplazoPaginasPdfAnotadasServiceSourceValidationTests()
        {
            _storageRoot = Path.Combine(_root, "storage");
            _finalFolder = Path.Combine(_storageRoot, "Contabil7", "00001");
            _tempRoot = Path.Combine(_root, "temp");
            Directory.CreateDirectory(_finalFolder);
            Directory.CreateDirectory(_tempRoot);
        }

        [Fact]
        public async Task ExecuteAsync_ShouldRejectStaleSourceDocumentHashBeforePreparingPdf()
        {
            CreatePdf(Path.Combine(_finalFolder, "DIG00000100.PDF"), [PdfPageSize.A4]);
            var annotated = CreateTemporaryPdf("usr_1", "af_1.pdf", PdfPageSize.A4);
            var largeUpload = new Mock<IStorageLargeUploadService>();
            var sut = BuildService(largeUpload: largeUpload.Object);

            var response = await sut.ExecuteAsync(
                BuildRequest(100, annotated.RutaTemporalId, annotated.ArchivoTemporalId, sourceHash: new string('0', 64)),
                "DA",
                "tester",
                141);

            Assert.False(response.success);
            Assert.Contains(response.errors!.Cast<AppError>(), e => e.Field == "sourceDocumentHashSha256");
            largeUpload.Verify(x => x.EnsureCompletedAsync(
                It.IsAny<string>(),
                It.IsAny<IReadOnlyList<string>>(),
                It.IsAny<int>()), Times.Never);
        }

        [Fact]
        public async Task ExecuteAsync_ShouldRejectDuplicatePagesBeforeUploadValidation()
        {
            var largeUpload = new Mock<IStorageLargeUploadService>();
            var sut = BuildService(largeUpload: largeUpload.Object);

            var response = await sut.ExecuteAsync(
                BuildRequestWithPages(
                    new PaginaPdfAnotadaTemporalDto
                    {
                        PageNumber = 1,
                        RutaTemporalId = "usr_1",
                        ArchivoTemporalId = "af_1.pdf",
                        ContentType = "application/pdf"
                    },
                    new PaginaPdfAnotadaTemporalDto
                    {
                        PageNumber = 1,
                        RutaTemporalId = "usr_2",
                        ArchivoTemporalId = "af_2.pdf",
                        ContentType = "application/pdf"
                    }),
                "DA",
                "tester",
                141);

            Assert.False(response.success);
            Assert.Contains(response.errors!.Cast<AppError>(), e => e.Field == "pageNumber");
            largeUpload.Verify(x => x.EnsureCompletedAsync(
                It.IsAny<string>(),
                It.IsAny<IReadOnlyList<string>>(),
                It.IsAny<int>()), Times.Never);
        }

        [Fact]
        public async Task ExecuteAsync_ShouldRejectNonPdfContentTypeBeforeUploadValidation()
        {
            var largeUpload = new Mock<IStorageLargeUploadService>();
            var sut = BuildService(largeUpload: largeUpload.Object);

            var response = await sut.ExecuteAsync(
                BuildRequestWithPages(new PaginaPdfAnotadaTemporalDto
                {
                    PageNumber = 1,
                    RutaTemporalId = "usr_1",
                    ArchivoTemporalId = "af_1.png",
                    ContentType = "image/png"
                }),
                "DA",
                "tester",
                141);

            Assert.False(response.success);
            Assert.Contains(response.errors!.Cast<AppError>(), e => e.Field == "contentType");
            largeUpload.Verify(x => x.EnsureCompletedAsync(
                It.IsAny<string>(),
                It.IsAny<IReadOnlyList<string>>(),
                It.IsAny<int>()), Times.Never);
        }

        [Fact]
        public async Task ExecuteAsync_ShouldRejectTemporaryPathTraversal()
        {
            CreatePdf(Path.Combine(_finalFolder, "DIG00000100.PDF"), [PdfPageSize.A4]);
            var largeUpload = new Mock<IStorageLargeUploadService>();
            largeUpload
                .Setup(x => x.EnsureCompletedAsync("usr_1", It.Is<IReadOnlyList<string>>(ids => ids.Contains(@"..\..\outside.pdf")), 141))
                .Returns(Task.CompletedTask);
            var sut = BuildService(largeUpload: largeUpload.Object);

            var response = await sut.ExecuteAsync(
                BuildRequestWithPages(new PaginaPdfAnotadaTemporalDto
                {
                    PageNumber = 1,
                    RutaTemporalId = "usr_1",
                    ArchivoTemporalId = @"..\..\outside.pdf",
                    ContentType = "application/pdf"
                }),
                "DA",
                "tester",
                141);

            Assert.False(response.success);
            Assert.Contains(response.errors!.Cast<AppError>(), e => e.Field == "storage" && e.Message.Contains("Path traversal"));
        }

        [Fact]
        public async Task ExecuteAsync_ShouldRejectTemporaryFileWithNonPdfExtension()
        {
            CreatePdf(Path.Combine(_finalFolder, "DIG00000100.PDF"), [PdfPageSize.A4]);
            var path = Path.Combine(_tempRoot, "usr_1", "af_1.txt");
            Directory.CreateDirectory(Path.GetDirectoryName(path)!);
            File.WriteAllText(path, "not a pdf");

            var largeUpload = new Mock<IStorageLargeUploadService>();
            largeUpload
                .Setup(x => x.EnsureCompletedAsync("usr_1", It.Is<IReadOnlyList<string>>(ids => ids.Contains("af_1.txt")), 141))
                .Returns(Task.CompletedTask);
            var sut = BuildService(largeUpload: largeUpload.Object);

            var response = await sut.ExecuteAsync(
                BuildRequestWithPages(new PaginaPdfAnotadaTemporalDto
                {
                    PageNumber = 1,
                    RutaTemporalId = "usr_1",
                    ArchivoTemporalId = "af_1.txt",
                    ContentType = "application/pdf"
                }),
                "DA",
                "tester",
                141);

            Assert.False(response.success);
            Assert.Contains(response.errors!.Cast<AppError>(), e => e.Field == "archivoTemporalId" && e.Message.Contains("PDF"));
        }

        [Fact]
        public async Task ExecuteAsync_ShouldNotResolveInjectedCabinetAsExistingDocument()
        {
            var largeUpload = new Mock<IStorageLargeUploadService>();
            var sut = BuildService(largeUpload: largeUpload.Object);

            var response = await sut.ExecuteAsync(
                BuildRequestWithPages("Contabil;DROP TABLE logdocuarchi", new PaginaPdfAnotadaTemporalDto
                {
                    PageNumber = 1,
                    RutaTemporalId = "usr_1",
                    ArchivoTemporalId = "af_1.pdf",
                    ContentType = "application/pdf"
                }),
                "DA",
                "tester",
                141);

            Assert.False(response.success);
            Assert.Contains(response.errors!.Cast<AppError>(), e => e.Field == "idDocumento");
            largeUpload.Verify(x => x.EnsureCompletedAsync(
                It.IsAny<string>(),
                It.IsAny<IReadOnlyList<string>>(),
                It.IsAny<int>()), Times.Never);
        }

        [Fact]
        public async Task ExecuteAsync_ShouldRejectSignedDocumentBeforeUploadValidation()
        {
            CreatePdf(Path.Combine(_finalFolder, "DIG00000100.PDF"), [PdfPageSize.A4]);
            var largeUpload = new Mock<IStorageLargeUploadService>();
            var sut = BuildService(largeUpload: largeUpload.Object, signedDocument: true);

            var response = await sut.ExecuteAsync(
                BuildRequestWithPages(new PaginaPdfAnotadaTemporalDto
                {
                    PageNumber = 1,
                    RutaTemporalId = "usr_1",
                    ArchivoTemporalId = "af_1.pdf",
                    ContentType = "application/pdf"
                }),
                "DA",
                "tester",
                141);

            Assert.False(response.success);
            Assert.Contains(response.errors!.Cast<AppError>(), e => e.Field == "idDocumento");
            largeUpload.Verify(x => x.EnsureCompletedAsync(
                It.IsAny<string>(),
                It.IsAny<IReadOnlyList<string>>(),
                It.IsAny<int>()), Times.Never);
        }

        [Fact]
        public async Task ExecuteAsync_ShouldRejectMismatchedSourcePageGeometryBeforePreparingPdf()
        {
            var source = Path.Combine(_finalFolder, "DIG00000100.PDF");
            CreatePdf(source, [PdfPageSize.A4]);
            var annotated = CreateTemporaryPdf("usr_1", "af_1.pdf", PdfPageSize.A4);
            var sourceHash = await ComputeSha256Async(source);
            var largeUpload = new Mock<IStorageLargeUploadService>();
            var sut = BuildService(largeUpload: largeUpload.Object);

            var response = await sut.ExecuteAsync(
                BuildRequest(
                    100,
                    annotated.RutaTemporalId,
                    annotated.ArchivoTemporalId,
                    sourceHash,
                    sourceWidth: 100,
                    sourceHeight: PdfPageSize.A4.GetHeight(),
                    sourceRotation: 0),
                "DA",
                "tester",
                141);

            Assert.False(response.success);
            Assert.Contains(response.errors!.Cast<AppError>(), e => e.Field == "sourcePageWidth");
            largeUpload.Verify(x => x.EnsureCompletedAsync(
                It.IsAny<string>(),
                It.IsAny<IReadOnlyList<string>>(),
                It.IsAny<int>()), Times.Never);
        }

        [Fact]
        public async Task ExecuteAsync_ShouldAcceptMatchingSourceFingerprintAndAuditSafeFlags()
        {
            var source = Path.Combine(_finalFolder, "DIG00000100.PDF");
            CreatePdf(source, [PdfPageSize.A4]);
            var annotated = CreateTemporaryPdf("usr_1", "af_1.pdf", PdfPageSize.A4);
            var sourceHash = await ComputeSha256Async(source);
            var sourceFingerprint = BuildPageMetadataFingerprint(PdfPageSize.A4.GetWidth(), PdfPageSize.A4.GetHeight(), 0);
            LogDocuarchiEntryModel? audit = null;
            var logRepository = new Mock<ILogDocuarchiRepository>();
            logRepository
                .Setup(x => x.InsertAsync(It.IsAny<LogDocuarchiEntryModel>(), "DA"))
                .Callback<LogDocuarchiEntryModel, string>((entry, _) => audit = entry)
                .ReturnsAsync(1);

            var largeUpload = new Mock<IStorageLargeUploadService>();
            largeUpload
                .Setup(x => x.EnsureCompletedAsync("usr_1", It.Is<IReadOnlyList<string>>(ids => ids.Contains("af_1.pdf")), 141))
                .Returns(Task.CompletedTask);
            largeUpload
                .Setup(x => x.DeleteCompletedAsync("usr_1", "af_1.pdf", 141))
                .Returns(Task.CompletedTask);

            var sut = BuildService(largeUpload.Object, logRepository.Object);

            var response = await sut.ExecuteAsync(
                BuildRequest(
                    100,
                    annotated.RutaTemporalId,
                    annotated.ArchivoTemporalId,
                    sourceHash,
                    PdfPageSize.A4.GetWidth(),
                    PdfPageSize.A4.GetHeight(),
                    0,
                    sourceFingerprint),
                "DA",
                "tester",
                141);

            Assert.True(response.success);
            Assert.NotNull(audit);
            using var campos = JsonDocument.Parse(audit!.Campos);
            Assert.True(campos.RootElement.GetProperty("sourceDocumentHashSuministrado").GetBoolean());
            Assert.True(campos.RootElement.GetProperty("sourceDocumentHashValidated").GetBoolean());
            Assert.True(campos.RootElement.GetProperty("sourcePageGeometryValidated").GetBoolean());
            Assert.True(campos.RootElement.GetProperty("sourcePageFingerprintValidated").GetBoolean());
            Assert.Contains("Se reemplazaron las paginas 1", campos.RootElement.GetProperty("resumenUsuario").GetString());
            Assert.Contains("<reemplazoPdf", campos.RootElement.GetProperty("xmlResumen").GetString());
        }

        private ReemplazoPaginasPdfAnotadasService BuildService(
            IStorageLargeUploadService? largeUpload = null,
            ILogDocuarchiRepository? logRepository = null,
            bool signedDocument = false)
        {
            var uploadPathResolver = new Mock<IStorageUploadPathResolver>();
            uploadPathResolver.Setup(x => x.GetTempRoot()).Returns(_tempRoot);
            uploadPathResolver
                .Setup(x => x.GetFinalFilePath(It.IsAny<string>(), It.IsAny<string>()))
                .Returns<string, string>((rutaTemporalId, archivoTemporalId) => Path.Combine(_tempRoot, rutaTemporalId, archivoTemporalId));

            var storagePathResolver = new Mock<IStoragePathResolver>();
            storagePathResolver
                .Setup(x => x.ResolveSafePath(_storageRoot, It.IsAny<string>()))
                .Returns<string, string>((root, relative) => Path.GetFullPath(Path.Combine(root, relative)));

            var folderPolicy = new Mock<IStorageFolderLegacyPolicy>();
            folderPolicy
                .Setup(x => x.ResolveFolder(_storageRoot, "Contabil", 7, 1))
                .Returns(new StorageFolderResult
                {
                    CarpetaLegacy = "00001",
                    RutaGabineteDisco = Path.Combine(_storageRoot, "Contabil7"),
                    RutaFinal = _finalFolder
                });

            var location = new Mock<IReemplazoPdfDocumentLocationRepository>();
            location
                .Setup(x => x.GetLocationByIdAsync("Contabil", 100, "DA"))
                .ReturnsAsync(new StorageDocumentLocationModel
                {
                    IdAlmacen = 100,
                    Disco = 7,
                    Carpeta = 1,
                    Paginas = 1,
                    TipoDocumento = "PDF"
                });

            var route = new Mock<IStorageRouteRepository>();
            route
                .Setup(x => x.GetRouteAsync("Contabil", "DA"))
                .ReturnsAsync(new StorageRouteModel
                {
                    NombreGabinete = "Contabil",
                    RutaAlmacenamiento = _storageRoot
                });

            var firma = new Mock<IFirmaElectronicaDocumentoService>();
            firma
                .Setup(x => x.GetFirmaElectronicaDocumentoAsync(100, "Contabil", "DA"))
                .ReturnsAsync(new AppResponses<FirmaElectronicaDocumentoResponseDto>
                {
                    success = true,
                    data = new FirmaElectronicaDocumentoResponseDto
                    {
                        IdArchivo = 100,
                        NombreGabinete = "Contabil",
                        FirmadoElectronico = signedDocument,
                        IdCertificado = signedDocument ? 33 : 0
                    },
                    meta = new AppMeta { Status = "success" },
                    errors = []
                });

            return new ReemplazoPaginasPdfAnotadasService(
                largeUpload ?? Mock.Of<IStorageLargeUploadService>(),
                uploadPathResolver.Object,
                storagePathResolver.Object,
                route.Object,
                folderPolicy.Object,
                location.Object,
                firma.Object,
                new ReemplazoPdfStorageReplacementExecutor(
                    uploadPathResolver.Object,
                    logRepository ?? Mock.Of<ILogDocuarchiRepository>(),
                    Mock.Of<ILogger<ReemplazoPdfStorageReplacementExecutor>>()),
                new PdfPageReplacementService(),
                Mock.Of<ILogger<ReemplazoPaginasPdfAnotadasService>>());
        }

        private static ReemplazarPaginasPdfAnotadasRequest BuildRequest(
            long idDocumento,
            string rutaTemporalId,
            string archivoTemporalId,
            string? sourceHash,
            double? sourceWidth = null,
            double? sourceHeight = null,
            int? sourceRotation = null,
            string? sourcePageFingerprint = null)
        {
            return new ReemplazarPaginasPdfAnotadasRequest
            {
                NombreGabinete = "Contabil",
                IdDocumento = idDocumento,
                SourceDocumentHashSha256 = sourceHash,
                Paginas =
                [
                    new PaginaPdfAnotadaTemporalDto
                    {
                        PageNumber = 1,
                        RutaTemporalId = rutaTemporalId,
                        ArchivoTemporalId = archivoTemporalId,
                        ContentType = "application/pdf",
                        SourcePageWidth = sourceWidth,
                        SourcePageHeight = sourceHeight,
                        SourcePageRotation = sourceRotation,
                        SourcePageFingerprintSha256 = sourcePageFingerprint
                    }
                ]
            };
        }

        private static ReemplazarPaginasPdfAnotadasRequest BuildRequestWithPages(params PaginaPdfAnotadaTemporalDto[] paginas)
        {
            return BuildRequestWithPages("Contabil", paginas);
        }

        private static ReemplazarPaginasPdfAnotadasRequest BuildRequestWithPages(
            string nombreGabinete,
            params PaginaPdfAnotadaTemporalDto[] paginas)
        {
            return new ReemplazarPaginasPdfAnotadasRequest
            {
                NombreGabinete = nombreGabinete,
                IdDocumento = 100,
                Paginas = paginas
            };
        }

        private (string RutaTemporalId, string ArchivoTemporalId) CreateTemporaryPdf(
            string rutaTemporalId,
            string archivoTemporalId,
            PdfPageSize pageSize)
        {
            var path = Path.Combine(_tempRoot, rutaTemporalId, archivoTemporalId);
            Directory.CreateDirectory(Path.GetDirectoryName(path)!);
            CreatePdf(path, [pageSize]);
            return (rutaTemporalId, archivoTemporalId);
        }

        private static void CreatePdf(string path, IReadOnlyList<PdfPageSize> pageSizes)
        {
            Directory.CreateDirectory(Path.GetDirectoryName(path)!);
            using var document = new PdfDocument(new PdfWriter(path));
            foreach (var pageSize in pageSizes)
            {
                document.AddNewPage(pageSize);
            }
        }

        private static async Task<string> ComputeSha256Async(string filePath)
        {
            await using var stream = new FileStream(filePath, FileMode.Open, FileAccess.Read, FileShare.Read);
            var hash = await SHA256.HashDataAsync(stream);
            return Convert.ToHexString(hash).ToLowerInvariant();
        }

        private static string BuildPageMetadataFingerprint(double width, double height, int rotation)
        {
            var normalized = FormattableString.Invariant($"{width:0.###}|{height:0.###}|{rotation}");
            var hash = SHA256.HashData(Encoding.UTF8.GetBytes(normalized));
            return Convert.ToHexString(hash).ToLowerInvariant();
        }

        public void Dispose()
        {
            try
            {
                Directory.Delete(_root, recursive: true);
            }
            catch
            {
            }
        }
    }
}
