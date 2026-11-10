using MiApp.Models.Models.GestorDocumental.AlmacenamientoDocumental.Physical;
using MiApp.Models.Models.GestorDocumental.AlmacenamientoDocumental.Inventario;
using MiApp.Models.Models.GestorDocumental.AlmacenamientoDocumental.Expediente;
using System.Collections.Generic;
using System.Data;
using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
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
using MiApp.Repository.DataAccess;
using MiApp.Repository.Repositorio.GestionCorrespondencia.GestionRespuesta.Core;
using MiApp.Repository.Repositorio.GestorDocumental.AlmacenamientoDocumental.Disk;
using MiApp.Repository.Repositorio.GestorDocumental.AlmacenamientoDocumental.Compensation;
using MiApp.Repository.Repositorio.GestorDocumental.AlmacenamientoDocumental.Expediente;
using MiApp.Repository.Repositorio.GestorDocumental.AlmacenamientoDocumental.Gabinete;
using MiApp.Services.Service.GestorDocumental.AlmacenamientoDocumental.AnexosRespuesta;
using MiApp.Services.Service.GestorDocumental.AlmacenamientoDocumental;
using MiApp.Services.Service.GestorDocumental.AlmacenamientoDocumental.Compensation;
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

        [Theory]
        [InlineData("conocida", false, false)]
        [InlineData("desconocida", false, false)]
        [InlineData("resultado_sin_causa", false, false)]
        [InlineData("conocida", true, false)]
        [InlineData("conocida", false, true)]
        public async Task HttpProduction_AnexoConservaCausaSinExponerDatos(string caso, bool fallaRollback, bool fallaCompensacion)
        {
            const string marcador = "PRIVATE_DOCUMENT_VALUE_498";
            const string codigo = StorageAnexoRespuestaErrorCatalog.InsertFailed;
            Exception proveedor = caso == "conocida"
                ? ExpedienteDetailTestFixture.Provider(1062, $"Duplicate entry '{marcador}' for key 'fixture_index'")
                : new InvalidOperationException($"Error con valor {marcador}");
            var motor = new Mock<IDapperCrudEngine>();
            motor.Setup(x => x.GetAllBeginTransAsync<StorageAnexoRespuestaSchemaColumnRow>(
                It.IsAny<QueryOptions>(), It.IsAny<IDbConnection>(), It.IsAny<IDbTransaction>(), false))
                .ReturnsAsync(new QueryResult<StorageAnexoRespuestaSchemaColumnRow> { Success = true, Data = ExpectedColumns() });
            motor.Setup(x => x.GetAllBeginTransAsync<StorageAnexoRespuestaParentValidationRow>(
                It.IsAny<QueryOptions>(), It.IsAny<IDbConnection>(), It.IsAny<IDbTransaction>(), true))
                .ReturnsAsync(new QueryResult<StorageAnexoRespuestaParentValidationRow>
                {
                    Success = true,
                    Data = [new() { IdRespuestaRadicado = 777, EstadoRespuesta = 0 }]
                });
            motor.Setup(x => x.GetAllBeginTransAsync<StorageAnexoRespuestaExistingRow>(
                It.IsAny<QueryOptions>(), It.IsAny<IDbConnection>(), It.IsAny<IDbTransaction>(), true))
                .ReturnsAsync(new QueryResult<StorageAnexoRespuestaExistingRow> { Success = true });
            var dbFactory = new Mock<IDbConnectionFactory>();
            dbFactory.Setup(x => x.ProviderBsd()).Returns("mysql");
            var motorReal = new DapperCrudEngine(dbFactory.Object);
            QueryResult<int>? falloPersistencia = null;
            motor.Setup(x => x.InsertBeginTrandAsync(It.IsAny<QueryOptions>(), It.IsAny<object>(), It.IsAny<string>(),
                It.IsAny<IDbConnection>(), It.IsAny<IDbTransaction>(), true, "id_anexo_respuesta"))
                .Returns(async (QueryOptions options, object entity, string user, IDbConnection conn, IDbTransaction tx, bool returnKey, string key) =>
                {
                    falloPersistencia = caso == "resultado_sin_causa"
                        ? new QueryResult<int> { Success = false, ErrorMessage = marcador }
                        : await motorReal.InsertBeginTrandAsync(options, entity, user, conn, tx, returnKey, key);
                    return falloPersistencia;
                });

            using var logsTransaccion = new CloseRadicationHttpTests.CaptureProvider("AlmacenamientoDocumental");
            using var fabricaLogger = LoggerFactory.Create(builder => builder.AddProvider(logsTransaccion));
            var fixture = BuildFixture(new RespuestaRadicadoAnexoWriteRepository(motor.Object),
                fabricaLogger.CreateLogger<StorageTransactionCoordinator>());
            fixture.Connection.Setup(x => x.CreateCommand()).Throws(proveedor);
            if (fallaRollback)
                fixture.Transaction.Setup(x => x.Rollback()).Throws(new InvalidOperationException(marcador + "_SECONDARY"));

            var orquestador = new Mock<IDocumentStorageOrchestrator>();
            orquestador.Setup(x => x.ExecuteAsync(It.IsAny<StorageContext>())).Returns(async (StorageContext context) =>
            {
                context.PhysicalMetadata = BuildContext(ValidAnexo()).PhysicalMetadata;
                try
                {
                    await fixture.Coordinator.ExecuteAsync(context, BuildReservation());
                }
                catch (StorageTransactionException fallo) when (fallaCompensacion)
                {
                    var conexionFallida = new Mock<IDbConnectionFactory>();
                    conexionFallida.Setup(x => x.GetOpenConnectionAsync("DA"))
                        .ThrowsAsync(new InvalidOperationException(marcador + "_COMPENSATION"));
                    var compensacion = new StorageDbCompensationService(
                        conexionFallida.Object, Mock.Of<IStorageDbCompensationRepository>(),
                        Mock.Of<IExpedienteLegacyRepository>(), Mock.Of<IUnidadConservacionLegacyRepository>(),
                        fabricaLogger.CreateLogger<StorageDbCompensationService>());
                    var resultado = await compensacion.ExecuteAsync(new StorageCompensationDbPlan
                    {
                        RequestId = context.RequestId, DefaultDbAlias = "DA", NombreGabinete = "Contabil",
                        IdAlmacen = 16170, Disco = 2, NumeroPaginasDocumento = 1, PreviousFolderPages = 0, NewFolderPages = 1
                    });
                    Assert.Equal(StorageCompensationDbStatus.Failed, resultado.Estado);
                    Assert.DoesNotContain(marcador, resultado.ErrorMessage);
                    fallo.Data["StorageCompensationStatus"] = resultado.Estado.ToString();
                    throw;
                }
                throw new InvalidOperationException("El fixture debe fallar en persistencia.");
            });
            var (app, cliente, logs) = await StorageAnexoRespuestaHttpProductionTests.IniciarHost(orquestador.Object);
            await using var servidor = app;
            using var http = cliente;
            var requestId = "scrum498-persistencia-" + Guid.NewGuid().ToString("N");
            using var respuesta = await http.PostAsJsonAsync("/api/gestor-documental/almacenamiento", new AlmacenarDocumentoRequest
            {
                NombreGabinete = "Contabil",
                RutaTemporalId = "synthetic",
                NombreDocumento = "sintetico.pdf",
                RequestId = requestId,
                Trd = new() { IdTipoDocumento = 10 },
                Documentos = [new() { IdDocumento = "1", ArchivoTemporalId = "sintetico.pdf", NombreOriginal = "sintetico.pdf", Extension = ".pdf", NumeroPaginas = 1 }],
                AnexoRespuesta = new() { IdRespuestaRadicado = 777, NombreArchivo = marcador + ".pdf" }
            });
            var contenido = await respuesta.Content.ReadAsStringAsync();
            Assert.Equal(HttpStatusCode.InternalServerError, respuesta.StatusCode);
            Assert.DoesNotContain(marcador, contenido);
            using var json = JsonDocument.Parse(contenido);
            var cuerpo = json.RootElement;
            Assert.False(cuerpo.GetProperty("success").GetBoolean());
            Assert.Equal(codigo, cuerpo.GetProperty("errors")[0].GetProperty("Code").GetString());
            var meta = cuerpo.GetProperty("meta");
            Assert.Equal(requestId, meta.GetProperty("RequestId").GetString());
            var diagnostico = meta.GetProperty("Metadata");
            Assert.Equal("insert", diagnostico.GetProperty("Stage").GetString());
            Assert.Equal("StoreDocument", diagnostico.GetProperty("Operation").GetString());
            Assert.Equal(caso == "conocida" ? "MYSQL_1062" : null, diagnostico.GetProperty("TechnicalCode").GetString());
            Assert.Equal(caso == "conocida" ? "La base de datos rechazó una clave duplicada." : null,
                diagnostico.GetProperty("TechnicalDetail").GetString());
            Assert.Equal(fallaRollback, diagnostico.GetProperty("RollbackFailed").GetBoolean());
            Assert.Equal(fallaCompensacion, diagnostico.GetProperty("CompensationFailed").GetBoolean());
            Assert.NotNull(falloPersistencia);
            Assert.False(falloPersistencia.Success);
            fixture.Transaction.Verify(x => x.Rollback(), Times.Once);
            fixture.Transaction.Verify(x => x.Commit(), Times.Never);
            Assert.All(logsTransaccion.Entries, evento => Assert.Null(evento.Exception));
            Assert.DoesNotContain(marcador, string.Join(" ", logsTransaccion.Messages));
            if (fallaCompensacion)
                Assert.Contains(logsTransaccion.Entries, evento =>
                    Equals(evento.Fields.GetValueOrDefault("RequestId"), requestId)
                    && Equals(evento.Fields.GetValueOrDefault("ErrorCode"), "COMPENSATION_STEP_FAILED"));
            var eventoPublico = Assert.Single(logs.Entries, evento => evento.Fields.ContainsKey("ErrorCode"));
            Assert.Equal(requestId, eventoPublico.Fields["RequestId"]);
            Assert.Equal("insert", eventoPublico.Fields["Stage"]);
            Assert.Equal(codigo, eventoPublico.Fields["ErrorCode"]);
            Assert.Equal("error", eventoPublico.Fields["MetaStatus"]);
            Assert.Equal(25, eventoPublico.Fields["UsuarioId"]);
            Assert.True(eventoPublico.Fields.ContainsKey("DurationMs"));
            Assert.DoesNotContain(marcador, string.Join(" ", logs.Messages));
        }

        private static Fixture BuildFixture(IRespuestaRadicadoAnexoWriteRepository? repositorioReal = null,
            ILogger<StorageTransactionCoordinator>? logger = null)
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
            dbFactory.Setup(x => x.GetOpenConnectionAsync("DA")).ReturnsAsync(connection.Object);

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
                logger ?? Mock.Of<ILogger<StorageTransactionCoordinator>>(),
                gabineteStorageRepository: gabineteRepo.Object,
                respuestaRadicadoAnexoWriteRepository: repositorioReal ?? anexoRepository.Object,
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
