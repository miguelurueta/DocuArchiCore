using MiApp.Models.Models.GestorDocumental.AlmacenamientoDocumental.Physical;
using MiApp.Models.Models.GestorDocumental.AlmacenamientoDocumental.Inventario;
using MiApp.Models.Models.GestorDocumental.AlmacenamientoDocumental.Expediente;
using System.Collections.Generic;
using System.Data;
using System.Threading.Tasks;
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
using MiApp.Models.Models.GestorDocumental.AlmacenamientoDocumental.Enums;
using MiApp.Models.Models.GestorDocumental.AlmacenamientoDocumental.Exceptions;
using MiApp.Models.Models.GestorDocumental.AlmacenamientoDocumental.Metadata;
using MiApp.Repository.Repositorio.DataAccess;
using MiApp.Repository.Repositorio.GestionCorrespondencia.GestionRespuesta.Core;
using MiApp.Repository.Repositorio.GestorDocumental.AlmacenamientoDocumental.Disk;
using MiApp.Repository.Repositorio.GestorDocumental.AlmacenamientoDocumental.Gabinete;
using MiApp.Services.Service.GestorDocumental.AlmacenamientoDocumental.AnexosRespuesta;
using MiApp.Services.Service.GestorDocumental.AlmacenamientoDocumental.Errors;
using MiApp.Services.Service.GestorDocumental.AlmacenamientoDocumental.Identity;
using MiApp.Services.Service.GestorDocumental.AlmacenamientoDocumental.Transaction;
using MiApp.Services.Service.GestorDocumental.AlmacenamientoDocumental.Validation;
using Moq;
using Xunit;

namespace TramiteDiasVencimiento.Tests
{
    public sealed class StorageTransactionCoordinatorAnexoRespuestaTests
    {
        [Theory]
        [InlineData(0, null)]
        [InlineData(0, 0)]
        [InlineData(0, 7)]
        [InlineData(null, 0)]
        [InlineData(1, null)]
        [InlineData(1, 0)]
        [InlineData(1, 7)]
        public async Task AlmacenarAnexo_DebeInsertarUnaRelacionAntesDelCommit_SinAlterarElPadre(
            int? estadoRespuesta, int? estadoAprobacion)
        {
            var fixture = BuildFixture();
            var parent = new StorageAnexoRespuestaParentValidationRow
            {
                IdRespuestaRadicado = 777,
                EstadoRespuesta = estadoRespuesta,
                EstadoAprobacion = estadoAprobacion
            };
            fixture.AnexoRepository
                .Setup(x => x.ValidateRespuestaRadicadoAsync(777, fixture.Connection.Object, fixture.Transaction.Object))
                .ReturnsAsync(parent);
            var events = new List<string>();
            fixture.AnexoRepository
                .Setup(x => x.InsertAnexoRespuestaAsync(777, 16170, "Contabil", "documento-usuario.pdf",
                    fixture.Connection.Object, fixture.Transaction.Object, "usr"))
                .Callback(() => events.Add("insert"))
                .ReturnsAsync(99);
            fixture.Transaction.Setup(x => x.Commit()).Callback(() => events.Add("commit"));

            var result = await fixture.Coordinator.ExecuteAsync(BuildContext(ValidAnexo()), BuildReservation());

            Assert.True(result.Success);
            Assert.True(result.AnexoRespuestaMutationReport!.AnexoRespuestaCreated);
            Assert.Equal(99, result.AnexoRespuestaMutationReport.IdAnexoRespuesta);
            Assert.Equal(new[] { "insert", "commit" }, events);
            Assert.Equal(estadoRespuesta, parent.EstadoRespuesta);
            Assert.Equal(estadoAprobacion, parent.EstadoAprobacion);
            fixture.AnexoRepository.Verify(x => x.InsertAnexoRespuestaAsync(777, 16170, "Contabil", "documento-usuario.pdf",
                fixture.Connection.Object, fixture.Transaction.Object, "usr"), Times.Once);
            fixture.Transaction.Verify(x => x.Commit(), Times.Once);
            fixture.Transaction.Verify(x => x.Rollback(), Times.Never);
        }

