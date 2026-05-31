using Microsoft.Extensions.Caching.Memory;
using Microsoft.Extensions.Logging;
using MiApp.DTOs.DTOs.Errors;
using MiApp.DTOs.DTOs.GestorDocumental.Documentos.VisualizacionDocumento;
using MiApp.Models.Models.GestorDocumental.AlmacenamientoDocumental.Physical;
using MiApp.Models.Models.GestorDocumental.Documentos.ReemplazoPdf;
using MiApp.Repository.Repositorio.GestorDocumental.AlmacenamientoDocumental.StorageRoute;
using MiApp.Repository.Repositorio.GestorDocumental.Documentos.ReemplazoPdf;
using MiApp.Services.Service.GestorDocumental.AlmacenamientoDocumental.Physical;
using MiApp.Services.Service.GestorDocumental.Documentos.PdfTools;
using MiApp.Services.Service.GestorDocumental.Documentos.VisualizacionDocumento;
using Moq;
using Xunit;

namespace TramiteDiasVencimiento.Tests
{
    public sealed class VisualizacionDocumentoServiceTests : IDisposable
    {
        private readonly string _tempRoot = Path.Combine(Path.GetTempPath(), "docuarchi-visualizacion-tests", Guid.NewGuid().ToString("N"));

        [Fact]
        public async Task ResolveAsync_ShouldUseSecondRoute_WhenFirstRouteDoesNotContainFile()
        {
            var root1 = Path.Combine(_tempRoot, "root1");
            var root2 = Path.Combine(_tempRoot, "root2");
            var finalFolder = Path.Combine(root2, "gab2", "00015");
            Directory.CreateDirectory(finalFolder);
            File.WriteAllText(Path.Combine(finalFolder, "DIG00015416.pdf"), "pdf");

            var locationRepository = BuildLocationRepository(15416, disco: 2, carpeta: 15, paginas: 1);
            var routeRepository = BuildRouteRepository(
                Route(root1, orden: 1, id: 10),
                Route(root2, orden: 2, id: 11));

            var service = BuildService(locationRepository.Object, routeRepository.Object);

            var response = await service.ResolveAsync(Request(15416), "DA", 169);

            Assert.True(response.success);
            Assert.Equal("success", response.meta?.Status);
            Assert.NotNull(response.data);
            Assert.Equal("application/pdf", response.data!.ContentType);
            Assert.Equal("ORIGINAL", response.data.Origen);
            Assert.Contains("/api/gestor-documental/documentos/visualizacion/download/", response.data.UrlTemporal);

            var token = response.data.UrlTemporal.Split('/').Last();
            var found = service.TryResolveDownload(token, 169, out var filePath, out var contentType, out var fileName);
            Assert.True(found);
            Assert.Equal("application/pdf", contentType);
            Assert.Equal("DIG00015416.pdf", fileName);
            Assert.EndsWith("DIG00015416.pdf", filePath, StringComparison.OrdinalIgnoreCase);
        }

        [Fact]
        public async Task ResolveAsync_ShouldReturnValidation_WhenAllRoutesFail()
        {
            var root1 = Path.Combine(_tempRoot, "root1");
            var root2 = Path.Combine(_tempRoot, "root2");
            Directory.CreateDirectory(Path.Combine(root1, "gab2", "00015"));
            Directory.CreateDirectory(Path.Combine(root2, "gab2", "00015"));

            var locationRepository = BuildLocationRepository(15416, disco: 2, carpeta: 15, paginas: 1);
            var routeRepository = BuildRouteRepository(
                Route(root1, orden: 1, id: 10),
                Route(root2, orden: 2, id: 11));

            var service = BuildService(locationRepository.Object, routeRepository.Object);

            var response = await service.ResolveAsync(Request(15416), "DA", 169);

            Assert.False(response.success);
            Assert.Equal("validation", response.meta?.Status);
            Assert.Contains("rutasEvaluadas=2", response.message);
            Assert.DoesNotContain(root1, response.message, StringComparison.OrdinalIgnoreCase);
            Assert.DoesNotContain(root2, response.message, StringComparison.OrdinalIgnoreCase);
            var error = Assert.IsType<AppError>(response.errors![0]);
            Assert.Equal("No se encontró documento físico para visualización", error.Message);
        }

