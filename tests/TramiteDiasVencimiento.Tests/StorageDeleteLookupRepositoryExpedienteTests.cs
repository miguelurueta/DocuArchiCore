using MiApp.Repository.DataAccess;
using MiApp.Repository.Repositorio.GestorDocumental.EliminarDocumento;
using Moq;
using Xunit;

namespace TramiteDiasVencimiento.Tests
{
    public sealed class StorageDeleteLookupRepositoryExpedienteTests
    {
        [Fact]
        public async Task ResolveExpedienteStateByDocumentAsync_ShouldResolveThroughProduccionRecord()
        {
            var dapper = new Mock<IDapperCrudEngine>();
            var captured = new List<QueryOptions>();

            dapper.Setup(x => x.GetAllAsync<StorageDeleteProduccionRecordRow>(It.IsAny<QueryOptions>()))
                .Callback<QueryOptions>(o => captured.Add(o))
                .ReturnsAsync(new QueryResult<StorageDeleteProduccionRecordRow>
                {
                    Success = true,
                    ErrorMessage = "YES",
                    Data =
                    [
                        new StorageDeleteProduccionRecordRow
                        {
                            IdRegistroProduccionDocumental = 900
                        }
                    ]
                });

            dapper.Setup(x => x.GetAllAsync<StorageDeleteExpedienteLinkRow>(It.IsAny<QueryOptions>()))
                .Callback<QueryOptions>(o => captured.Add(o))
                .ReturnsAsync(new QueryResult<StorageDeleteExpedienteLinkRow>
                {
                    Success = true,
                    ErrorMessage = "YES",
                    Data =
                    [
                        new StorageDeleteExpedienteLinkRow
                        {
                            IdExpediente = 575
                        }
                    ]
                });

            dapper.Setup(x => x.GetAllAsync<StorageDeleteExpedienteStateRow>(It.IsAny<QueryOptions>()))
                .Callback<QueryOptions>(o => captured.Add(o))
                .ReturnsAsync(new QueryResult<StorageDeleteExpedienteStateRow>
                {
                    Success = true,
                    ErrorMessage = "YES",
                    Data =
                    [
                        new StorageDeleteExpedienteStateRow
                        {
                            EstadoExpediente = 2
                        }
                    ]
                });

            var repo = new StorageDeleteLookupRepository(dapper.Object);
            var state = await repo.ResolveExpedienteStateByDocumentAsync(15638, "contabil", "DA");

            Assert.True(state.HasProduccionRecord);
            Assert.Equal(900, state.ProduccionRecordId);
            Assert.True(state.HasExpedienteLink);
            Assert.True(state.IsExpedienteClosed);
            Assert.Equal(575, state.IdExpediente);
            Assert.Equal(2, state.EstadoExpediente);

            Assert.Equal("registro_producion_documental", captured[0].TableName);
            Assert.Equal(15638L, captured[0].Filters["ID_DOCUMENTO_DOCUARCHI_ALMACEN"]);
            Assert.Equal("contabil", captured[0].Filters["NOMBRE_GABINETE"]);

            Assert.Equal("ra_cert_indice_expediente", captured[1].TableName);
            Assert.Equal(900L, captured[1].Filters["registro_producion_documental_ID_REGISTRO_PRODUCION_DOCUMENTAL"]);

            Assert.Equal("expediente_archivo", captured[2].TableName);
            Assert.Equal(575, captured[2].Filters["ID_EXPEDIENTE"]);
        }

        [Fact]
        public async Task ResolveExpedienteStateByDocumentAsync_ShouldReturnEmpty_WhenNoProduccionRecord()
        {
            var dapper = new Mock<IDapperCrudEngine>();
            dapper.Setup(x => x.GetAllAsync<StorageDeleteProduccionRecordRow>(It.IsAny<QueryOptions>()))
                .ReturnsAsync(new QueryResult<StorageDeleteProduccionRecordRow>
                {
                    Success = true,
                    ErrorMessage = "YES",
                    Data = []
                });

            var repo = new StorageDeleteLookupRepository(dapper.Object);
            var state = await repo.ResolveExpedienteStateByDocumentAsync(10, "GAB1", "DA");

            Assert.False(state.HasProduccionRecord);
            Assert.False(state.HasExpedienteLink);
            Assert.False(state.IsExpedienteClosed);
            dapper.Verify(x => x.GetAllAsync<StorageDeleteExpedienteLinkRow>(It.IsAny<QueryOptions>()), Times.Never);
        }

