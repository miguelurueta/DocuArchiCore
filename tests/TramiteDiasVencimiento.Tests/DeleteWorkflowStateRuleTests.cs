using MiApp.Models.Models.GestorDocumental.EliminarDocumento;
using MiApp.Services.Service.GestorDocumental.EliminarDocumento.Restriction;
using MiApp.Services.Service.GestorDocumental.EliminarDocumento.Restriction.Rules;
using Moq;
using Xunit;

namespace TramiteDiasVencimiento.Tests
{
    public sealed class DeleteWorkflowStateRuleTests
    {
        [Fact]
        public async Task ShouldAllow_WhenWorkflowTaskOnlyComesFromHistoricalLog()
        {
            var dataProvider = new Mock<IStorageDeleteRestrictionDataProvider>(MockBehavior.Strict);
            var rule = new DeleteWorkflowStateRule(dataProvider.Object);

            var result = await rule.EvaluateAsync(new StorageDeleteRestrictionContext
            {
                Snapshot = new StorageDeleteSnapshot
                {
                    IdAlmacen = 10,
                    NombreGabinete = "GAB1",
                    Disco = 1,
                    Carpeta = 1,
                    Paginas = 1,
                    IdTareaWorkflow = 77,
                    WorkflowRelationState = new WorkflowDeleteRelationState
                    {
                        HasWorkflowTaskHint = true,
                        IdTareaWorkflow = 77,
                        HasRelationRow = false
                    }
                }
            });

            Assert.True(result.CanDelete);
            Assert.Empty(result.Errors);
            dataProvider.VerifyNoOtherCalls();
        }

        [Fact]
        public async Task ShouldBlock_WhenPrincipalWorkflowDocumentHasNoReplacement()
        {
            var rule = new DeleteWorkflowStateRule(Mock.Of<IStorageDeleteRestrictionDataProvider>());

            var result = await rule.EvaluateAsync(new StorageDeleteRestrictionContext
            {
                Snapshot = new StorageDeleteSnapshot
                {
                    IdAlmacen = 10,
                    NombreGabinete = "GAB1",
                    Disco = 1,
                    Carpeta = 1,
                    Paginas = 1,
                    IdTareaWorkflow = 77,
                    WorkflowRelationState = new WorkflowDeleteRelationState
                    {
                        HasWorkflowTaskHint = true,
                        HasRelationRow = true,
                        IsPrincipalDocument = true,
                        HasReplacementCandidate = false,
                        IdTareaWorkflow = 77,
                        IdImagen = 10
                    }
                }
            });

            Assert.False(result.CanDelete);
            Assert.Contains(result.Errors, e => e.Code == "DELETE_WORKFLOW_BLOCKED");
        }

        [Fact]
        public async Task ShouldBlock_WhenPrincipalWorkflowDocumentIsDeletedOutsideWorkflow()
        {
            var dataProvider = new Mock<IStorageDeleteRestrictionDataProvider>();
            dataProvider.Setup(x => x.HasMasterDeleteByGabineteAsync(141, "GAB1", "DA", default))
                .ReturnsAsync(false);
            var rule = new DeleteWorkflowStateRule(dataProvider.Object);

            var result = await rule.EvaluateAsync(new StorageDeleteRestrictionContext
            {
                SourceModule = DeleteSourceModuleCatalog.GdProduccion,
                UsuarioId = 141,
                DefaultDbAlias = "DA",
                Snapshot = new StorageDeleteSnapshot
                {
                    IdAlmacen = 10,
                    NombreGabinete = "GAB1",
                    Disco = 1,
                    Carpeta = 1,
                    Paginas = 1,
                    WorkflowRelationState = new WorkflowDeleteRelationState
                    {
                        HasWorkflowTaskHint = true,
                        HasRelationRow = true,
                        IsPrincipalDocument = true,
                        HasReplacementCandidate = true,
                        ReplacementDocumentId = 11
                    }
                }
            });

            Assert.False(result.CanDelete);
            Assert.Contains(result.Errors, e =>
                e.Code == "DELETE_WORKFLOW_BLOCKED" &&
                e.Field == "sourceModule");
        }

