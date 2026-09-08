using MiApp.Models.Models.GestorDocumental.AlmacenamientoDocumental.Physical;
using MiApp.Models.Models.GestorDocumental.AlmacenamientoDocumental.Metadata;
using MiApp.Models.Models.GestorDocumental.AlmacenamientoDocumental.Inventario;
using MiApp.Models.Models.GestorDocumental.AlmacenamientoDocumental.Expediente;
using System.Data;
using Microsoft.Extensions.Logging;
using MiApp.DTOs.DTOs.GestorDocumental.AlmacenamientoDocumental;
using MiApp.Models.Models.GestorDocumental.AlmacenamientoDocumental.Input;
using MiApp.Models.Models.GestorDocumental.AlmacenamientoDocumental.AnexosRespuesta;
using MiApp.Models.Models.GestorDocumental.AlmacenamientoDocumental.Compensation;
using MiApp.Models.Models.GestorDocumental.AlmacenamientoDocumental.Core;
using MiApp.Models.Models.GestorDocumental.AlmacenamientoDocumental.DiskQuota;
using MiApp.Models.Models.GestorDocumental.AlmacenamientoDocumental.Gabinete;
using MiApp.Models.Models.GestorDocumental.AlmacenamientoDocumental.Identity;
using MiApp.Models.Models.GestorDocumental.AlmacenamientoDocumental.IndiceElectronico;
using MiApp.Models.Models.GestorDocumental.AlmacenamientoDocumental.Naming;
using MiApp.Models.Models.GestorDocumental.AlmacenamientoDocumental.Options;
using MiApp.Models.Models.GestorDocumental.AlmacenamientoDocumental.Preindex;
using MiApp.Models.Models.GestorDocumental.AlmacenamientoDocumental.Validation;
using MiApp.Models.Models.GestorDocumental.AlmacenamientoDocumental.Workflow;
using MiApp.Models.Models.GestorDocumental.AlmacenamientoDocumental.Xml;
using MiApp.Models.Models.GestorDocumental.AlmacenamientoDocumental.Exceptions;
using MiApp.Repository.Repositorio.GestorDocumental.AlmacenamientoDocumental.Disk;
using MiApp.Repository.Repositorio.GestorDocumental.AlmacenamientoDocumental.SystemStorage;
using MiApp.Services.Service.GestorDocumental.AlmacenamientoDocumental.Identity;
using Moq;
using Xunit;

namespace TramiteDiasVencimiento.Tests
{
    public class StorageIdentityAllocatorTests
    {
        [Fact]
        public async Task ReserveAsync_ShouldThrow_WhenConnectionClosed()
        {
            var allocator = new StorageIdentityAllocator(
                Mock.Of<ISystemStorageRepository>(),
                Mock.Of<IStorageIdentityPolicy>(),
                Mock.Of<IStorageDiskQuotaRepository>(),
                Mock.Of<IStorageDiskQuotaPolicy>(),
                Mock.Of<ILogger<StorageIdentityAllocator>>());
            var conn = new Mock<IDbConnection>();
            conn.SetupGet(x => x.State).Returns(ConnectionState.Closed);

            await Assert.ThrowsAsync<StorageTransactionException>(() =>
                allocator.ReserveAsync(BuildContext(), conn.Object, Mock.Of<IDbTransaction>()));
        }