        [Fact]
        public async Task ResolveAsync_ShouldReturnValidationAndNotReadRoutes_WhenMetadataIsInvalid()
        {
            var locationRepository = BuildLocationRepository(15416, disco: 0, carpeta: 15, paginas: 1);
            var routeRepository = new Mock<IStorageRouteRepository>();

            var service = BuildService(locationRepository.Object, routeRepository.Object);

            var response = await service.ResolveAsync(Request(15416), "DA", 169);

            Assert.False(response.success);
            Assert.Equal("validation", response.meta?.Status);
            Assert.Contains("DISC invalido", response.message);
            routeRepository.Verify(x => x.GetRoutesAsync(It.IsAny<string>(), It.IsAny<string>()), Times.Never);
        }

        [Fact]
        public async Task ResolveAsync_ShouldEvaluateDuplicateRouteOnlyOnce()
        {
            var duplicateRoot = Path.Combine(_tempRoot, "duplicate");
            var winnerRoot = Path.Combine(_tempRoot, "winner");
            Directory.CreateDirectory(Path.Combine(duplicateRoot, "gab2", "00015"));
            var winnerFolder = Path.Combine(winnerRoot, "gab2", "00015");
            Directory.CreateDirectory(winnerFolder);
            File.WriteAllText(Path.Combine(winnerFolder, "DIG00015416.pdf"), "pdf");

            var locationRepository = BuildLocationRepository(15416, disco: 2, carpeta: 15, paginas: 1);
            var routeRepository = BuildRouteRepository(
                Route(duplicateRoot, orden: 1, id: 10),
                Route(duplicateRoot, orden: 2, id: 11),
                Route(winnerRoot, orden: 3, id: 12));
            var folderPolicy = new Mock<IStorageFolderLegacyPolicy>();
            folderPolicy.Setup(x => x.ResolveFolder(duplicateRoot, "gab", 2, 15))
                .Returns(Folder(duplicateRoot));
            folderPolicy.Setup(x => x.ResolveFolder(winnerRoot, "gab", 2, 15))
                .Returns(Folder(winnerRoot));

            var service = BuildService(locationRepository.Object, routeRepository.Object, folderPolicy: folderPolicy.Object);

            var response = await service.ResolveAsync(Request(15416), "DA", 169);

            Assert.True(response.success);
            folderPolicy.Verify(x => x.ResolveFolder(duplicateRoot, "gab", 2, 15), Times.Once);
            folderPolicy.Verify(x => x.ResolveFolder(winnerRoot, "gab", 2, 15), Times.Once);
        }

        [Fact]
        public async Task ResolveAsync_ShouldReturnValidation_WhenRouteEscapesStorageRoot()
        {
            var root = Path.Combine(_tempRoot, "root");
            var outside = Path.Combine(_tempRoot, "outside", "gab2", "00015");
            Directory.CreateDirectory(outside);
            File.WriteAllText(Path.Combine(outside, "DIG00015416.pdf"), "pdf");

            var locationRepository = BuildLocationRepository(15416, disco: 2, carpeta: 15, paginas: 1);
            var routeRepository = BuildRouteRepository(Route(root, orden: 1, id: 10));
            var folderPolicy = new Mock<IStorageFolderLegacyPolicy>();
            folderPolicy.Setup(x => x.ResolveFolder(root, "gab", 2, 15))
                .Returns(new StorageFolderResult
                {
                    CarpetaLegacy = "00015",
                    RutaGabineteDisco = Path.Combine(_tempRoot, "outside", "gab2"),
                    RutaFinal = outside
                });

            var service = BuildService(locationRepository.Object, routeRepository.Object, folderPolicy: folderPolicy.Object);

            var response = await service.ResolveAsync(Request(15416), "DA", 169);

            Assert.False(response.success);
            Assert.Equal("validation", response.meta?.Status);
            Assert.DoesNotContain(outside, response.message, StringComparison.OrdinalIgnoreCase);
        }

        [Fact]
        public async Task ResolveAsync_ShouldReturnValidation_WhenRouteStorageRootIsEmpty()
        {
            var locationRepository = BuildLocationRepository(15416, disco: 2, carpeta: 15, paginas: 1);
            var routeRepository = BuildRouteRepository(new StorageRouteModel
            {
                NombreGabinete = "gab",
                RutaAlmacenamiento = string.Empty,
                OrdenRuta = 1,
                IdRuta = 10
            });

            var service = BuildService(locationRepository.Object, routeRepository.Object);

            var response = await service.ResolveAsync(Request(15416), "DA", 169);

            Assert.False(response.success);
            Assert.Equal("validation", response.meta?.Status);
            Assert.Contains("sin rutas evaluables", response.message);
        }

