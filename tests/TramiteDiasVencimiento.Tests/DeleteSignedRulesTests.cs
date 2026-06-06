using MiApp.Models.Models.GestorDocumental.EliminarDocumento;
using MiApp.Services.Service.GestorDocumental.EliminarDocumento.Restriction;
using MiApp.Services.Service.GestorDocumental.EliminarDocumento.Restriction.Policy;
using MiApp.Services.Service.GestorDocumental.EliminarDocumento.Restriction.Rules;
using Moq;
using Xunit;

namespace TramiteDiasVencimiento.Tests
{
    public class DeleteSignedRulesTests
    {
        [Fact]
        public async Task DeleteSignedDocumentRule_ShouldBlock_WhenSignedAndOverridePolicyDenies()
        {
            var policy = new Mock<IDeleteOverridePolicy>();
            policy.Setup(x => x.CanOverrideAsync(
                    "DELETE_SIGNED_DOCUMENT_BLOCKED",
                    It.IsAny<StorageDeleteRestrictionContext>(),
                    default))
                .ReturnsAsync(DeleteOverrideDecision.Deny(
                    "DELETE_SIGNED_DOCUMENT_BLOCKED",
                    DeleteSourceModuleCatalog.Docuarchi,
                    "permission_missing"));

            var rule = new DeleteSignedDocumentRule(policy.Object);
            var result = await rule.EvaluateAsync(new StorageDeleteRestrictionContext
            {
                SourceModule = DeleteSourceModuleCatalog.Docuarchi,
                RequestId = "req-1",
                Snapshot = new StorageDeleteSnapshot
                {
                    IdAlmacen = 1,
                    NombreGabinete = "GAB",
                    Disco = 1,
                    Carpeta = 1,
                    Paginas = 1,
                    IsSignedDocument = true
                }
            });

            Assert.False(result.CanDelete);
            Assert.Contains(result.Errors, e => e.Code == "DELETE_SIGNED_DOCUMENT_BLOCKED");
        }

        [Fact]
        public async Task DeleteSignedDocumentRule_ShouldAllow_WhenSignedAndOverridePolicyAllows()
        {
            var policy = new Mock<IDeleteOverridePolicy>();
            policy.Setup(x => x.CanOverrideAsync(
                    "DELETE_SIGNED_DOCUMENT_BLOCKED",
                    It.IsAny<StorageDeleteRestrictionContext>(),
                    default))
                .ReturnsAsync(DeleteOverrideDecision.Allow(
                    "DELETE_SIGNED_DOCUMENT_BLOCKED",
                    DeleteSourceModuleCatalog.Docuarchi,
                    DeletePermissionCode.FirmaMasterEliminaDocumento,
                    "permission_granted"));

            var rule = new DeleteSignedDocumentRule(policy.Object);
            var result = await rule.EvaluateAsync(new StorageDeleteRestrictionContext
            {
                SourceModule = DeleteSourceModuleCatalog.Docuarchi,
                RequestId = "req-1",
                Snapshot = new StorageDeleteSnapshot
                {
                    IdAlmacen = 1,
                    NombreGabinete = "GAB",
                    Disco = 1,
                    Carpeta = 1,
                    Paginas = 1,
                    IsSignedDocument = true
                }
            });

            Assert.True(result.CanDelete);
            Assert.Empty(result.Errors);
        }

        [Fact]
        public async Task DeleteSignedVersionsRule_ShouldBlock_WhenMultipleSignedVersionsAndOverridePolicyDenies()
        {
            var policy = new Mock<IDeleteOverridePolicy>();
            policy.Setup(x => x.CanOverrideAsync(
                    "DELETE_SIGNED_VERSIONS_BLOCKED",
                    It.IsAny<StorageDeleteRestrictionContext>(),
                    default))
                .ReturnsAsync(DeleteOverrideDecision.Deny(
                    "DELETE_SIGNED_VERSIONS_BLOCKED",
                    DeleteSourceModuleCatalog.Docuarchi,
                    "permission_missing"));

            var rule = new DeleteSignedVersionsRule(policy.Object);
            var result = await rule.EvaluateAsync(new StorageDeleteRestrictionContext
            {
                SourceModule = DeleteSourceModuleCatalog.Docuarchi,
                RequestId = "req-1",
                Snapshot = new StorageDeleteSnapshot
                {
                    IdAlmacen = 1,
                    NombreGabinete = "GAB",
                    Disco = 1,
                    Carpeta = 1,
                    Paginas = 1,
                    SignedVersionsCount = 2
                }
            });

            Assert.False(result.CanDelete);
            Assert.Contains(result.Errors, e => e.Code == "DELETE_SIGNED_VERSIONS_BLOCKED");
        }
    }
}
