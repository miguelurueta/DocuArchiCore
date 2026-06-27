using MiApp.Models.Models.GestorDocumental.AlmacenamientoDocumental.Physical;
using MiApp.Models.Models.GestorDocumental.AlmacenamientoDocumental.Inventario;
using MiApp.Models.Models.GestorDocumental.AlmacenamientoDocumental.Expediente;
using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using System.Threading.Tasks;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Logging.Abstractions;
using Microsoft.Extensions.Options;
using Microsoft.Extensions.DependencyInjection;
using MiApp.DTOs.DTOs.Errors;
using MiApp.DTOs.DTOs.GestorDocumental.AlmacenamientoDocumental;
using MiApp.Models.Models.GestorDocumental.AlmacenamientoDocumental.AnexosRespuesta;
using MiApp.Models.Models.GestorDocumental.AlmacenamientoDocumental.Compensation;
using MiApp.Models.Models.GestorDocumental.AlmacenamientoDocumental.Core;
using MiApp.Models.Models.GestorDocumental.AlmacenamientoDocumental.Input;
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
using MiApp.Models.Models.GestorDocumental.AlmacenamientoDocumental.CabinetIndexProviders;
using MiApp.Services.Service.GestorDocumental.AlmacenamientoDocumental;
using MiApp.Services.Service.GestorDocumental.AlmacenamientoDocumental.CabinetIndexProviders;
using MiApp.Services.Service.GestorDocumental.AlmacenamientoDocumental.Compensation;
using MiApp.Services.Service.GestorDocumental.AlmacenamientoDocumental.Errors;
using MiApp.Services.Service.GestorDocumental.AlmacenamientoDocumental.Identity;
using MiApp.Services.Service.GestorDocumental.AlmacenamientoDocumental.Metadata;
using MiApp.Services.Service.GestorDocumental.AlmacenamientoDocumental.Physical;
using MiApp.Services.Service.GestorDocumental.AlmacenamientoDocumental.TemporaryUpload;
using MiApp.Services.Service.GestorDocumental.AlmacenamientoDocumental.Transaction;
using MiApp.Services.Service.GestorDocumental.AlmacenamientoDocumental.Validation;
using Moq;
using Xunit;

namespace TramiteDiasVencimiento.Tests
{
    public class AlmacenarDocumentoUseCaseTests
    {
        [Fact]
        public async Task ExecuteAsync_ShouldReturnValidation_WhenRequestIsNull()
        {
            var orchestrator = new Mock<IDocumentStorageOrchestrator>(MockBehavior.Strict);
            var logger = new Mock<ILogger<AlmacenarDocumentoUseCase>>();
            var useCase = new AlmacenarDocumentoUseCase(orchestrator.Object, logger.Object);

            var result = await useCase.ExecuteAsync(null!, "db", "usr", 1);

            Assert.False(result.success);
            Assert.Equal("validation", result.meta?.Status);
            Assert.False(string.IsNullOrWhiteSpace(result.meta?.RequestId));
            var error = Assert.IsType<AppError>(Assert.Single(result.errors!));
            Assert.Equal(StorageErrorCatalog.RequestNull, error.Code);
            Assert.Equal("La solicitud de almacenamiento esta vacia", error.Message);
        }

        [Fact]
        public async Task ExecuteAsync_ShouldReturnStoCode_WhenGabineteIsMissing()
        {
            var orchestrator = new Mock<IDocumentStorageOrchestrator>(MockBehavior.Strict);
            var useCase = new AlmacenarDocumentoUseCase(
                orchestrator.Object,
                NullLogger<AlmacenarDocumentoUseCase>.Instance);

            var result = await useCase.ExecuteAsync(new AlmacenarDocumentoRequest
            {
                RequestId = "req-gab",
                NombreGabinete = "",
                RutaTemporalId = "tmp",
                NombreDocumento = "doc.pdf",
                Documentos = new List<DocumentoEntradaDto>
                {
                    new DocumentoEntradaDto { IdDocumento = "1", ArchivoTemporalId = "file", NumeroPaginas = 1 }
                }
            }, "db", "usr", 1);

            Assert.False(result.success);
            Assert.Equal("req-gab", result.meta?.RequestId);
            var error = Assert.IsType<AppError>(Assert.Single(result.errors!));
            Assert.Equal(StorageErrorCatalog.GabineteRequired, error.Code);
            Assert.Equal("Debe indicar el gabinete donde se almacenara el documento", error.Message);
            orchestrator.Verify(x => x.ExecuteAsync(It.IsAny<StorageContext>()), Times.Never);
        }

