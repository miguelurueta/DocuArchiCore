using System.Data;
using MiApp.Models.Models.GestorDocumental.EliminarDocumento;
using MiApp.Repository.DataAccess;
using MiApp.Repository.Repositorio.GestorDocumental.Common.Audit;
using MiApp.Repository.Repositorio.GestorDocumental.EliminarDocumento;
using Moq;
using Xunit;

namespace TramiteDiasVencimiento.Tests
{
    public class StorageDeleteWriteRepositoryTests
    {
        [Fact]
        public async Task LockDocumentAsync_ShouldUseGabineteTableAndForUpdate()
        {
            var dapper = new Mock<IDapperCrudEngine>();
            QueryOptions? captured = null;
            dapper.Setup(x => x.GetAllBeginTransAsync<StorageDeleteLockedDocumentRow>(
                    It.IsAny<QueryOptions>(),
                    It.IsAny<IDbConnection>(),
                    It.IsAny<IDbTransaction>(),
                    false))
                .Callback<QueryOptions, IDbConnection, IDbTransaction, bool>((q, _, _, _) => captured = q)
                .ReturnsAsync(new QueryResult<StorageDeleteLockedDocumentRow>
                {
                    Success = true,
                    ErrorMessage = "YES",
                    Data =
                    [
                        new StorageDeleteLockedDocumentRow
                        {
                            IdAlmacen = 10,
                            Disco = 1,
                            Carpeta = 1,
                            Paginas = 1
                        }
                    ]
                });

            var repo = new StorageDeleteWriteRepository(dapper.Object, Mock.Of<ILogDocuarchiRepository>());
            var result = await repo.LockDocumentAsync(
                BuildSnapshot(),
                MockOpenConnection().Object,
                Mock.Of<IDbTransaction>());

            Assert.NotNull(result);
            Assert.NotNull(captured);
            Assert.Equal("GAB1", captured!.TableName);
            Assert.Equal(10L, captured.Filters["ID"]);
            Assert.Equal(QueryLockMode.ForUpdate, captured.LockMode);
        }

        [Fact]
        public async Task DeleteDocumentAsync_ShouldDeleteOneRowById()
        {
            var dapper = new Mock<IDapperCrudEngine>();
            QueryOptions? captured = null;
            dapper.Setup(x => x.DeleteBeginTransAsync<object>(
                    It.IsAny<QueryOptions>(),
                    It.IsAny<IDbConnection>(),
                    It.IsAny<IDbTransaction>()))
                .Callback<QueryOptions, IDbConnection, IDbTransaction>((q, _, _) => captured = q)
                .ReturnsAsync(new QueryResult<bool>
                {
                    Success = true,
                    ErrorMessage = "YES",
                    TotalRecords = 1,
                    Data = [true]
                });

            var repo = new StorageDeleteWriteRepository(dapper.Object, Mock.Of<ILogDocuarchiRepository>());
            var rows = await repo.DeleteDocumentAsync(
                "GAB1",
                10,
                MockOpenConnection().Object,
                Mock.Of<IDbTransaction>());

            Assert.Equal(1, rows);
            Assert.NotNull(captured);
            Assert.Equal("GAB1", captured!.TableName);
            Assert.Equal(10L, captured.Filters["ID"]);
        }

        [Fact]
        public async Task UpdateDiskUsageAsync_ShouldUpdateNumeroImagenes()
        {
            var dapper = new Mock<IDapperCrudEngine>();
            QueryOptions? captured = null;
            dapper.Setup(x => x.UpdateBeginTransAsync(
                    It.IsAny<QueryOptions>(),
                    It.IsAny<IDbConnection>(),
                    It.IsAny<IDbTransaction>(),
                    It.IsAny<string>()))
                .Callback<QueryOptions, IDbConnection, IDbTransaction, string>((q, _, _, _) => captured = q)
                .ReturnsAsync(new QueryResult<bool>
                {
                    Success = true,
                    ErrorMessage = "YES",
                    TotalRecords = 1,
                    Data = [true]
                });

            var repo = new StorageDeleteWriteRepository(dapper.Object, Mock.Of<ILogDocuarchiRepository>());
            var rows = await repo.UpdateDiskUsageAsync(
                "GAB1",
                2,
                15,
                MockOpenConnection().Object,
                Mock.Of<IDbTransaction>());

            Assert.Equal(1, rows);
            Assert.NotNull(captured);
            Assert.Equal("disco_detalle", captured!.TableName);
            Assert.Equal(2, captured.Filters["disco"]);
            Assert.Equal("GAB1", captured.Filters["gabinete"]);
            Assert.Equal(15, captured.UpdateValues["NUMERO_IMAGENES"]);
        }

