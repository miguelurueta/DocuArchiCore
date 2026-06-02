using MiApp.Models.Models.GestorDocumental.EliminarDocumento;
using MiApp.Repository.DataAccess;
using MiApp.Repository.Repositorio.GestorDocumental.EliminarDocumento;
using Moq;
using Xunit;

namespace TramiteDiasVencimiento.Tests
{
    public sealed class StorageDeleteLookupRepositoryWorkflowLogTests
    {
        [Fact]
        public async Task GetLatestWorkflowLogByIdAndGabineteAsync_ShouldFilterLogsWithWorkflowTask()
        {
            var dapper = new Mock<IDapperCrudEngine>();
            QueryOptions? query = null;
            dapper.Setup(x => x.GetAllAsync<StorageDeleteLookupModel>(It.IsAny<QueryOptions>()))
                .Callback<QueryOptions>(o => query = o)
                .ReturnsAsync(new QueryResult<StorageDeleteLookupModel>
                {
                    Success = true,
                    ErrorMessage = "YES",
                    Data =
                    [
                        new StorageDeleteLookupModel
                        {
                            NombreGabinete = "GAB1",
                            IdTareaWorkflow = 77,
                            IdRutaWorkflow = 2
                        }
                    ]
                });

            var repository = new StorageDeleteLookupRepository(dapper.Object);

            var log = await repository.GetLatestWorkflowLogByIdAndGabineteAsync(99, "GAB1", "DA");

            Assert.NotNull(log);
            Assert.Equal(77, log!.IdTareaWorkflow);
            Assert.Equal("logdocuarchi", query!.TableName);
            Assert.Equal(99L, query.Filters["id_tran"]);
            Assert.Equal("GAB1", query.Filters["GABINETE"]);
            Assert.Contains("AND ID_TAREA_WF IS NOT NULL", query.RawConditions);
            Assert.Contains("AND ID_TAREA_WF > 0", query.RawConditions);
            Assert.Equal(1, query.Limit);
        }
    }
}
