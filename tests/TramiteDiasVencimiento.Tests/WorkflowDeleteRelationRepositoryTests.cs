using MiApp.Repository.DataAccess;
using MiApp.Repository.Repositorio.GestorDocumental.EliminarDocumento;
using Moq;
using Xunit;

namespace TramiteDiasVencimiento.Tests
{
    public sealed class WorkflowDeleteRelationRepositoryTests
    {
        [Fact]
        public async Task ResolveRelationAsync_ShouldQueryRouteDynamicTableAndReplacementCandidate()
        {
            var dapper = new Mock<IDapperCrudEngine>();
            QueryOptions? routeQuery = null;
            QueryOptions? relationQuery = null;
            QueryOptions? replacementQuery = null;

            dapper.Setup(x => x.GetAllAsync<WorkflowDeleteRouteRow>(It.IsAny<QueryOptions>()))
                .Callback<QueryOptions>(o => routeQuery = o)
                .ReturnsAsync(new QueryResult<WorkflowDeleteRouteRow>
                {
                    Success = true,
                    ErrorMessage = "YES",
                    Data =
                    [
                        new WorkflowDeleteRouteRow
                        {
                            IdRutaWorkflow = 2,
                            NombreRuta = "RUTA1"
                        }
                    ]
                });

            dapper.Setup(x => x.GetAllAsync<WorkflowDeleteRelationRow>(It.IsAny<QueryOptions>()))
                .Callback<QueryOptions>(o => relationQuery = o)
                .ReturnsAsync(new QueryResult<WorkflowDeleteRelationRow>
                {
                    Success = true,
                    ErrorMessage = "YES",
                    Data =
                    [
                        new WorkflowDeleteRelationRow
                        {
                            IdTareaWorkflow = 77,
                            IdImagen = 99,
                            IdGabinete = 5,
                            Radicado = "RAD-1"
                        }
                    ]
                });

            dapper.Setup(x => x.GetAllAsync<WorkflowDeleteReplacementRow>(It.IsAny<QueryOptions>()))
                .Callback<QueryOptions>(o => replacementQuery = o)
                .ReturnsAsync(new QueryResult<WorkflowDeleteReplacementRow>
                {
                    Success = true,
                    ErrorMessage = "YES",
                    Data =
                    [
                        new WorkflowDeleteReplacementRow
                        {
                            IdAlmacen = 100
                        }
                    ]
                });

            var repository = new WorkflowDeleteRelationRepository(dapper.Object);

            var state = await repository.ResolveRelationAsync(99, "GAB1", 77, 2, "WF", "DA");

            Assert.True(state.IsPrincipalDocument);
            Assert.True(state.HasReplacementCandidate);
            Assert.Equal(100, state.ReplacementDocumentId);
            Assert.Equal("rutas_workflow", routeQuery!.TableName);
            Assert.Equal("WF", routeQuery.DefaultAlias);
            Assert.Equal(2, routeQuery.Filters["id_Ruta"]);
            Assert.Equal("dat_adic_tarRUTA1", relationQuery!.TableName);
            Assert.Equal("WF", relationQuery.DefaultAlias);
            Assert.Equal(77L, relationQuery.Filters["INICIO_TAREAS_WORKFLOW_ID_TAREA"]);
            Assert.Equal("GAB1", replacementQuery!.TableName);
            Assert.Equal("DA", replacementQuery.DefaultAlias);
            Assert.Equal("RAD-1", replacementQuery.Filters["ENLASE"]);
            Assert.Contains("AND ID <> 99", replacementQuery.RawConditions);
        }

        [Fact]
        public async Task ResolveRelationAsync_ShouldReturnNoRelation_WhenTaskHasNoDynamicRow()
        {
            var dapper = new Mock<IDapperCrudEngine>();
            dapper.Setup(x => x.GetAllAsync<WorkflowDeleteRouteRow>(It.IsAny<QueryOptions>()))
                .ReturnsAsync(new QueryResult<WorkflowDeleteRouteRow>
                {
                    Success = true,
                    ErrorMessage = "YES",
                    Data =
                    [
                        new WorkflowDeleteRouteRow
                        {
                            IdRutaWorkflow = 2,
                            NombreRuta = "RUTA1"
                        }
                    ]
                });
            dapper.Setup(x => x.GetAllAsync<WorkflowDeleteRelationRow>(It.IsAny<QueryOptions>()))
                .ReturnsAsync(new QueryResult<WorkflowDeleteRelationRow>
                {
                    Success = true,
                    ErrorMessage = "YES",
                    Data = []
                });

            var repository = new WorkflowDeleteRelationRepository(dapper.Object);

            var state = await repository.ResolveRelationAsync(99, "GAB1", 77, 2, "WF", "DA");

            Assert.True(state.HasWorkflowTaskHint);
            Assert.False(state.HasRelationRow);
            dapper.Verify(x => x.GetAllAsync<WorkflowDeleteReplacementRow>(It.IsAny<QueryOptions>()), Times.Never);
        }

        [Fact]
        public async Task ResolveRelationAsync_ShouldRejectInvalidGabineteIdentifier()
        {
            var repository = new WorkflowDeleteRelationRepository(Mock.Of<IDapperCrudEngine>());

            await Assert.ThrowsAsync<ArgumentException>(() =>
                repository.ResolveRelationAsync(99, "GAB-1", 77, 2, "WF", "DA"));
        }
    }
}
