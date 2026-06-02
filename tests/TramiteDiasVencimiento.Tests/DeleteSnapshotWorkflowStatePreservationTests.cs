using MiApp.Models.Models.GestorDocumental.EliminarDocumento;
using MiApp.Services.Service.GestorDocumental.EliminarDocumento.Restriction;
using MiApp.Services.Service.GestorDocumental.EliminarDocumento.Restriction.Rules;
using Moq;
using Xunit;

namespace TramiteDiasVencimiento.Tests
{
    public sealed class DeleteSnapshotWorkflowStatePreservationTests
    {
        [Fact]
        public async Task SharedDocumentRule_ShouldPreserveWorkflowState_WhenMergingSnapshot()
        {
            var dataProvider = new Mock<IStorageDeleteRestrictionDataProvider>();
            dataProvider
                .Setup(x => x.ResolveSharedDocumentStateAsync(10, "GAB1", "DA", It.IsAny<CancellationToken>()))
                .ReturnsAsync(StorageSharedDocumentRestrictionState.Empty());

            var context = BuildContext();
            var sharedRule = new DeleteSharedDocumentRule(dataProvider.Object);
            await sharedRule.EvaluateAsync(context);

            var workflowResult = await new DeleteWorkflowStateRule(dataProvider.Object).EvaluateAsync(context);

            Assert.False(workflowResult.CanDelete);
            Assert.Contains(workflowResult.Errors, e => e.Code == "DELETE_RUNTIME_INVALID");
        }

        [Fact]
        public async Task ProductionRadicadoRule_ShouldPreserveWorkflowState_WhenMergingSnapshot()
        {
            var dataProvider = new Mock<IStorageDeleteRestrictionDataProvider>();
            dataProvider
                .Setup(x => x.ResolveProductionRadicadoStateAsync(10, "GAB1", "DA", It.IsAny<CancellationToken>()))
                .ReturnsAsync(StorageProductionRadicadoRestrictionState.Empty());

            var context = BuildContext();
            var productionRule = new DeleteProductionRadicadoRule(dataProvider.Object);
            await productionRule.EvaluateAsync(context);

            var workflowResult = await new DeleteWorkflowStateRule(dataProvider.Object).EvaluateAsync(context);

            Assert.False(workflowResult.CanDelete);
            Assert.Contains(workflowResult.Errors, e => e.Code == "DELETE_RUNTIME_INVALID");
        }

        private static StorageDeleteRestrictionContext BuildContext()
        {
            return new StorageDeleteRestrictionContext
            {
                IdAlmacen = 10,
                NombreGabinete = "GAB1",
                DefaultDbAlias = "DA",
                SourceModule = DeleteSourceModuleCatalog.GdProduccion,
                UsuarioId = 99,
                RequestId = "req-1",
                Snapshot = new StorageDeleteSnapshot
                {
                    IdAlmacen = 10,
                    NombreGabinete = "GAB1",
                    Disco = 1,
                    Carpeta = 1,
                    Paginas = 1,
                    IdTareaWorkflow = 77,
                    IdRutaWorkflow = 2,
                    WorkflowRelationState = WorkflowDeleteRelationState.RuntimeInvalid(
                        77,
                        2,
                        "No fue posible resolver la relación workflow funcional para eliminación")
                }
            };
        }
    }
}
