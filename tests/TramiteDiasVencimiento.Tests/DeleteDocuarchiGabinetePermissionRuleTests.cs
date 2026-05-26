using MiApp.Models.Models.GestorDocumental.EliminarDocumento;
using MiApp.Services.Service.GestorDocumental.EliminarDocumento.Restriction;
using MiApp.Services.Service.GestorDocumental.EliminarDocumento.Restriction.Rules;
using Moq;
using Xunit;

namespace TramiteDiasVencimiento.Tests
{
    public class DeleteDocuarchiGabinetePermissionRuleTests
    {
        [Fact]
        public async Task ShouldAllow_WhenSourceModuleIsNotDaConsultaLibre()
        {
            var provider = new Mock<IStorageDeleteRestrictionDataProvider>();
            var rule = new DeleteDocuarchiGabinetePermissionRule(provider.Object);

            var result = await rule.EvaluateAsync(new StorageDeleteRestrictionContext
            {
                IdAlmacen = 1,
                NombreGabinete = "GAB1",
                SourceModule = DeleteSourceModuleCatalog.GdProduccion,
                UsuarioId = 99,
                DefaultDbAlias = "DA",
                RequestId = "req-1"
            });

            Assert.True(result.CanDelete);
        }

        [Fact]
        public async Task ShouldBlock_WhenIdUsuarioDaClaimIsMissing()
        {
            var provider = new Mock<IStorageDeleteRestrictionDataProvider>();
            var missingIdUsuarioDa = 0L;
            provider.Setup(x => x.TryGetIdUsuarioDa(out missingIdUsuarioDa)).Returns(false);

            var rule = new DeleteDocuarchiGabinetePermissionRule(provider.Object);
            var result = await rule.EvaluateAsync(new StorageDeleteRestrictionContext
            {
                IdAlmacen = 1,
                NombreGabinete = "GAB1",
                SourceModule = DeleteSourceModuleCatalog.DaConsultaLibre,
                UsuarioId = 99,
                DefaultDbAlias = "DA",
                RequestId = "req-1"
            });

            Assert.False(result.CanDelete);
            Assert.Contains(result.Errors, e => e.Code == "DELETE_FORBIDDEN_OWNER");
        }

        [Fact]
        public async Task ShouldAllow_WhenGroupHasMasterDelete()
        {
            var provider = new Mock<IStorageDeleteRestrictionDataProvider>();
            var idUsuarioDa = 123L;
            provider.Setup(x => x.TryGetIdUsuarioDa(out idUsuarioDa)).Returns(true);
            provider.Setup(x => x.ResolveDocuarchiGroupIdAsync(123, "DA", default))
                .ReturnsAsync(7);
            provider.Setup(x => x.ResolveDocuarchiGabineteDeletePermissionAsync(123, 7, "GAB1", "DA", default))
                .ReturnsAsync(new StorageGabineteDeletePermission
                {
                    HasRow = true,
                    MasterEliminarRegistro = true,
                    Source = "GROUP"
                });

            var rule = new DeleteDocuarchiGabinetePermissionRule(provider.Object);
            var result = await rule.EvaluateAsync(new StorageDeleteRestrictionContext
            {
                IdAlmacen = 1,
                NombreGabinete = "GAB1",
                SourceModule = DeleteSourceModuleCatalog.DaConsultaLibre,
                UsuarioId = 99,
                DefaultDbAlias = "DA",
                RequestId = "req-1"
            });

            Assert.True(result.CanDelete);
        }

        [Fact]
        public async Task ShouldBlock_WhenGroupRowDeniesDelete()
        {
            var provider = new Mock<IStorageDeleteRestrictionDataProvider>();
            var idUsuarioDa = 123L;
            provider.Setup(x => x.TryGetIdUsuarioDa(out idUsuarioDa)).Returns(true);
            provider.Setup(x => x.ResolveDocuarchiGroupIdAsync(123, "DA", default))
                .ReturnsAsync(7);
            provider.Setup(x => x.ResolveDocuarchiGabineteDeletePermissionAsync(123, 7, "GAB1", "DA", default))
                .ReturnsAsync(new StorageGabineteDeletePermission
                {
                    HasRow = true,
                    EliminarRegistro = false,
                    MasterEliminarRegistro = false,
                    Source = "GROUP"
                });

            var rule = new DeleteDocuarchiGabinetePermissionRule(provider.Object);
            var result = await rule.EvaluateAsync(new StorageDeleteRestrictionContext
            {
                IdAlmacen = 1,
                NombreGabinete = "GAB1",
                SourceModule = DeleteSourceModuleCatalog.DaConsultaLibre,
                UsuarioId = 99,
                DefaultDbAlias = "DA",
                RequestId = "req-1"
            });

            Assert.False(result.CanDelete);
            Assert.Contains(result.Errors, e => e.Code == "DELETE_FORBIDDEN_OWNER");
        }

        [Fact]
        public async Task ShouldAllow_WhenNoGroupRow_AndUserCanDelete()
        {
            var provider = new Mock<IStorageDeleteRestrictionDataProvider>();
            var idUsuarioDa = 123L;
            provider.Setup(x => x.TryGetIdUsuarioDa(out idUsuarioDa)).Returns(true);
            provider.Setup(x => x.ResolveDocuarchiGroupIdAsync(123, "DA", default))
                .ReturnsAsync((int?)null);
            provider.Setup(x => x.ResolveDocuarchiGabineteDeletePermissionAsync(123, null, "GAB1", "DA", default))
                .ReturnsAsync(new StorageGabineteDeletePermission
                {
                    HasRow = true,
                    EliminarRegistro = true,
                    Source = "USER"
                });

            var rule = new DeleteDocuarchiGabinetePermissionRule(provider.Object);
            var result = await rule.EvaluateAsync(new StorageDeleteRestrictionContext
            {
                IdAlmacen = 1,
                NombreGabinete = "GAB1",
                SourceModule = DeleteSourceModuleCatalog.DaConsultaLibre,
                UsuarioId = 99,
                DefaultDbAlias = "DA",
                RequestId = "req-1"
            });

            Assert.True(result.CanDelete);
        }

        [Fact]
        public async Task ShouldBlock_WhenNoPermissionRowsExist()
        {
            var provider = new Mock<IStorageDeleteRestrictionDataProvider>();
            var idUsuarioDa = 123L;
            provider.Setup(x => x.TryGetIdUsuarioDa(out idUsuarioDa)).Returns(true);
            provider.Setup(x => x.ResolveDocuarchiGroupIdAsync(123, "DA", default))
                .ReturnsAsync((int?)null);
            provider.Setup(x => x.ResolveDocuarchiGabineteDeletePermissionAsync(123, null, "GAB1", "DA", default))
                .ReturnsAsync(new StorageGabineteDeletePermission
                {
                    HasRow = false,
                    Source = "NONE"
                });

            var rule = new DeleteDocuarchiGabinetePermissionRule(provider.Object);
            var result = await rule.EvaluateAsync(new StorageDeleteRestrictionContext
            {
                IdAlmacen = 1,
                NombreGabinete = "GAB1",
                SourceModule = DeleteSourceModuleCatalog.DaConsultaLibre,
                UsuarioId = 99,
                DefaultDbAlias = "DA",
                RequestId = "req-1"
            });

            Assert.False(result.CanDelete);
            Assert.Contains(result.Errors, e => e.Code == "DELETE_FORBIDDEN_OWNER");
        }
    }
}
