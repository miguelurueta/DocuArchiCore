using MiApp.Models.Models.GestorDocumental.EliminarDocumento;
using MiApp.Services.Service.GestorDocumental.EliminarDocumento.Restriction;
using MiApp.Services.Service.GestorDocumental.EliminarDocumento.Restriction.Rules;
using MiApp.Services.Service.Seguridad.Autorizacion.Permisos;
using Moq;
using Xunit;

namespace TramiteDiasVencimiento.Tests
{
    public class DeleteOwnershipRuleTests
    {
        [Fact]
        public async Task ShouldAllow_WhenSourceModuleIsGdProduccion_AndUserHasRequiredPermission()
        {
            var provider = new Mock<IStorageDeleteRestrictionDataProvider>();
            provider.Setup(x => x.HasPermission(DocuArchiPermissionsGD.GA_ELIMINA_DOCUMENTOS))
                .Returns(true);

            var rule = new DeleteOwnershipRule(provider.Object);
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
            Assert.Empty(result.Errors);
        }

        [Fact]
        public async Task ShouldBlock_WhenSourceModuleIsGdProduccion_AndUserLacksRequiredPermission()
        {
            var provider = new Mock<IStorageDeleteRestrictionDataProvider>();
            provider.Setup(x => x.HasPermission(DocuArchiPermissionsGD.GA_ELIMINA_DOCUMENTOS))
                .Returns(false);

            var rule = new DeleteOwnershipRule(provider.Object);
            var result = await rule.EvaluateAsync(new StorageDeleteRestrictionContext
            {
                IdAlmacen = 1,
                NombreGabinete = "GAB1",
                SourceModule = DeleteSourceModuleCatalog.GdProduccion,
                UsuarioId = 99,
                DefaultDbAlias = "DA",
                RequestId = "req-1"
            });

            Assert.False(result.CanDelete);
            Assert.Contains(result.Errors, e => e.Code == "DELETE_FORBIDDEN_OWNER");
        }

        [Fact]
        public async Task ShouldBlock_WhenSourceModuleIsInvalid()
        {
            var provider = new Mock<IStorageDeleteRestrictionDataProvider>();
            var rule = new DeleteOwnershipRule(provider.Object);

            var result = await rule.EvaluateAsync(new StorageDeleteRestrictionContext
            {
                IdAlmacen = 1,
                NombreGabinete = "GAB1",
                SourceModule = "INVALID",
                UsuarioId = 99,
                DefaultDbAlias = "DA",
                RequestId = "req-1"
            });

            Assert.False(result.CanDelete);
            Assert.Contains(result.Errors, e => e.Code == "DELETE_FORBIDDEN_OWNER");
        }

        [Fact]
        public async Task ShouldAllow_WhenSourceModuleIsWorkflow_AndUserHasMasterDelete()
        {
            var provider = new Mock<IStorageDeleteRestrictionDataProvider>();
            provider.Setup(x => x.HasMasterDeleteByGabineteAsync(99, "GAB1", "DA", default))
                .ReturnsAsync(true);

            var rule = new DeleteOwnershipRule(provider.Object);
            var result = await rule.EvaluateAsync(new StorageDeleteRestrictionContext
            {
                IdAlmacen = 1,
                NombreGabinete = "GAB1",
                SourceModule = DeleteSourceModuleCatalog.Workflow,
                UsuarioId = 99,
                DefaultDbAlias = "DA",
                RequestId = "req-1",
                Snapshot = new StorageDeleteSnapshot
                {
                    IdAlmacen = 1,
                    NombreGabinete = "GAB1",
                    Disco = 1,
                    Carpeta = 1,
                    Paginas = 1
                }
            });

            Assert.True(result.CanDelete);
        }

        [Fact]
        public async Task ShouldAllow_WhenSourceModuleIsWorkflow_AndOwnerMatchesLogin()
        {
            var provider = new Mock<IStorageDeleteRestrictionDataProvider>();
            provider.Setup(x => x.HasMasterDeleteByGabineteAsync(99, "GAB1", "DA", default))
                .ReturnsAsync(false);
            provider.Setup(x => x.GetCurrentLogin())
                .Returns("usuario1");
            provider.Setup(x => x.GetGabineteOwnerByIdAsync("GAB1", 1, "DA", default))
                .ReturnsAsync("USUARIO1");

            var rule = new DeleteOwnershipRule(provider.Object);
            var result = await rule.EvaluateAsync(new StorageDeleteRestrictionContext
            {
                IdAlmacen = 1,
                NombreGabinete = "GAB1",
                SourceModule = DeleteSourceModuleCatalog.Workflow,
                UsuarioId = 99,
                DefaultDbAlias = "DA",
                RequestId = "req-1",
                Snapshot = new StorageDeleteSnapshot
                {
                    IdAlmacen = 1,
                    NombreGabinete = "GAB1",
                    Disco = 1,
                    Carpeta = 1,
                    Paginas = 1
                }
            });

            Assert.True(result.CanDelete);
        }