        [Fact]
        public async Task ExecuteAsync_ShouldMapTransactionException_ToSafeStoError()
        {
            var orchestrator = new Mock<IDocumentStorageOrchestrator>();
            orchestrator
                .Setup(x => x.ExecuteAsync(It.IsAny<StorageContext>()))
                .ThrowsAsync(new StorageTransactionException("SELECT * FROM system1 WHERE password=secret"));
            var useCase = new AlmacenarDocumentoUseCase(
                orchestrator.Object,
                NullLogger<AlmacenarDocumentoUseCase>.Instance);

            var result = await useCase.ExecuteAsync(BuildValidRequest("req-db"), "db", "usr", 1);

            Assert.False(result.success);
            Assert.Equal("error", result.meta?.Status);
            var error = Assert.IsType<AppError>(Assert.Single(result.errors!));
            Assert.Equal(StorageErrorCatalog.TransactionFailed, error.Code);
            Assert.Equal("No fue posible completar el almacenamiento. Intente nuevamente", error.Message);
            Assert.DoesNotContain("SELECT", result.message, StringComparison.OrdinalIgnoreCase);
            Assert.DoesNotContain("password=secret", result.message, StringComparison.OrdinalIgnoreCase);
        }

        [Fact]
        public async Task ExecuteAsync_ShouldMapPhysicalException_WithoutPhysicalPath()
        {
            var orchestrator = new Mock<IDocumentStorageOrchestrator>();
            orchestrator
                .Setup(x => x.ExecuteAsync(It.IsAny<StorageContext>()))
                .ThrowsAsync(new StoragePhysicalException(@"No existe D:\storage\contabil\file.pdf"));
            var useCase = new AlmacenarDocumentoUseCase(
                orchestrator.Object,
                NullLogger<AlmacenarDocumentoUseCase>.Instance);

            var result = await useCase.ExecuteAsync(BuildValidRequest("req-fs"), "db", "usr", 1);

            Assert.False(result.success);
            var error = Assert.IsType<AppError>(Assert.Single(result.errors!));
            Assert.Equal(StorageErrorCatalog.FileSystemCopyFailed, error.Code);
            Assert.DoesNotContain(@"D:\storage", result.message, StringComparison.OrdinalIgnoreCase);
            Assert.DoesNotContain(@"D:\storage", error.Message, StringComparison.OrdinalIgnoreCase);
        }

        [Fact]
        public async Task ExecuteAsync_ShouldMapPhysicalException_WithCompensationStatus()
        {
            var exception = new StoragePhysicalException("fallo post commit");
            exception.Data["StorageCompensationStatus"] = "Partial";
            var orchestrator = new Mock<IDocumentStorageOrchestrator>();
            orchestrator
                .Setup(x => x.ExecuteAsync(It.IsAny<StorageContext>()))
                .ThrowsAsync(exception);
            var useCase = new AlmacenarDocumentoUseCase(
                orchestrator.Object,
                NullLogger<AlmacenarDocumentoUseCase>.Instance);

            var result = await useCase.ExecuteAsync(BuildValidRequest("req-comp"), "db", "usr", 1);

            var error = Assert.IsType<AppError>(Assert.Single(result.errors!));
            Assert.Equal(StorageErrorCatalog.CompensationPersisted, error.Code);
            Assert.Equal("El almacenamiento quedo en revision tecnica", error.Message);
        }

        [Fact]
        public async Task ExecuteAsync_ShouldMapSuccessResponse_FromOrchestrator()
        {
            var orchestrator = new Mock<IDocumentStorageOrchestrator>();
            orchestrator
                .Setup(x => x.ExecuteAsync(It.IsAny<StorageContext>()))
                .ReturnsAsync((StorageContext ctx) => new AlmacenarDocumentoResult
                {
                    IdAlmacen = 99,
                    IdRegistroProduccionDocumental = 77,
                    NombreArchivoFinal = "final.pdf",
                    RequestId = ctx.RequestId,
                    Estado = StorageDocumentState.Completed
                });

            var logger = new Mock<ILogger<AlmacenarDocumentoUseCase>>();
            var useCase = new AlmacenarDocumentoUseCase(orchestrator.Object, logger.Object);

            var request = new AlmacenarDocumentoRequest
            {
                RequestId = "req-164",
                NombreGabinete = "g1",
                RutaTemporalId = "tmp-1",
                NombreDocumento = "doc.pdf",
                Documentos = new List<DocumentoEntradaDto>
                {
                    new DocumentoEntradaDto { IdDocumento = "1", ArchivoTemporalId = "f-1", NumeroPaginas = 1 }
                }
            };

            var result = await useCase.ExecuteAsync(request, "dbAlias", "usuario", 10);

            Assert.True(result.success);
            Assert.NotNull(result.data);
            Assert.Equal(99, result.data!.Documento.IdAlmacen);
            Assert.Equal(77, result.data.Documento.IdRegistroProduccionDocumental);
            Assert.Equal("final.pdf", result.data.Documento.NombreArchivoFinal);
            Assert.Equal("req-164", result.meta?.RequestId);
            Assert.Equal("1.1", result.meta?.ResponseVersion);

            orchestrator.Verify(x => x.ExecuteAsync(It.Is<StorageContext>(ctx =>
                ctx.RequestId == "req-164"
                && ctx.DefaultDbAlias == "dbAlias"
                && ctx.Usuario == "usuario"
                && ctx.UsuarioId == 10
                && ctx.NombreGabinete == "g1"
                && ctx.RutaTemporalId == "tmp-1"
                && ctx.NombreDocumento == "doc.pdf"
                && ctx.ArchivosTemporales.Count == 1
                && ctx.ArchivosTemporales[0] == "f-1")), Times.Once);
        }

