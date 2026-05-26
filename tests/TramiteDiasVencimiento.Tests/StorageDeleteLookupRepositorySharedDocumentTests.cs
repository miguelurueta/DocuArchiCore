using MiApp.Repository.DataAccess;
using MiApp.Repository.Repositorio.GestorDocumental.EliminarDocumento;
using Moq;
using Xunit;

namespace TramiteDiasVencimiento.Tests
{
    public class StorageDeleteLookupRepositorySharedDocumentTests
    {
        [Fact]
        public async Task GetSharedDocumentRecordIdByImageAndGabineteAsync_ShouldQuerySharedRelationTable()
        {
            var dapper = new Mock<IDapperCrudEngine>();
            QueryOptions? captured = null;

            dapper.Setup(x => x.GetAllAsync<StorageDeleteSharedRelationRow>(It.IsAny<QueryOptions>()))
                .Callback<QueryOptions>(o => captured = o)
                .ReturnsAsync(new QueryResult<StorageDeleteSharedRelationRow>
                {
                    Success = true,
                    ErrorMessage = "YES",
                    Data =
                    [
                        new StorageDeleteSharedRelationRow
                        {
                            SharedRecordId = 77
                        }
                    ]
                });

            var repo = new StorageDeleteLookupRepository(dapper.Object);
            var result = await repo.GetSharedDocumentRecordIdByImageAndGabineteAsync(10, "GAB1", "DA");

            Assert.Equal(77, result);
            Assert.NotNull(captured);
            Assert.Equal("ra_cd_doumentos_gabinete_compartidos", captured!.TableName);
            Assert.Equal("DA", captured.DefaultAlias);
            Assert.Equal(10L, captured.Filters["ID_IMAGEN"]);
            Assert.Equal("GAB1", captured.Filters["NOMBRE_GABINETE"]);
            Assert.Equal(1, captured.Limit);
        }

        [Fact]
        public async Task ExistsSharedDocumentRecordAsync_ShouldReturnTrue_WhenRecordExists()
        {
            var dapper = new Mock<IDapperCrudEngine>();
            QueryOptions? captured = null;

            dapper.Setup(x => x.GetAllAsync<StorageDeleteSharedRecordRow>(It.IsAny<QueryOptions>()))
                .Callback<QueryOptions>(o => captured = o)
                .ReturnsAsync(new QueryResult<StorageDeleteSharedRecordRow>
                {
                    Success = true,
                    ErrorMessage = "YES",
                    Data =
                    [
                        new StorageDeleteSharedRecordRow
                        {
                            IdSharedRecord = 88
                        }
                    ]
                });

            var repo = new StorageDeleteLookupRepository(dapper.Object);
            var result = await repo.ExistsSharedDocumentRecordAsync(88, "DA");

            Assert.True(result);
            Assert.NotNull(captured);
            Assert.Equal("ra_cd_documentos_compartidos", captured!.TableName);
            Assert.Equal(88L, captured.Filters["ID_RA_CD_DOCUMENTOS_COMPARTIDOS"]);
            Assert.Equal(1, captured.Limit);
        }

        [Fact]
        public async Task ExistsSharedDocumentRecordAsync_ShouldReturnFalse_WhenNoRows()
        {
            var dapper = new Mock<IDapperCrudEngine>();
            dapper.Setup(x => x.GetAllAsync<StorageDeleteSharedRecordRow>(It.IsAny<QueryOptions>()))
                .ReturnsAsync(new QueryResult<StorageDeleteSharedRecordRow>
                {
                    Success = true,
                    ErrorMessage = "YES",
                    Data = []
                });

            var repo = new StorageDeleteLookupRepository(dapper.Object);
            var result = await repo.ExistsSharedDocumentRecordAsync(88, "DA");

            Assert.False(result);
        }
    }
}