        [Fact]
        public async Task ExecuteAsync_ShouldInsertAnexoRespuestaBeforeCommit_WhenMetadataIsValid()
        {
            var fixture = BuildFixture();
            var context = BuildContext(new StorageAnexoRespuestaInputModel
            {
                IdRespuestaRadicado = 777,
                NombreArchivo = " documento-usuario.pdf "
            });

            var result = await fixture.Coordinator.ExecuteAsync(context, BuildReservation());

            Assert.True(result.Success);
            Assert.NotNull(result.AnexoRespuestaMutationReport);
            Assert.True(result.AnexoRespuestaMutationReport!.AnexoRespuestaCreated);
            Assert.Equal("documento-usuario.pdf", result.AnexoRespuestaMutationReport.NombreArchivo);
            fixture.AnexoRepository.Verify(x => x.InsertAnexoRespuestaAsync(
                777,
                16170,
                "Contabil",
                "documento-usuario.pdf",
                fixture.Connection.Object,
                fixture.Transaction.Object,
                "usr"), Times.Once);
            fixture.Transaction.Verify(x => x.Commit(), Times.Once);
            fixture.Transaction.Verify(x => x.Rollback(), Times.Never);
        }

        [Fact]
        public async Task ExecuteAsync_ShouldTruncateFrontendFilenameBeforePersistence()
        {
            var fixture = BuildFixture();
            var longName = new string('a', 150) + ".pdf";
            var context = BuildContext(new StorageAnexoRespuestaInputModel
            {
                IdRespuestaRadicado = 777,
                NombreArchivo = longName
            });
            string? persistedName = null;

            fixture.AnexoRepository
                .Setup(x => x.InsertAnexoRespuestaAsync(
                    It.IsAny<long>(),
                    It.IsAny<long>(),
                    It.IsAny<string>(),
                    It.IsAny<string>(),
                    fixture.Connection.Object,
                    fixture.Transaction.Object,
                    It.IsAny<string>()))
                .Callback<long, long, string, string, IDbConnection, IDbTransaction, string>((_, _, _, name, _, _, _) => persistedName = name)
                .ReturnsAsync(99);

            var result = await fixture.Coordinator.ExecuteAsync(context, BuildReservation());

            Assert.True(result.Success);
            Assert.NotNull(persistedName);
            Assert.Equal(120, persistedName!.Length);
            Assert.Equal(persistedName, result.AnexoRespuestaMutationReport!.NombreArchivo);
        }

        [Fact]
        public async Task ExecuteAsync_ShouldSkipAnexoWrite_WhenAnexoRespuestaIsNull()
        {
            var fixture = BuildFixture();
            var context = BuildContext(anexoRespuesta: null);

            var result = await fixture.Coordinator.ExecuteAsync(context, BuildReservation());

            Assert.True(result.Success);
            Assert.Null(result.AnexoRespuestaMutationReport);
            fixture.AnexoRepository.Verify(x => x.ValidateSourceOfTruthAsync(
                It.IsAny<IDbConnection>(),
                It.IsAny<IDbTransaction>()), Times.Never);
            fixture.AnexoRepository.Verify(x => x.InsertAnexoRespuestaAsync(
                It.IsAny<long>(),
                It.IsAny<long>(),
                It.IsAny<string>(),
                It.IsAny<string>(),
                It.IsAny<IDbConnection>(),
                It.IsAny<IDbTransaction>(),
                It.IsAny<string>()), Times.Never);
            fixture.Transaction.Verify(x => x.Commit(), Times.Once);
        }