        [Fact]
        public async Task ExecuteAsync_ShouldMapVersionedBlocks_WhenResultContainsExtensionEvidence()
        {
            var orchestrator = new Mock<IDocumentStorageOrchestrator>();
            orchestrator
                .Setup(x => x.ExecuteAsync(It.IsAny<StorageContext>()))
                .ReturnsAsync((StorageContext ctx) => new AlmacenarDocumentoResult
                {
                    IdAlmacen = 9967,
                    IdRegistroProduccionDocumental = 23040,
                    NombreArchivoFinal = "DIG00009967.pdf",
                    RequestId = ctx.RequestId,
                    Estado = StorageDocumentState.Completed,
                    AnexoRespuestaMutationReport = new StorageAnexoRespuestaMutationReport
                    {
                        RequestId = ctx.RequestId,
                        IdAnexoRespuesta = 150,
                        IdRespuestaRadicado = 672,
                        IdAlmacen = 9967,
                        NombreGabinete = "CORRESPO",
                        NombreArchivo = "soporte-respuesta.pdf",
                        RowsAffected = 1,
                        AnexoRespuestaCreated = true,
                        MutationStep = "insert_completed"
                    },
                    IndexProviderKey = "RADICACION",
                    IndexResolved = true,
                    IndexSourceTrace = "ra_respuesta_radicado",
                    WorkflowLogInserted = true,
                    IdTareaWorkflow = 933,
                    IdRutaWorkflow = 9
                });

            var useCase = new AlmacenarDocumentoUseCase(
                orchestrator.Object,
                NullLogger<AlmacenarDocumentoUseCase>.Instance);

            var result = await useCase.ExecuteAsync(BuildValidRequest("workflow-anexo-2600466700021-001"), "db", "usr", 1);

            Assert.True(result.success);
            Assert.Equal("OK", result.message);
            Assert.Equal("success", result.meta?.Status);
            Assert.Equal("workflow-anexo-2600466700021-001", result.meta?.RequestId);
            Assert.Equal("1.1", result.meta?.ResponseVersion);

            Assert.NotNull(result.data);
            Assert.Equal(9967, result.data!.Documento.IdAlmacen);
            Assert.Equal(23040, result.data.Documento.IdRegistroProduccionDocumental);
            Assert.Equal("DIG00009967.pdf", result.data.Documento.NombreArchivoFinal);

            Assert.NotNull(result.data.AnexoRespuesta);
            Assert.Equal(150, result.data.AnexoRespuesta!.IdAnexoRespuesta);
            Assert.Equal(672, result.data.AnexoRespuesta.IdRespuestaRadicado);
            Assert.Equal(9967, result.data.AnexoRespuesta.IdAlmacen);
            Assert.Equal("CORRESPO", result.data.AnexoRespuesta.NombreGabinete);
            Assert.Equal("soporte-respuesta.pdf", result.data.AnexoRespuesta.NombreArchivo);
            Assert.True(result.data.AnexoRespuesta.Created);

            Assert.NotNull(result.data.Indice);
            Assert.Equal("RADICACION", result.data.Indice!.ProviderKey);
            Assert.True(result.data.Indice.Resolved);
            Assert.Equal("ra_respuesta_radicado", result.data.Indice.SourceTrace);

            Assert.NotNull(result.data.Workflow);
            Assert.True(result.data.Workflow!.LogInserted);
            Assert.Equal(933, result.data.Workflow.IdTareaWorkflow);
            Assert.Equal(9, result.data.Workflow.IdRutaWorkflow);
        }