        [Fact]
        public async Task ResolveAsync_ShouldKeepTifToPdfFlow_WhenTifFileIsResolved()
        {
            var root = Path.Combine(_tempRoot, "root");
            var finalFolder = Path.Combine(root, "gab2", "00015");
            Directory.CreateDirectory(finalFolder);
            var tifPath = Path.Combine(finalFolder, "DIG00015416.tif");
            File.WriteAllText(tifPath, "tif");
            var pdfPath = Path.Combine(_tempRoot, "converted.pdf");
            File.WriteAllText(pdfPath, "pdf");

            var locationRepository = BuildLocationRepository(15416, disco: 2, carpeta: 15, paginas: 1);
            var routeRepository = BuildRouteRepository(Route(root, orden: 1, id: 10));
            var converter = new Mock<ITifToPdfConverterService>();
            converter.Setup(x => x.BuildTemporaryPdfFromTiffAsync("gab", 15416, It.Is<IReadOnlyList<string>>(files => files.Contains(tifPath))))
                .ReturnsAsync(pdfPath);

            var service = BuildService(locationRepository.Object, routeRepository.Object, converter.Object);

            var response = await service.ResolveAsync(Request(15416), "DA", 169);

            Assert.True(response.success);
            Assert.Equal("application/pdf", response.data!.ContentType);
            Assert.Equal("TIF_TO_PDF", response.data.Origen);
            converter.VerifyAll();
        }

        public void Dispose()
        {
            if (Directory.Exists(_tempRoot))
            {
                Directory.Delete(_tempRoot, recursive: true);
            }
        }

        private static VisualizacionDocumentoService BuildService(
            IReemplazoPdfDocumentLocationRepository locationRepository,
            IStorageRouteRepository routeRepository,
            ITifToPdfConverterService? converter = null,
            IStorageFolderLegacyPolicy? folderPolicy = null)
        {
            return new VisualizacionDocumentoService(
                locationRepository,
                routeRepository,
                folderPolicy ?? new StorageFolderLegacyPolicy(),
                new StoragePathResolver(),
                converter ?? Mock.Of<ITifToPdfConverterService>(),
                new MemoryCache(new MemoryCacheOptions()),
                Mock.Of<ILogger<VisualizacionDocumentoService>>());
        }

        private static Mock<IReemplazoPdfDocumentLocationRepository> BuildLocationRepository(long idDocumento, int disco, int carpeta, int paginas)
        {
            var repository = new Mock<IReemplazoPdfDocumentLocationRepository>();
            repository.Setup(x => x.GetLocationByIdAsync("gab", idDocumento, "DA"))
                .ReturnsAsync(new StorageDocumentLocationModel
                {
                    IdAlmacen = idDocumento,
                    Disco = disco,
                    Carpeta = carpeta,
                    Paginas = paginas
                });
            return repository;
        }

        private static Mock<IStorageRouteRepository> BuildRouteRepository(params StorageRouteModel[] routes)
        {
            var repository = new Mock<IStorageRouteRepository>();
            repository.Setup(x => x.GetRoutesAsync("gab", "DA")).ReturnsAsync(routes);
            return repository;
        }

        private static StorageRouteModel Route(string root, int orden, int id)
        {
            return new StorageRouteModel
            {
                NombreGabinete = "gab",
                RutaAlmacenamiento = root,
                OrdenRuta = orden,
                IdRuta = id
            };
        }

        private static StorageFolderResult Folder(string root)
        {
            return new StorageFolderResult
            {
                CarpetaLegacy = "00015",
                RutaGabineteDisco = Path.Combine(root, "gab2"),
                RutaFinal = Path.Combine(root, "gab2", "00015")
            };
        }

        private static VisualizacionDocumentoRequestDto Request(long idDocumento)
        {
            return new VisualizacionDocumentoRequestDto
            {
                NombreGabinete = "gab",
                IdDocumento = idDocumento
            };
        }
    }
}
