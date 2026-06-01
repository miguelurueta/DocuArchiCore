using MiApp.Models.Models.GestorDocumental.EliminarDocumento;
using MiApp.Services.Service.GestorDocumental.EliminarDocumento.Restriction.Rules;
using Xunit;

namespace TramiteDiasVencimiento.Tests
{
    public sealed class DeleteWorkflowStateRuleTests
    {
        [Fact]
        public async Task ShouldBlock_WhenDocumentHasActiveWorkflowTask()
        {
            var rule = new DeleteWorkflowStateRule();

            var result = await rule.EvaluateAsync(new StorageDeleteRestrictionContext
            {
                Snapshot = new StorageDeleteSnapshot
                {
                    IdAlmacen = 10,
                    NombreGabinete = "GAB1",
                    Disco = 1,
                    Carpeta = 1,
                    Paginas = 1,
                    IdTareaWorkflow = 77
                }
            });

            Assert.False(result.CanDelete);
            Assert.Contains(result.Errors, e => e.Code == "DELETE_WORKFLOW_BLOCKED");
        }

        [Fact]
        public async Task ShouldAllow_WhenDocumentHasNoWorkflowTask()
        {
            var rule = new DeleteWorkflowStateRule();

            var result = await rule.EvaluateAsync(new StorageDeleteRestrictionContext
            {
                Snapshot = new StorageDeleteSnapshot
                {
                    IdAlmacen = 10,
                    NombreGabinete = "GAB1",
                    Disco = 1,
                    Carpeta = 1,
                    Paginas = 1,
                    IdTareaWorkflow = 0
                }
            });

            Assert.True(result.CanDelete);
            Assert.Empty(result.Errors);
        }
    }
}
