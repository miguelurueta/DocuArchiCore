using MiApp.DTOs.DTOs.Errors;
using MiApp.Models.Models.GestorDocumental.EliminarDocumento;
using MiApp.Services.Service.GestorDocumental.EliminarDocumento.Errors;
using Xunit;

namespace TramiteDiasVencimiento.Tests
{
    public class DeleteErrorResponseFactoryTests
    {
        [Fact]
        public void Build_ShouldPreserveSafeSourceMessageInAppErrorMessage()
        {
            var response = DeleteErrorResponseFactory.Build<StorageDeleteResult>(
                DeleteErrorCatalog.DbMutationFailed,
                "req-safe",
                "db",
                "Indice funcional inconsistente");

            var error = Assert.IsType<AppError>(response.errors![0]);
            Assert.Equal("Indice funcional inconsistente", error.Message);
            Assert.NotEqual(error.Message, error.UserMessage);
            Assert.Equal("No fue posible completar la eliminacion documental", error.UserMessage);
        }

        [Theory]
        [InlineData("Fallo en D:\\storage\\gab1\\DIG00000015.pdf", "D:\\storage\\gab1\\DIG00000015.pdf")]
        [InlineData("Fallo en /var/storage/gab1/DIG00000015.pdf", "/var/storage/gab1/DIG00000015.pdf")]
        [InlineData("Fallo en \\\\server\\share\\gab1\\DIG00000015.pdf", "\\\\server\\share\\gab1\\DIG00000015.pdf")]
        [InlineData("SELECT * FROM documentos WHERE password='abc'", "password='abc'")]
        [InlineData("authorization=Bearer abc.def.ghi", "abc.def.ghi")]
        public void Build_ShouldSanitizeSensitiveSourceMessage(string sourceMessage, string sensitiveValue)
        {
            var response = DeleteErrorResponseFactory.Build<StorageDeleteResult>(
                DeleteErrorCatalog.PhysicalFailed,
                "req-sensitive",
                "filesystem",
                sourceMessage);

            var error = Assert.IsType<AppError>(response.errors![0]);
            Assert.DoesNotContain(sensitiveValue, error.Message);
            Assert.DoesNotContain(sensitiveValue, response.message);
            Assert.Equal("No fue posible eliminar fisicamente el documento", error.UserMessage);
        }

        [Fact]
        public void Build_ShouldFallbackSafelyForUnknownCode()
        {
            var response = DeleteErrorResponseFactory.Build<StorageDeleteResult>(
                "UNKNOWN_DELETE_CODE",
                string.Empty,
                "delete",
                null);

            var error = Assert.IsType<AppError>(response.errors![0]);
            Assert.False(response.success);
            Assert.Equal(DeleteErrorCatalog.Unexpected, error.Code);
            Assert.False(string.IsNullOrWhiteSpace(response.meta?.RequestId));
        }

        [Fact]
        public void BuildFromRestriction_ShouldPreserveRestrictionContract()
        {
            var restriction = StorageDeleteRestrictionResult.Block(
            [
                new StorageDeleteRestrictionError
                {
                    Code = DeleteErrorCatalog.ForbiddenOwner,
                    Field = "usuarioid",
                    Message = "Usuario no propietario"
                }
            ]);

            var response = DeleteErrorResponseFactory.BuildFromRestriction<StorageDeleteResult>(
                restriction,
                "req-restriction");

            var error = Assert.IsType<AppError>(response.errors![0]);
            Assert.False(response.success);
            Assert.Equal("forbidden", response.meta?.Status);
            Assert.Equal(DeleteErrorCatalog.ForbiddenOwner, error.Code);
            Assert.Equal("Usuario no propietario", error.Message);
            Assert.Equal("No tiene permisos para eliminar este documento", error.UserMessage);
        }

        [Fact]
        public void BuildFromTransaction_ShouldPreserveTransactionCodeAndMessage()
        {
            var transaction = StorageDeleteTransactionResult.Fail(
                DeleteErrorCatalog.DbConcurrencyConflict,
                "Filas afectadas inesperadas");

            var response = DeleteErrorResponseFactory.BuildFromTransaction<StorageDeleteResult>(
                transaction,
                "req-transaction");

            var error = Assert.IsType<AppError>(response.errors![0]);
            Assert.False(response.success);
            Assert.Equal("business", response.meta?.Status);
            Assert.Equal(DeleteErrorCatalog.DbConcurrencyConflict, error.Code);
            Assert.Equal("Filas afectadas inesperadas", error.Message);
            Assert.Equal("No fue posible completar la eliminacion por concurrencia", error.UserMessage);
        }

        [Fact]
        public void DeleteErrorNormalization_ShouldNotReferenceAspNetCoreHttpOrMvc()
        {
            var errorsPath = Path.GetFullPath(Path.Combine(
                AppContext.BaseDirectory,
                "..",
                "..",
                "..",
                "..",
                "..",
                "..",
                "MiApp.Services",
                "Service",
                "GestorDocumental",
                "EliminarDocumento",
                "Errors"));

            var source = string.Join(
                Environment.NewLine,
                Directory.EnumerateFiles(errorsPath, "*.cs").Select(File.ReadAllText));

            Assert.DoesNotContain("using Microsoft.AspNetCore.Http", source);
            Assert.DoesNotContain("using Microsoft.AspNetCore.Mvc", source);
            Assert.DoesNotContain("StatusCodes.", source);
        }
    }
}