        [Fact]
        public async Task ShouldBlock_WhenNonPrincipalWorkflowRelationIsDeletedOutsideWorkflow()
        {
            var dataProvider = new Mock<IStorageDeleteRestrictionDataProvider>();
            dataProvider.Setup(x => x.HasMasterDeleteByGabineteAsync(141, "GAB1", "DA", default))
                .ReturnsAsync(false);
            var rule = new DeleteWorkflowStateRule(dataProvider.Object);

            var result = await rule.EvaluateAsync(new StorageDeleteRestrictionContext
            {
                SourceModule = DeleteSourceModuleCatalog.DaConsultaLibre,
                UsuarioId = 141,
                DefaultDbAlias = "DA",
                Snapshot = new StorageDeleteSnapshot
                {
                    IdAlmacen = 10,
                    NombreGabinete = "GAB1",
                    Disco = 1,
                    Carpeta = 1,
                    Paginas = 1,
                    WorkflowRelationState = new WorkflowDeleteRelationState
                    {
                        HasWorkflowTaskHint = true,
                        HasRelationRow = true,
                        IsPrincipalDocument = false,
                        IdTareaWorkflow = 77,
                        IdImagen = 11
                    }
                }
            });

            Assert.False(result.CanDelete);
            Assert.Contains(result.Errors, e =>
                e.Code == "DELETE_WORKFLOW_BLOCKED" &&
                e.Message.Contains("relacionado a workflow"));
        }

        [Fact]
        public async Task ShouldAllow_WhenWorkflowRelationIsDeletedOutsideWorkflowByMaster()
        {
            var dataProvider = new Mock<IStorageDeleteRestrictionDataProvider>();
            dataProvider.Setup(x => x.HasMasterDeleteByGabineteAsync(141, "GAB1", "DA", default))
                .ReturnsAsync(true);
            var rule = new DeleteWorkflowStateRule(dataProvider.Object);

            var result = await rule.EvaluateAsync(new StorageDeleteRestrictionContext
            {
                SourceModule = DeleteSourceModuleCatalog.GdProduccion,
                UsuarioId = 141,
                DefaultDbAlias = "DA",
                Snapshot = new StorageDeleteSnapshot
                {
                    IdAlmacen = 10,
                    NombreGabinete = "GAB1",
                    Disco = 1,
                    Carpeta = 1,
                    Paginas = 1,
                    WorkflowRelationState = new WorkflowDeleteRelationState
                    {
                        HasWorkflowTaskHint = true,
                        HasRelationRow = true,
                        IsPrincipalDocument = false,
                        IdTareaWorkflow = 77,
                        IdImagen = 11
                    }
                }
            });

            Assert.True(result.CanDelete);
            Assert.Empty(result.Errors);
        }

        [Fact]
        public async Task ShouldAllow_WhenPrincipalWorkflowDocumentHasReplacementAndSourceIsWorkflow()
        {
            var dataProvider = new Mock<IStorageDeleteRestrictionDataProvider>(MockBehavior.Strict);
            var rule = new DeleteWorkflowStateRule(dataProvider.Object);

            var result = await rule.EvaluateAsync(new StorageDeleteRestrictionContext
            {
                SourceModule = DeleteSourceModuleCatalog.Workflow,
                Snapshot = new StorageDeleteSnapshot
                {
                    IdAlmacen = 10,
                    NombreGabinete = "GAB1",
                    Disco = 1,
                    Carpeta = 1,
                    Paginas = 1,
                    WorkflowRelationState = new WorkflowDeleteRelationState
                    {
                        HasWorkflowTaskHint = true,
                        HasRelationRow = true,
                        IsPrincipalDocument = true,
                        HasReplacementCandidate = true,
                        ReplacementDocumentId = 11
                    }
                }
            });

            Assert.True(result.CanDelete);
            Assert.Empty(result.Errors);
            dataProvider.VerifyNoOtherCalls();
        }

        [Fact]
        public async Task ShouldBlockWithRuntimeInvalid_WhenWorkflowRelationIsInvalid()
        {
            var dataProvider = new Mock<IStorageDeleteRestrictionDataProvider>(MockBehavior.Strict);
            var rule = new DeleteWorkflowStateRule(dataProvider.Object);

            var result = await rule.EvaluateAsync(new StorageDeleteRestrictionContext
            {
                SourceModule = DeleteSourceModuleCatalog.Workflow,
                Snapshot = new StorageDeleteSnapshot
                {
                    IdAlmacen = 10,
                    NombreGabinete = "GAB1",
                    Disco = 1,
                    Carpeta = 1,
                    Paginas = 1,
                    WorkflowRelationState = WorkflowDeleteRelationState.RuntimeInvalid(
                        77,
                        2,
                        "NombreRuta invalido")
                }
            });

            Assert.False(result.CanDelete);
            Assert.Contains(result.Errors, e => e.Code == "DELETE_RUNTIME_INVALID");
            dataProvider.VerifyNoOtherCalls();
        }
    }
}
