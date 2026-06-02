using System.Collections.Concurrent;
using System.Data;
using Microsoft.Extensions.Logging;
using MiApp.Models.Models.GestorDocumental.EliminarDocumento;
using MiApp.Repository.Repositorio.DataAccess;
using MiApp.Repository.Repositorio.GestorDocumental.AlmacenamientoDocumental.StorageRoute;
using MiApp.Repository.Repositorio.GestorDocumental.EliminarDocumento;
using MiApp.Services.Service.GestorDocumental.AlmacenamientoDocumental.Physical;
using MiApp.Services.Service.GestorDocumental.EliminarDocumento.Transaction;
using Moq;
using Xunit;

namespace TramiteDiasVencimiento.Tests;

public sealed class StorageDeleteDbIntegrationTests
{
    [Fact]
    public async Task ExecuteAsync_ConcurrentRequests_ShouldCommitOneTransactionPerRequest()
    {
        var dbFactory = new Mock<IDbConnectionFactory>();
        var txStates = new ConcurrentBag<TxState>();

        dbFactory.Setup(x => x.GetOpenConnectionAsync("DA"))
            .ReturnsAsync(() =>
            {
                var txState = new TxState();
                var tx = new Mock<IDbTransaction>();
                tx.Setup(t => t.Commit()).Callback(() => txState.Committed = true);
                tx.Setup(t => t.Rollback()).Callback(() => txState.RolledBack = true);

                var conn = new Mock<IDbConnection>();
                conn.SetupGet(c => c.State).Returns(ConnectionState.Open);
                conn.Setup(c => c.BeginTransaction(IsolationLevel.Serializable)).Returns(tx.Object);
                txStates.Add(txState);
                return conn.Object;
            });

        var writeRepo = BuildWriteRepository();
        var coordinator = new StorageDeleteTransactionCoordinator(
            dbFactory.Object,
            writeRepo.Object,
            Mock.Of<IWorkflowDeleteRelationRepository>(),
            Mock.Of<IStorageRouteRepository>(),
            Mock.Of<IStorageFolderLegacyPolicy>(),
            Mock.Of<ILogger<StorageDeleteTransactionCoordinator>>());

        var tasks = Enumerable.Range(1, 8)
            .Select(i => coordinator.ExecuteAsync(BuildContext(i, $"req-{i:D2}")));
        var results = await Task.WhenAll(tasks);

        Assert.Equal(8, results.Length);
        Assert.All(results, r => Assert.True(r.Success));
        Assert.Equal(8, txStates.Count);
        Assert.All(txStates, s =>
        {
            Assert.True(s.Committed);
            Assert.False(s.RolledBack);
        });
    }

    [Fact]
    public async Task ExecuteAsync_MixedRequests_ShouldRollbackOnlyFailingTransaction()
    {
        var dbFactory = new Mock<IDbConnectionFactory>();
        var txStates = new ConcurrentBag<TxState>();

        dbFactory.Setup(x => x.GetOpenConnectionAsync("DA"))
            .ReturnsAsync(() =>
            {
                var txState = new TxState();
                var tx = new Mock<IDbTransaction>();
                tx.Setup(t => t.Commit()).Callback(() => txState.Committed = true);
                tx.Setup(t => t.Rollback()).Callback(() => txState.RolledBack = true);

                var conn = new Mock<IDbConnection>();
                conn.SetupGet(c => c.State).Returns(ConnectionState.Open);
                conn.Setup(c => c.BeginTransaction(IsolationLevel.Serializable)).Returns(tx.Object);
                txStates.Add(txState);
                return conn.Object;
            });

        var writeRepo = BuildWriteRepository();
        writeRepo.Setup(x => x.DeleteDocumentAsync("GAB1", 200, It.IsAny<IDbConnection>(), It.IsAny<IDbTransaction>()))
            .ReturnsAsync(0);

        var coordinator = new StorageDeleteTransactionCoordinator(
            dbFactory.Object,
            writeRepo.Object,
            Mock.Of<IWorkflowDeleteRelationRepository>(),
            Mock.Of<IStorageRouteRepository>(),
            Mock.Of<IStorageFolderLegacyPolicy>(),
            Mock.Of<ILogger<StorageDeleteTransactionCoordinator>>());

        var successTask = coordinator.ExecuteAsync(BuildContext(100, "req-ok"));
        var failTask = coordinator.ExecuteAsync(BuildContext(200, "req-fail"));

        var successResult = await successTask;
        var failResult = await failTask;

        Assert.True(successResult.Success);
        Assert.False(failResult.Success);
        Assert.Equal("DELETE_DB_CONCURRENCY_CONFLICT", failResult.Code);

        Assert.Equal(2, txStates.Count);
        Assert.Equal(1, txStates.Count(s => s.Committed));
        Assert.Equal(1, txStates.Count(s => s.RolledBack));
    }

