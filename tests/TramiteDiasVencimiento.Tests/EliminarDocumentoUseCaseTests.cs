using MiApp.Models.Models.GestorDocumental.EliminarDocumento;
using MiApp.Services.Service.GestorDocumental.EliminarDocumento;
using MiApp.Services.Service.GestorDocumental.EliminarDocumento.Orchestrator;
using MiApp.Services.Service.GestorDocumental.EliminarDocumento.Restriction;
using Microsoft.Extensions.Logging;
using Moq;
using Xunit;
using MiApp.DTOs.DTOs.Errors;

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
            var useCase = BuildUseCase(pipeline, BuildOrchestratorSuccess());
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
            var useCase = BuildUseCase(pipeline, BuildOrchestratorSuccess());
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
        public async Task ShouldReturnSuccess_WhenRestrictionsAllowAndTransactionSucceeds()
        {
            var pipeline = BuildRealPipeline();
            var useCase = BuildUseCase(pipeline, BuildOrchestratorSuccess());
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

            Assert.True(result.success);
            Assert.Equal("success", result.meta?.Status);
            Assert.True(result.data?.Deleted);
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

            var useCase = BuildUseCase(pipeline.Object, BuildOrchestratorSuccess());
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
            Assert.Equal("req-1", result.meta?.RequestId);
            Assert.Equal("DELETE_NOT_FOUND", ((AppError)result.errors![0]).Code);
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

            var useCase = BuildUseCase(pipeline.Object, BuildOrchestratorSuccess());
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
            Assert.Equal("req-1", result.meta?.RequestId);
            Assert.Equal("DELETE_FORBIDDEN_OWNER", ((AppError)result.errors![0]).Code);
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

            var useCase = BuildUseCase(pipeline.Object, BuildOrchestratorSuccess());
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
            Assert.Equal("req-1", result.meta?.RequestId);
            Assert.Equal("DELETE_RADICADO_INVENTORY_BLOCKED", ((AppError)result.errors![0]).Code);
        }

        [Fact]
        public async Task ShouldReturnBusiness_WhenTransactionFailsWithConflictCode()
        {
            var pipeline = new Mock<IStorageDeleteRestrictionPipeline>();
            pipeline.Setup(x => x.EvaluateAsync(It.IsAny<StorageDeleteRestrictionContext>(), default))
                .ReturnsAsync(StorageDeleteRestrictionResult.Allow());

            var orchestrator = new Mock<IStorageDeleteOrchestrator>();
            orchestrator.Setup(x => x.ExecuteAsync(It.IsAny<StorageDeleteRestrictionContext>(), default))
                .ReturnsAsync(StorageDeleteTransactionResult.Fail("DELETE_ALREADY_REMOVED", "Documento ya eliminado"));

            var useCase = BuildUseCase(pipeline.Object, orchestrator.Object);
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
            Assert.Equal("DELETE_ALREADY_REMOVED", ((AppError)result.errors![0]).Code);
        }

        [Fact]
        public async Task ShouldReturnError_WhenTransactionFailsWithTechnicalCode()
        {
            var pipeline = new Mock<IStorageDeleteRestrictionPipeline>();
            pipeline.Setup(x => x.EvaluateAsync(It.IsAny<StorageDeleteRestrictionContext>(), default))
                .ReturnsAsync(StorageDeleteRestrictionResult.Allow());

            var orchestrator = new Mock<IStorageDeleteOrchestrator>();
            orchestrator.Setup(x => x.ExecuteAsync(It.IsAny<StorageDeleteRestrictionContext>(), default))
                .ReturnsAsync(StorageDeleteTransactionResult.Fail("DELETE_DB_MUTATION_FAILED", "Error DB"));

            var useCase = BuildUseCase(pipeline.Object, orchestrator.Object);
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
            Assert.Equal("error", result.meta?.Status);
            Assert.Equal("DELETE_DB_MUTATION_FAILED", ((AppError)result.errors![0]).Code);
        }

        [Fact]
        public async Task ShouldSanitizeTechnicalMessage_WhenTransactionErrorContainsPath()
        {
            var pipeline = new Mock<IStorageDeleteRestrictionPipeline>();
            pipeline.Setup(x => x.EvaluateAsync(It.IsAny<StorageDeleteRestrictionContext>(), default))
                .ReturnsAsync(StorageDeleteRestrictionResult.Allow());

            var orchestrator = new Mock<IStorageDeleteOrchestrator>();
            orchestrator.Setup(x => x.ExecuteAsync(It.IsAny<StorageDeleteRestrictionContext>(), default))
                .ReturnsAsync(StorageDeleteTransactionResult.Fail(
                    "DELETE_PHYSICAL_FAILED",
                    "Fallo en D:\\storage\\gab1\\DIG00000015.pdf durante delete"));

            var useCase = BuildUseCase(pipeline.Object, orchestrator.Object);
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
            Assert.Contains("[REDACTED_PATH]", result.message);
            Assert.DoesNotContain("D:\\storage\\gab1\\DIG00000015.pdf", result.message);
        }

        private static IStorageDeleteRestrictionPipeline BuildRealPipeline()
        {
            return new StorageDeleteRestrictionPipeline(
                [],
                Mock.Of<ILogger<StorageDeleteRestrictionPipeline>>());
        }

        private static EliminarDocumentoUseCase BuildUseCase(
            IStorageDeleteRestrictionPipeline? pipeline = null,
            IStorageDeleteOrchestrator? orchestrator = null)
        {
            pipeline ??= BuildRealPipeline();
            orchestrator ??= BuildOrchestratorSuccess();
            return new EliminarDocumentoUseCase(
                Mock.Of<ILogger<EliminarDocumentoUseCase>>(),
                pipeline,
                orchestrator);
        }

        private static IStorageDeleteOrchestrator BuildOrchestratorSuccess()
        {
            var orchestrator = new Mock<IStorageDeleteOrchestrator>();
            orchestrator.Setup(x => x.ExecuteAsync(It.IsAny<StorageDeleteRestrictionContext>(), default))
                .ReturnsAsync(StorageDeleteTransactionResult.Ok(new StorageDeleteMutationReport
                {
                    RequestId = "req-1",
                    IdAlmacen = 1,
                    NombreGabinete = "GAB1",
                    Disco = 1,
                    PaginasLiberadas = 1,
                    DbCommitSuccess = true,
                    ReadyForPhysicalPhase = true
                }));
            return orchestrator.Object;
        }
    }
}
