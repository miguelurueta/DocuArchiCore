using Microsoft.Extensions.Logging;
using MiApp.Models.Models.GestorDocumental.EliminarDocumento;
using MiApp.Repository.Repositorio.GestorDocumental.EliminarDocumento;
using MiApp.Services.Service.GestorDocumental.EliminarDocumento.Restriction;
using Moq;
using Xunit;

namespace TramiteDiasVencimiento.Tests
{
    public sealed class WorkflowDeleteRelationResolverTests
    {
        [Fact]
        public async Task ResolveAsync_ShouldReturnNoTask_WhenLatestLogHasNoWorkflowTask()
        {
            var repository = new Mock<IWorkflowDeleteRelationRepository>(MockBehavior.Strict);
            var resolver = BuildResolver(repository.Object);

            var state = await resolver.ResolveAsync(BuildContext(DeleteSourceModuleCatalog.GdProduccion), null);

            Assert.False(state.HasWorkflowTaskHint);
            repository.VerifyNoOtherCalls();
        }

        [Fact]
        public async Task ResolveAsync_ShouldPrepareReplacementUpdate_WhenPrincipalHasReplacementAndSourceIsWorkflow()
        {
            var repository = new Mock<IWorkflowDeleteRelationRepository>();
            repository.Setup(x => x.ResolveRelationAsync(99, "GAB1", 77, 2, "WF", "DA"))
                .ReturnsAsync(new WorkflowDeleteRelationState
                {
                    HasWorkflowTaskHint = true,
                    HasRelationRow = true,
                    IdTareaWorkflow = 77,
                    IdRutaWorkflow = 2,
                    NombreRuta = "RUTA1",
                    IdImagen = 99,
                    IsPrincipalDocument = true,
                    HasReplacementCandidate = true,
                    ReplacementDocumentId = 100
                });

            var resolver = BuildResolver(repository.Object);

            var state = await resolver.ResolveAsync(
                BuildContext(DeleteSourceModuleCatalog.Workflow),
                new StorageDeleteLookupModel
                {
                    IdTareaWorkflow = 77,
                    IdRutaWorkflow = 2
                });

            Assert.True(state.RequiresReplacementUpdate);
            Assert.NotNull(state.ReplacementUpdate);
            Assert.Equal(100, state.ReplacementUpdate!.ReplacementDocumentId);
            Assert.Equal("WF", state.ReplacementUpdate.WorkflowDbAlias);
        }

        [Fact]
        public async Task ResolveAsync_ShouldNotPrepareReplacementUpdate_WhenSourceIsNotWorkflow()
        {
            var repository = new Mock<IWorkflowDeleteRelationRepository>();
            repository.Setup(x => x.ResolveRelationAsync(99, "GAB1", 77, 2, "WF", "DA"))
                .ReturnsAsync(new WorkflowDeleteRelationState
                {
                    HasWorkflowTaskHint = true,
                    HasRelationRow = true,
                    IdTareaWorkflow = 77,
                    IdRutaWorkflow = 2,
                    NombreRuta = "RUTA1",
                    IdImagen = 99,
                    IsPrincipalDocument = true,
                    HasReplacementCandidate = true,
                    ReplacementDocumentId = 100
                });

            var resolver = BuildResolver(repository.Object);

            var state = await resolver.ResolveAsync(
                BuildContext(DeleteSourceModuleCatalog.GdProduccion),
                new StorageDeleteLookupModel
                {
                    IdTareaWorkflow = 77,
                    IdRutaWorkflow = 2
                });

            Assert.False(state.RequiresReplacementUpdate);
            Assert.Null(state.ReplacementUpdate);
        }

        [Fact]
        public async Task ResolveAsync_ShouldReturnRuntimeInvalid_WhenWorkflowAliasMissing()
        {
            var repository = new Mock<IWorkflowDeleteRelationRepository>(MockBehavior.Strict);
            var resolver = BuildResolver(repository.Object);

            var state = await resolver.ResolveAsync(
                BuildContext(DeleteSourceModuleCatalog.Workflow, workflowDbAlias: string.Empty),
                new StorageDeleteLookupModel
                {
                    IdTareaWorkflow = 77,
                    IdRutaWorkflow = 2
                });

            Assert.True(state.IsRuntimeInvalid);
            Assert.Equal(77, state.IdTareaWorkflow);
            Assert.Equal(2, state.IdRutaWorkflow);
            Assert.Equal(
                "Claim defaulaliaswf requerido para resolver relación workflow de eliminación",
                state.RuntimeInvalidMessage);
            repository.VerifyNoOtherCalls();
        }

        [Fact]
        public async Task ResolveAsync_ShouldReturnRuntimeInvalid_WhenRepositoryRejectsIdentifier()
        {
            var repository = new Mock<IWorkflowDeleteRelationRepository>();
            repository.Setup(x => x.ResolveRelationAsync(99, "GAB1", 77, 2, "WF", "DA"))
                .ThrowsAsync(new ArgumentException("NombreRuta invalido"));

            var resolver = BuildResolver(repository.Object);

            var state = await resolver.ResolveAsync(
                BuildContext(DeleteSourceModuleCatalog.Workflow),
                new StorageDeleteLookupModel
                {
                    IdTareaWorkflow = 77,
                    IdRutaWorkflow = 2
                });

            Assert.True(state.IsRuntimeInvalid);
            Assert.Equal("NombreRuta invalido", state.RuntimeInvalidMessage);
        }

        [Fact]
        public async Task ResolveAsync_ShouldReturnRuntimeInvalid_WhenRepositoryThrowsTechnicalException()
        {
            var repository = new Mock<IWorkflowDeleteRelationRepository>();
            repository.Setup(x => x.ResolveRelationAsync(99, "GAB1", 77, 2, "WF", "DA"))
                .ThrowsAsync(new InvalidOperationException("Tabla dinamica workflow no disponible"));

            var resolver = BuildResolver(repository.Object);

            var state = await resolver.ResolveAsync(
                BuildContext(DeleteSourceModuleCatalog.Workflow),
                new StorageDeleteLookupModel
                {
                    IdTareaWorkflow = 77,
                    IdRutaWorkflow = 2
                });

            Assert.True(state.IsRuntimeInvalid);
            Assert.Equal(
                "No fue posible resolver la relación workflow funcional para eliminación",
                state.RuntimeInvalidMessage);
        }

        private static WorkflowDeleteRelationResolver BuildResolver(IWorkflowDeleteRelationRepository repository)
        {
            return new WorkflowDeleteRelationResolver(
                repository,
                Mock.Of<ILogger<WorkflowDeleteRelationResolver>>());
        }

        private static StorageDeleteRestrictionContext BuildContext(
            string sourceModule,
            string workflowDbAlias = "WF")
        {
            return new StorageDeleteRestrictionContext
            {
                IdAlmacen = 99,
                NombreGabinete = "GAB1",
                SourceModule = sourceModule,
                UsuarioId = 10,
                DefaultDbAlias = "DA",
                WorkflowDbAlias = workflowDbAlias,
                RequestId = "req-1"
            };
        }
    }
}
