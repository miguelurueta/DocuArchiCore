using System;
using System.Collections.Generic;
using System.IO;
using System.Threading.Tasks;
using Microsoft.Extensions.Logging;
using MiApp.Models.Models.GestorDocumental.AlmacenamientoDocumental.Physical;
using MiApp.Models.Models.GestorDocumental.EliminarDocumento;
using MiApp.Repository.Repositorio.GestorDocumental.AlmacenamientoDocumental.StorageRoute;
using MiApp.Services.Service.GestorDocumental.AlmacenamientoDocumental.Physical;
using MiApp.Services.Service.GestorDocumental.EliminarDocumento.Physical;
using Moq;
using Xunit;

namespace TramiteDiasVencimiento.Tests
{
    public class StorageDeletePhysicalExecutorTests
    {
        [Fact]
        public async Task ShouldSkip_WhenDbCommitIsFalse()
        {
            var sut = BuildSut();
            var context = BuildContext();
            var report = BuildReport(dbCommitSuccess: false);

            var result = await sut.ExecuteAsync(context, report);

            Assert.False(result.Success);
            Assert.Equal("DELETE_PHYSICAL_SKIPPED_DB_NOT_COMMITTED", result.Code);
        }

        [Fact]
        public async Task ShouldReturnSuccessWithMissing_WhenFolderDoesNotExist()
        {
            var routeRepository = new Mock<IStorageRouteRepository>();
            routeRepository.Setup(x => x.GetRouteAsync("GAB1", "DA"))
                .ReturnsAsync(new StorageRouteModel
                {
                    NombreGabinete = "GAB1",
                    RutaAlmacenamiento = Path.Combine(Path.GetTempPath(), Guid.NewGuid().ToString("N"))
                });

            var folderPolicy = new Mock<IStorageFolderLegacyPolicy>();
            folderPolicy.Setup(x => x.ResolveFolder(It.IsAny<string>(), It.IsAny<string>(), It.IsAny<int>(), It.IsAny<int>()))
                .Returns(new StorageFolderResult
                {
                    CarpetaLegacy = "00001",
                    RutaGabineteDisco = Path.Combine(Path.GetTempPath(), Guid.NewGuid().ToString("N")),
                    RutaFinal = Path.Combine(Path.GetTempPath(), Guid.NewGuid().ToString("N"))
                });

            var pathResolver = new Mock<IStoragePathResolver>();
            pathResolver.Setup(x => x.ResolveSafePath(It.IsAny<string>(), It.IsAny<string>()))
                .Returns((string _, string __) => Path.Combine(Path.GetTempPath(), Guid.NewGuid().ToString("N")));

            var sut = BuildSut(routeRepository, folderPolicy, pathResolver);

            var result = await sut.ExecuteAsync(BuildContext(), BuildReport());

            Assert.True(result.Success);
            Assert.Equal("DELETE_PHYSICAL_OK_MISSING", result.Code);
            Assert.Contains("DIG", result.MissingFiles);
        }

        [Fact]
        public async Task ShouldMarkXmlIndexReconciliation_WhenExpedienteIsPresent()
        {
            var routeRepository = new Mock<IStorageRouteRepository>();
            routeRepository.Setup(x => x.GetRouteAsync("GAB1", "DA"))
                .ReturnsAsync(new StorageRouteModel
                {
                    NombreGabinete = "GAB1",
                    RutaAlmacenamiento = Path.GetTempPath()
                });

            var folderPolicy = new Mock<IStorageFolderLegacyPolicy>();
            folderPolicy.Setup(x => x.ResolveFolder(It.IsAny<string>(), It.IsAny<string>(), It.IsAny<int>(), It.IsAny<int>()))
                .Returns(new StorageFolderResult
                {
                    CarpetaLegacy = "00001",
                    RutaGabineteDisco = Path.GetTempPath(),
                    RutaFinal = Path.GetTempPath()
                });

            var pathResolver = new Mock<IStoragePathResolver>();
            pathResolver.Setup(x => x.ResolveSafePath(It.IsAny<string>(), It.IsAny<string>()))
                .Returns(Path.GetTempPath());

            var compensation = new Mock<IStorageDeleteCompensationService>();
            compensation.Setup(x => x.ExecuteAsync(
                    It.IsAny<StorageDeleteRestrictionContext>(),
                    It.IsAny<StorageDeleteMutationReport>(),
                    It.IsAny<string>(),
                    It.IsAny<IReadOnlyCollection<string>>(),
                    default))
                .ReturnsAsync(true);

            var audit = new Mock<IStorageDeleteAuditService>();
            audit.Setup(x => x.WriteAsync(
                    It.IsAny<StorageDeleteRestrictionContext>(),
                    It.IsAny<StorageDeleteMutationReport>(),
                    It.IsAny<StorageDeletePhysicalResult>(),
                    default))
                .Returns(Task.CompletedTask);

            var sut = new StorageDeletePhysicalExecutor(
                routeRepository.Object,
                folderPolicy.Object,
                pathResolver.Object,
                compensation.Object,
                audit.Object,
                Mock.Of<ILogger<StorageDeletePhysicalExecutor>>());

            var result = await sut.ExecuteAsync(BuildContext(), BuildReport(expedienteId: 22));

            Assert.True(result.Success);
            Assert.True(result.XmlIndexReconciliationMarked);
            compensation.Verify(x => x.ExecuteAsync(
                It.IsAny<StorageDeleteRestrictionContext>(),
                It.IsAny<StorageDeleteMutationReport>(),
                "DEL-FS-XML-INDEX-RECONCILE",
                It.Is<IReadOnlyCollection<string>>(f => f.Count == 1),
                default), Times.Once);
        }