        [Fact]
        public async Task ExecuteAsync_ShouldRollback_WhenParentResponseIsNotFound()
        {
            var fixture = BuildFixture();
            fixture.AnexoRepository
                .Setup(x => x.ValidateRespuestaRadicadoAsync(777, fixture.Connection.Object, fixture.Transaction.Object))
                .ReturnsAsync((StorageAnexoRespuestaParentValidationRow?)null);

            var exception = await Assert.ThrowsAsync<StorageTransactionException>(() =>
                fixture.Coordinator.ExecuteAsync(BuildContext(ValidAnexo()), BuildReservation()));

            Assert.Equal(StorageAnexoRespuestaErrorCatalog.NotFound, exception.Data["StorageAnexoRespuestaErrorCode"]);
            fixture.Transaction.Verify(x => x.Rollback(), Times.Once);
            fixture.Transaction.Verify(x => x.Commit(), Times.Never);
        }

        [Fact]
        public async Task ExecuteAsync_ShouldRollback_WhenParentResponseIsInactive()
        {
            var fixture = BuildFixture();
            fixture.AnexoRepository
                .Setup(x => x.ValidateRespuestaRadicadoAsync(777, fixture.Connection.Object, fixture.Transaction.Object))
                .ReturnsAsync(new StorageAnexoRespuestaParentValidationRow
                {
                    IdRespuestaRadicado = 777,
                    EstadoRespuesta = -1,
                    EstadoAprobacion = 0
                });

            var exception = await Assert.ThrowsAsync<StorageTransactionException>(() =>
                fixture.Coordinator.ExecuteAsync(BuildContext(ValidAnexo()), BuildReservation()));

            Assert.Equal(StorageAnexoRespuestaErrorCatalog.Inactive, exception.Data["StorageAnexoRespuestaErrorCode"]);
            Assert.Equal(
                "No se puede subir el anexo porque la respuesta asociada no permite anexos: El estado de la respuesta asociada no permite adjuntar documentos.",
                exception.Message);
            fixture.Transaction.Verify(x => x.Rollback(), Times.Once);
            fixture.Transaction.Verify(x => x.Commit(), Times.Never);
        }

        [Fact]
        public async Task ExecuteAsync_ShouldRollback_WhenDuplicateRelationExists()
        {
            var fixture = BuildFixture();
            fixture.AnexoRepository
                .Setup(x => x.ExistsAnexoRespuestaAsync(777, 16170, "Contabil", fixture.Connection.Object, fixture.Transaction.Object))
                .ReturnsAsync(new StorageAnexoRespuestaExistingRow
                {
                    IdAnexoRespuesta = 33,
                    IdRespuestaRadicado = 777,
                    IdAlmacen = 16170,
                    NombreGabinete = "Contabil",
                    NombreArchivo = "documento-usuario.pdf"
                });

            var exception = await Assert.ThrowsAsync<StorageTransactionException>(() =>
                fixture.Coordinator.ExecuteAsync(BuildContext(ValidAnexo()), BuildReservation()));

            Assert.Equal(StorageAnexoRespuestaErrorCatalog.Duplicated, exception.Data["StorageAnexoRespuestaErrorCode"]);
            Assert.IsType<StorageAnexoRespuestaMutationReport>(exception.Data["StorageAnexoRespuestaMutationReport"]);
            fixture.Transaction.Verify(x => x.Rollback(), Times.Once);
            fixture.Transaction.Verify(x => x.Commit(), Times.Never);
        }

        [Fact]
        public async Task ExecuteAsync_ShouldRollbackWithFkCode_WhenInsertFailsByConstraint()
        {
            var fixture = BuildFixture();
            fixture.AnexoRepository
                .Setup(x => x.InsertAnexoRespuestaAsync(
                    777,
                    16170,
                    "Contabil",
                    "documento-usuario.pdf",
                    fixture.Connection.Object,
                    fixture.Transaction.Object,
                    "usr"))
                .ThrowsAsync(new System.InvalidOperationException("foreign key constraint fails"));

            var exception = await Assert.ThrowsAsync<StorageTransactionException>(() =>
                fixture.Coordinator.ExecuteAsync(BuildContext(ValidAnexo()), BuildReservation()));

            Assert.Equal(StorageAnexoRespuestaErrorCatalog.FkInvalid, exception.Data["StorageAnexoRespuestaErrorCode"]);
            fixture.Transaction.Verify(x => x.Rollback(), Times.Once);
            fixture.Transaction.Verify(x => x.Commit(), Times.Never);
        }