        [Fact]
        public async Task UpdateDiskFolderPagesAsync_ShouldUpdateNumPagCarp()
        {
            var dapper = new Mock<IDapperCrudEngine>();
            QueryOptions? captured = null;
            dapper.Setup(x => x.UpdateBeginTransAsync(
                    It.IsAny<QueryOptions>(),
                    It.IsAny<IDbConnection>(),
                    It.IsAny<IDbTransaction>(),
                    It.IsAny<string>()))
                .Callback<QueryOptions, IDbConnection, IDbTransaction, string>((q, _, _, _) => captured = q)
                .ReturnsAsync(new QueryResult<bool>
                {
                    Success = true,
                    ErrorMessage = "YES",
                    TotalRecords = 1,
                    Data = [true]
                });

            var repo = new StorageDeleteWriteRepository(dapper.Object, Mock.Of<ILogDocuarchiRepository>());
            var rows = await repo.UpdateDiskFolderPagesAsync(
                "GAB1",
                2,
                11,
                MockOpenConnection().Object,
                Mock.Of<IDbTransaction>());

            Assert.Equal(1, rows);
            Assert.NotNull(captured);
            Assert.Equal("disco_detalle", captured!.TableName);
            Assert.Equal(11, captured.UpdateValues["NUMPAG_CARP"]);
        }

        [Fact]
        public async Task DeleteProduccionDocumentalAsync_ShouldDeleteRegistroProduccionDocumental()
        {
            var dapper = new Mock<IDapperCrudEngine>();
            QueryOptions? captured = null;
            dapper.Setup(x => x.DeleteBeginTransAsync<object>(
                    It.IsAny<QueryOptions>(),
                    It.IsAny<IDbConnection>(),
                    It.IsAny<IDbTransaction>()))
                .Callback<QueryOptions, IDbConnection, IDbTransaction>((q, _, _) => captured = q)
                .ReturnsAsync(new QueryResult<bool>
                {
                    Success = true,
                    ErrorMessage = "YES",
                    TotalRecords = 1,
                    Data = [true]
                });

            var repo = new StorageDeleteWriteRepository(dapper.Object, Mock.Of<ILogDocuarchiRepository>());
            var rows = await repo.DeleteProduccionDocumentalAsync(
                777,
                MockOpenConnection().Object,
                Mock.Of<IDbTransaction>());

            Assert.Equal(1, rows);
            Assert.NotNull(captured);
            Assert.Equal("registro_producion_documental", captured!.TableName);
            Assert.Equal(777L, captured.Filters["ID_REGISTRO_PRODUCION_DOCUMENTAL"]);
            Assert.Empty(captured.UpdateValues);
            dapper.Verify(x => x.UpdateBeginTransAsync(
                It.IsAny<QueryOptions>(),
                It.IsAny<IDbConnection>(),
                It.IsAny<IDbTransaction>(),
                It.IsAny<string>()), Times.Never);
        }

