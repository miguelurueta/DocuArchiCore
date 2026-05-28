using MiApp.Models.Models.GestorDocumental.EliminarDocumento;
using MiApp.Repository.Repositorio.GestorDocumental.EliminarDocumento;
using MiApp.Services.Service.GestorDocumental.EliminarDocumento.Physical;
using Microsoft.Extensions.Logging;
using Moq;
using Xunit;

namespace TramiteDiasVencimiento.Tests
{
    public class StorageDeleteCompensationServiceTests
    {
        [Fact]
        public async Task ShouldPersistEvidence_WhenFailedFilesProvided()
        {
            var repository = new Mock<IStorageDeleteCompensationRepository>();
            repository
                .Setup(x => x.WriteEvidenceAsync(It.IsAny<StorageDeleteCompensationEvidence>(), "DA"))
                .ReturnsAsync(true);

            var service = new StorageDeleteCompensationService(
                repository.Object,
                Mock.Of<ILogger<StorageDeleteCompensationService>>());

            var context = new StorageDeleteRestrictionContext
            {
                IdAlmacen = 10,
                NombreGabinete = "GAB1",
                SourceModule = "GD_PRODUCCION",
                UsuarioId = 1,
                DefaultDbAlias = "DA",
                RequestId = "req-1"
            };

            var report = new StorageDeleteMutationReport
            {
                RequestId = "req-1",
                IdAlmacen = 10,
                NombreGabinete = "GAB1",
                ProduccionRecordId = 99
            };

            var ok = await service.ExecuteAsync(
                context,
                report,
                "DEL-FS-PHYSICAL-PARTIAL",
                ["XML:FXL00000010.xml"]);

            Assert.True(ok);
            repository.Verify(x => x.WriteEvidenceAsync(
                It.Is<StorageDeleteCompensationEvidence>(e =>
                    e.RequestId == "req-1"
                    && e.IdAlmacen == 10
                    && e.NombreGabinete == "GAB1"
                    && e.SourceModule == "GD_PRODUCCION"
                    && e.ErrorCode == "DEL-FS-PHYSICAL-PARTIAL"),
                "DA"), Times.Once);
        }

        [Fact]
        public async Task ShouldReturnFalse_WhenDefaultAliasMissing()
        {
            var repository = new Mock<IStorageDeleteCompensationRepository>();
            var service = new StorageDeleteCompensationService(
                repository.Object,
                Mock.Of<ILogger<StorageDeleteCompensationService>>());

            var context = new StorageDeleteRestrictionContext
            {
                IdAlmacen = 10,
                NombreGabinete = "GAB1",
                SourceModule = "GD_PRODUCCION",
                UsuarioId = 1,
                DefaultDbAlias = string.Empty,
                RequestId = "req-1"
            };

            var report = new StorageDeleteMutationReport
            {
                RequestId = "req-1",
                IdAlmacen = 10,
                NombreGabinete = "GAB1"
            };

            var ok = await service.ExecuteAsync(
                context,
                report,
                "DEL-FS-PHYSICAL-PARTIAL",
                ["XML:FXL00000010.xml"]);

            Assert.False(ok);
            repository.Verify(x => x.WriteEvidenceAsync(It.IsAny<StorageDeleteCompensationEvidence>(), It.IsAny<string>()), Times.Never);
        }
    }
}