    private static Mock<IStorageDeleteWriteRepository> BuildWriteRepository()
    {
        var writeRepo = new Mock<IStorageDeleteWriteRepository>();

        writeRepo.Setup(x => x.LockDocumentAsync(
                It.IsAny<StorageDeleteSnapshot>(),
                It.IsAny<IDbConnection>(),
                It.IsAny<IDbTransaction>()))
            .ReturnsAsync((StorageDeleteSnapshot snapshot, IDbConnection _, IDbTransaction _) => new StorageDeleteLockedDocumentRow
            {
                IdAlmacen = snapshot.IdAlmacen,
                Disco = 2,
                Carpeta = 10,
                Paginas = snapshot.Paginas > 0 ? snapshot.Paginas : 1,
                UsuarioPropietarioGabinete = "USR1"
            });

        writeRepo.Setup(x => x.LockDiskAsync(
                "GAB1",
                2,
                It.IsAny<IDbConnection>(),
                It.IsAny<IDbTransaction>()))
            .ReturnsAsync(new StorageDeleteLockedDiskRow
            {
                Disco = 2,
                NombreGabinete = "GAB1",
                NumeroImagenes = 100,
                NumPagCarp = 100
            });

        writeRepo.Setup(x => x.DeleteDocumentAsync(
                "GAB1",
                It.IsAny<long>(),
                It.IsAny<IDbConnection>(),
                It.IsAny<IDbTransaction>()))
            .ReturnsAsync(1);

        writeRepo.Setup(x => x.UpdateDiskUsageAsync(
                "GAB1",
                2,
                It.IsAny<int>(),
                It.IsAny<IDbConnection>(),
                It.IsAny<IDbTransaction>()))
            .ReturnsAsync(1);

        writeRepo.Setup(x => x.UpdateDiskFolderPagesAsync(
                "GAB1",
                2,
                It.IsAny<int>(),
                It.IsAny<IDbConnection>(),
                It.IsAny<IDbTransaction>()))
            .ReturnsAsync(1);

        writeRepo.Setup(x => x.InsertDeleteLogAsync(
                It.IsAny<StorageDeleteSnapshot>(),
                It.IsAny<StorageDeleteRestrictionContext>(),
                It.IsAny<StorageDeleteLockedDocumentRow>(),
                It.IsAny<IDbConnection>(),
                It.IsAny<IDbTransaction>()))
            .ReturnsAsync(1);

        return writeRepo;
    }

    private static StorageDeleteRestrictionContext BuildContext(long idAlmacen, string requestId)
    {
        return new StorageDeleteRestrictionContext
        {
            IdAlmacen = idAlmacen,
            NombreGabinete = "GAB1",
            SourceModule = "GD_PRODUCCION",
            UsuarioId = 1001,
            DefaultDbAlias = "DA",
            RequestId = requestId,
            IpAddress = "127.0.0.1",
            Snapshot = new StorageDeleteSnapshot
            {
                IdAlmacen = idAlmacen,
                NombreGabinete = "GAB1",
                Disco = 2,
                Carpeta = 10,
                Paginas = 3,
                TipoDocumentoEstado = 1
            }
        };
    }

    private sealed class TxState
    {
        public bool Committed { get; set; }
        public bool RolledBack { get; set; }
    }
}