        [Fact]
        public async Task ExecuteAsync_ShouldResolveCabinetIndexBeforeOrchestrator_WhenSeedIsPresent()
        {
            var steps = new List<string>();
            var resolutionPoint = new Mock<ICabinetIndexResolutionPoint>(MockBehavior.Strict);
            resolutionPoint
                .Setup(x => x.ResolveAsync(It.IsAny<StorageContext>()))
                .Callback<StorageContext>(ctx =>
                {
                    steps.Add("cabinet-index");
                    ctx.CabinetIndexResolution = new StorageCabinetIndexResolution
                    {
                        ProviderName = "RADICACION",
                        ProviderVersion = "1.0.0",
                        CabinetName = ctx.NombreGabinete,
                        SourceModule = "RADICACION",
                        Fields = new[]
                        {
                            new StorageCabinetIndexField
                            {
                                LogicalName = "RADICADO_ORIGEN",
                                Value = "2026-000123"
                            }
                        },
                        ResolvedExpediente = new StorageExpedienteInputModel
                        {
                            IdExpediente = 575,
                            IdTipoExpediente = 12,
                            IdTipoUnidadDocumental = 3,
                            NombreExpediente = "EGRESOS 2026 ABRIL"
                        },
                        SourceTrace = "expediente_archivo"
                    };
                    ctx.StorageEffectiveCamposIndexacion = new[]
                    {
                        new StorageIndexFieldInputModel
                        {
                            NombreCampo = "RADICADO_ORIGEN",
                            Valor = "2026-000123"
                        }
                    };
                })
                .Returns(Task.CompletedTask);

            var orchestrator = new Mock<IDocumentStorageOrchestrator>(MockBehavior.Strict);
            orchestrator
                .Setup(x => x.ExecuteAsync(It.IsAny<StorageContext>()))
                .Callback<StorageContext>(ctx =>
                {
                    steps.Add("orchestrator");
                    Assert.NotNull(ctx.CabinetIndexResolution);
                    Assert.NotNull(ctx.Command?.StorageExpediente);
                    Assert.Equal(575, ctx.Command!.StorageExpediente!.IdExpediente);
                    Assert.Equal(12, ctx.Command.StorageExpediente.IdTipoExpediente);
                    Assert.Equal(3, ctx.Command.StorageExpediente.IdTipoUnidadDocumental);
                    Assert.Equal("EGRESOS 2026 ABRIL", ctx.Command.StorageExpediente.NombreExpediente);
                    Assert.Contains(ctx.StorageEffectiveCamposIndexacion, field =>
                        field.NombreCampo == "RADICADO_ORIGEN"
                        && field.Valor == "2026-000123");
                })
                .ReturnsAsync((StorageContext ctx) => new AlmacenarDocumentoResult
                {
                    IdAlmacen = 99,
                    IdRegistroProduccionDocumental = 77,
                    NombreArchivoFinal = "final.pdf",
                    RequestId = ctx.RequestId,
                    Estado = StorageDocumentState.Completed
                });

            var useCase = new AlmacenarDocumentoUseCase(
                orchestrator.Object,
                resolutionPoint.Object,
                NullLogger<AlmacenarDocumentoUseCase>.Instance);

            var result = await useCase.ExecuteAsync(BuildValidRequestWithCabinetIndexSeed("req-cab"), "db", "usr", 1);

            Assert.True(result.success);
            Assert.Equal(new[] { "cabinet-index", "orchestrator" }, steps);
            resolutionPoint.Verify(x => x.ResolveAsync(It.IsAny<StorageContext>()), Times.Once);
            orchestrator.Verify(x => x.ExecuteAsync(It.IsAny<StorageContext>()), Times.Once);
        }

        [Fact]
        public async Task ExecuteAsync_ShouldStopBeforeOrchestrator_WhenCabinetIndexResolutionFails()
        {
            var resolutionPoint = new Mock<ICabinetIndexResolutionPoint>(MockBehavior.Strict);
            resolutionPoint
                .Setup(x => x.ResolveAsync(It.IsAny<StorageContext>()))
                .ThrowsAsync(new StorageValidationException(new[]
                {
                    new StorageError
                    {
                        Code = "CABIDX_POLICY_NOT_FOUND",
                        Message = "Policy RADICACION requerida"
                    }
                }));

            var orchestrator = new Mock<IDocumentStorageOrchestrator>(MockBehavior.Strict);
            var useCase = new AlmacenarDocumentoUseCase(
                orchestrator.Object,
                resolutionPoint.Object,
                NullLogger<AlmacenarDocumentoUseCase>.Instance);

            var result = await useCase.ExecuteAsync(BuildValidRequestWithCabinetIndexSeed("req-cab-fail"), "db", "usr", 1);

            Assert.False(result.success);
            Assert.Equal("validation", result.meta?.Status);
            orchestrator.Verify(x => x.ExecuteAsync(It.IsAny<StorageContext>()), Times.Never);
            resolutionPoint.Verify(x => x.ResolveAsync(It.IsAny<StorageContext>()), Times.Once);
        }

        [Fact]
        public async Task ExecuteAsync_ShouldKeepLegacyFlow_WhenSeedAndIndexFieldsAreMissing()
        {
            var resolutionPoint = new Mock<ICabinetIndexResolutionPoint>(MockBehavior.Strict);
            var orchestrator = new Mock<IDocumentStorageOrchestrator>(MockBehavior.Strict);
            orchestrator
                .Setup(x => x.ExecuteAsync(It.IsAny<StorageContext>()))
                .ReturnsAsync((StorageContext ctx) => new AlmacenarDocumentoResult
                {
                    IdAlmacen = 99,
                    IdRegistroProduccionDocumental = 77,
                    NombreArchivoFinal = "final.pdf",
                    RequestId = ctx.RequestId,
                    Estado = StorageDocumentState.Completed
                });

            var useCase = new AlmacenarDocumentoUseCase(
                orchestrator.Object,
                resolutionPoint.Object,
                NullLogger<AlmacenarDocumentoUseCase>.Instance);

            var result = await useCase.ExecuteAsync(BuildValidRequest("req-legacy"), "db", "usr", 1);

            Assert.True(result.success);
            resolutionPoint.Verify(x => x.ResolveAsync(It.IsAny<StorageContext>()), Times.Never);
            orchestrator.Verify(x => x.ExecuteAsync(It.IsAny<StorageContext>()), Times.Once);
        }

