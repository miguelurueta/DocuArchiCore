using System.Linq;
using MiApp.DTOs.DTOs.Errors;
using MiApp.Services.Service.GestorDocumental.AlmacenamientoDocumental.Errors;
using Xunit;

namespace TramiteDiasVencimiento.Tests
{
    public class StorageErrorCatalogTests
    {
        [Fact]
        public void Catalog_ShouldHaveUniqueCodesAndCompleteDescriptors()
        {
            var descriptors = StorageErrorCatalog.All.ToList();

            Assert.Equal(descriptors.Count, descriptors.Select(x => x.Code).Distinct().Count());
            Assert.All(descriptors, descriptor =>
            {
                Assert.True(
                    descriptor.Code.StartsWith("STO-") || descriptor.Code.StartsWith("CABIDX_"),
                    $"Unexpected storage error code prefix: {descriptor.Code}");
                Assert.False(string.IsNullOrWhiteSpace(descriptor.Type));
                Assert.False(string.IsNullOrWhiteSpace(descriptor.Phase));
                Assert.False(string.IsNullOrWhiteSpace(descriptor.TechnicalMessage));
                Assert.False(string.IsNullOrWhiteSpace(descriptor.UserMessage));
                Assert.False(string.IsNullOrWhiteSpace(descriptor.ProbableCause));
                Assert.False(string.IsNullOrWhiteSpace(descriptor.SuggestedAction));
                Assert.InRange(descriptor.HttpStatus, 400, 599);
                Assert.False(string.IsNullOrWhiteSpace(descriptor.MetaStatus));
            });
        }

        [Theory]
        [InlineData(StorageErrorCatalog.RequestNull)]
        [InlineData(StorageErrorCatalog.AliasRequired)]
        [InlineData(StorageErrorCatalog.UserUnresolved)]
        [InlineData(StorageErrorCatalog.FeatureDisabled)]
        [InlineData(StorageErrorCatalog.GabineteRequired)]
        [InlineData(StorageErrorCatalog.DocumentosRequired)]
        [InlineData(StorageErrorCatalog.RutaTemporalRequired)]
        [InlineData(StorageErrorCatalog.TemporaryFileNotFound)]
        [InlineData(StorageErrorCatalog.CampoObligatorio)]
        [InlineData(StorageErrorCatalog.CampoTipoInvalido)]
        [InlineData(StorageErrorCatalog.ExtensionNotAllowed)]
        [InlineData(StorageErrorCatalog.TrdRequired)]
        [InlineData(StorageErrorCatalog.ExpedienteRequired)]
        [InlineData(StorageErrorCatalog.TransactionFailed)]
        [InlineData(StorageErrorCatalog.FileSystemCopyFailed)]
        [InlineData(StorageErrorCatalog.XmlWriteFailed)]
        [InlineData(StorageErrorCatalog.CompensationPersisted)]
        [InlineData(StorageErrorCatalog.CompensationFailed)]
        [InlineData(StorageErrorCatalog.UnexpectedError)]
        public void Catalog_ShouldResolveMandatoryCode(string code)
        {
            var descriptor = StorageErrorCatalog.Resolve(code);

            Assert.Equal(code, descriptor.Code);
        }

        [Fact]
        public void ResponseFactory_ShouldBuildSafeAppResponses()
        {
            var response = StorageErrorResponseFactory.Build<object>(
                StorageErrorCatalog.TransactionFailed,
                "REQ-1",
                "storage",
                @"SELECT * FROM tabla WHERE password=abc D:\storage\file.pdf");

            Assert.False(response.success);
            Assert.Equal("error", response.meta?.Status);
            Assert.Equal("REQ-1", response.meta?.RequestId);
            Assert.NotNull(response.errors);
            var error = Assert.IsType<AppError>(Assert.Single(response.errors!));
            Assert.Equal(StorageErrorCatalog.TransactionFailed, error.Code);
            Assert.Equal(error.Message, error.UserMessage);
            Assert.DoesNotContain("SELECT", response.message);
            Assert.DoesNotContain(@"D:\storage", response.message);
            Assert.DoesNotContain("password=abc", response.message);
        }
    }
}
