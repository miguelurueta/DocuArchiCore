using MiApp.Models.Models.GestorDocumental.AlmacenamientoDocumental.Physical;
using MiApp.Models.Models.GestorDocumental.AlmacenamientoDocumental.Metadata;
using MiApp.Models.Models.GestorDocumental.AlmacenamientoDocumental.Inventario;
using MiApp.Models.Models.GestorDocumental.AlmacenamientoDocumental.Expediente;
using System.Collections.Concurrent;
using System.Data;
using System.Collections.Generic;
using Microsoft.Extensions.Logging;
using MiApp.DTOs.DTOs.GestorDocumental.AlmacenamientoDocumental;
using MiApp.Models.Models.GestorDocumental.AlmacenamientoDocumental.Input;
using MiApp.Models.Models.GestorDocumental.AlmacenamientoDocumental.AnexosRespuesta;
using MiApp.Models.Models.GestorDocumental.AlmacenamientoDocumental.Compensation;
using MiApp.Models.Models.GestorDocumental.AlmacenamientoDocumental.Core;
using MiApp.Models.Models.GestorDocumental.AlmacenamientoDocumental.DiskQuota;
using MiApp.Models.Models.GestorDocumental.AlmacenamientoDocumental.Gabinete;
using MiApp.Models.Models.GestorDocumental.AlmacenamientoDocumental.Identity;
using MiApp.Models.Models.GestorDocumental.AlmacenamientoDocumental.IndiceElectronico;
using MiApp.Models.Models.GestorDocumental.AlmacenamientoDocumental.Naming;
using MiApp.Models.Models.GestorDocumental.AlmacenamientoDocumental.Options;
using MiApp.Models.Models.GestorDocumental.AlmacenamientoDocumental.Preindex;
using MiApp.Models.Models.GestorDocumental.AlmacenamientoDocumental.Validation;
using MiApp.Models.Models.GestorDocumental.AlmacenamientoDocumental.Workflow;
using MiApp.Models.Models.GestorDocumental.AlmacenamientoDocumental.Xml;
using MiApp.Models.Models.GestorDocumental.AlmacenamientoDocumental.Exceptions;
using MiApp.Repository.Repositorio.DataAccess;
using MiApp.Repository.Repositorio.GestorDocumental.AlmacenamientoDocumental.Disk;
using MiApp.Repository.Repositorio.GestorDocumental.AlmacenamientoDocumental.Gabinete;
using MiApp.Services.Service.GestorDocumental.AlmacenamientoDocumental.Identity;
using MiApp.Services.Service.GestorDocumental.AlmacenamientoDocumental.Transaction;
using Moq;
using Xunit;

namespace TramiteDiasVencimiento.Tests;

public sealed class StorageTransactionCoordinatorIntegrationTests
{
    [Fact]
    public async Task ExecuteAsync_ConcurrentRequests_ShouldCommitOneTransactionPerRequest()
    {
        var dbFactory = new Mock<IDbConnectionFactory>();
        var identityAllocator = BuildIdentityAllocator();
        var diskRepo = BuildDiskRepo();
        var gabineteRepo = BuildGabineteRepo();
        var txStates = new ConcurrentBag<TxState>();

        dbFactory.Setup(x => x.GetOpenConnectionAsync("db"))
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

        var coordinator = new StorageTransactionCoordinator(
            dbFactory.Object,
            identityAllocator.Object,
            diskRepo.Object,
            Mock.Of<ILogger<StorageTransactionCoordinator>>(),
            gabineteStorageRepository: gabineteRepo.Object);

        var tasks = Enumerable.Range(1, 10)
            .Select(i => coordinator.ExecuteAsync(
                BuildContext($"req-{i:D2}", $"rad-{i:D2}"),
                BuildReservation(2000 + i)));
        var results = await Task.WhenAll(tasks);

        Assert.Equal(10, results.Length);
        Assert.All(results, r => Assert.True(r.Success));
        Assert.Equal(10, txStates.Count);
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
        var diskRepo = BuildDiskRepo();
        var gabineteRepo = BuildGabineteRepo();
        var txStates = new ConcurrentBag<TxState>();

        dbFactory.Setup(x => x.GetOpenConnectionAsync("db"))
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

        var identityAllocator = new Mock<IStorageIdentityAllocator>();
        var failGabineteRepo = BuildGabineteRepo();
        failGabineteRepo.Setup(x => x.InsertAsync(
                It.IsAny<GabineteInsertModel>(),
                It.IsAny<IDbConnection>(),
                It.IsAny<IDbTransaction>()))
            .ThrowsAsync(new StorageTransactionException("forced failure"));

        var coordinator = new StorageTransactionCoordinator(
            dbFactory.Object,
                identityAllocator.Object,
                diskRepo.Object,
                Mock.Of<ILogger<StorageTransactionCoordinator>>(),
                gabineteStorageRepository: gabineteRepo.Object);
        var failingCoordinator = new StorageTransactionCoordinator(
            dbFactory.Object,
            identityAllocator.Object,
            diskRepo.Object,
            Mock.Of<ILogger<StorageTransactionCoordinator>>(),
            gabineteStorageRepository: failGabineteRepo.Object);

        var successTask = coordinator.ExecuteAsync(BuildContext("req-ok", "rad-ok"), BuildReservation(1001));
        var failTask = failingCoordinator.ExecuteAsync(BuildContext("req-fail", "rad-fail"), BuildReservation(1002));

        var successResult = await successTask;
        await Assert.ThrowsAsync<StorageTransactionException>(() => failTask);

        Assert.True(successResult.Success);
        Assert.Equal(2, txStates.Count);
        Assert.Equal(1, txStates.Count(s => s.Committed));
        Assert.Equal(1, txStates.Count(s => s.RolledBack));
    }