        [Fact]
        public async Task ReserveAsync_ShouldReserveAndUpdateIdentityResources_WhenValid()
        {
            var systemRepo = new Mock<ISystemStorageRepository>();
            var diskRepo = new Mock<IStorageDiskQuotaRepository>();
            var identityPolicy = new Mock<IStorageIdentityPolicy>();
            var diskPolicy = new Mock<IStorageDiskQuotaPolicy>();
            var logger = new Mock<ILogger<StorageIdentityAllocator>>();

            var systemRow = new SystemStorageRow { Disco = 2, ProxId = 10, TamDisc = 572523149, NumCarp = 1, NumPagCarp = 10 };
            var reservation = new StorageIdentityReservationResult
            {
                Identity = new StorageIdentityModel { IdAlmacen = 11, Disco = 2, Carpeta = 1, NumeroPaginasCarpeta = 12 },
                PreviousProxId = 10,
                NewProxId = 11,
                PreviousFolder = 1,
                NewFolder = 1,
                PreviousFolderPages = 10,
                NewFolderPages = 12,
                TamDisc = 572523149
            };

            systemRepo
                .Setup(x => x.LockByGabineteAsync(It.IsAny<string>(), It.IsAny<IDbConnection>(), It.IsAny<IDbTransaction>()))
                .ReturnsAsync(systemRow);
            identityPolicy
                .Setup(x => x.Calculate(systemRow, It.IsAny<int>()))
                .Returns(reservation);
            diskRepo
                .Setup(x => x.LockDiskStatusAsync(It.IsAny<string>(), 2, It.IsAny<IDbConnection>(), It.IsAny<IDbTransaction>()))
                .ReturnsAsync(new DiskQuotaStatusModel { Disco = 2, NombreGabinete = "gab", NumeroImagenes = 20, NumPagCarp = 10 });
            systemRepo
                .Setup(x => x.UpdateReservationAsync(It.IsAny<string>(), reservation, It.IsAny<IDbConnection>(), It.IsAny<IDbTransaction>()))
                .ReturnsAsync(1);
            diskRepo
                .Setup(x => x.UpdateDiskUsageAsync(It.IsAny<DiskQuotaUpdateModel>(), It.IsAny<IDbConnection>(), It.IsAny<IDbTransaction>()))
                .ReturnsAsync(1);

            var allocator = new StorageIdentityAllocator(
                systemRepo.Object,
                identityPolicy.Object,
                diskRepo.Object,
                diskPolicy.Object,
                logger.Object);

            var conn = new Mock<IDbConnection>();
            conn.SetupGet(x => x.State).Returns(ConnectionState.Open);

            var result = await allocator.ReserveAsync(BuildContext(), conn.Object, Mock.Of<IDbTransaction>());

            Assert.Equal(11, result.Identity.IdAlmacen);
            systemRepo.Verify(x => x.UpdateReservationAsync("gab", reservation, It.IsAny<IDbConnection>(), It.IsAny<IDbTransaction>()), Times.Once);
            diskRepo.Verify(x => x.UpdateDiskUsageAsync(
                It.Is<DiskQuotaUpdateModel>(m =>
                    m.Disco == 2
                    && m.NombreGabinete == "gab"
                    && m.NuevoNumeroImagenes == 22
                    && m.NuevoNumPagCarp == 12),
                It.IsAny<IDbConnection>(),
                It.IsAny<IDbTransaction>()), Times.Once);
            diskPolicy.Verify(x => x.ValidateDiskAvailable(It.IsAny<DiskQuotaStatusModel?>(), It.IsAny<long>()), Times.Once);
        }

        [Fact]
        public async Task ReserveAsync_ShouldUsePhysicalMetadataPages_WhenPresent()
        {
            var systemRepo = new Mock<ISystemStorageRepository>();
            var diskRepo = new Mock<IStorageDiskQuotaRepository>();
            var identityPolicy = new Mock<IStorageIdentityPolicy>();
            var diskPolicy = new Mock<IStorageDiskQuotaPolicy>();

            var systemRow = new SystemStorageRow { Disco = 2, ProxId = 10, TamDisc = 572523149, NumCarp = 1, NumPagCarp = 10 };
            var reservation = new StorageIdentityReservationResult
            {
                Identity = new StorageIdentityModel { IdAlmacen = 11, Disco = 2, Carpeta = 1, NumeroPaginasCarpeta = 19 },
                PreviousProxId = 10,
                NewProxId = 11,
                PreviousFolder = 1,
                NewFolder = 1,
                PreviousFolderPages = 10,
                NewFolderPages = 19,
                TamDisc = 572523149
            };

            systemRepo
                .Setup(x => x.LockByGabineteAsync(It.IsAny<string>(), It.IsAny<IDbConnection>(), It.IsAny<IDbTransaction>()))
                .ReturnsAsync(systemRow);
            identityPolicy
                .Setup(x => x.Calculate(systemRow, 9))
                .Returns(reservation);
            diskRepo
                .Setup(x => x.LockDiskStatusAsync(It.IsAny<string>(), 2, It.IsAny<IDbConnection>(), It.IsAny<IDbTransaction>()))
                .ReturnsAsync(new DiskQuotaStatusModel { Disco = 2, NombreGabinete = "gab", NumeroImagenes = 20, NumPagCarp = 10 });
            systemRepo
                .Setup(x => x.UpdateReservationAsync(It.IsAny<string>(), reservation, It.IsAny<IDbConnection>(), It.IsAny<IDbTransaction>()))
                .ReturnsAsync(1);
            diskRepo
                .Setup(x => x.UpdateDiskUsageAsync(It.IsAny<DiskQuotaUpdateModel>(), It.IsAny<IDbConnection>(), It.IsAny<IDbTransaction>()))
                .ReturnsAsync(1);

            var allocator = new StorageIdentityAllocator(
                systemRepo.Object,
                identityPolicy.Object,
                diskRepo.Object,
                diskPolicy.Object,
                Mock.Of<ILogger<StorageIdentityAllocator>>());

            var context = BuildContext();
            context.PhysicalMetadata = new MiApp.Models.Models.GestorDocumental.AlmacenamientoDocumental.Metadata.StorageDocumentPhysicalMetadata
            {
                NumeroPaginas = 9
            };

            var conn = new Mock<IDbConnection>();
            conn.SetupGet(x => x.State).Returns(ConnectionState.Open);

            var result = await allocator.ReserveAsync(context, conn.Object, Mock.Of<IDbTransaction>());

            Assert.Equal(11, result.Identity.IdAlmacen);
            identityPolicy.Verify(x => x.Calculate(systemRow, 9), Times.Once);
        }

