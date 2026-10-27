using System.Data;
using MiApp.Models.Models.GestorDocumental.EliminarDocumento;
using MiApp.Repository.Repositorio.GestorDocumental.AlmacenamientoDocumental.StorageRoute;
using MiApp.Repository.Repositorio.DataAccess;
using MiApp.Repository.Repositorio.GestorDocumental.EliminarDocumento;
using MiApp.Services.Service.GestorDocumental.AlmacenamientoDocumental.Physical;
using MiApp.Services.Service.GestorDocumental.EliminarDocumento.Transaction;
using Microsoft.Extensions.Logging;
using Moq;
using MiApp.Services.Service.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud;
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
            writeRepo.Setup(x => x.InsertDeleteLogAsync(
                    It.IsAny<StorageDeleteSnapshot>(),
                    It.IsAny<StorageDeleteRestrictionContext>(),
                    It.IsAny<StorageDeleteLockedDocumentRow>(),
                    conn.Object,
                    tx.Object))
                .ReturnsAsync(1);

            var processing = new Mock<IStorageProcessingAdmissionService>();
            processing.Setup(x=>x.RevalidateAfterMutationAsync("DA","GAB1",99,It.IsAny<string>(),default))
                .Callback(()=>tx.Verify(x=>x.Commit(),Times.Once()))
                .Returns(Task.CompletedTask);
            var sut = new StorageDeleteTransactionCoordinator(
                dbFactory.Object,
                writeRepo.Object,
                Mock.Of<IWorkflowDeleteRelationRepository>(),
                Mock.Of<IStorageRouteRepository>(),
                Mock.Of<IStorageFolderLegacyPolicy>(),
                Mock.Of<ILogger<StorageDeleteTransactionCoordinator>>(), processing.Object);

            var result = await sut.ExecuteAsync(BuildContext());

            Assert.True(result.Success);
            processing.Verify(x=>x.RevalidateAfterMutationAsync("DA","GAB1",99,It.IsAny<string>(),default),Times.Once());
            Assert.Equal("DELETE_DB_OK", result.Code);
            Assert.NotNull(result.MutationReport);
            Assert.True(result.MutationReport!.DbCommitSuccess);
            Assert.Equal(0, result.MutationReport.ResponseAttachmentRowsFound);
            Assert.Equal(0, result.MutationReport.ResponseAttachmentRowsDeleted);
            Assert.True(result.MutationReport.ResponseAttachmentCleanupExecuted);
            Assert.False(result.MutationReport.ResponseAttachmentCleanupFailed);
            Assert.Equal(0, result.MutationReport.RowsAffected["update_disk_folder_pages"]);
            Assert.Equal(0, result.MutationReport.RowsAffected["delete_response_attachments"]);
            writeRepo.Verify(x => x.UpdateDiskFolderPagesAsync(
                It.IsAny<string>(),
                It.IsAny<int>(),
                It.IsAny<int>(),
                It.IsAny<IDbConnection>(),
                It.IsAny<IDbTransaction>()), Times.Never);
            tx.Verify(x => x.Commit(), Times.Once);
            tx.Verify(x => x.Rollback(), Times.Never);
        }

        [Fact]
        public async Task ExecuteAsync_ShouldNotBlockDelete_WhenNumPagCarpIsZero()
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
                    Paginas = 861,
                    UsuarioPropietarioGabinete = "USR1"
                });
            writeRepo.Setup(x => x.LockDiskAsync("GAB1", 2, conn.Object, tx.Object))
                .ReturnsAsync(new StorageDeleteLockedDiskRow
                {
                    Disco = 2,
                    NombreGabinete = "GAB1",
                    NumeroImagenes = 32361,
                    NumPagCarp = 0
                });
            writeRepo.Setup(x => x.DeleteDocumentAsync("GAB1", 99, conn.Object, tx.Object)).ReturnsAsync(1);
            writeRepo.Setup(x => x.UpdateDiskUsageAsync("GAB1", 2, 31500, conn.Object, tx.Object)).ReturnsAsync(1);
            writeRepo.Setup(x => x.InsertDeleteLogAsync(
                    It.IsAny<StorageDeleteSnapshot>(),
                    It.IsAny<StorageDeleteRestrictionContext>(),
                    It.IsAny<StorageDeleteLockedDocumentRow>(),
                    conn.Object,
                    tx.Object))
                .ReturnsAsync(1);
            var logger = new Mock<ILogger<StorageDeleteTransactionCoordinator>>();

            var sut = new StorageDeleteTransactionCoordinator(
                dbFactory.Object,
                writeRepo.Object,
                Mock.Of<IWorkflowDeleteRelationRepository>(),
                Mock.Of<IStorageRouteRepository>(),
                Mock.Of<IStorageFolderLegacyPolicy>(),
                logger.Object);

            var result = await sut.ExecuteAsync(BuildContext());

            Assert.True(result.Success);
            Assert.Equal("DELETE_DB_OK", result.Code);
            Assert.Equal(0, result.MutationReport!.RowsAffected["update_disk_folder_pages"]);
            writeRepo.Verify(x => x.UpdateDiskUsageAsync(
                "GAB1",
                2,
                31500,
                conn.Object,
                tx.Object), Times.Once);
            writeRepo.Verify(x => x.UpdateDiskFolderPagesAsync(
                It.IsAny<string>(),
                It.IsAny<int>(),
                It.IsAny<int>(),
                It.IsAny<IDbConnection>(),
                It.IsAny<IDbTransaction>()), Times.Never);
            logger.VerifyLog(LogLevel.Warning, Times.AtLeastOnce());
            tx.Verify(x => x.Commit(), Times.Once);
            tx.Verify(x => x.Rollback(), Times.Never);
        }

        [Fact]
        public async Task ExecuteAsync_ShouldDeleteResponseAttachments_WhenRowsExist()
        {
            var tx = new Mock<IDbTransaction>();
            var conn = new Mock<IDbConnection>();
            conn.SetupGet(x => x.State).Returns(ConnectionState.Open);
            conn.Setup(x => x.BeginTransaction(IsolationLevel.Serializable)).Returns(tx.Object);

            var dbFactory = new Mock<IDbConnectionFactory>();
            dbFactory.Setup(x => x.GetOpenConnectionAsync("DA")).ReturnsAsync(conn.Object);

            var writeRepo = BuildSuccessfulWriteRepository(conn.Object, tx.Object);
            writeRepo.Setup(x => x.ResolveAnexosRespuestaByDocumentoAsync("GAB1", 99, conn.Object, tx.Object))
                .ReturnsAsync(new[]
                {
                    new StorageDeleteAnexoRespuestaRow
                    {
                        IdAnexoRespuesta = 10,
                        IdRespuestaRadicado = 20,
                        IdImagenGabinete = 99,
                        NombreGabinete = "GAB1",
                        NombreArchivo = "respuesta.pdf"
                    }
                });
            writeRepo.Setup(x => x.DeleteAnexosRespuestaByDocumentoAsync("GAB1", 99, conn.Object, tx.Object))
                .ReturnsAsync(1);

            var sut = new StorageDeleteTransactionCoordinator(
                dbFactory.Object,
                writeRepo.Object,
                Mock.Of<IWorkflowDeleteRelationRepository>(),
                Mock.Of<IStorageRouteRepository>(),
                Mock.Of<IStorageFolderLegacyPolicy>(),
                Mock.Of<ILogger<StorageDeleteTransactionCoordinator>>());

            var result = await sut.ExecuteAsync(BuildContext());

            Assert.True(result.Success);
            Assert.Equal(1, result.MutationReport!.ResponseAttachmentRowsFound);
            Assert.Equal(1, result.MutationReport.ResponseAttachmentRowsDeleted);
            Assert.Equal(1, result.MutationReport.RowsAffected["delete_response_attachments"]);
            writeRepo.Verify(x => x.DeleteAnexosRespuestaByDocumentoAsync("GAB1", 99, conn.Object, tx.Object), Times.Once);
            tx.Verify(x => x.Commit(), Times.Once);
            tx.Verify(x => x.Rollback(), Times.Never);
        }

        [Fact]
        public async Task ExecuteAsync_ShouldRollback_WhenResponseAttachmentCleanupRowsMismatch()
        {
            var tx = new Mock<IDbTransaction>();
            var conn = new Mock<IDbConnection>();
            conn.SetupGet(x => x.State).Returns(ConnectionState.Open);
            conn.Setup(x => x.BeginTransaction(IsolationLevel.Serializable)).Returns(tx.Object);

            var dbFactory = new Mock<IDbConnectionFactory>();
            dbFactory.Setup(x => x.GetOpenConnectionAsync("DA")).ReturnsAsync(conn.Object);

            var writeRepo = BuildSuccessfulWriteRepository(conn.Object, tx.Object);
            writeRepo.Setup(x => x.ResolveAnexosRespuestaByDocumentoAsync("GAB1", 99, conn.Object, tx.Object))
                .ReturnsAsync(new[]
                {
                    new StorageDeleteAnexoRespuestaRow
                    {
                        IdAnexoRespuesta = 10,
                        IdRespuestaRadicado = 20,
                        IdImagenGabinete = 99,
                        NombreGabinete = "GAB1",
                        NombreArchivo = "respuesta.pdf"
                    }
                });
            writeRepo.Setup(x => x.DeleteAnexosRespuestaByDocumentoAsync("GAB1", 99, conn.Object, tx.Object))
                .ReturnsAsync(0);

            var sut = new StorageDeleteTransactionCoordinator(
                dbFactory.Object,
                writeRepo.Object,
                Mock.Of<IWorkflowDeleteRelationRepository>(),
                Mock.Of<IStorageRouteRepository>(),
                Mock.Of<IStorageFolderLegacyPolicy>(),
                Mock.Of<ILogger<StorageDeleteTransactionCoordinator>>());

            var result = await sut.ExecuteAsync(BuildContext());

            Assert.False(result.Success);
            Assert.Equal("DELETE_RESPONSE_ATTACHMENT_CLEANUP_FAILED", result.Code);
            Assert.NotNull(result.MutationReport);
            Assert.Equal(1, result.MutationReport!.ResponseAttachmentRowsFound);
            Assert.Equal(0, result.MutationReport.ResponseAttachmentRowsDeleted);
            Assert.True(result.MutationReport.ResponseAttachmentCleanupFailed);
            Assert.True(result.MutationReport.RollbackExecuted);
            tx.Verify(x => x.Rollback(), Times.Once);
            tx.Verify(x => x.Commit(), Times.Never);
        }

        [Fact]
        public async Task ExecuteAsync_ShouldDeleteAllResponseAttachments_WhenMultipleRowsExist()
        {
            var tx = new Mock<IDbTransaction>();
            var conn = new Mock<IDbConnection>();
            conn.SetupGet(x => x.State).Returns(ConnectionState.Open);
            conn.Setup(x => x.BeginTransaction(IsolationLevel.Serializable)).Returns(tx.Object);

            var dbFactory = new Mock<IDbConnectionFactory>();
            dbFactory.Setup(x => x.GetOpenConnectionAsync("DA")).ReturnsAsync(conn.Object);

            var writeRepo = BuildSuccessfulWriteRepository(conn.Object, tx.Object);
            writeRepo.Setup(x => x.ResolveAnexosRespuestaByDocumentoAsync("GAB1", 99, conn.Object, tx.Object))
                .ReturnsAsync(new[]
                {
                    new StorageDeleteAnexoRespuestaRow { IdAnexoRespuesta = 10, IdRespuestaRadicado = 20, IdImagenGabinete = 99, NombreGabinete = "GAB1" },
                    new StorageDeleteAnexoRespuestaRow { IdAnexoRespuesta = 11, IdRespuestaRadicado = 21, IdImagenGabinete = 99, NombreGabinete = "GAB1" }
                });
            writeRepo.Setup(x => x.DeleteAnexosRespuestaByDocumentoAsync("GAB1", 99, conn.Object, tx.Object))
                .ReturnsAsync(2);
            var logger = new Mock<ILogger<StorageDeleteTransactionCoordinator>>();

            var sut = new StorageDeleteTransactionCoordinator(
                dbFactory.Object,
                writeRepo.Object,
                Mock.Of<IWorkflowDeleteRelationRepository>(),
                Mock.Of<IStorageRouteRepository>(),
                Mock.Of<IStorageFolderLegacyPolicy>(),
                logger.Object);

            var result = await sut.ExecuteAsync(BuildContext());

            Assert.True(result.Success);
            Assert.Equal(2, result.MutationReport!.ResponseAttachmentRowsFound);
            Assert.Equal(2, result.MutationReport.ResponseAttachmentRowsDeleted);
            Assert.Equal(2, result.MutationReport.RowsAffected["delete_response_attachments"]);
            logger.VerifyLog(LogLevel.Warning, Times.AtLeastOnce());
            tx.Verify(x => x.Commit(), Times.Once);
            tx.Verify(x => x.Rollback(), Times.Never);
        }

        [Fact]
        public async Task ExecuteAsync_ShouldRollback_WhenResponseAttachmentResolverThrows()
        {
            var tx = new Mock<IDbTransaction>();
            var conn = new Mock<IDbConnection>();
            conn.SetupGet(x => x.State).Returns(ConnectionState.Open);
            conn.Setup(x => x.BeginTransaction(IsolationLevel.Serializable)).Returns(tx.Object);

            var dbFactory = new Mock<IDbConnectionFactory>();
            dbFactory.Setup(x => x.GetOpenConnectionAsync("DA")).ReturnsAsync(conn.Object);

            var writeRepo = BuildSuccessfulWriteRepository(conn.Object, tx.Object);
            writeRepo.Setup(x => x.ResolveAnexosRespuestaByDocumentoAsync("GAB1", 99, conn.Object, tx.Object))
                .ThrowsAsync(new InvalidOperationException("resolver failed"));

            var sut = new StorageDeleteTransactionCoordinator(
                dbFactory.Object,
                writeRepo.Object,
                Mock.Of<IWorkflowDeleteRelationRepository>(),
                Mock.Of<IStorageRouteRepository>(),
                Mock.Of<IStorageFolderLegacyPolicy>(),
                Mock.Of<ILogger<StorageDeleteTransactionCoordinator>>());

            var result = await sut.ExecuteAsync(BuildContext());

            Assert.False(result.Success);
            Assert.Equal("DELETE_RESPONSE_ATTACHMENT_CLEANUP_FAILED", result.Code);
            AssertNoTechnicalTrace(result.Message, "resolver failed");
            Assert.True(result.MutationReport!.RollbackExecuted);
            tx.Verify(x => x.Rollback(), Times.Once);
            tx.Verify(x => x.Commit(), Times.Never);
        }

        [Fact]
        public async Task ExecuteAsync_ShouldRollback_WhenResponseAttachmentDeleteThrows()
        {
            var tx = new Mock<IDbTransaction>();
            var conn = new Mock<IDbConnection>();
            conn.SetupGet(x => x.State).Returns(ConnectionState.Open);
            conn.Setup(x => x.BeginTransaction(IsolationLevel.Serializable)).Returns(tx.Object);

            var dbFactory = new Mock<IDbConnectionFactory>();
            dbFactory.Setup(x => x.GetOpenConnectionAsync("DA")).ReturnsAsync(conn.Object);

            var writeRepo = BuildSuccessfulWriteRepository(conn.Object, tx.Object);
            writeRepo.Setup(x => x.ResolveAnexosRespuestaByDocumentoAsync("GAB1", 99, conn.Object, tx.Object))
                .ReturnsAsync(new[]
                {
                    new StorageDeleteAnexoRespuestaRow { IdAnexoRespuesta = 10, IdRespuestaRadicado = 20, IdImagenGabinete = 99, NombreGabinete = "GAB1" }
                });
            writeRepo.Setup(x => x.DeleteAnexosRespuestaByDocumentoAsync("GAB1", 99, conn.Object, tx.Object))
                .ThrowsAsync(new InvalidOperationException("delete failed"));

            var sut = new StorageDeleteTransactionCoordinator(
                dbFactory.Object,
                writeRepo.Object,
                Mock.Of<IWorkflowDeleteRelationRepository>(),
                Mock.Of<IStorageRouteRepository>(),
                Mock.Of<IStorageFolderLegacyPolicy>(),
                Mock.Of<ILogger<StorageDeleteTransactionCoordinator>>());

            var result = await sut.ExecuteAsync(BuildContext());

            Assert.False(result.Success);
            Assert.Equal("DELETE_RESPONSE_ATTACHMENT_CLEANUP_FAILED", result.Code);
            AssertNoTechnicalTrace(result.Message, "delete failed");
            Assert.True(result.MutationReport!.ResponseAttachmentCleanupFailed);
            Assert.True(result.MutationReport.RollbackExecuted);
            tx.Verify(x => x.Rollback(), Times.Once);
            tx.Verify(x => x.Commit(), Times.Never);
        }

        [Fact]
        public async Task ExecuteAsync_ShouldRollback_WhenResponseAttachmentRowIsInconsistent()
        {
            var tx = new Mock<IDbTransaction>();
            var conn = new Mock<IDbConnection>();
            conn.SetupGet(x => x.State).Returns(ConnectionState.Open);
            conn.Setup(x => x.BeginTransaction(IsolationLevel.Serializable)).Returns(tx.Object);

            var dbFactory = new Mock<IDbConnectionFactory>();
            dbFactory.Setup(x => x.GetOpenConnectionAsync("DA")).ReturnsAsync(conn.Object);

            var writeRepo = BuildSuccessfulWriteRepository(conn.Object, tx.Object);
            writeRepo.Setup(x => x.ResolveAnexosRespuestaByDocumentoAsync("GAB1", 99, conn.Object, tx.Object))
                .ReturnsAsync(new[]
                {
                    new StorageDeleteAnexoRespuestaRow { IdAnexoRespuesta = 10, IdRespuestaRadicado = 20, IdImagenGabinete = 100, NombreGabinete = "GAB1" }
                });

            var sut = new StorageDeleteTransactionCoordinator(
                dbFactory.Object,
                writeRepo.Object,
                Mock.Of<IWorkflowDeleteRelationRepository>(),
                Mock.Of<IStorageRouteRepository>(),
                Mock.Of<IStorageFolderLegacyPolicy>(),
                Mock.Of<ILogger<StorageDeleteTransactionCoordinator>>());

            var result = await sut.ExecuteAsync(BuildContext());

            Assert.False(result.Success);
            Assert.Equal("DELETE_RESPONSE_ATTACHMENT_INCONSISTENT", result.Code);
            Assert.True(result.MutationReport!.RollbackExecuted);
            writeRepo.Verify(x => x.DeleteAnexosRespuestaByDocumentoAsync(
                It.IsAny<string>(),
                It.IsAny<long>(),
                It.IsAny<IDbConnection>(),
                It.IsAny<IDbTransaction>()), Times.Never);
            tx.Verify(x => x.Rollback(), Times.Once);
            tx.Verify(x => x.Commit(), Times.Never);
        }

        [Fact]
        public async Task ExecuteAsync_ShouldFailBeforeMutation_WhenSnapshotIdAlmacenIsInvalid()
        {
            var dbFactory = new Mock<IDbConnectionFactory>();
            var writeRepo = new Mock<IStorageDeleteWriteRepository>();
            var sut = new StorageDeleteTransactionCoordinator(
                dbFactory.Object,
                writeRepo.Object,
                Mock.Of<IWorkflowDeleteRelationRepository>(),
                Mock.Of<IStorageRouteRepository>(),
                Mock.Of<IStorageFolderLegacyPolicy>(),
                Mock.Of<ILogger<StorageDeleteTransactionCoordinator>>());
            var context = BuildContext();
            context.Snapshot = new StorageDeleteSnapshot
            {
                IdAlmacen = 0,
                NombreGabinete = "GAB1",
                Disco = 2,
                Carpeta = 10,
                Paginas = 3,
                TipoDocumentoEstado = 1
            };

            var result = await sut.ExecuteAsync(context);

            Assert.False(result.Success);
            Assert.Equal("DELETE_DB_INCONSISTENT_STATE", result.Code);
            Assert.Null(result.MutationReport);
            dbFactory.Verify(x => x.GetOpenConnectionAsync(It.IsAny<string>()), Times.Never);
            writeRepo.Verify(x => x.LockDocumentAsync(
                It.IsAny<StorageDeleteSnapshot>(),
                It.IsAny<IDbConnection>(),
                It.IsAny<IDbTransaction>()), Times.Never);
        }

        [Fact]
        public async Task ExecuteAsync_ShouldFailBeforeMutation_WhenSnapshotNombreGabineteIsInvalid()
        {
            var dbFactory = new Mock<IDbConnectionFactory>();
            var writeRepo = new Mock<IStorageDeleteWriteRepository>();
            var sut = new StorageDeleteTransactionCoordinator(
                dbFactory.Object,
                writeRepo.Object,
                Mock.Of<IWorkflowDeleteRelationRepository>(),
                Mock.Of<IStorageRouteRepository>(),
                Mock.Of<IStorageFolderLegacyPolicy>(),
                Mock.Of<ILogger<StorageDeleteTransactionCoordinator>>());
            var context = BuildContext();
            context.Snapshot = new StorageDeleteSnapshot
            {
                IdAlmacen = 99,
                NombreGabinete = " ",
                Disco = 2,
                Carpeta = 10,
                Paginas = 3,
                TipoDocumentoEstado = 1
            };

            var result = await sut.ExecuteAsync(context);

            Assert.False(result.Success);
            Assert.Equal("DELETE_DB_INCONSISTENT_STATE", result.Code);
            Assert.Null(result.MutationReport);
            dbFactory.Verify(x => x.GetOpenConnectionAsync(It.IsAny<string>()), Times.Never);
            writeRepo.Verify(x => x.LockDocumentAsync(
                It.IsAny<StorageDeleteSnapshot>(),
                It.IsAny<IDbConnection>(),
                It.IsAny<IDbTransaction>()), Times.Never);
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
                Mock.Of<IWorkflowDeleteRelationRepository>(),
                Mock.Of<IStorageRouteRepository>(),
                Mock.Of<IStorageFolderLegacyPolicy>(),
                Mock.Of<ILogger<StorageDeleteTransactionCoordinator>>());

            var result = await sut.ExecuteAsync(BuildContext());

            Assert.False(result.Success);
            Assert.Equal("DELETE_ALREADY_REMOVED", result.Code);
            tx.Verify(x => x.Rollback(), Times.Once);
            tx.Verify(x => x.Commit(), Times.Never);
        }

        [Fact]
        public async Task ExecuteAsync_ShouldPreserveNumeroImagenes_WhenLegacyDeleteWouldMakeItNegative()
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
            writeRepo.Setup(x => x.DeleteDocumentAsync("GAB1", 99, conn.Object, tx.Object)).ReturnsAsync(1);
            writeRepo.Setup(x => x.UpdateDiskUsageAsync("GAB1", 2, 3, conn.Object, tx.Object)).ReturnsAsync(1);
            writeRepo.Setup(x => x.InsertDeleteLogAsync(
                    It.IsAny<StorageDeleteSnapshot>(),
                    It.IsAny<StorageDeleteRestrictionContext>(),
                    It.IsAny<StorageDeleteLockedDocumentRow>(),
                    conn.Object,
                    tx.Object))
                .ReturnsAsync(1);
            var logger = new Mock<ILogger<StorageDeleteTransactionCoordinator>>();

            var sut = new StorageDeleteTransactionCoordinator(
                dbFactory.Object,
                writeRepo.Object,
                Mock.Of<IWorkflowDeleteRelationRepository>(),
                Mock.Of<IStorageRouteRepository>(),
                Mock.Of<IStorageFolderLegacyPolicy>(),
                logger.Object);

            var result = await sut.ExecuteAsync(BuildContext());

            Assert.True(result.Success);
            Assert.Equal("DELETE_DB_OK", result.Code);
            writeRepo.Verify(x => x.UpdateDiskUsageAsync("GAB1", 2, 3, conn.Object, tx.Object), Times.Once);
            writeRepo.Verify(x => x.UpdateDiskFolderPagesAsync(
                It.IsAny<string>(),
                It.IsAny<int>(),
                It.IsAny<int>(),
                It.IsAny<IDbConnection>(),
                It.IsAny<IDbTransaction>()), Times.Never);
            logger.VerifyLog(LogLevel.Warning, Times.AtLeastOnce());
            tx.Verify(x => x.Commit(), Times.Once);
            tx.Verify(x => x.Rollback(), Times.Never);
        }

        [Fact]
        public async Task ExecuteAsync_ShouldClampExpedienteFoliosToZero_WhenDeleteWouldMakeThemNegative()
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
                    Paginas = 5,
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
            writeRepo.Setup(x => x.UpdateDiskUsageAsync("GAB1", 2, 15, conn.Object, tx.Object)).ReturnsAsync(1);
            writeRepo.Setup(x => x.ResolveInventarioLinkAsync(501, conn.Object, tx.Object))
                .ReturnsAsync(new StorageDeleteInventarioLinkRow
                {
                    IdRegistroProduccionDocumental = 501,
                    IdExpediente = 77,
                    NumeroFolios = 5
                });
            writeRepo.Setup(x => x.DeleteProduccionDocumentalAsync(501, conn.Object, tx.Object)).ReturnsAsync(1);
            writeRepo.Setup(x => x.DeleteIndiceElectronicoByInventarioAsync(501, conn.Object, tx.Object)).ReturnsAsync(1);
            writeRepo.Setup(x => x.LockExpedienteAsync(77, conn.Object, tx.Object))
                .ReturnsAsync(new StorageDeleteLockedExpedienteRow
                {
                    IdExpediente = 77,
                    NumeroFoliosContenidos = 2,
                    NumeroElectronicoContenido = 1,
                    OrdenIndice = 3,
                    UltimaPaginaIndice = 2
                });
            writeRepo.Setup(x => x.UpdateExpedienteIndiceAfterDeleteAsync(
                    It.Is<StorageDeleteLockedExpedienteRow>(e => e.IdExpediente == 77),
                    2,
                    0,
                    0,
                    conn.Object,
                    tx.Object))
                .ReturnsAsync(1);
            writeRepo.Setup(x => x.UpdateExpedienteFoliosElectronicosAsync(77, 1, 0, conn.Object, tx.Object))
                .ReturnsAsync(1);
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
                Mock.Of<IWorkflowDeleteRelationRepository>(),
                Mock.Of<IStorageRouteRepository>(),
                Mock.Of<IStorageFolderLegacyPolicy>(),
                Mock.Of<ILogger<StorageDeleteTransactionCoordinator>>());

            var context = BuildContextWithProduccionRecord();

            var result = await sut.ExecuteAsync(context);

            Assert.True(result.Success);
            Assert.Equal("DELETE_DB_OK", result.Code);
            Assert.Equal(1, result.MutationReport!.RowsAffected["update_expediente_indice"]);
            Assert.Equal(1, result.MutationReport.RowsAffected["update_expediente_folios"]);
            writeRepo.Verify(x => x.UpdateExpedienteIndiceAfterDeleteAsync(
                It.Is<StorageDeleteLockedExpedienteRow>(e => e.IdExpediente == 77),
                2,
                0,
                0,
                conn.Object,
                tx.Object), Times.Once);
            writeRepo.Verify(x => x.UpdateExpedienteFoliosElectronicosAsync(77, 1, 0, conn.Object, tx.Object), Times.Once);
            tx.Verify(x => x.Commit(), Times.Once);
            tx.Verify(x => x.Rollback(), Times.Never);
        }

        [Fact]
        public async Task ExecuteAsync_ShouldUpdateWorkflowReplacement_WhenSnapshotRequiresIt()
        {
            var tx = new Mock<IDbTransaction>();
            var conn = new Mock<IDbConnection>();
            conn.SetupGet(x => x.State).Returns(ConnectionState.Open);
            conn.Setup(x => x.BeginTransaction(IsolationLevel.Serializable)).Returns(tx.Object);
            var workflowTx = new Mock<IDbTransaction>();
            var workflowConn = new Mock<IDbConnection>();
            workflowConn.SetupGet(x => x.State).Returns(ConnectionState.Open);
            workflowConn.Setup(x => x.BeginTransaction(IsolationLevel.Serializable)).Returns(workflowTx.Object);

            var dbFactory = new Mock<IDbConnectionFactory>();
            dbFactory.Setup(x => x.GetOpenConnectionAsync("DA")).ReturnsAsync(conn.Object);
            dbFactory.Setup(x => x.GetOpenConnectionAsync("WF")).ReturnsAsync(workflowConn.Object);

            var writeRepo = BuildSuccessfulWriteRepository(conn.Object, tx.Object);
            var workflowRepo = new Mock<IWorkflowDeleteRelationRepository>();
            workflowRepo.Setup(x => x.UpdateWorkflowReplacementAsync(
                    It.IsAny<WorkflowDeleteReplacementUpdate>(),
                    workflowConn.Object,
                    workflowTx.Object))
                .ReturnsAsync(1);

            var sut = new StorageDeleteTransactionCoordinator(
                dbFactory.Object,
                writeRepo.Object,
                workflowRepo.Object,
                Mock.Of<IStorageRouteRepository>(),
                Mock.Of<IStorageFolderLegacyPolicy>(),
                Mock.Of<ILogger<StorageDeleteTransactionCoordinator>>());

            var context = BuildContextWithWorkflowReplacement();

            var result = await sut.ExecuteAsync(context);

            Assert.True(result.Success);
            Assert.Equal(100, result.MutationReport!.WorkflowReplacementDocumentId);
            Assert.Equal(1, result.MutationReport.RowsAffected["update_workflow_replacement"]);
            workflowRepo.Verify(x => x.UpdateWorkflowReplacementAsync(
                It.Is<WorkflowDeleteReplacementUpdate>(u => u.ReplacementDocumentId == 100),
                workflowConn.Object,
                workflowTx.Object), Times.Once);
            tx.Verify(x => x.Commit(), Times.Once);
            tx.Verify(x => x.Rollback(), Times.Never);
            workflowTx.Verify(x => x.Commit(), Times.Once);
            workflowTx.Verify(x => x.Rollback(), Times.Never);
        }

        [Fact]
        public async Task ExecuteAsync_ShouldRollback_WhenWorkflowReplacementUpdateAffectsNoRows()
        {
            var tx = new Mock<IDbTransaction>();
            var conn = new Mock<IDbConnection>();
            conn.SetupGet(x => x.State).Returns(ConnectionState.Open);
            conn.Setup(x => x.BeginTransaction(IsolationLevel.Serializable)).Returns(tx.Object);
            var workflowTx = new Mock<IDbTransaction>();
            var workflowConn = new Mock<IDbConnection>();
            workflowConn.SetupGet(x => x.State).Returns(ConnectionState.Open);
            workflowConn.Setup(x => x.BeginTransaction(IsolationLevel.Serializable)).Returns(workflowTx.Object);

            var dbFactory = new Mock<IDbConnectionFactory>();
            dbFactory.Setup(x => x.GetOpenConnectionAsync("DA")).ReturnsAsync(conn.Object);
            dbFactory.Setup(x => x.GetOpenConnectionAsync("WF")).ReturnsAsync(workflowConn.Object);

            var writeRepo = BuildSuccessfulWriteRepository(conn.Object, tx.Object);
            var workflowRepo = new Mock<IWorkflowDeleteRelationRepository>();
            workflowRepo.Setup(x => x.UpdateWorkflowReplacementAsync(
                    It.IsAny<WorkflowDeleteReplacementUpdate>(),
                    workflowConn.Object,
                    workflowTx.Object))
                .ReturnsAsync(0);

            var sut = new StorageDeleteTransactionCoordinator(
                dbFactory.Object,
                writeRepo.Object,
                workflowRepo.Object,
                Mock.Of<IStorageRouteRepository>(),
                Mock.Of<IStorageFolderLegacyPolicy>(),
                Mock.Of<ILogger<StorageDeleteTransactionCoordinator>>());

            var context = BuildContextWithWorkflowReplacement();

            var result = await sut.ExecuteAsync(context);

            Assert.False(result.Success);
            Assert.Equal("DELETE_DB_CONCURRENCY_CONFLICT", result.Code);
            tx.Verify(x => x.Rollback(), Times.Once);
            tx.Verify(x => x.Commit(), Times.Never);
            workflowTx.Verify(x => x.Rollback(), Times.Once);
            workflowTx.Verify(x => x.Commit(), Times.Never);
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

        private static StorageDeleteRestrictionContext BuildContextWithWorkflowReplacement()
        {
            return new StorageDeleteRestrictionContext
            {
                IdAlmacen = 99,
                NombreGabinete = "GAB1",
                SourceModule = "WORKFLOW",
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
                    TipoDocumentoEstado = 1,
                    WorkflowReplacementUpdate = new WorkflowDeleteReplacementUpdate
                    {
                        WorkflowDbAlias = "WF",
                        NombreRuta = "RUTA1",
                        IdTareaWorkflow = 77,
                        CurrentDocumentId = 99,
                        ReplacementDocumentId = 100
                    }
                }
            };
        }

        private static StorageDeleteRestrictionContext BuildContextWithProduccionRecord()
        {
            var context = BuildContext();
            context.Snapshot = new StorageDeleteSnapshot
            {
                IdAlmacen = 99,
                NombreGabinete = "GAB1",
                Disco = 2,
                Carpeta = 10,
                Paginas = 5,
                TipoDocumentoEstado = 1,
                HasProduccionRecord = true,
                ProduccionRecordId = 501
            };

            return context;
        }

        private static Mock<IStorageDeleteWriteRepository> BuildSuccessfulWriteRepository(
            IDbConnection conn,
            IDbTransaction tx)
        {
            var writeRepo = new Mock<IStorageDeleteWriteRepository>();
            writeRepo.Setup(x => x.LockDocumentAsync(It.IsAny<StorageDeleteSnapshot>(), conn, tx))
                .ReturnsAsync(new StorageDeleteLockedDocumentRow
                {
                    IdAlmacen = 99,
                    Disco = 2,
                    Carpeta = 10,
                    Paginas = 3,
                    UsuarioPropietarioGabinete = "USR1"
                });
            writeRepo.Setup(x => x.LockDiskAsync("GAB1", 2, conn, tx))
                .ReturnsAsync(new StorageDeleteLockedDiskRow
                {
                    Disco = 2,
                    NombreGabinete = "GAB1",
                    NumeroImagenes = 20,
                    NumPagCarp = 20
                });
            writeRepo.Setup(x => x.DeleteDocumentAsync("GAB1", 99, conn, tx)).ReturnsAsync(1);
            writeRepo.Setup(x => x.UpdateDiskUsageAsync("GAB1", 2, 17, conn, tx)).ReturnsAsync(1);
            writeRepo.Setup(x => x.ResolveAnexosRespuestaByDocumentoAsync("GAB1", 99, conn, tx))
                .ReturnsAsync(Array.Empty<StorageDeleteAnexoRespuestaRow>());
            writeRepo.Setup(x => x.InsertDeleteLogAsync(
                    It.IsAny<StorageDeleteSnapshot>(),
                    It.IsAny<StorageDeleteRestrictionContext>(),
                    It.IsAny<StorageDeleteLockedDocumentRow>(),
                    conn,
                    tx))
                .ReturnsAsync(1);

            return writeRepo;
        }

        private static void AssertNoTechnicalTrace(string message, string technicalMessage)
        {
            Assert.DoesNotContain(technicalMessage, message, StringComparison.OrdinalIgnoreCase);
            Assert.DoesNotContain("System.", message, StringComparison.OrdinalIgnoreCase);
            Assert.DoesNotContain(" at ", message, StringComparison.OrdinalIgnoreCase);
        }
    }
}
