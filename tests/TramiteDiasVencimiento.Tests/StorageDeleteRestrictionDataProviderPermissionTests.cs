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

        private static StorageDeleteRestrictionDataProvider BuildProvider(ICurrentUserService currentUserService)
        {
            return new StorageDeleteRestrictionDataProvider(
                Mock.Of<IStorageDeleteLookupRepository>(),
                Mock.Of<IReemplazoPdfDocumentLocationRepository>(),
                Mock.Of<IFirmaElectronicaDocumentoService>(),
                currentUserService,
                Mock.Of<ILogger<StorageDeleteRestrictionDataProvider>>());
        }
    }
}