        [Fact]
        public async Task ReserveAsync_ShouldLogWarning_WhenReservedFolderReachesWarningThreshold()
        {
            var systemRepo = new Mock<ISystemStorageRepository>();
            var diskRepo = new Mock<IStorageDiskQuotaRepository>();
            var identityPolicy = new Mock<IStorageIdentityPolicy>();
            var diskPolicy = new Mock<IStorageDiskQuotaPolicy>();
            var logger = new Mock<ILogger<StorageIdentityAllocator>>();

            var systemRow = new SystemStorageRow { Disco = 2, ProxId = 10, TamDisc = 572523149, NumCarp = 89999, NumPagCarp = 700 };
            var reservation = new StorageIdentityReservationResult
            {
                Identity = new StorageIdentityModel { IdAlmacen = 11, Disco = 2, Carpeta = 90000, NumeroPaginasCarpeta = 1 },
                PreviousProxId = 10,
                NewProxId = 11,
                PreviousFolder = 89999,
                NewFolder = 90000,
                PreviousFolderPages = 700,
                NewFolderPages = 1,
                TamDisc = 572523149,
                MaxPaginasPorCarpeta = 700,
                MaxNumeroCarpeta = 99999,
                WarnNumeroCarpetaDesde = 90000
            };

            systemRepo
                .Setup(x => x.LockByGabineteAsync(It.IsAny<string>(), It.IsAny<IDbConnection>(), It.IsAny<IDbTransaction>()))
                .ReturnsAsync(systemRow);
            identityPolicy
                .Setup(x => x.Calculate(systemRow, 2))
                .Returns(reservation);
            diskRepo
                .Setup(x => x.LockDiskStatusAsync(It.IsAny<string>(), 2, It.IsAny<IDbConnection>(), It.IsAny<IDbTransaction>()))
                .ReturnsAsync(new DiskQuotaStatusModel { Disco = 2, NombreGabinete = "gab", NumeroImagenes = 20, NumPagCarp = 700 });
            systemRepo
                .Setup(x => x.UpdateReservationAsync(It.IsAny<string>(), reservation, It.IsAny<IDbConnection>(), It.IsAny<IDbTransaction>()))
                .ReturnsAsync(1);
            diskRepo
                .Setup(x => x.UpdateDiskUsageAsync(It.IsAny<DiskQuotaUpdateModel>(), It.IsAny<IDbConnection>(), It.IsAny<IDbTransaction>()))
                .ReturnsAsync(1);

            var allocator = new StorageIdentityAllocator(
                systemRepo.Object,
                identityPolicy.Object,
                diskRepo.Object,
                diskPolicy.Object,
                logger.Object);

            var conn = new Mock<IDbConnection>();
            conn.SetupGet(x => x.State).Returns(ConnectionState.Open);

            await allocator.ReserveAsync(BuildContext(), conn.Object, Mock.Of<IDbTransaction>());

            logger.VerifyLog(LogLevel.Warning, Times.Once());
        }

        private static StorageContext BuildContext()
        {
            return new StorageContext
            {
                DefaultDbAlias = "db",
                Usuario = "u",
                UsuarioId = 1,
                RequestId = "req",
                NombreGabinete = "gab",
                RutaTemporalId = "tmp",
                NombreDocumento = "doc",
                ArchivosTemporales = new[] { "f1" },
                Command = new AlmacenarDocumentoCommand
                {
                    NombreGabinete = "gab",
                    RutaTemporalId = "tmp",
                    NombreDocumento = "doc",
                    RequestId = "req",
                    StorageDocumentos = new[]
                    {
                        new StorageDocumentInputModel { IdDocumento = "1", ArchivoTemporalId = "f1", NumeroPaginas = 2 }
                    }
                }
            };
        }
    }
}