    private static Mock<IStorageIdentityAllocator> BuildIdentityAllocator()
    {
        var idCounter = 2000;
        var mock = new Mock<IStorageIdentityAllocator>();
        mock.Setup(x => x.ReserveAsync(It.IsAny<StorageContext>(), It.IsAny<IDbConnection>(), It.IsAny<IDbTransaction>()))
            .ReturnsAsync(() =>
            {
                var next = Interlocked.Increment(ref idCounter);
                return new StorageIdentityReservationResult
                {
                    Identity = new StorageIdentityModel
                    {
                        IdAlmacen = next,
                        Disco = 1,
                        Carpeta = 2,
                        NumeroPaginasCarpeta = 5
                    },
                    PreviousProxId = next - 1,
                    NewProxId = next,
                    PreviousFolder = 2,
                    NewFolder = 2,
                    PreviousFolderPages = 3,
                    NewFolderPages = 5,
                    TamDisc = 572523149
                };
            });
        return mock;
    }

    private static Mock<IStorageDiskQuotaRepository> BuildDiskRepo()
    {
        var mock = new Mock<IStorageDiskQuotaRepository>();
        mock.Setup(x => x.LockDiskStatusAsync("gab", 1, It.IsAny<IDbConnection>(), It.IsAny<IDbTransaction>()))
            .ReturnsAsync(new DiskQuotaStatusModel
            {
                Disco = 1,
                NombreGabinete = "gab",
                NumeroImagenes = 10,
                NumPagCarp = 3
            });
        mock.Setup(x => x.UpdateDiskUsageAsync(It.IsAny<DiskQuotaUpdateModel>(), It.IsAny<IDbConnection>(), It.IsAny<IDbTransaction>()))
            .ReturnsAsync(1);
        return mock;
    }

    private static StorageIdentityReservationResult BuildReservation(long idAlmacen)
    {
        return new StorageIdentityReservationResult
        {
            Identity = new StorageIdentityModel
            {
                IdAlmacen = idAlmacen,
                Disco = 1,
                Carpeta = 2,
                NumeroPaginasCarpeta = 5
            },
            PreviousProxId = idAlmacen - 1,
            NewProxId = idAlmacen,
            PreviousFolder = 2,
            NewFolder = 2,
            PreviousFolderPages = 3,
            NewFolderPages = 5,
            TamDisc = 572523149
        };
    }

    private static Mock<IGabineteStorageRepository> BuildGabineteRepo()
    {
        var mock = new Mock<IGabineteStorageRepository>();
        mock.Setup(x => x.InsertAsync(
                It.IsAny<GabineteInsertModel>(),
                It.IsAny<IDbConnection>(),
                It.IsAny<IDbTransaction>()))
            .ReturnsAsync(1);
        mock.Setup(x => x.UpdateByIdAsync(
                It.IsAny<string>(),
                It.IsAny<long>(),
                It.IsAny<IReadOnlyDictionary<string, object?>>(),
                It.IsAny<IDbConnection>(),
                It.IsAny<IDbTransaction>()))
            .ReturnsAsync(1);
        return mock;
    }

    private static StorageContext BuildContext(string requestId, string radicado)
    {
        return new StorageContext
        {
            DefaultDbAlias = "db",
            Usuario = "user",
            UsuarioId = 1,
            RequestId = requestId,
            NombreGabinete = "gab",
            RutaTemporalId = "tmp",
            NombreDocumento = "doc.pdf",
            ArchivosTemporales = ["tmp-1"],
            Command = new AlmacenarDocumentoCommand
            {
                NombreGabinete = "gab",
                RutaTemporalId = "tmp",
                NombreDocumento = "doc.pdf",
                RequestId = requestId,
                NumeroPaginasDeclaradas = 2,
                StorageTrd = new StorageTrdInputModel { IdTipoDocumento = 5 },
                StorageInventario = new StorageInventoryInputModel
                {
                    IdUsuarioGestion = 1,
                    IdEmpresa = 10,
                    Radicado = radicado
                },
                StorageDocumentos =
                [
                    new StorageDocumentInputModel
                    {
                        IdDocumento = "1",
                        ArchivoTemporalId = "tmp-1",
                        NumeroPaginas = 2
                    }
                ]
            }
        };
    }

    private sealed class TxState
    {
        public bool Committed { get; set; }
        public bool RolledBack { get; set; }
    }
}
