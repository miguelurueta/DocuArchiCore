using System.Data;
using MiApp.Models.Models.GestorDocumental.EliminarDocumento;
using MiApp.Repository.Repositorio.DataAccess;
using MiApp.Repository.Repositorio.GestorDocumental.EliminarDocumento;
using MiApp.Services.Service.GestorDocumental.EliminarDocumento.Transaction;
using Microsoft.Extensions.Logging;
using Moq;
using Xunit;

namespace TramiteDiasVencimiento.Tests
{
    public class StorageDeleteTransactionCoordinatorTests
    {
        [Fact]
        public async Task ExecuteAsync_ShouldCommit_WhenAllMutationStepsSucceed()
        {
            var tx = new Mock<IDbTransaction>();
            var conn = new Mock<IDbConnection>();
            conn.SetupGet(x => x.State).Returns(ConnectionState.Open);
            conn.Setup(x => x.BeginTransaction(IsolationLevel.Serializable)).Returns(tx.Object);

            var dbFactory = new Mock<IDbConnectionFactory>();
            dbFactory.Setup(x => x.GetOpenConnectionAsync("DA")).ReturnsAsync(conn.Object);

            var writeRepo = new Mock<IStorageDeleteWriteRepository>();
            writeRepo.Setup(x => x.LockDocumentAsync(It.IsAny<StorageDeleteSnapshot>(), conn.Object, tx.Object))
                .ReturnsAsync(new StorageDeleteLockedDocumentRow
                {
                    IdAlmacen = 99,
                    Disco = 2,
                    Carpeta = 10,
                    Paginas = 3,
                    UsuarioPropietarioGabinete = "USR1"
                });
            writeRepo.Setup(x => x.LockDiskAsync("GAB1", 2, conn.Object, tx.Object))
                .ReturnsAsync(new StorageDeleteLockedDiskRow
                {
                    Disco = 2,
                    NombreGabinete = "GAB1",
                    NumeroImagenes = 20,
                    NumPagCarp = 20
                });
            writeRepo.Setup(x => x.DeleteDocumentAsync("GAB1", 99, conn.Object, tx.Object)).ReturnsAsync(1);
            writeRepo.Setup(x => x.UpdateDiskUsageAsync("GAB1", 2, 17, conn.Object, tx.Object)).ReturnsAsync(1);
            writeRepo.Setup(x => x.UpdateDiskFolderPagesAsync("GAB1", 2, 17, conn.Object, tx.Object)).ReturnsAsync(1);
            writeRepo.Setup(x => x.InsertDeleteLogAsync(
                    It.IsAny<StorageDeleteSnapshot>(),
                    It.IsAny<StorageDeleteRestrictionContext>(),
                    It.IsAny<StorageDeleteLockedDocumentRow>(),
                    conn.Object,
                    tx.Object))
                .ReturnsAsync(1);

            var sut = new StorageDeleteTransactionCoordinator(
                dbFactory.Object,
                writeRepo.Object,
                Mock.Of<ILogger<StorageDeleteTransactionCoordinator>>());

            var result = await sut.ExecuteAsync(BuildContext());

            Assert.True(result.Success);
            Assert.Equal("DELETE_DB_OK", result.Code);
            Assert.NotNull(result.MutationReport);
            Assert.True(result.MutationReport!.DbCommitSuccess);
            tx.Verify(x => x.Commit(), Times.Once);
            tx.Verify(x => x.Rollback(), Times.Never);
        }

        [Fact]
        public async Task ExecuteAsync_ShouldReturnAlreadyRemoved_WhenDocumentLockReturnsNull()
        {
            var tx = new Mock<IDbTransaction>();
            var conn = new Mock<IDbConnection>();
            conn.SetupGet(x => x.State).Returns(ConnectionState.Open);
            conn.Setup(x => x.BeginTransaction(IsolationLevel.Serializable)).Returns(tx.Object);

            var dbFactory = new Mock<IDbConnectionFactory>();
            dbFactory.Setup(x => x.GetOpenConnectionAsync("DA")).ReturnsAsync(conn.Object);

            var writeRepo = new Mock<IStorageDeleteWriteRepository>();
            writeRepo.Setup(x => x.LockDocumentAsync(It.IsAny<StorageDeleteSnapshot>(), conn.Object, tx.Object))
                .ReturnsAsync((StorageDeleteLockedDocumentRow?)null);

            var sut = new StorageDeleteTransactionCoordinator(
                dbFactory.Object,
                writeRepo.Object,
                Mock.Of<ILogger<StorageDeleteTransactionCoordinator>>());

            var result = await sut.ExecuteAsync(BuildContext());

            Assert.False(result.Success);
            Assert.Equal("DELETE_ALREADY_REMOVED", result.Code);
            tx.Verify(x => x.Rollback(), Times.Once);
            tx.Verify(x => x.Commit(), Times.Never);
        }

        [Fact]
        public async Task ExecuteAsync_ShouldReturnInconsistentState_WhenDiskWouldGoNegative()
        {
            var tx = new Mock<IDbTransaction>();
            var conn = new Mock<IDbConnection>();
            conn.SetupGet(x => x.State).Returns(ConnectionState.Open);
            conn.Setup(x => x.BeginTransaction(IsolationLevel.Serializable)).Returns(tx.Object);

            var dbFactory = new Mock<IDbConnectionFactory>();
            dbFactory.Setup(x => x.GetOpenConnectionAsync("DA")).ReturnsAsync(conn.Object);

            var writeRepo = new Mock<IStorageDeleteWriteRepository>();
            writeRepo.Setup(x => x.LockDocumentAsync(It.IsAny<StorageDeleteSnapshot>(), conn.Object, tx.Object))
                .ReturnsAsync(new StorageDeleteLockedDocumentRow
                {
                    IdAlmacen = 99,
                    Disco = 2,
                    Carpeta = 10,
                    Paginas = 8
                });
            writeRepo.Setup(x => x.LockDiskAsync("GAB1", 2, conn.Object, tx.Object))
                .ReturnsAsync(new StorageDeleteLockedDiskRow
                {
                    Disco = 2,
                    NombreGabinete = "GAB1",
                    NumeroImagenes = 3,
                    NumPagCarp = 3
                });

            var sut = new StorageDeleteTransactionCoordinator(
                dbFactory.Object,
                writeRepo.Object,
                Mock.Of<ILogger<StorageDeleteTransactionCoordinator>>());

            var result = await sut.ExecuteAsync(BuildContext());

            Assert.False(result.Success);
            Assert.Equal("DELETE_DB_INCONSISTENT_STATE", result.Code);
            tx.Verify(x => x.Rollback(), Times.Once);
            tx.Verify(x => x.Commit(), Times.Never);
        }

        private static StorageDeleteRestrictionContext BuildContext()
        {
            return new StorageDeleteRestrictionContext
            {
                IdAlmacen = 99,
                NombreGabinete = "GAB1",
                SourceModule = "GD_PRODUCCION",
                UsuarioId = 1001,
                DefaultDbAlias = "DA",
                RequestId = "req-1",
                IpAddress = "127.0.0.1",
                Snapshot = new StorageDeleteSnapshot
                {
                    IdAlmacen = 99,
                    NombreGabinete = "GAB1",
                    Disco = 2,
                    Carpeta = 10,
                    Paginas = 3,
                    TipoDocumentoEstado = 1
                }
            };
        }
    }
}