        [Fact]
        public async Task ExecuteAsync_ShouldRollbackWithInsertFailedCode_WhenInsertFailsWithoutConstraint()
        {
            var fixture = BuildFixture();
            fixture.AnexoRepository
                .Setup(x => x.InsertAnexoRespuestaAsync(
                    777,
                    16170,
                    "Contabil",
                    "documento-usuario.pdf",
                    fixture.Connection.Object,
                    fixture.Transaction.Object,
                    "usr"))
                .ThrowsAsync(new System.InvalidOperationException("insert failed"));

            var exception = await Assert.ThrowsAsync<StorageTransactionException>(() =>
                fixture.Coordinator.ExecuteAsync(BuildContext(ValidAnexo()), BuildReservation()));

            Assert.Equal(StorageAnexoRespuestaErrorCatalog.InsertFailed, exception.Data["StorageAnexoRespuestaErrorCode"]);
            fixture.Transaction.Verify(x => x.Rollback(), Times.Once);
            fixture.Transaction.Verify(x => x.Commit(), Times.Never);
        }

        private static Fixture BuildFixture()
        {
            var dbFactory = new Mock<IDbConnectionFactory>();
            var identityAllocator = new Mock<IStorageIdentityAllocator>();
            var diskRepo = new Mock<IStorageDiskQuotaRepository>();
            var gabineteRepo = BuildGabineteRepository();
            var anexoRepository = new Mock<IRespuestaRadicadoAnexoWriteRepository>();
            var connection = new Mock<IDbConnection>();
            var transaction = new Mock<IDbTransaction>();

            connection.SetupGet(x => x.State).Returns(ConnectionState.Open);
            connection.Setup(x => x.BeginTransaction(IsolationLevel.Serializable)).Returns(transaction.Object);
            dbFactory.Setup(x => x.GetOpenConnectionAsync("db")).ReturnsAsync(connection.Object);

            anexoRepository
                .Setup(x => x.ValidateSourceOfTruthAsync(connection.Object, transaction.Object))
                .ReturnsAsync(ExpectedColumns());
            anexoRepository
                .Setup(x => x.ValidateRespuestaRadicadoAsync(777, connection.Object, transaction.Object))
                .ReturnsAsync(new StorageAnexoRespuestaParentValidationRow
                {
                    IdRespuestaRadicado = 777,
                    EstadoRespuesta = 1,
                    EstadoAprobacion = 0
                });
            anexoRepository
                .Setup(x => x.ExistsAnexoRespuestaAsync(777, 16170, "Contabil", connection.Object, transaction.Object))
                .ReturnsAsync((StorageAnexoRespuestaExistingRow?)null);
            anexoRepository
                .Setup(x => x.InsertAnexoRespuestaAsync(777, 16170, "Contabil", "documento-usuario.pdf", connection.Object, transaction.Object, "usr"))
                .ReturnsAsync(99);

            var coordinator = new StorageTransactionCoordinator(
                dbFactory.Object,
                identityAllocator.Object,
                diskRepo.Object,
                Mock.Of<ILogger<StorageTransactionCoordinator>>(),
                gabineteStorageRepository: gabineteRepo.Object,
                respuestaRadicadoAnexoWriteRepository: anexoRepository.Object,
                anexoRespuestaValidator: new StorageAnexoRespuestaValidator(new StorageAnexoRespuestaErrorFactory()),
                anexoRespuestaErrorFactory: new StorageAnexoRespuestaErrorFactory(),
                anexoRespuestaMutationReportBuilder: new StorageAnexoRespuestaMutationReportBuilder());

            return new Fixture(coordinator, anexoRepository, connection, transaction);
        }