        [Fact]
        public async Task ShouldBlock_WhenSourceModuleIsWorkflow_AndOwnerDiffersFromLogin()
        {
            var provider = new Mock<IStorageDeleteRestrictionDataProvider>();
            provider.Setup(x => x.HasMasterDeleteByGabineteAsync(99, "GAB1", "DA", default))
                .ReturnsAsync(false);
            provider.Setup(x => x.GetCurrentLogin())
                .Returns("usuario1");
            provider.Setup(x => x.GetGabineteOwnerByIdAsync("GAB1", 1, "DA", default))
                .ReturnsAsync("OTROUSUARIO");

            var rule = new DeleteOwnershipRule(provider.Object);
            var result = await rule.EvaluateAsync(new StorageDeleteRestrictionContext
            {
                IdAlmacen = 1,
                NombreGabinete = "GAB1",
                SourceModule = DeleteSourceModuleCatalog.Workflow,
                UsuarioId = 99,
                DefaultDbAlias = "DA",
                RequestId = "req-1",
                Snapshot = new StorageDeleteSnapshot
                {
                    IdAlmacen = 1,
                    NombreGabinete = "GAB1",
                    Disco = 1,
                    Carpeta = 1,
                    Paginas = 1
                }
            });

            Assert.False(result.CanDelete);
            Assert.Contains(result.Errors, e => e.Code == "DELETE_FORBIDDEN_OWNER");
        }

        [Fact]
        public async Task ShouldBlock_WhenSourceModuleIsWorkflow_AndWorkflowActive_AndOwnerDiffersFromLogin()
        {
            var provider = new Mock<IStorageDeleteRestrictionDataProvider>();
            provider.Setup(x => x.HasMasterDeleteByGabineteAsync(99, "GAB1", "DA", default))
                .ReturnsAsync(false);
            provider.Setup(x => x.GetCurrentLogin())
                .Returns("usuario1");
            provider.Setup(x => x.GetGabineteOwnerByIdAsync("GAB1", 1, "DA", default))
                .ReturnsAsync("OTROUSUARIO");

            var rule = new DeleteOwnershipRule(provider.Object);

            var result = await rule.EvaluateAsync(new StorageDeleteRestrictionContext
            {
                IdAlmacen = 1,
                NombreGabinete = "GAB1",
                SourceModule = DeleteSourceModuleCatalog.Workflow,
                UsuarioId = 99,
                DefaultDbAlias = "DA",
                RequestId = "req-1",
                Snapshot = new StorageDeleteSnapshot
                {
                    IdAlmacen = 1,
                    NombreGabinete = "GAB1",
                    Disco = 1,
                    Carpeta = 1,
                    Paginas = 1,
                    IdTareaWorkflow = 44
                }
            });

            Assert.False(result.CanDelete);
            Assert.Contains(result.Errors, e => e.Code == "DELETE_FORBIDDEN_OWNER");
            provider.Verify(x => x.HasMasterDeleteByGabineteAsync(99, "GAB1", "DA", default), Times.Once);
            provider.Verify(x => x.GetGabineteOwnerByIdAsync("GAB1", 1, "DA", default), Times.Once);
        }

        [Fact]
        public async Task ShouldAllow_WhenSourceModuleIsWorkflow_AndWorkflowActive_AndOwnerMatchesLogin()
        {
            var provider = new Mock<IStorageDeleteRestrictionDataProvider>();
            provider.Setup(x => x.HasMasterDeleteByGabineteAsync(99, "GAB1", "DA", default))
                .ReturnsAsync(false);
            provider.Setup(x => x.GetCurrentLogin())
                .Returns("usuario1");
            provider.Setup(x => x.GetGabineteOwnerByIdAsync("GAB1", 1, "DA", default))
                .ReturnsAsync("USUARIO1");

            var rule = new DeleteOwnershipRule(provider.Object);

            var result = await rule.EvaluateAsync(new StorageDeleteRestrictionContext
            {
                IdAlmacen = 1,
                NombreGabinete = "GAB1",
                SourceModule = DeleteSourceModuleCatalog.Workflow,
                UsuarioId = 99,
                DefaultDbAlias = "DA",
                RequestId = "req-1",
                Snapshot = new StorageDeleteSnapshot
                {
                    IdAlmacen = 1,
                    NombreGabinete = "GAB1",
                    Disco = 1,
                    Carpeta = 1,
                    Paginas = 1,
                    IdTareaWorkflow = 44
                }
            });

            Assert.True(result.CanDelete);
            Assert.Empty(result.Errors);
            provider.Verify(x => x.HasMasterDeleteByGabineteAsync(99, "GAB1", "DA", default), Times.Once);
            provider.Verify(x => x.GetGabineteOwnerByIdAsync("GAB1", 1, "DA", default), Times.Once);
        }

        [Fact]
        public async Task ShouldAllow_WhenSourceModuleIsDaConsultaLibre()
        {
            var provider = new Mock<IStorageDeleteRestrictionDataProvider>();
            var rule = new DeleteOwnershipRule(provider.Object);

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
    }
}