        [Fact]
        public async Task ServiceProvider_ShouldInjectCabinetIndexResolutionPoint_WhenRegistered()
        {
            var resolutionPoint = new Mock<ICabinetIndexResolutionPoint>(MockBehavior.Strict);
            resolutionPoint
                .Setup(x => x.ResolveAsync(It.IsAny<StorageContext>()))
                .Returns(Task.CompletedTask);

            var largeUpload = new Mock<IStorageLargeUploadService>(MockBehavior.Strict);
            largeUpload
                .Setup(x => x.EnsureCompletedAsync("tmp-1", It.IsAny<IReadOnlyList<string>>(), 1))
                .Returns(Task.CompletedTask);

            var orchestrator = new Mock<IDocumentStorageOrchestrator>(MockBehavior.Strict);
            orchestrator
                .Setup(x => x.ExecuteAsync(It.IsAny<StorageContext>()))
                .ReturnsAsync((StorageContext ctx) => new AlmacenarDocumentoResult
                {
                    IdAlmacen = 99,
                    IdRegistroProduccionDocumental = 77,
                    NombreArchivoFinal = "final.pdf",
                    RequestId = ctx.RequestId,
                    Estado = StorageDocumentState.Completed
                });

            var services = new ServiceCollection();
            services.AddSingleton(orchestrator.Object);
            services.AddSingleton(largeUpload.Object);
            services.AddSingleton(resolutionPoint.Object);
            services.AddSingleton<ILogger<AlmacenarDocumentoUseCase>>(NullLogger<AlmacenarDocumentoUseCase>.Instance);
            services.AddTransient<AlmacenarDocumentoUseCase>();

            var useCase = services.BuildServiceProvider().GetRequiredService<AlmacenarDocumentoUseCase>();

            var result = await useCase.ExecuteAsync(BuildValidRequestWithCabinetIndexSeed("req-di"), "db", "usr", 1);

            Assert.True(result.success);
            largeUpload.Verify(x => x.EnsureCompletedAsync("tmp-1", It.IsAny<IReadOnlyList<string>>(), 1), Times.Once);
            resolutionPoint.Verify(x => x.ResolveAsync(It.IsAny<StorageContext>()), Times.Once);
            orchestrator.Verify(x => x.ExecuteAsync(It.IsAny<StorageContext>()), Times.Once);
        }

        [Fact]
        public async Task Orchestrator_ShouldThrowValidationException_WhenPipelineIsInvalid()
        {
            var logger = new Mock<ILogger<DocumentStorageOrchestrator>>();
            var pipeline = new Mock<IStorageValidationPipeline>();
            var metadata = new Mock<IStorageDocumentMetadataAnalyzer>();
            var pathResolver = new Mock<IStoragePathResolver>();
            var identityReservation = new Mock<IStorageIdentityReservationCoordinator>();
            var txCoordinator = new Mock<IStorageTransactionCoordinator>();
            var physicalExecutor = new Mock<IStoragePhysicalPhaseExecutor>();
            var dbCompensation = new Mock<IStorageDbCompensationService>();

            pipeline
                .Setup(x => x.ValidateAsync(It.IsAny<StorageContext>()))
                .ReturnsAsync(new StorageValidationResult
                {
                    IsValid = false,
                    Errors = new List<StorageError>
                    {
                        new StorageError { Code = "TEST", Message = "validation failed" }
                    }
                });

            var orchestrator = new DocumentStorageOrchestrator(
                logger.Object,
                pipeline.Object,
                metadata.Object,
                pathResolver.Object,
                identityReservation.Object,
                txCoordinator.Object,
                physicalExecutor.Object,
                dbCompensation.Object);

            await Assert.ThrowsAsync<StorageValidationException>(() => orchestrator.ExecuteAsync(new StorageContext
            {
                DefaultDbAlias = "db",
                Usuario = "usr",
                UsuarioId = 1,
                RequestId = "req-abc",
                NombreGabinete = "g1",
                RutaTemporalId = "tmp-1",
                NombreDocumento = "doc.pdf",
                ArchivosTemporales = new List<string> { "f-1" }
            }));

            pipeline.Verify(x => x.ValidateAsync(It.IsAny<StorageContext>()), Times.Once);
            txCoordinator.Verify(x => x.ExecuteAsync(
                It.IsAny<StorageContext>(),
                It.IsAny<StorageIdentityReservationResult>()), Times.Never);
            physicalExecutor.Verify(x => x.ExecuteAsync(It.IsAny<StorageContext>(), It.IsAny<StorageTransactionResult>()), Times.Never);
        }

