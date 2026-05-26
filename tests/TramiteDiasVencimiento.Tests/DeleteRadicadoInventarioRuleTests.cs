using MiApp.Models.Models.GestorDocumental.EliminarDocumento;
using MiApp.Services.Service.GestorDocumental.EliminarDocumento.Restriction;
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
            var rule = new DeleteRadicadoInventarioRule(provider.Object);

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
            var rule = new DeleteRadicadoInventarioRule(provider.Object);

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
            provider.Verify(x => x.HasMasterDeleteByGabineteAsync(It.IsAny<long>(), It.IsAny<string>(), It.IsAny<string>(), default), Times.Never);
        }

        [Fact]
        public async Task ShouldAllow_WhenUserHasMasterDelete()
        {
            var provider = new Mock<IStorageDeleteRestrictionDataProvider>();
            provider.Setup(x => x.HasMasterDeleteByGabineteAsync(2, "GAB1", "DA", default))
                .ReturnsAsync(true);

            var rule = new DeleteRadicadoInventarioRule(provider.Object);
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
        }

        [Fact]
        public async Task ShouldBlock_WhenInventarioHasRadicado_AndNoMasterDelete()
        {
            var provider = new Mock<IStorageDeleteRestrictionDataProvider>();
            provider.Setup(x => x.HasMasterDeleteByGabineteAsync(2, "GAB1", "DA", default))
                .ReturnsAsync(false);
            provider.Setup(x => x.GetInventarioIdByDocumentAsync("GAB1", 10, "DA", default))
                .ReturnsAsync(123);
            provider.Setup(x => x.GetRadicadoByInventarioIdAsync(123, "DA", default))
                .ReturnsAsync("2026-0001");

            var rule = new DeleteRadicadoInventarioRule(provider.Object);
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
            provider.Setup(x => x.HasMasterDeleteByGabineteAsync(2, "GAB1", "DA", default))
                .ReturnsAsync(false);
            provider.Setup(x => x.GetInventarioIdByDocumentAsync("GAB1", 10, "DA", default))
                .ReturnsAsync((long?)null);

            var rule = new DeleteRadicadoInventarioRule(provider.Object);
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
        }
    }
}