        private static StorageDeleteRestrictionContext BuildContext()
        {
            return new StorageDeleteRestrictionContext
            {
                IdAlmacen = 15,
                NombreGabinete = "GAB1",
                DefaultDbAlias = "DA",
                RequestId = "req-1",
                UsuarioId = 10,
                SourceModule = "GD_PRODUCCION"
            };
        }

        private static StorageDeleteMutationReport BuildReport(bool dbCommitSuccess = true, int? expedienteId = null)
        {
            return new StorageDeleteMutationReport
            {
                RequestId = "req-1",
                IdAlmacen = 15,
                NombreGabinete = "GAB1",
                Disco = 1,
                Carpeta = 1,
                PaginasLiberadas = 1,
                DbCommitSuccess = dbCommitSuccess,
                ReadyForPhysicalPhase = true,
                ExpedienteId = expedienteId,
                RowsAffected = new Dictionary<string, int>()
            };
        }

        private static StorageDeletePhysicalExecutor BuildSut(
            Mock<IStorageRouteRepository>? routeRepository = null,
            Mock<IStorageFolderLegacyPolicy>? folderPolicy = null,
            Mock<IStoragePathResolver>? pathResolver = null)
        {
            routeRepository ??= new Mock<IStorageRouteRepository>();
            routeRepository.Setup(x => x.GetRouteAsync(It.IsAny<string>(), It.IsAny<string>()))
                .ReturnsAsync(new StorageRouteModel
                {
                    NombreGabinete = "GAB1",
                    RutaAlmacenamiento = Path.GetTempPath()
                });

            folderPolicy ??= new Mock<IStorageFolderLegacyPolicy>();
            folderPolicy.Setup(x => x.ResolveFolder(It.IsAny<string>(), It.IsAny<string>(), It.IsAny<int>(), It.IsAny<int>()))
                .Returns(new StorageFolderResult
                {
                    CarpetaLegacy = "00001",
                    RutaGabineteDisco = Path.GetTempPath(),
                    RutaFinal = Path.GetTempPath()
                });

            pathResolver ??= new Mock<IStoragePathResolver>();
            pathResolver.Setup(x => x.ResolveSafePath(It.IsAny<string>(), It.IsAny<string>()))
                .Returns(Path.GetTempPath());

            var compensation = new Mock<IStorageDeleteCompensationService>();
            compensation.Setup(x => x.ExecuteAsync(
                    It.IsAny<StorageDeleteRestrictionContext>(),
                    It.IsAny<StorageDeleteMutationReport>(),
                    It.IsAny<string>(),
                    It.IsAny<IReadOnlyCollection<string>>(),
                    default))
                .ReturnsAsync(true);

            var audit = new Mock<IStorageDeleteAuditService>();
            audit.Setup(x => x.WriteAsync(
                    It.IsAny<StorageDeleteRestrictionContext>(),
                    It.IsAny<StorageDeleteMutationReport>(),
                    It.IsAny<StorageDeletePhysicalResult>(),
                    default))
                .Returns(Task.CompletedTask);

            return new StorageDeletePhysicalExecutor(
                routeRepository.Object,
                folderPolicy.Object,
                pathResolver.Object,
                compensation.Object,
                audit.Object,
                Mock.Of<ILogger<StorageDeletePhysicalExecutor>>());
        }
    }
}