        [Fact]
        public async Task Orchestrator_ShouldNotResolveCabinetIndex_WhenContextAlreadyResolved()
        {
            var logger = new Mock<ILogger<DocumentStorageOrchestrator>>();
            var pipeline = new Mock<IStorageValidationPipeline>();
            var metadata = new Mock<IStorageDocumentMetadataAnalyzer>();
            var pathResolver = new Mock<IStoragePathResolver>();
            var cabinetIndexResolutionPoint = new Mock<ICabinetIndexResolutionPoint>(MockBehavior.Strict);
            var identityReservation = new Mock<IStorageIdentityReservationCoordinator>();
            var txCoordinator = new Mock<IStorageTransactionCoordinator>();
            var physicalExecutor = new Mock<IStoragePhysicalPhaseExecutor>();
            var dbCompensation = new Mock<IStorageDbCompensationService>();

            pipeline
                .Setup(x => x.ValidateAsync(It.IsAny<StorageContext>()))
                .ReturnsAsync(new StorageValidationResult
                {
                    IsValid = false,
                    Errors = new List<StorageError>
                    {
                        new StorageError { Code = "TEST", Message = "validation failed" }
                    }
                });

            var orchestrator = new DocumentStorageOrchestrator(
                logger.Object,
                pipeline.Object,
                metadata.Object,
                pathResolver.Object,
                cabinetIndexResolutionPoint.Object,
                identityReservation.Object,
                txCoordinator.Object,
                physicalExecutor.Object,
                dbCompensation.Object);

            await Assert.ThrowsAsync<StorageValidationException>(() => orchestrator.ExecuteAsync(new StorageContext
            {
                DefaultDbAlias = "db",
                Usuario = "usr",
                UsuarioId = 1,
                RequestId = "req-cab-resolved",
                NombreGabinete = "RADICACION",
                RutaTemporalId = "tmp-1",
                NombreDocumento = "doc.pdf",
                ArchivosTemporales = new List<string> { "f-1" },
                StorageCabinetIndexSeed = new StorageCabinetIndexSeedModel
                {
                    SourceModule = "RADICACION",
                    ProviderKey = "RADICACION",
                    Version = "1.0.0"
                },
                CabinetIndexResolution = new StorageCabinetIndexResolution
                {
                    ProviderName = "RADICACION",
                    ProviderVersion = "1.0.0",
                    CabinetName = "RADICACION",
                    SourceModule = "RADICACION",
                    Fields = new[]
                    {
                        new StorageCabinetIndexField
                        {
                            LogicalName = "RADICADO_ORIGEN",
                            Value = "2026-000123"
                        }
                    }
                },
                StorageEffectiveCamposIndexacion = new[]
                {
                    new StorageIndexFieldInputModel
                    {
                        NombreCampo = "RADICADO_ORIGEN",
                        Valor = "2026-000123"
                    }
                },
                Command = new AlmacenarDocumentoCommand
                {
                    NombreGabinete = "RADICACION",
                    RutaTemporalId = "tmp-1",
                    NombreDocumento = "doc.pdf",
                    RequestId = "req-cab-resolved",
                    StorageCabinetIndexSeed = new StorageCabinetIndexSeedModel
                    {
                        SourceModule = "RADICACION",
                        ProviderKey = "RADICACION",
                        Version = "1.0.0"
                    },
                    StorageDocumentos = new List<StorageDocumentInputModel>
                    {
                        new StorageDocumentInputModel
                        {
                            IdDocumento = "1",
                            ArchivoTemporalId = "f-1",
                            NumeroPaginas = 1
                        }
                    }
                }
            }));

            cabinetIndexResolutionPoint.Verify(x => x.ResolveAsync(It.IsAny<StorageContext>()), Times.Never);
            pipeline.Verify(x => x.ValidateAsync(It.IsAny<StorageContext>()), Times.Once);
        }