        [Fact]
        public async Task ResolveExpedienteStateByDocumentAsync_ShouldAllow_WhenProduccionRecordHasNoExpedienteIndex()
        {
            var dapper = new Mock<IDapperCrudEngine>();
            dapper.Setup(x => x.GetAllAsync<StorageDeleteProduccionRecordRow>(It.IsAny<QueryOptions>()))
                .ReturnsAsync(new QueryResult<StorageDeleteProduccionRecordRow>
                {
                    Success = true,
                    ErrorMessage = "YES",
                    Data =
                    [
                        new StorageDeleteProduccionRecordRow
                        {
                            IdRegistroProduccionDocumental = 900
                        }
                    ]
                });
            dapper.Setup(x => x.GetAllAsync<StorageDeleteExpedienteLinkRow>(It.IsAny<QueryOptions>()))
                .ReturnsAsync(new QueryResult<StorageDeleteExpedienteLinkRow>
                {
                    Success = true,
                    ErrorMessage = "YES",
                    Data = []
                });

            var repo = new StorageDeleteLookupRepository(dapper.Object);
            var state = await repo.ResolveExpedienteStateByDocumentAsync(10, "GAB1", "DA");

            Assert.True(state.HasProduccionRecord);
            Assert.False(state.HasExpedienteLink);
            Assert.False(state.IsExpedienteClosed);
            dapper.Verify(x => x.GetAllAsync<StorageDeleteExpedienteStateRow>(It.IsAny<QueryOptions>()), Times.Never);
        }

        [Fact]
        public async Task ResolveExpedienteStateByDocumentAsync_ShouldBlock_WhenExpedienteStateIsNull()
        {
            var dapper = BuildDapperWithExpedienteState(null);
            var repo = new StorageDeleteLookupRepository(dapper.Object);

            var state = await repo.ResolveExpedienteStateByDocumentAsync(10, "GAB1", "DA");

            Assert.True(state.HasExpedienteLink);
            Assert.True(state.IsExpedienteClosed);
            Assert.Null(state.EstadoExpediente);
        }

        [Fact]
        public async Task ResolveExpedienteStateByDocumentAsync_ShouldAllow_WhenExpedienteStateIsActive()
        {
            var dapper = BuildDapperWithExpedienteState(1);
            var repo = new StorageDeleteLookupRepository(dapper.Object);

            var state = await repo.ResolveExpedienteStateByDocumentAsync(10, "GAB1", "DA");

            Assert.True(state.HasExpedienteLink);
            Assert.False(state.IsExpedienteClosed);
            Assert.Equal(1, state.EstadoExpediente);
        }

        [Fact]
        public async Task ResolveExpedienteStateByDocumentAsync_ShouldMarkMissingExpedienteWithoutBlocking()
        {
            var dapper = new Mock<IDapperCrudEngine>();
            dapper.Setup(x => x.GetAllAsync<StorageDeleteProduccionRecordRow>(It.IsAny<QueryOptions>()))
                .ReturnsAsync(new QueryResult<StorageDeleteProduccionRecordRow>
                {
                    Success = true,
                    ErrorMessage = "YES",
                    Data =
                    [
                        new StorageDeleteProduccionRecordRow
                        {
                            IdRegistroProduccionDocumental = 900
                        }
                    ]
                });
            dapper.Setup(x => x.GetAllAsync<StorageDeleteExpedienteLinkRow>(It.IsAny<QueryOptions>()))
                .ReturnsAsync(new QueryResult<StorageDeleteExpedienteLinkRow>
                {
                    Success = true,
                    ErrorMessage = "YES",
                    Data =
                    [
                        new StorageDeleteExpedienteLinkRow
                        {
                            IdExpediente = 575
                        }
                    ]
                });
            dapper.Setup(x => x.GetAllAsync<StorageDeleteExpedienteStateRow>(It.IsAny<QueryOptions>()))
                .ReturnsAsync(new QueryResult<StorageDeleteExpedienteStateRow>
                {
                    Success = true,
                    ErrorMessage = "YES",
                    Data = []
                });

            var repo = new StorageDeleteLookupRepository(dapper.Object);
            var state = await repo.ResolveExpedienteStateByDocumentAsync(10, "GAB1", "DA");

            Assert.True(state.HasExpedienteLink);
            Assert.True(state.HasMissingExpediente);
            Assert.False(state.IsExpedienteClosed);
        }

        private static Mock<IDapperCrudEngine> BuildDapperWithExpedienteState(int? estadoExpediente)
        {
            var dapper = new Mock<IDapperCrudEngine>();
            dapper.Setup(x => x.GetAllAsync<StorageDeleteProduccionRecordRow>(It.IsAny<QueryOptions>()))
                .ReturnsAsync(new QueryResult<StorageDeleteProduccionRecordRow>
                {
                    Success = true,
                    ErrorMessage = "YES",
                    Data =
                    [
                        new StorageDeleteProduccionRecordRow
                        {
                            IdRegistroProduccionDocumental = 900
                        }
                    ]
                });
            dapper.Setup(x => x.GetAllAsync<StorageDeleteExpedienteLinkRow>(It.IsAny<QueryOptions>()))
                .ReturnsAsync(new QueryResult<StorageDeleteExpedienteLinkRow>
                {
                    Success = true,
                    ErrorMessage = "YES",
                    Data =
                    [
                        new StorageDeleteExpedienteLinkRow
                        {
                            IdExpediente = 575
                        }
                    ]
                });
            dapper.Setup(x => x.GetAllAsync<StorageDeleteExpedienteStateRow>(It.IsAny<QueryOptions>()))
                .ReturnsAsync(new QueryResult<StorageDeleteExpedienteStateRow>
                {
                    Success = true,
                    ErrorMessage = "YES",
                    Data =
                    [
                        new StorageDeleteExpedienteStateRow
                        {
                            EstadoExpediente = estadoExpediente
                        }
                    ]
                });

            return dapper;
        }
    }
}