        private static StorageContext BuildContext(StorageAnexoRespuestaInputModel? anexoRespuesta)
        {
            return new StorageContext
            {
                DefaultDbAlias = "db",
                Usuario = "usr",
                UsuarioId = 141,
                RequestId = "SCRUM-250-tx",
                NombreGabinete = "Contabil",
                RutaTemporalId = "tmp",
                NombreDocumento = "doc.pdf",
                ArchivosTemporales = new[] { "af_1.pdf" },
                PhysicalMetadata = new StorageDocumentPhysicalMetadata
                {
                    TotalBytes = 100,
                    TamanoLegacy = "0.1 Kb",
                    Formato = ".PDF",
                    NumeroPaginas = 1,
                    PaginasCalculadasDesdeArchivo = true
                },
                Command = new AlmacenarDocumentoCommand
                {
                    NombreGabinete = "Contabil",
                    RutaTemporalId = "tmp",
                    NombreDocumento = "doc.pdf",
                    RequestId = "SCRUM-250-tx",
                    NumeroPaginasDeclaradas = 1,
                    StorageTrd = new StorageTrdInputModel { IdTipoDocumento = 10 },
                    StorageDocumentos = new[]
                    {
                        new StorageDocumentInputModel
                        {
                            IdDocumento = "1",
                            ArchivoTemporalId = "af_1.pdf",
                            NumeroPaginas = 1
                        }
                    },
                    StorageAnexoRespuesta = anexoRespuesta
                }
            };
        }

        private static StorageAnexoRespuestaInputModel ValidAnexo()
        {
            return new StorageAnexoRespuestaInputModel
            {
                IdRespuestaRadicado = 777,
                NombreArchivo = "documento-usuario.pdf"
            };
        }

        private static StorageIdentityReservationResult BuildReservation()
        {
            return new StorageIdentityReservationResult
            {
                Identity = new StorageIdentityModel
                {
                    IdAlmacen = 16170,
                    Disco = 2,
                    Carpeta = 1,
                    NumeroPaginasCarpeta = 1
                },
                PreviousProxId = 16169,
                NewProxId = 16170,
                PreviousFolder = 1,
                NewFolder = 1,
                PreviousFolderPages = 0,
                NewFolderPages = 1,
                TamDisc = 572523149
            };
        }

        private static Mock<IGabineteStorageRepository> BuildGabineteRepository()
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

        private static StorageAnexoRespuestaSchemaColumnRow[] ExpectedColumns()
        {
            return
            [
                new StorageAnexoRespuestaSchemaColumnRow { ColumnName = "id_anexo_respuesta", DataType = "int", IsNullable = "NO", ColumnKey = "PRI" },
                new StorageAnexoRespuestaSchemaColumnRow { ColumnName = "ra_respuesta_radicado_ID_RESPUESTA_RADICADO", DataType = "int", IsNullable = "NO" },
                new StorageAnexoRespuestaSchemaColumnRow { ColumnName = "id_imagen_gabinete", DataType = "int", IsNullable = "NO" },
                new StorageAnexoRespuestaSchemaColumnRow { ColumnName = "nombre_gabinete", DataType = "varchar", IsNullable = "NO", CharacterMaximumLength = 10 },
                new StorageAnexoRespuestaSchemaColumnRow { ColumnName = "nombre_archivo", DataType = "varchar", IsNullable = "NO", CharacterMaximumLength = 120 }
            ];
        }

        private sealed record Fixture(
            StorageTransactionCoordinator Coordinator,
            Mock<IRespuestaRadicadoAnexoWriteRepository> AnexoRepository,
            Mock<IDbConnection> Connection,
            Mock<IDbTransaction> Transaction);
    }
}