        [Fact]
        public async Task Orchestrator_ShouldExecuteDbCompensation_WhenPhysicalPhaseFailsAfterCommit()
        {
            var logger = new Mock<ILogger<DocumentStorageOrchestrator>>();
            var pipeline = new Mock<IStorageValidationPipeline>();
            var metadata = new Mock<IStorageDocumentMetadataAnalyzer>();
            var pathResolver = new Mock<IStoragePathResolver>();
            var identityReservation = new Mock<IStorageIdentityReservationCoordinator>();
            var txCoordinator = new Mock<IStorageTransactionCoordinator>();
            var physicalExecutor = new Mock<IStoragePhysicalPhaseExecutor>();
            var dbCompensation = new Mock<IStorageDbCompensationService>();

            pipeline
                .Setup(x => x.ValidateAsync(It.IsAny<StorageContext>()))
                .ReturnsAsync(new StorageValidationResult { IsValid = true });

            pathResolver
                .Setup(x => x.GetTemporaryFilePath("tmp-1", "f-1"))
                .Returns("C:\\tmp\\f-1.pdf");

            metadata
                .Setup(x => x.AnalyzeAsync(It.IsAny<StorageContext>(), It.IsAny<IReadOnlyList<string>>()))
                .ReturnsAsync(new StorageDocumentPhysicalMetadata
                {
                    NumeroPaginas = 3,
                    TamanoLegacy = "10 Kb",
                    TotalBytes = 10240,
                    Formato = ".PDF",
                    PaginasCalculadasDesdeArchivo = true
                });

            var txResult = new StorageTransactionResult
            {
                IdAlmacen = 1001,
                IdentityReservation = new StorageIdentityReservationResult
                {
                    Identity = new StorageIdentityModel
                    {
                        IdAlmacen = 1001,
                        Disco = 7,
                        Carpeta = 11,
                        NumeroPaginasCarpeta = 30
                    },
                    PreviousProxId = 1000,
                    NewProxId = 1001,
                    PreviousFolder = 11,
                    NewFolder = 11,
                    PreviousFolderPages = 27,
                    NewFolderPages = 30,
                    TamDisc = 572523149
                },
                IdRegistroProduccionDocumental = 500,
                Success = true,
                Estado = StorageDocumentState.Reserved,
                RequestId = "req-phys-fail",
                FechaEjecucion = System.DateTime.UtcNow,
                DuracionMs = 20,
                DiskUsageUpdated = true,
                WorkflowLogInserted = true
            };

            identityReservation
                .Setup(x => x.ReserveAsync(It.IsAny<StorageContext>()))
                .ReturnsAsync(txResult.IdentityReservation);

            txCoordinator
                .Setup(x => x.ExecuteAsync(
                    It.IsAny<StorageContext>(),
                    It.IsAny<StorageIdentityReservationResult>()))
                .ReturnsAsync(txResult);

            physicalExecutor
                .Setup(x => x.ExecuteAsync(It.IsAny<StorageContext>(), It.IsAny<StorageTransactionResult>()))
                .ThrowsAsync(new StoragePhysicalException("fallo copia archivo"));

            dbCompensation
                .Setup(x => x.ExecuteAsync(It.IsAny<StorageCompensationDbPlan>()))
                .ReturnsAsync(new StorageCompensationDbResult
                {
                    Estado = StorageCompensationDbStatus.Partial,
                    DiskUsageReverted = true,
                    GabineteDeleted = false,
                    InventarioAnnulled = true,
                    ExpedienteReverted = false,
                    UnidadReverted = false,
                    WorkflowLogDeleted = true,
                    AuditWritten = false,
                    ErrorMessage = "PARTIAL",
                    DuracionMs = 35
                });

            var orchestrator = new DocumentStorageOrchestrator(
                logger.Object,
                pipeline.Object,
                metadata.Object,
                pathResolver.Object,
                identityReservation.Object,
                txCoordinator.Object,
                physicalExecutor.Object,
                dbCompensation.Object);

            var context = new StorageContext
            {
                DefaultDbAlias = "db",
                Usuario = "usr",
                UsuarioId = 10,
                RequestId = "req-phys-fail",
                NombreGabinete = "GAB_TEST",
                RutaTemporalId = "tmp-1",
                NombreDocumento = "doc.pdf",
                ArchivosTemporales = new List<string> { "f-1" },
                Command = new AlmacenarDocumentoCommand
                {
                    NombreGabinete = "GAB_TEST",
                    RutaTemporalId = "tmp-1",
                    NombreDocumento = "doc.pdf",
                    RequestId = "req-phys-fail",
                    StorageDocumentos = new List<StorageDocumentInputModel>
                    {
                        new StorageDocumentInputModel
                        {
                            IdDocumento = "1",
                            ArchivoTemporalId = "f-1",
                            NumeroPaginas = 3
                        }
                    }
                }
            };

            await Assert.ThrowsAsync<StoragePhysicalException>(() => orchestrator.ExecuteAsync(context));

            dbCompensation.Verify(x => x.ExecuteAsync(It.Is<StorageCompensationDbPlan>(p =>
                p.RequestId == "req-phys-fail"
                && p.IdAlmacen == 1001
                && p.Disco == 7
                && p.NumeroPaginasDocumento == 3
                && p.NewFolderPages == 30
                && p.PreviousFolderPages == 27
                && p.IdRegistroProduccionDocumental == 500)), Times.Once);
        }
        [Fact]
        public async Task ExecuteAsync_ShouldAcceptCompletedUploadReference()
        {
            var tempRoot = Path.Combine(Path.GetTempPath(), "docuarchi-tests", Guid.NewGuid().ToString("N"));
            try
            {
                var optionsPath = Options.Create(new StoragePathOptions { Temp = tempRoot });
                var optionsUpload = Options.Create(new MiApp.Models.Models.GestorDocumental.AlmacenamientoDocumental.TemporaryUpload.StorageUploadOptions
                {
                    MaxFileSizeBytes = 1024 * 1024,
                    ChunkSizeBytes = 1024,
                    AllowedExtensions = new[] { ".pdf" },
                    TtlMinutes = 60
                });

                var pathResolver = new StorageUploadPathResolver(optionsPath);
                var sessionStore = new StorageUploadSessionStore(pathResolver);
                var largeUpload = new StorageLargeUploadService(
                    sessionStore,
                    pathResolver,
                    new StorageUploadPolicy(),
                    optionsUpload,
                    NullLogger<StorageLargeUploadService>.Instance);

                var init = await largeUpload.InitAsync(new MiApp.DTOs.DTOs.GestorDocumental.AlmacenamientoDocumental.TemporaryUpload.StorageUploadInitRequestDto
                {
                    NombreOriginal = "doc.pdf",
                    TamanoBytes = 4,
                    Extension = ".pdf",
                    NumeroChunks = 1
                }, usuarioId: 55);

                await largeUpload.UploadChunkAsync(
                    init.RutaTemporalId,
                    init.ArchivoTemporalId,
                    chunkIndex: 0,
                    totalChunks: 1,
                    contentLength: 4,
                    content: new MemoryStream(Encoding.UTF8.GetBytes("ABCD")),
                    usuarioId: 55);

                await largeUpload.CompleteAsync(init.RutaTemporalId, init.ArchivoTemporalId, usuarioId: 55);

                var orchestrator = new Mock<IDocumentStorageOrchestrator>();
                orchestrator
                    .Setup(x => x.ExecuteAsync(It.IsAny<StorageContext>()))
                    .ReturnsAsync(new AlmacenarDocumentoResult
                    {
                        IdAlmacen = 5000,
                        IdRegistroProduccionDocumental = 7000,
                        NombreArchivoFinal = "DIG00005000.pdf",
                        RequestId = "req-int",
                        Estado = StorageDocumentState.Completed
                    });

                var useCase = new AlmacenarDocumentoUseCase(
                    orchestrator.Object,
                    largeUpload,
                    NullLogger<AlmacenarDocumentoUseCase>.Instance);

                var result = await useCase.ExecuteAsync(new AlmacenarDocumentoRequest
                {
                    RequestId = "req-int",
                    NombreGabinete = "GAB_INTEGRATION",
                    RutaTemporalId = init.RutaTemporalId,
                    NombreDocumento = "doc.pdf",
                    Documentos = new List<DocumentoEntradaDto>
                    {
                        new DocumentoEntradaDto
                        {
                            IdDocumento = "1",
                            ArchivoTemporalId = init.ArchivoTemporalId,
                            NumeroPaginas = 1
                        }
                    }
                }, "db", "usr", 55);

                Assert.True(result.success);
                Assert.NotNull(result.data);
                Assert.Equal(5000, result.data!.Documento.IdAlmacen);
                orchestrator.Verify(x => x.ExecuteAsync(It.IsAny<StorageContext>()), Times.Once);
            }
            finally
            {
                if (Directory.Exists(tempRoot))
                {
                    Directory.Delete(tempRoot, true);
                }
            }
        }

