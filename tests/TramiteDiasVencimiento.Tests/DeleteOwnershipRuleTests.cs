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
    }
}
