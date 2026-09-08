using System.Linq;
using MiApp.DTOs.DTOs.Errors;
using MiApp.Services.Service.GestorDocumental.AlmacenamientoDocumental.Errors;
using Xunit;

namespace TramiteDiasVencimiento.Tests
{
    public sealed class StorageAnexoRespuestaErrorTests
    {
        private static readonly string[] RequiredCodes =
        [
            StorageAnexoRespuestaErrorCatalog.Invalid,
            StorageAnexoRespuestaErrorCatalog.NotFound,
            StorageAnexoRespuestaErrorCatalog.Inactive,
            StorageAnexoRespuestaErrorCatalog.Duplicated,
            StorageAnexoRespuestaErrorCatalog.InsertFailed,
            StorageAnexoRespuestaErrorCatalog.FkInvalid,
            StorageAnexoRespuestaErrorCatalog.TransactionFailed,
            StorageAnexoRespuestaErrorCatalog.Unexpected
        ];

        [Fact]
        public void Catalog_ShouldExposeAllRequiredCodes()
        {
            var codes = StorageAnexoRespuestaErrorCatalog.All.Select(x => x.Code).ToArray();

            Assert.All(RequiredCodes, code => Assert.Contains(code, codes));
            Assert.Equal(codes.Length, codes.Distinct().Count());
        }

        [Theory]
        [InlineData(StorageAnexoRespuestaErrorCatalog.Invalid, 400, "validation")]
        [InlineData(StorageAnexoRespuestaErrorCatalog.NotFound, 404, "business")]
        [InlineData(StorageAnexoRespuestaErrorCatalog.Inactive, 409, "business")]
        [InlineData(StorageAnexoRespuestaErrorCatalog.Duplicated, 409, "business")]
        [InlineData(StorageAnexoRespuestaErrorCatalog.InsertFailed, 500, "error")]
        [InlineData(StorageAnexoRespuestaErrorCatalog.FkInvalid, 409, "business")]
        [InlineData(StorageAnexoRespuestaErrorCatalog.TransactionFailed, 500, "error")]
        [InlineData(StorageAnexoRespuestaErrorCatalog.Unexpected, 500, "error")]
        public void Factory_ShouldResolveHttpAndMetaStatus(string code, int expectedHttp, string expectedMetaStatus)
        {
            var factory = new StorageAnexoRespuestaErrorFactory();

            var response = factory.Build<object>(code, "req-250", technicalDetail: "SELECT * FROM t WHERE password=secret");

            Assert.Equal(expectedHttp, factory.ResolveHttpStatus(code));
            Assert.False(response.success);
            Assert.Equal(expectedMetaStatus, response.meta?.Status);
            Assert.Equal("req-250", response.meta?.RequestId);
            Assert.DoesNotContain("SELECT", response.message);
            Assert.DoesNotContain("password=secret", response.message);
            var error = Assert.IsType<AppError>(Assert.Single(response.errors!));
            Assert.Equal(code, error.Code);
            Assert.Equal("anexoRespuesta", error.Field);
            Assert.False(string.IsNullOrWhiteSpace(error.UserMessage));
        }

        [Fact]
        public void Catalog_ShouldResolveUnknownCodeToUnexpected()
        {
            var descriptor = StorageAnexoRespuestaErrorCatalog.Resolve("UNKNOWN");

            Assert.Equal(StorageAnexoRespuestaErrorCatalog.Unexpected, descriptor.Code);
        }

        [Fact]
        public void Factory_ShouldNotDuplicateTechnicalMessage_WhenDetailAlreadyContainsIt()
        {
            var factory = new StorageAnexoRespuestaErrorFactory();
            var technicalMessage = StorageAnexoRespuestaErrorCatalog
                .Resolve(StorageAnexoRespuestaErrorCatalog.Inactive)
                .TechnicalMessage;

            var response = factory.Build<object>(
                StorageAnexoRespuestaErrorCatalog.Inactive,
                "documental-1",
                technicalDetail: $"{technicalMessage}: La respuesta asociada esta inactiva o anulada. Verifica que la respuesta este activa antes de adjuntar documentos.");

            Assert.Equal(
                $"{technicalMessage}: La respuesta asociada esta inactiva o anulada. Verifica que la respuesta este activa antes de adjuntar documentos.",
                response.message);
            Assert.Equal("documental-1", response.meta?.RequestId);
            var error = Assert.IsType<AppError>(Assert.Single(response.errors!));
            Assert.Equal(StorageAnexoRespuestaErrorCatalog.Inactive, error.Code);
        }
    }
}
