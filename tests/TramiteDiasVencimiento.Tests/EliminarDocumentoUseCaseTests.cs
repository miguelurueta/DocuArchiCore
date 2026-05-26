using MiApp.Models.Models.GestorDocumental.EliminarDocumento;
using MiApp.Services.Service.GestorDocumental.EliminarDocumento;
using MiApp.Services.Service.GestorDocumental.EliminarDocumento.Restriction;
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
            var pipeline = BuildRealPipeline();
            var useCase = BuildUseCase(pipeline);
            var result = await useCase.ExecuteAsync(new StorageDeleteRequest
            {
                IdAlmacen = 0,
                NombreGabinete = "GAB1",
                SourceModule = "GD_PRODUCCION",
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
            var pipeline = BuildRealPipeline();
            var useCase = BuildUseCase(pipeline);
            var result = await useCase.ExecuteAsync(new StorageDeleteRequest
            {
                IdAlmacen = 15,
                NombreGabinete = "GAB1",
                SourceModule = "GD_PRODUCCION",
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
            var pipeline = BuildRealPipeline();
            var useCase = BuildUseCase(pipeline);
            var result = await useCase.ExecuteAsync(new StorageDeleteRequest
            {
                IdAlmacen = 15,
                NombreGabinete = "GAB1",
                SourceModule = "GD_PRODUCCION",
                DefaultDbAlias = "DA",
                UsuarioId = 99,
                RequestId = "req-1",
                IpAddress = "127.0.0.1"
            });

            Assert.False(result.success);
            Assert.Equal("business", result.meta?.Status);
        }

        [Fact]
        public async Task ShouldReturnNotFound_WhenRestrictionBlocksWithNotFound()
        {
            var pipeline = new Mock<IStorageDeleteRestrictionPipeline>();
            pipeline.Setup(x => x.EvaluateAsync(It.IsAny<StorageDeleteRestrictionContext>(), default))
                .ReturnsAsync(StorageDeleteRestrictionResult.Block(
                [
                    new StorageDeleteRestrictionError
                    {
                        Code = "DELETE_NOT_FOUND",
                        Message = "No existe"
                    }
                ]));

            var useCase = BuildUseCase(pipeline.Object);
            var result = await useCase.ExecuteAsync(new StorageDeleteRequest
            {
                IdAlmacen = 15,
                NombreGabinete = "GAB1",
                SourceModule = "GD_PRODUCCION",
                DefaultDbAlias = "DA",
                UsuarioId = 99,
                RequestId = "req-1",
                IpAddress = "127.0.0.1"
            });

            Assert.False(result.success);
            Assert.Equal("not_found", result.meta?.Status);
        }

        [Fact]
        public async Task ShouldReturnForbidden_WhenRestrictionBlocksWithForbidden()
        {
            var pipeline = new Mock<IStorageDeleteRestrictionPipeline>();
            pipeline.Setup(x => x.EvaluateAsync(It.IsAny<StorageDeleteRestrictionContext>(), default))
                .ReturnsAsync(StorageDeleteRestrictionResult.Block(
                [
                    new StorageDeleteRestrictionError
                    {
                        Code = "DELETE_FORBIDDEN_OWNER",
                        Message = "Sin permiso"
                    }
                ]));

            var useCase = BuildUseCase(pipeline.Object);
            var result = await useCase.ExecuteAsync(new StorageDeleteRequest
            {
                IdAlmacen = 15,
                NombreGabinete = "GAB1",
                SourceModule = "GD_PRODUCCION",
                DefaultDbAlias = "DA",
                UsuarioId = 99,
                RequestId = "req-1",
                IpAddress = "127.0.0.1"
            });

            Assert.False(result.success);
            Assert.Equal("forbidden", result.meta?.Status);
        }

        [Fact]
        public async Task ShouldReturnBusiness_WhenRestrictionBlocksWithRadicadoInventoryCode()
        {
            var pipeline = new Mock<IStorageDeleteRestrictionPipeline>();
            pipeline.Setup(x => x.EvaluateAsync(It.IsAny<StorageDeleteRestrictionContext>(), default))
                .ReturnsAsync(StorageDeleteRestrictionResult.Block(
                [
                    new StorageDeleteRestrictionError
                    {
                        Code = "DELETE_RADICADO_INVENTORY_BLOCKED",
                        Message = "Radicado detectado"
                    }
                ]));

            var useCase = BuildUseCase(pipeline.Object);
            var result = await useCase.ExecuteAsync(new StorageDeleteRequest
            {
                IdAlmacen = 15,
                NombreGabinete = "GAB1",
                SourceModule = "GD_PRODUCCION",
                DefaultDbAlias = "DA",
                UsuarioId = 99,
                RequestId = "req-1",
                IpAddress = "127.0.0.1"
            });

            Assert.False(result.success);
            Assert.Equal("business", result.meta?.Status);
        }

        private static IStorageDeleteRestrictionPipeline BuildRealPipeline()
        {
            return new StorageDeleteRestrictionPipeline(
                [],
                Mock.Of<ILogger<StorageDeleteRestrictionPipeline>>());
        }

        private static EliminarDocumentoUseCase BuildUseCase(IStorageDeleteRestrictionPipeline? pipeline = null)
        {
            pipeline ??= BuildRealPipeline();
            return new EliminarDocumentoUseCase(
                Mock.Of<ILogger<EliminarDocumentoUseCase>>(),
                pipeline);
        }
    }
}
