using Microsoft.Extensions.Logging;
using MiApp.Repository.Repositorio.GestorDocumental.Documentos.ReemplazoPdf;
using MiApp.Repository.Repositorio.GestorDocumental.EliminarDocumento;
using MiApp.Services.Service.GestorDocumental.Documentos.FirmaElectronica;
using MiApp.Services.Service.GestorDocumental.EliminarDocumento.Restriction;
using MiApp.Services.Service.Seguridad.Autorizacion.CurrentClaim;
using MiApp.Services.Service.Seguridad.Autorizacion.Permisos;
using Moq;
using Xunit;

namespace TramiteDiasVencimiento.Tests
{
    public class StorageDeleteRestrictionDataProviderPermissionTests
    {
        [Fact]
        public void HasMasterSignatureDeletePermission_ShouldReturnTrue_WhenUserHasFIRMasterEliminaDocumento()
        {
            var currentUser = new Mock<ICurrentUserService>();
            currentUser.Setup(x => x.HasPermission(DocuArchiPermissionsGD.FIR_MASTER_ELIMINA_DOCUMENTO))
                .Returns(true);

            var provider = BuildProvider(currentUser.Object);
            var result = provider.HasMasterSignatureDeletePermission();

            Assert.True(result);
            currentUser.Verify(x => x.HasPermission(DocuArchiPermissionsGD.FIR_MASTER_ELIMINA_DOCUMENTO), Times.Once);
            currentUser.Verify(x => x.HasPermission(DocuArchiPermissionsGD.FIR_MASTER_ELIMINA_REGISTRO), Times.Never);
        }

        [Fact]
        public void HasMasterSignatureDeletePermission_ShouldReturnFalse_WhenUserHasOnlyFIRMasterEliminaRegistro()
        {
            var currentUser = new Mock<ICurrentUserService>();
            currentUser.Setup(x => x.HasPermission(DocuArchiPermissionsGD.FIR_MASTER_ELIMINA_DOCUMENTO))
                .Returns(false);
            currentUser.Setup(x => x.HasPermission(DocuArchiPermissionsGD.FIR_MASTER_ELIMINA_REGISTRO))
                .Returns(true);

            var provider = BuildProvider(currentUser.Object);
            var result = provider.HasMasterSignatureDeletePermission();

            Assert.False(result);
            currentUser.Verify(x => x.HasPermission(DocuArchiPermissionsGD.FIR_MASTER_ELIMINA_DOCUMENTO), Times.Once);
            currentUser.Verify(x => x.HasPermission(DocuArchiPermissionsGD.FIR_MASTER_ELIMINA_REGISTRO), Times.Never);
        }

        [Fact]
        public async Task HasMasterDeleteByGabineteAsync_ShouldDelegateToLookupRepository()
        {
            var lookup = new Mock<IStorageDeleteLookupRepository>();
            lookup.Setup(x => x.HasMasterDeleteByGabineteAsync(5, "GAB1", "DA"))
                .ReturnsAsync(true);

            var provider = BuildProvider(
                currentUserService: Mock.Of<ICurrentUserService>(),
                lookupRepository: lookup.Object);

            var result = await provider.HasMasterDeleteByGabineteAsync(5, "GAB1", "DA");

            Assert.True(result);
            lookup.Verify(x => x.HasMasterDeleteByGabineteAsync(5, "GAB1", "DA"), Times.Once);
        }

        [Fact]
        public async Task GetInventarioIdByDocumentAsync_ShouldDelegateToLookupRepository()
        {
            var lookup = new Mock<IStorageDeleteLookupRepository>();
            lookup.Setup(x => x.GetInventarioIdByDocumentAsync("GAB1", 44, "DA"))
                .ReturnsAsync(778);

            var provider = BuildProvider(
                currentUserService: Mock.Of<ICurrentUserService>(),
                lookupRepository: lookup.Object);

            var result = await provider.GetInventarioIdByDocumentAsync("GAB1", 44, "DA");

            Assert.Equal(778, result);
            lookup.Verify(x => x.GetInventarioIdByDocumentAsync("GAB1", 44, "DA"), Times.Once);
        }

        [Fact]
        public async Task GetRadicadoByInventarioIdAsync_ShouldDelegateToLookupRepository()
        {
            var lookup = new Mock<IStorageDeleteLookupRepository>();
            lookup.Setup(x => x.GetRadicadoByInventarioIdAsync(778, "DA"))
                .ReturnsAsync("RAD-01");

            var provider = BuildProvider(
                currentUserService: Mock.Of<ICurrentUserService>(),
                lookupRepository: lookup.Object);

            var result = await provider.GetRadicadoByInventarioIdAsync(778, "DA");

            Assert.Equal("RAD-01", result);
            lookup.Verify(x => x.GetRadicadoByInventarioIdAsync(778, "DA"), Times.Once);
        }

        [Fact]
        public async Task GetGabineteOwnerByIdAsync_ShouldDelegateToLookupRepository()
        {
            var lookup = new Mock<IStorageDeleteLookupRepository>();
            lookup.Setup(x => x.GetGabineteOwnerByIdAsync("GAB1", 44, "DA"))
                .ReturnsAsync("USUARIO_OWNER");

            var provider = BuildProvider(
                currentUserService: Mock.Of<ICurrentUserService>(),
                lookupRepository: lookup.Object);

            var result = await provider.GetGabineteOwnerByIdAsync("GAB1", 44, "DA");

            Assert.Equal("USUARIO_OWNER", result);
            lookup.Verify(x => x.GetGabineteOwnerByIdAsync("GAB1", 44, "DA"), Times.Once);
        }

        [Fact]
        public void GetCurrentLogin_ShouldReturnLoginClaim()
        {
            var currentUser = new Mock<ICurrentUserService>();
            currentUser.Setup(x => x.GetClaimValue("login"))
                .Returns("usr1");

            var provider = BuildProvider(currentUser.Object);
            var login = provider.GetCurrentLogin();

            Assert.Equal("usr1", login);
            currentUser.Verify(x => x.GetClaimValue("login"), Times.Once);
        }

        private static StorageDeleteRestrictionDataProvider BuildProvider(
            ICurrentUserService currentUserService,
            IStorageDeleteLookupRepository? lookupRepository = null)
        {
            return new StorageDeleteRestrictionDataProvider(
                lookupRepository ?? Mock.Of<IStorageDeleteLookupRepository>(),
                Mock.Of<IReemplazoPdfDocumentLocationRepository>(),
                Mock.Of<IFirmaElectronicaDocumentoService>(),
                currentUserService,
                Mock.Of<ILogger<StorageDeleteRestrictionDataProvider>>());
        }
    }
}
