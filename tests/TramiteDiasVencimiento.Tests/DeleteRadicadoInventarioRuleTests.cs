using MiApp.Models.Models.GestorDocumental.EliminarDocumento;
using MiApp.Services.Service.GestorDocumental.EliminarDocumento.Restriction;
using MiApp.Services.Service.GestorDocumental.EliminarDocumento.Restriction.Policy;
using MiApp.Services.Service.GestorDocumental.EliminarDocumento.Restriction.Rules;
using Moq;
using Xunit;

namespace TramiteDiasVencimiento.Tests
{
    public class DeleteRadicadoInventarioRuleTests
    {
        [Fact]
        public async Task ShouldAllow_WhenSnapshotIsNull()
        {
            var provider = new Mock<IStorageDeleteRestrictionDataProvider>();
            var policy = new Mock<IDeleteOverridePolicy>();
            var rule = new DeleteRadicadoInventarioRule(provider.Object, policy.Object);

            var result = await rule.EvaluateAsync(new StorageDeleteRestrictionContext
            {
                IdAlmacen = 10,
                NombreGabinete = "GAB1",
                SourceModule = DeleteSourceModuleCatalog.GdProduccion,
                UsuarioId = 2,
                DefaultDbAlias = "DA",
                RequestId = "req-1",
                Snapshot = null
            });

            Assert.True(result.CanDelete);
        }

        [Fact]
        public async Task ShouldAllow_WhenWorkflowIsActive()
        {
            var provider = new Mock<IStorageDeleteRestrictionDataProvider>();
            var policy = new Mock<IDeleteOverridePolicy>();
            var rule = new DeleteRadicadoInventarioRule(provider.Object, policy.Object);

            var result = await rule.EvaluateAsync(new StorageDeleteRestrictionContext
            {
                IdAlmacen = 10,
                NombreGabinete = "GAB1",
                SourceModule = DeleteSourceModuleCatalog.GdProduccion,
                UsuarioId = 2,
                DefaultDbAlias = "DA",
                RequestId = "req-1",
                Snapshot = new StorageDeleteSnapshot
                {
                    IdAlmacen = 10,
                    NombreGabinete = "GAB1",
                    Disco = 1,
                    Carpeta = 1,
                    Paginas = 1,
                    IdTareaWorkflow = 50
                }
            });

            Assert.True(result.CanDelete);
            policy.Verify(x => x.CanOverrideAsync(It.IsAny<string>(), It.IsAny<StorageDeleteRestrictionContext>(), default), Times.Never);
        }

        [Fact]
        public async Task ShouldAllow_WhenOverridePolicyAllows()
        {
            var provider = new Mock<IStorageDeleteRestrictionDataProvider>();
            provider.Setup(x => x.GetInventarioIdByDocumentAsync("GAB1", 10, "DA", default))
                .ReturnsAsync(123);
            provider.Setup(x => x.GetRadicadoByInventarioIdAsync(123, "DA", default))
                .ReturnsAsync("2026-0001");

            var policy = new Mock<IDeleteOverridePolicy>();
            policy.Setup(x => x.CanOverrideAsync(
                    "DELETE_RADICADO_INVENTORY_BLOCKED",
                    It.IsAny<StorageDeleteRestrictionContext>(),
                    default))
                .ReturnsAsync(DeleteOverrideDecision.Allow(
                    "DELETE_RADICADO_INVENTORY_BLOCKED",
                    DeleteSourceModuleCatalog.GdProduccion,
                    DeletePermissionCode.MasterEliminarRegistro,
                    "permission_granted"));

            var rule = new DeleteRadicadoInventarioRule(provider.Object, policy.Object);
            var context = new StorageDeleteRestrictionContext
            {
                IdAlmacen = 10,
                NombreGabinete = "GAB1",
                SourceModule = DeleteSourceModuleCatalog.GdProduccion,
                UsuarioId = 2,
                DefaultDbAlias = "DA",
                RequestId = "req-1",
                Snapshot = new StorageDeleteSnapshot
                {
                    IdAlmacen = 10,
                    NombreGabinete = "GAB1",
                    Disco = 1,
                    Carpeta = 1,
                    Paginas = 1
                }
            };

            var result = await rule.EvaluateAsync(context);

            Assert.True(result.CanDelete);
            policy.Verify(x => x.CanOverrideAsync("DELETE_RADICADO_INVENTORY_BLOCKED", context, default), Times.Once);
        }

        [Fact]
        public async Task ShouldBlock_WhenInventarioHasRadicado_AndOverridePolicyDenies()
        {
            var provider = new Mock<IStorageDeleteRestrictionDataProvider>();
            provider.Setup(x => x.GetInventarioIdByDocumentAsync("GAB1", 10, "DA", default))
                .ReturnsAsync(123);
            provider.Setup(x => x.GetRadicadoByInventarioIdAsync(123, "DA", default))
                .ReturnsAsync("2026-0001");

            var policy = new Mock<IDeleteOverridePolicy>();
            policy.Setup(x => x.CanOverrideAsync(
                    "DELETE_RADICADO_INVENTORY_BLOCKED",
                    It.IsAny<StorageDeleteRestrictionContext>(),
                    default))
                .ReturnsAsync(DeleteOverrideDecision.Deny(
                    "DELETE_RADICADO_INVENTORY_BLOCKED",
                    DeleteSourceModuleCatalog.GdProduccion,
                    "permission_missing"));

            var rule = new DeleteRadicadoInventarioRule(provider.Object, policy.Object);
            var result = await rule.EvaluateAsync(new StorageDeleteRestrictionContext
            {
                IdAlmacen = 10,
                NombreGabinete = "GAB1",
                SourceModule = DeleteSourceModuleCatalog.GdProduccion,
                UsuarioId = 2,
                DefaultDbAlias = "DA",
                RequestId = "req-1",
                Snapshot = new StorageDeleteSnapshot
                {
                    IdAlmacen = 10,
                    NombreGabinete = "GAB1",
                    Disco = 1,
                    Carpeta = 1,
                    Paginas = 1
                }
            });

            Assert.False(result.CanDelete);
            Assert.Contains(result.Errors, e => e.Code == "DELETE_RADICADO_INVENTORY_BLOCKED");
        }

        [Fact]
        public async Task ShouldAllow_WhenNoInventario_AndNoMasterDelete()
        {
            var provider = new Mock<IStorageDeleteRestrictionDataProvider>();
            provider.Setup(x => x.GetInventarioIdByDocumentAsync("GAB1", 10, "DA", default))
                .ReturnsAsync((long?)null);
            var policy = new Mock<IDeleteOverridePolicy>();

            var rule = new DeleteRadicadoInventarioRule(provider.Object, policy.Object);
            var result = await rule.EvaluateAsync(new StorageDeleteRestrictionContext
            {
                IdAlmacen = 10,
                NombreGabinete = "GAB1",
                SourceModule = DeleteSourceModuleCatalog.GdProduccion,
                UsuarioId = 2,
                DefaultDbAlias = "DA",
                RequestId = "req-1",
                Snapshot = new StorageDeleteSnapshot
                {
                    IdAlmacen = 10,
                    NombreGabinete = "GAB1",
                    Disco = 1,
                    Carpeta = 1,
                    Paginas = 1
                }
            });

            Assert.True(result.CanDelete);
            policy.Verify(x => x.CanOverrideAsync(It.IsAny<string>(), It.IsAny<StorageDeleteRestrictionContext>(), default), Times.Never);
        }
    }
}
