using MiApp.Repository.DataAccess;
using MiApp.Repository.Repositorio.GestorDocumental.EliminarDocumento;
using Moq;
using Xunit;

namespace TramiteDiasVencimiento.Tests
{
    public class StorageDeleteLookupRepositoryProductionRadicadoTests
    {
        [Fact]
        public async Task GetProduccionRecordIdByDocumentoGabineteAsync_ShouldQueryProduccionTable()
        {
            var dapper = new Mock<IDapperCrudEngine>();
            QueryOptions? captured = null;

            dapper.Setup(x => x.GetAllAsync<StorageDeleteProduccionRecordRow>(It.IsAny<QueryOptions>()))
                .Callback<QueryOptions>(o => captured = o)
                .ReturnsAsync(new QueryResult<StorageDeleteProduccionRecordRow>
                {
                    Success = true,
                    ErrorMessage = "YES",
                    Data =
                    [
                        new StorageDeleteProduccionRecordRow
                        {
                            IdRegistroProduccionDocumental = 123
                        }
                    ]
                });

            var repo = new StorageDeleteLookupRepository(dapper.Object);
            var result = await repo.GetProduccionRecordIdByDocumentoGabineteAsync(10, "GAB1", "DA");

            Assert.Equal(123, result);
            Assert.NotNull(captured);
            Assert.Equal("registro_producion_documental", captured!.TableName);
            Assert.Equal("DA", captured.DefaultAlias);
            Assert.Equal(10L, captured.Filters["ID_DOCUMENTO_DOCUARCHI_ALMACEN"]);
            Assert.Equal("GAB1", captured.Filters["NOMBRE_GABINETE"]);
            Assert.Equal(1, captured.Limit);
        }

        [Fact]
        public async Task GetRadicadoByProduccionRecordIdAsync_ShouldQueryRelacionRadicadoTable()
        {
            var dapper = new Mock<IDapperCrudEngine>();
            QueryOptions? captured = null;

            dapper.Setup(x => x.GetAllAsync<StorageDeleteProduccionRadicadoRow>(It.IsAny<QueryOptions>()))
                .Callback<QueryOptions>(o => captured = o)
                .ReturnsAsync(new QueryResult<StorageDeleteProduccionRadicadoRow>
                {
                    Success = true,
                    ErrorMessage = "YES",
                    Data =
                    [
                        new StorageDeleteProduccionRadicadoRow
                        {
                            Radicado = "RAD-001"
                        }
                    ]
                });

            var repo = new StorageDeleteLookupRepository(dapper.Object);
            var result = await repo.GetRadicadoByProduccionRecordIdAsync(123, "DA");

            Assert.Equal("RAD-001", result);
            Assert.NotNull(captured);
            Assert.Equal("ra_pro_relacion_rad_interno", captured!.TableName);
            Assert.Equal(123L, captured.Filters["registro_producion_documental_ID_REGISTRO_PRODUCION_DOCUMENTAL"]);
            Assert.Equal(1, captured.Limit);
        }

        [Fact]
        public async Task GetRadicadoByProduccionRecordIdAsync_ShouldReturnNull_WhenNoRows()
        {
            var dapper = new Mock<IDapperCrudEngine>();
            dapper.Setup(x => x.GetAllAsync<StorageDeleteProduccionRadicadoRow>(It.IsAny<QueryOptions>()))
                .ReturnsAsync(new QueryResult<StorageDeleteProduccionRadicadoRow>
                {
                    Success = true,
                    ErrorMessage = "YES",
                    Data = []
                });

            var repo = new StorageDeleteLookupRepository(dapper.Object);
            var result = await repo.GetRadicadoByProduccionRecordIdAsync(123, "DA");

            Assert.Null(result);
        }
    }
}
