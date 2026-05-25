using MiApp.Models.Models.GestorDocumental.EliminarDocumento;
using MiApp.Services.Service.GestorDocumental.EliminarDocumento.Restriction;
using MiApp.Services.Service.GestorDocumental.EliminarDocumento.Restriction.Rules;
using Moq;
using Xunit;

namespace TramiteDiasVencimiento.Tests
{
    public class DeleteSignedRulesTests
    {
        [Fact]
        public async Task DeleteSignedDocumentRule_ShouldBlock_WhenSignedAndNoMasterPermission()
        {
            var provider = new Mock<IStorageDeleteRestrictionDataProvider>();
            provider.Setup(x => x.HasMasterSignatureDeletePermission()).Returns(false);

            var rule = new DeleteSignedDocumentRule(provider.Object);
            var result = await rule.EvaluateAsync(new StorageDeleteRestrictionContext
            {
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
        public async Task DeleteSignedDocumentRule_ShouldAllow_WhenSignedAndMasterPermission()
        {
            var provider = new Mock<IStorageDeleteRestrictionDataProvider>();
            provider.Setup(x => x.HasMasterSignatureDeletePermission()).Returns(true);

            var rule = new DeleteSignedDocumentRule(provider.Object);
            var result = await rule.EvaluateAsync(new StorageDeleteRestrictionContext
            {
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
        public async Task DeleteSignedVersionsRule_ShouldBlock_WhenMultipleSignedVersionsAndNoMasterPermission()
        {
            var provider = new Mock<IStorageDeleteRestrictionDataProvider>();
            provider.Setup(x => x.HasMasterSignatureDeletePermission()).Returns(false);

            var rule = new DeleteSignedVersionsRule(provider.Object);
            var result = await rule.EvaluateAsync(new StorageDeleteRestrictionContext
            {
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
