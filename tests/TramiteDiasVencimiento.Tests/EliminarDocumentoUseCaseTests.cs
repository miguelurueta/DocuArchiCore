using MiApp.Models.Models.GestorDocumental.EliminarDocumento;
using MiApp.Services.Service.GestorDocumental.EliminarDocumento;
using Microsoft.Extensions.Logging;
using Moq;
using Xunit;

namespace TramiteDiasVencimiento.Tests
{
    public class EliminarDocumentoUseCaseTests
    {
        [Fact]
        public async Task ShouldReturnValidation_WhenRequestIsNull()
        {
            var useCase = BuildUseCase();
            var result = await useCase.ExecuteAsync(null!);

            Assert.False(result.success);
            Assert.Equal("validation", result.meta?.Status);
        }

        [Fact]
        public async Task ShouldReturnValidation_WhenIdAlmacenIsInvalid()
        {
            var useCase = BuildUseCase();
            var result = await useCase.ExecuteAsync(new StorageDeleteRequest
            {
                IdAlmacen = 0,
                DefaultDbAlias = "DA",
                UsuarioId = 1,
                RequestId = "req-1",
                IpAddress = "127.0.0.1"
            });

            Assert.False(result.success);
            Assert.Equal("validation", result.meta?.Status);
        }

        [Fact]
        public async Task ShouldReturnValidation_WhenAliasIsMissing()
        {
            var useCase = BuildUseCase();
            var result = await useCase.ExecuteAsync(new StorageDeleteRequest
            {
                IdAlmacen = 15,
                DefaultDbAlias = string.Empty,
                UsuarioId = 1,
                RequestId = "req-1",
                IpAddress = "127.0.0.1"
            });

            Assert.False(result.success);
            Assert.Equal("validation", result.meta?.Status);
        }

        [Fact]
        public async Task ShouldReturnBusiness_WhenBoundaryIsValid()
        {
            var useCase = BuildUseCase();
            var result = await useCase.ExecuteAsync(new StorageDeleteRequest
            {
                IdAlmacen = 15,
                DefaultDbAlias = "DA",
                UsuarioId = 99,
                RequestId = "req-1",
                IpAddress = "127.0.0.1"
            });

            Assert.False(result.success);
            Assert.Equal("business", result.meta?.Status);
        }

        private static EliminarDocumentoUseCase BuildUseCase()
        {
            return new EliminarDocumentoUseCase(Mock.Of<ILogger<EliminarDocumentoUseCase>>());
        }
    }
}