        private static AlmacenarDocumentoRequest BuildValidRequest(string requestId)
        {
            return new AlmacenarDocumentoRequest
            {
                RequestId = requestId,
                NombreGabinete = "g1",
                RutaTemporalId = "tmp-1",
                NombreDocumento = "doc.pdf",
                Documentos = new List<DocumentoEntradaDto>
                {
                    new DocumentoEntradaDto
                    {
                        IdDocumento = "1",
                        ArchivoTemporalId = "f-1",
                        NombreOriginal = "doc.pdf",
                        Extension = ".pdf",
                        NumeroPaginas = 1
                    }
                }
            };
        }

        private static AlmacenarDocumentoRequest BuildValidRequestWithCabinetIndexSeed(string requestId)
        {
            return new AlmacenarDocumentoRequest
            {
                RequestId = requestId,
                NombreGabinete = "RADICACION",
                RutaTemporalId = "tmp-1",
                NombreDocumento = "doc.pdf",
                Documentos = new List<DocumentoEntradaDto>
                {
                    new DocumentoEntradaDto
                    {
                        IdDocumento = "1",
                        ArchivoTemporalId = "f-1",
                        NombreOriginal = "doc.pdf",
                        Extension = ".pdf",
                        NumeroPaginas = 1
                    }
                },
                CamposIndexacion = new List<CampoIndexacionDto>
                {
                    new CampoIndexacionDto
                    {
                        NombreCampo = "ID_TIPODOCUMENTO",
                        Valor = "15",
                        EsObligatorio = true
                    }
                },
                CabinetIndexSeed = new CabinetIndexSeedEnvelope
                {
                    SourceModule = "RADICACION",
                    ProviderKey = "RADICACION",
                    Version = "1.0.0"
                }
            };
        }
    }
}