        [Fact]
        public async Task InsertDeleteLogAsync_ShouldForwardAuditModel()
        {
            var dapper = new Mock<IDapperCrudEngine>();
            var logRepo = new Mock<ILogDocuarchiRepository>();
            MiApp.Models.Models.GestorDocumental.Common.Audit.LogDocuarchiEntryModel? captured = null;

            logRepo.Setup(x => x.InsertBeginTransAsync(
                    It.IsAny<MiApp.Models.Models.GestorDocumental.Common.Audit.LogDocuarchiEntryModel>(),
                    It.IsAny<IDbConnection>(),
                    It.IsAny<IDbTransaction>(),
                    It.IsAny<string>()))
                .Callback<MiApp.Models.Models.GestorDocumental.Common.Audit.LogDocuarchiEntryModel, IDbConnection, IDbTransaction, string>((m, _, _, _) => captured = m)
                .ReturnsAsync(1);

            var repo = new StorageDeleteWriteRepository(dapper.Object, logRepo.Object);
            var rows = await repo.InsertDeleteLogAsync(
                BuildSnapshot(),
                new StorageDeleteRestrictionContext
                {
                    IdAlmacen = 10,
                    NombreGabinete = "GAB1",
                    SourceModule = "WORKFLOW",
                    UsuarioId = 33,
                    UsuarioLogin = "LUZ.AGUILERA",
                    DefaultDbAlias = "DA",
                    RequestId = "req-1",
                    IpAddress = "127.0.0.1",
                    DeleteAuditRutDocu = "D:/imagenes/discos/CONTABIL7/00097/DIG00016159.PDF",
                    DeleteAuditTipologiaDocumental = "CONTRATO TRD"
                },
                new StorageDeleteLockedDocumentRow
                {
                    IdAlmacen = 16159,
                    Disco = 7,
                    Carpeta = 97,
                    Paginas = 2,
                    UsuarioPropietarioGabinete = "USR1"
                },
                MockOpenConnection().Object,
                Mock.Of<IDbTransaction>());

            Assert.Equal(1, rows);
            Assert.NotNull(captured);
            Assert.Equal(10, captured!.IdTran);
            Assert.Equal("Eliminar", captured.DescOp);
            Assert.Equal("LUZ.AGUILERA", captured.UserOper);
            Assert.Equal("GAB1", captured.Gabinete);
            Assert.Equal("WORKFLOW", captured.ModuloRegistro);
            Assert.Equal("D:/imagenes/discos/CONTABIL7/00097/DIG00016159.PDF", captured.RutDocu);
            Assert.Equal("CONTRATO TRD", captured.TipologiaDocumental);
            Assert.Contains("ID=16159", captured.Campos);
        }

        [Theory]
        [InlineData("GD_PRODUCCION", "PRODUCCION")]
        [InlineData("DA_CONSULTA_LIBRE", "DOCUARCHI")]
        [InlineData("Workflow", "WORKFLOW")]
        public async Task InsertDeleteLogAsync_ShouldNormalizeModuloRegistro(string sourceModule, string expectedModulo)
        {
            var dapper = new Mock<IDapperCrudEngine>();
            var logRepo = new Mock<ILogDocuarchiRepository>();
            MiApp.Models.Models.GestorDocumental.Common.Audit.LogDocuarchiEntryModel? captured = null;

            logRepo.Setup(x => x.InsertBeginTransAsync(
                    It.IsAny<MiApp.Models.Models.GestorDocumental.Common.Audit.LogDocuarchiEntryModel>(),
                    It.IsAny<IDbConnection>(),
                    It.IsAny<IDbTransaction>(),
                    It.IsAny<string>()))
                .Callback<MiApp.Models.Models.GestorDocumental.Common.Audit.LogDocuarchiEntryModel, IDbConnection, IDbTransaction, string>((m, _, _, _) => captured = m)
                .ReturnsAsync(1);

            var repo = new StorageDeleteWriteRepository(dapper.Object, logRepo.Object);
            await repo.InsertDeleteLogAsync(
                BuildSnapshot(),
                new StorageDeleteRestrictionContext
                {
                    IdAlmacen = 10,
                    NombreGabinete = "GAB1",
                    SourceModule = sourceModule,
                    UsuarioId = 33,
                    UsuarioLogin = "LUZ.AGUILERA",
                    DefaultDbAlias = "DA",
                    RequestId = "req-1"
                },
                new StorageDeleteLockedDocumentRow
                {
                    IdAlmacen = 10,
                    Disco = 1,
                    Carpeta = 5,
                    Paginas = 2
                },
                MockOpenConnection().Object,
                Mock.Of<IDbTransaction>());

            Assert.NotNull(captured);
            Assert.Equal(expectedModulo, captured!.ModuloRegistro);
        }

        private static StorageDeleteSnapshot BuildSnapshot()
        {
            return new StorageDeleteSnapshot
            {
                IdAlmacen = 10,
                NombreGabinete = "GAB1",
                Disco = 1,
                Carpeta = 5,
                Paginas = 2,
                TipoDocumentoEstado = -2,
                TipoDocumento = "TIPO-TRD",
                UsuarioPropietario = "USR1"
            };
        }

        private static Mock<IDbConnection> MockOpenConnection()
        {
            var connection = new Mock<IDbConnection>();
            connection.SetupGet(x => x.State).Returns(ConnectionState.Open);
            return connection;
        }
    }
}
