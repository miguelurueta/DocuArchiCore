using MiApp.Models.Models.GestorDocumental.AlmacenamientoDocumental.Physical;
using MiApp.Models.Models.GestorDocumental.AlmacenamientoDocumental.Metadata;
using MiApp.Models.Models.GestorDocumental.AlmacenamientoDocumental.Inventario;
using MiApp.Models.Models.GestorDocumental.AlmacenamientoDocumental.Expediente;
using System.Collections.Generic;
using System.Linq;
using System.Text.Json;
using System.Threading.Tasks;
using Microsoft.Extensions.Logging.Abstractions;
using Microsoft.Extensions.Options;
using MiApp.DTOs.DTOs.GestorDocumental.AlmacenamientoDocumental;
using MiApp.Models.Models.GestorDocumental.AlmacenamientoDocumental.AnexosRespuesta;
using MiApp.Models.Models.GestorDocumental.AlmacenamientoDocumental.Compensation;
using MiApp.Models.Models.GestorDocumental.AlmacenamientoDocumental.Core;
using MiApp.Models.Models.GestorDocumental.AlmacenamientoDocumental.DiskQuota;
using MiApp.Models.Models.GestorDocumental.AlmacenamientoDocumental.Gabinete;
using MiApp.Models.Models.GestorDocumental.AlmacenamientoDocumental.Identity;
using MiApp.Models.Models.GestorDocumental.AlmacenamientoDocumental.IndiceElectronico;
using MiApp.Models.Models.GestorDocumental.AlmacenamientoDocumental.Input;
using MiApp.Models.Models.GestorDocumental.AlmacenamientoDocumental.Naming;
using MiApp.Models.Models.GestorDocumental.AlmacenamientoDocumental.Options;
using MiApp.Models.Models.GestorDocumental.AlmacenamientoDocumental.Preindex;
using MiApp.Models.Models.GestorDocumental.AlmacenamientoDocumental.Validation;
using MiApp.Models.Models.GestorDocumental.AlmacenamientoDocumental.Workflow;
using MiApp.Models.Models.GestorDocumental.AlmacenamientoDocumental.Xml;
using MiApp.Models.Models.GestorDocumental.AlmacenamientoDocumental.CabinetIndexProviders;
using MiApp.Models.Models.GestorDocumental.AlmacenamientoDocumental.Exceptions;
using MiApp.Services.Service.GestorDocumental.AlmacenamientoDocumental.CabinetIndexProviders;
using MiApp.Services.Service.GestorDocumental.AlmacenamientoDocumental.Metadata;
using MiApp.Services.Service.Mapping.GestorDocumental.AlmacenamientoDocumental;
using Xunit;

namespace TramiteDiasVencimiento.Tests.StorageEngine.CabinetIndexProviders
{
    public sealed class CabinetIndexContractAndFlowTests
    {
        [Fact]
        public void AlmacenarDocumentoRequest_ShouldAcceptNullCabinetIndexSeed()
        {
            var request = BuildRequest();

            Assert.Null(request.CabinetIndexSeed);
        }

        [Fact]
        public void SeedValidation_ShouldRejectInvalidSemver()
        {
            var context = BuildContext(new CabinetIndexSeedEnvelope
            {
                ProviderKey = "RADICACION",
                Version = "1",
                Payload = Payload("""{ "ModoResolucion": "RespuestaRadicado" }""")
            });
            var sut = new CabinetIndexSeedEnvelopeValidationService();

            var ex = Assert.Throws<StorageValidationException>(() => sut.Validate(context));

            Assert.Contains(ex.Errors, e => e.Code == CabinetIndexErrorCatalog.SeedVersionUnsupported);
        }

        [Fact]
        public void SeedValidation_ShouldRejectCommonContextDuplicationInPayload()
        {
            var context = BuildContext(new CabinetIndexSeedEnvelope
            {
                SourceModule = "RADICACION",
                ProviderKey = "RADICACION",
                Version = "1.0.0",
                Payload = Payload("""{ "IdRespuestaRadicado": 7788 }""")
            });
            var policy = new StorageCabinetIndexPolicyResolver(BuildPolicyCatalog()).Resolve(context);
            var sut = new CabinetIndexSeedEnvelopeValidationService();

            var ex = Assert.Throws<StorageValidationException>(() => sut.Validate(context, policy));

            Assert.Contains(ex.Errors, e => e.Code == CabinetIndexErrorCatalog.SeedPayloadInvalid);
        }

        [Fact]
        public void ExecutionContextBuilder_ShouldSeparateCommonContextAndSpecializedPayload()
        {
            var context = BuildContext(new CabinetIndexSeedEnvelope
            {
                SourceModule = "RADICACION",
                ProviderKey = "RADICACION",
                Version = "1.0.0",
                Payload = Payload("""{ "ModoResolucion": "RespuestaRadicado", "IdDocumentoOrigen": 456 }""")
            });
            var policy = new StorageCabinetIndexPolicyResolver(BuildPolicyCatalog()).Resolve(context);
            var sut = new CabinetIndexProviderExecutionContextBuilder();

            var result = sut.Build(context, policy);

            Assert.Equal("RADICACION", result.ProviderKey);
            Assert.Equal("REQ-001", result.CommonContext.RequestId);
            Assert.Equal(7788, result.CommonContext.StorageAnexoRespuesta!.IdRespuestaRadicado);
            Assert.True(result.SpecializedPayload!.Value.TryGetProperty("IdDocumentoOrigen", out _));
            Assert.False(result.SpecializedPayload!.Value.TryGetProperty("IdRespuestaRadicado", out _));
        }

        [Fact]
        public void SeedValidation_ShouldAllowProviderSpecificExternalPayload()
        {
            var context = BuildContext(new CabinetIndexSeedEnvelope
            {
                SourceModule = "RADICACION",
                ProviderKey = "RADICACION",
                Version = "1.0.0",
                Payload = Payload("""{ "ModoResolucion": "RadicadoExterno", "ProveedorExterno": "SII", "RadicadoExterno": "S002193503", "MatriculaSII": "453942" }""")
            });
            var policy = new StorageCabinetIndexPolicyResolver(BuildPolicyCatalog()).Resolve(context);
            var sut = new CabinetIndexSeedEnvelopeValidationService();

            sut.Validate(context, policy);
        }

        [Fact]
        public void EffectiveFields_ShouldKeepFrontendOwnedRadicacionTypeFields()
        {
            var context = BuildContext();
            var policy = new StorageCabinetIndexProviderPolicy
            {
                ProviderKey = "RADICACION",
                ProviderName = "RADICACION",
                FieldOwnership = new Dictionary<string, CabinetIndexFieldOwnershipStrategy>
                {
                    ["ID_TIPODOCUMENTO"] = CabinetIndexFieldOwnershipStrategy.FrontendOwned
                }
            };
            var resolution = new StorageCabinetIndexResolution
            {
                ProviderName = "RADICACION",
                ProviderVersion = "1.0.0",
                CabinetName = "RADICACION",
                SourceModule = "RADICACION",
                Fields = new[]
                {
                    new StorageCabinetIndexField
                    {
                        LogicalName = "ID_TIPODOCUMENTO",
                        Value = "99"
                    }
                }
            };
            var sut = new CabinetIndexEffectiveFieldsService(new CabinetIndexFieldOwnershipPolicy());

            var result = sut.Build(context, resolution, policy);

            Assert.Equal("15", result.StorageFields.Single(f => f.NombreCampo == "ID_TIPODOCUMENTO").Valor);
            Assert.Equal(1, result.OwnershipConflicts);
            Assert.NotEmpty(result.Warnings);
        }

        [Fact]
        public void EffectiveFields_ShouldKeepFrontendOwnedRadicacionTypeName()
        {
            var context = BuildContext();
            var policy = new StorageCabinetIndexProviderPolicy
            {
                ProviderKey = "RADICACION",
                ProviderName = "RADICACION",
                FieldOwnership = new Dictionary<string, CabinetIndexFieldOwnershipStrategy>
                {
                    ["TIPODOCUMENTO"] = CabinetIndexFieldOwnershipStrategy.FrontendOwned
                }
            };
            var resolution = new StorageCabinetIndexResolution
            {
                ProviderName = "RADICACION",
                ProviderVersion = "1.0.0",
                CabinetName = "RADICACION",
                SourceModule = "RADICACION",
                Fields = new[]
                {
                    new StorageCabinetIndexField
                    {
                        LogicalName = "TIPODOCUMENTO",
                        Value = "Documento origen"
                    }
                }
            };
            var sut = new CabinetIndexEffectiveFieldsService(new CabinetIndexFieldOwnershipPolicy());

            var result = sut.Build(context, resolution, policy);

            Assert.Equal("Respuesta a radicado", result.StorageFields.Single(f => f.NombreCampo == "TIPODOCUMENTO").Valor);
            Assert.Equal(1, result.OwnershipConflicts);
            Assert.Contains(result.Warnings, warning => warning.Contains("conserva request"));
        }

        [Fact]
        public void EffectiveFields_ShouldUseProviderOwnedWhenSourceExists()
        {
            var context = BuildContextWithFields(
            [
                new StorageIndexFieldInputModel { NombreCampo = "ID_AREA", Valor = "101" }
            ]);
            var policy = new StorageCabinetIndexProviderPolicy
            {
                ProviderKey = "RADICACION",
                ProviderName = "RADICACION",
                FieldOwnership = new Dictionary<string, CabinetIndexFieldOwnershipStrategy>
                {
                    ["ID_AREA"] = CabinetIndexFieldOwnershipStrategy.ProviderOwnedWhenSourceExists
                }
            };
            var resolution = BuildResolution(new StorageCabinetIndexField
            {
                LogicalName = "ID_AREA",
                Value = "11",
                Source = "EXPEDIENTE"
            });
            var sut = new CabinetIndexEffectiveFieldsService(new CabinetIndexFieldOwnershipPolicy());

            var result = sut.Build(context, resolution, policy);

            Assert.Equal("11", result.StorageFields.Single(f => f.NombreCampo == "ID_AREA").Valor);
            Assert.Contains(result.Warnings, warning => warning.Contains("conserva provider"));
        }

        [Fact]
        public void EffectiveFields_ShouldUseSeedFallbackWhenConditionalProviderHasNoValue()
        {
            var context = BuildContextWithFields(
            [
                new StorageIndexFieldInputModel { NombreCampo = "ID_SERIE", Valor = "201" }
            ]);
            var policy = new StorageCabinetIndexProviderPolicy
            {
                ProviderKey = "RADICACION",
                ProviderName = "RADICACION",
                FieldOwnership = new Dictionary<string, CabinetIndexFieldOwnershipStrategy>
                {
                    ["ID_SERIE"] = CabinetIndexFieldOwnershipStrategy.ProviderOwnedWhenSourceExists
                }
            };
            var resolution = BuildResolution(new StorageCabinetIndexField
            {
                LogicalName = "ID_SERIE",
                Value = ""
            });
            var sut = new CabinetIndexEffectiveFieldsService(new CabinetIndexFieldOwnershipPolicy());

            var result = sut.Build(context, resolution, policy);

            Assert.Equal("201", result.StorageFields.Single(f => f.NombreCampo == "ID_SERIE").Valor);
            Assert.Contains(result.Warnings, warning => warning.Contains("provider sin valor"));
        }

        [Fact]
        public void EffectiveFields_ShouldKeepProviderWinsForNonRadicacionProviderOwnedField()
        {
            var context = BuildContextWithFields(
            [
                new StorageIndexFieldInputModel { NombreCampo = "CAMPO_PROVIDER", Valor = "seed" }
            ]);
            var policy = new StorageCabinetIndexProviderPolicy
            {
                ProviderKey = "OTHER",
                ProviderName = "OTHER",
                FieldOwnership = new Dictionary<string, CabinetIndexFieldOwnershipStrategy>
                {
                    ["CAMPO_PROVIDER"] = CabinetIndexFieldOwnershipStrategy.ProviderOwned
                }
            };
            var resolution = BuildResolution(new StorageCabinetIndexField
            {
                LogicalName = "CAMPO_PROVIDER",
                Value = "provider"
            });
            var sut = new CabinetIndexEffectiveFieldsService(new CabinetIndexFieldOwnershipPolicy());

            var result = sut.Build(context, resolution, policy);

            Assert.Equal("provider", result.StorageFields.Single(f => f.NombreCampo == "CAMPO_PROVIDER").Valor);
        }

        [Fact]
        public void EffectiveFields_ShouldRejectDuplicateSeedFields()
        {
            var context = BuildContextWithFields(
            [
                new StorageIndexFieldInputModel { NombreCampo = "ID_AREA", Valor = "101" },
                new StorageIndexFieldInputModel { NombreCampo = "ID_AREA", Valor = "102" }
            ]);
            var sut = new CabinetIndexEffectiveFieldsService(new CabinetIndexFieldOwnershipPolicy());

            var ex = Assert.Throws<StorageValidationException>(() => sut.Build(context, null, null));

            Assert.Contains(ex.Errors, error => error.Code == CabinetIndexErrorCatalog.EffectiveFieldsInvalid);
        }

        [Fact]
        public void EffectiveFields_ShouldRejectDuplicateProviderFields()
        {
            var context = BuildContextWithFields(
            [
                new StorageIndexFieldInputModel { NombreCampo = "ID_AREA", Valor = "101" }
            ]);
            var resolution = BuildResolution(
                new StorageCabinetIndexField { LogicalName = "NOMBREAREA", Value = "Gestion" },
                new StorageCabinetIndexField { LogicalName = "NOMBREAREA", Value = "Gestion 2" });
            var sut = new CabinetIndexEffectiveFieldsService(new CabinetIndexFieldOwnershipPolicy());

            var ex = Assert.Throws<StorageValidationException>(() => sut.Build(context, resolution, null));

            Assert.Contains(ex.Errors, error => error.Code == CabinetIndexErrorCatalog.EffectiveFieldsInvalid);
        }

        [Fact]
        public void EffectiveFields_ShouldRejectRequiredEmptyField()
        {
            var context = BuildContextWithFields(
            [
                new StorageIndexFieldInputModel { NombreCampo = "ID_AREA", Valor = "", EsObligatorio = true }
            ]);
            var sut = new CabinetIndexEffectiveFieldsService(new CabinetIndexFieldOwnershipPolicy());

            var ex = Assert.Throws<StorageValidationException>(() => sut.Build(context, null, null));

            Assert.Contains(ex.Errors, error => error.Code == CabinetIndexErrorCatalog.EffectiveFieldsInvalid);
        }

        [Fact]
        public async Task ResolutionPoint_WithoutSeed_ShouldBuildEffectiveFieldsWithoutProvider()
        {
            var context = BuildContext();
            var sut = BuildResolutionPoint([]);

            await sut.ResolveAsync(context);

            Assert.Equal(2, context.StorageEffectiveCamposIndexacion.Count);
            Assert.Null(context.CabinetIndexResolution);
            Assert.Null(context.CabinetIndexProviderContext);
        }

        [Fact]
        public async Task ResolutionPoint_WithSeed_ShouldExecuteProviderOnceAndFillResolution()
        {
            var provider = new FakeCabinetIndexProvider();
            var context = BuildContext(new CabinetIndexSeedEnvelope
            {
                SourceModule = "RADICACION",
                ProviderKey = "RADICACION",
                Version = "1.0.0",
                Payload = Payload("""{ "ModoResolucion": "RespuestaRadicado", "IdDocumentoOrigen": 456 }""")
            });
            var sut = BuildResolutionPoint([provider]);

            await sut.ResolveAsync(context);

            Assert.Equal(1, provider.BuildCount);
            Assert.NotNull(context.CabinetIndexResolution);
            Assert.NotNull(context.CabinetIndexProviderContext);
            Assert.Contains(context.StorageEffectiveCamposIndexacion, f => f.NombreCampo == "RADICADO_ORIGEN" && f.Valor == "2026-000123");
        }

        [Fact]
        public async Task ResolutionPoint_WithSeedAndMissingProvider_ShouldFailBeforeResolution()
        {
            var context = BuildContext(new CabinetIndexSeedEnvelope
            {
                SourceModule = "RADICACION",
                ProviderKey = "RADICACION",
                Version = "1.0.0",
                Payload = Payload("""{ "ModoResolucion": "RespuestaRadicado" }""")
            });
            var sut = BuildResolutionPoint([]);

            var ex = await Assert.ThrowsAsync<StorageValidationException>(() => sut.ResolveAsync(context));

            Assert.Contains(ex.Errors, e => e.Code == CabinetIndexErrorCatalog.ProviderNotFound);
            Assert.Null(context.CabinetIndexResolution);
        }

        [Fact]
        public void PolicyCatalog_WithDuplicatePolicy_ShouldFailFast()
        {
            var catalog = new StorageCabinetIndexProviderPolicyCatalog(Options.Create(new CabinetIndexProviderCatalogOptions
            {
                Providers =
                [
                    new CabinetIndexProviderPolicyOptions
                    {
                        ProviderKey = "RADICACION",
                        ProviderName = "RADICACION",
                        ProviderVersion = "1.0.0"
                    },
                    new CabinetIndexProviderPolicyOptions
                    {
                        ProviderKey = "RADICACION",
                        ProviderName = "RADICACION",
                        ProviderVersion = "1.0.0"
                    }
                ]
            }));

            var ex = Assert.Throws<StorageValidationException>(() => catalog.Resolve("RADICACION", "1.0.0"));

            Assert.Contains(ex.Errors, e => e.Code == CabinetIndexErrorCatalog.PolicyAmbiguous);
        }

        [Fact]
        public void ProviderResolver_WithDuplicateProvider_ShouldFailFast()
        {
            var resolver = new StorageCabinetIndexProviderResolver(new IStorageCabinetIndexProvider[]
            {
                new FakeCabinetIndexProvider(),
                new FakeCabinetIndexProvider()
            });

            var ex = Assert.Throws<StorageValidationException>(() => resolver.Resolve(new StorageCabinetIndexProviderPolicy
            {
                ProviderKey = "RADICACION",
                ProviderName = "RADICACION",
                ProviderVersion = "1.0.0"
            }));

            Assert.Contains(ex.Errors, e => e.Code == CabinetIndexErrorCatalog.ProviderDuplicated);
        }

        [Fact]
        public async Task ResolutionPoint_WhenProviderReturnsNull_ShouldFailBeforeStorage()
        {
            var context = BuildContext(new CabinetIndexSeedEnvelope
            {
                SourceModule = "RADICACION",
                ProviderKey = "RADICACION",
                Version = "1.0.0",
                Payload = Payload("""{ "ModoResolucion": "RespuestaRadicado" }""")
            });
            var sut = BuildResolutionPoint([new NullCabinetIndexProvider()]);

            var ex = await Assert.ThrowsAsync<StorageValidationException>(() => sut.ResolveAsync(context));

            Assert.Contains(ex.Errors, e => e.Code == CabinetIndexErrorCatalog.EffectiveFieldsInvalid);
            Assert.Null(context.CabinetIndexResolution);
        }

        [Fact]
        public async Task ResolutionPoint_WhenProviderReturnsIncompleteResolution_ShouldFailBeforeStorage()
        {
            var context = BuildContext(new CabinetIndexSeedEnvelope
            {
                SourceModule = "RADICACION",
                ProviderKey = "RADICACION",
                Version = "1.0.0",
                Payload = Payload("""{ "ModoResolucion": "RespuestaRadicado" }""")
            });
            var sut = BuildResolutionPoint([new IncompleteCabinetIndexProvider()]);

            var ex = await Assert.ThrowsAsync<StorageValidationException>(() => sut.ResolveAsync(context));

            Assert.Contains(ex.Errors, e => e.Code == CabinetIndexErrorCatalog.EffectiveFieldsInvalid);
            Assert.Null(context.CabinetIndexResolution);
        }

        [Fact]
        public async Task ResolutionPoint_ShouldSkipProviderOnlyFieldsNotPresentInTargetMetadata()
        {
            var context = BuildContext(new CabinetIndexSeedEnvelope
            {
                SourceModule = "RADICACION",
                ProviderKey = "RADICACION",
                Version = "1.0.0",
                Payload = Payload("""{ "ModoResolucion": "RespuestaRadicado" }""")
            });
            var provider = new MultiFieldCabinetIndexProvider(
                new StorageCabinetIndexField { LogicalName = "RADICADO_ORIGEN", Value = "2026-000123" },
                new StorageCabinetIndexField { LogicalName = "CAMPO_NO_DESTINO", Value = "no debe persistir" });
            var sut = BuildResolutionPoint(
                [provider],
                ["ID_TIPODOCUMENTO", "TIPODOCUMENTO", "RADICADO_ORIGEN"]);

            await sut.ResolveAsync(context);

            Assert.Contains(context.StorageEffectiveCamposIndexacion, f => f.NombreCampo == "RADICADO_ORIGEN");
            Assert.DoesNotContain(context.StorageEffectiveCamposIndexacion, f => f.NombreCampo == "CAMPO_NO_DESTINO");
            Assert.DoesNotContain(context.CabinetIndexResolution!.Fields, f => f.LogicalName == "CAMPO_NO_DESTINO");
        }

        private static CabinetIndexResolutionPoint BuildResolutionPoint(
            IReadOnlyList<IStorageCabinetIndexProvider> providers,
            IReadOnlyList<string>? metadataFields = null)
        {
            return new CabinetIndexResolutionPoint(
                NullLogger<CabinetIndexResolutionPoint>.Instance,
                new CabinetIndexSeedEnvelopeValidationService(),
                new CabinetIndexProviderExecutionContextBuilder(),
                new StorageCabinetIndexPolicyResolver(BuildPolicyCatalog()),
                new StorageCabinetIndexProviderResolver(providers),
                new CabinetIndexValidationService(),
                new CabinetIndexEffectiveFieldsService(new CabinetIndexFieldOwnershipPolicy()),
                new FakeStorageGabineteMetadataProvider(metadataFields ?? ["ID_TIPODOCUMENTO", "TIPODOCUMENTO", "RADICADO_ORIGEN"]));
        }

        private static StorageContext BuildContext(CabinetIndexSeedEnvelope? seed = null)
        {
            var request = BuildRequest(seed);
            var command = StorageCommandManualMapper.MapToCommand(request, request.RequestId);

            return new StorageContext
            {
                DefaultDbAlias = "db",
                Usuario = "usr",
                UsuarioId = 136,
                RequestId = request.RequestId,
                NombreGabinete = request.NombreGabinete,
                RutaTemporalId = request.RutaTemporalId,
                NombreDocumento = request.NombreDocumento,
                ArchivosTemporales = new[] { "af_1.pdf" },
                Command = command,
                StorageCabinetIndexSeed = command.StorageCabinetIndexSeed
            };
        }

        private static StorageContext BuildContextWithFields(IReadOnlyList<StorageIndexFieldInputModel> fields)
        {
            return new StorageContext
            {
                DefaultDbAlias = "db",
                Usuario = "usr",
                UsuarioId = 136,
                RequestId = "REQ-001",
                NombreGabinete = "RADICACION",
                RutaTemporalId = "usr_136",
                NombreDocumento = "respuesta.pdf",
                ArchivosTemporales = new[] { "af_1.pdf" },
                Command = new AlmacenarDocumentoCommand
                {
                    NombreGabinete = "RADICACION",
                    RutaTemporalId = "usr_136",
                    NombreDocumento = "respuesta.pdf",
                    RequestId = "REQ-001",
                    StorageCamposIndexacion = fields
                }
            };
        }

        private static StorageCabinetIndexResolution BuildResolution(params StorageCabinetIndexField[] fields)
        {
            return new StorageCabinetIndexResolution
            {
                ProviderName = "RADICACION",
                ProviderVersion = "1.0.0",
                CabinetName = "RADICACION",
                SourceModule = "RADICACION",
                Fields = fields
            };
        }

        private static IStorageCabinetIndexProviderPolicyCatalog BuildPolicyCatalog()
        {
            return new StorageCabinetIndexProviderPolicyCatalog(Options.Create(new CabinetIndexProviderCatalogOptions
            {
                Providers =
                [
                    new CabinetIndexProviderPolicyOptions
                    {
                        ProviderKey = "RADICACION",
                        ProviderName = "RADICACION",
                        ProviderVersion = "1.0.0",
                        SourceModule = "RADICACION",
                        AllowNullPayload = false,
                        AllowedProperties =
                        [
                            "ModoResolucion",
                            "IdDocumentoOrigen",
                            "NombreGabineteOrigen",
                            "IdImagenOrigen",
                            "ProveedorExterno",
                            "proveedorExterno",
                            "MatriculaSII",
                            "matriculaSii",
                            "RadicadoExterno",
                            "radicadoExterno"
                        ],
                        ForbiddenCommonProperties =
                        [
                            "IdRespuestaRadicado",
                            "IdTareaWorkflow",
                            "IdRutaWorkflow",
                            "IdExpediente",
                            "IdTipoDocumento",
                            "NombreTipoDocumento"
                        ],
                        FieldOwnership = new Dictionary<string, string>
                        {
                            ["IdTipoDocumento"] = "FrontendOwned",
                            ["NombreTipoDocumento"] = "FrontendOwned",
                            ["ID_TIPODOCUMENTO"] = "FrontendOwned",
                            ["TIPODOCUMENTO"] = "FrontendOwned"
                        }
                    }
                ]
            }));
        }

        private static AlmacenarDocumentoRequest BuildRequest(CabinetIndexSeedEnvelope? seed = null)
        {
            return new AlmacenarDocumentoRequest
            {
                NombreGabinete = "RADICACION",
                RutaTemporalId = "usr_136",
                NombreDocumento = "respuesta.pdf",
                RequestId = "REQ-001",
                Documentos = new[]
                {
                    new DocumentoEntradaDto
                    {
                        IdDocumento = "doc-1",
                        ArchivoTemporalId = "af_1.pdf",
                        NombreOriginal = "respuesta.pdf",
                        Extension = ".pdf",
                        NumeroPaginas = 1
                    }
                },
                CamposIndexacion = new[]
                {
                    new CampoIndexacionDto { NombreCampo = "ID_TIPODOCUMENTO", Valor = "15", EsObligatorio = true },
                    new CampoIndexacionDto { NombreCampo = "TIPODOCUMENTO", Valor = "Respuesta a radicado", EsObligatorio = true }
                },
                Inventario = new InventarioDocumentalDto
                {
                    IdUsuarioGestion = 136,
                    IdEmpresa = 1,
                    Radicado = "2026-000123"
                },
                Trd = new TrdStorageDto
                {
                    IdTipoDocumento = 15,
                    NombreTipoDocumento = "Respuesta a radicado"
                },
                AnexoRespuesta = new AnexoRespuestaStorageDto
                {
                    IdRespuestaRadicado = 7788,
                    TipoAdjunto = "RESPUESTA"
                },
                CabinetIndexSeed = seed,
                NumeroPaginasDeclaradas = 1
            };
        }

        private static JsonElement Payload(string json)
        {
            using var document = JsonDocument.Parse(json);
            return document.RootElement.Clone();
        }

        private sealed class FakeCabinetIndexProvider : IStorageCabinetIndexProvider
        {
            public int BuildCount { get; private set; }
            public string ProviderName => "RADICACION";
            public string ProviderVersion => "1.0.0";
            public string SupportedProviderKey => "RADICACION";

            public Task<StorageCabinetIndexResolution> BuildAsync(CabinetIndexProviderExecutionContext context)
            {
                BuildCount++;
                return Task.FromResult(new StorageCabinetIndexResolution
                {
                    ProviderName = ProviderName,
                    ProviderVersion = ProviderVersion,
                    CabinetName = context.CommonContext.NombreGabinete,
                    SourceModule = context.SourceModule ?? "RADICACION",
                    Fields = new[]
                    {
                        new StorageCabinetIndexField
                        {
                            LogicalName = "RADICADO_ORIGEN",
                            Value = context.CommonContext.StorageInventario?.Radicado
                        }
                    }
                });
            }
        }

        private sealed class MultiFieldCabinetIndexProvider : IStorageCabinetIndexProvider
        {
            private readonly IReadOnlyList<StorageCabinetIndexField> _fields;

            public MultiFieldCabinetIndexProvider(params StorageCabinetIndexField[] fields)
            {
                _fields = fields;
            }

            public string ProviderName => "RADICACION";
            public string ProviderVersion => "1.0.0";
            public string SupportedProviderKey => "RADICACION";

            public Task<StorageCabinetIndexResolution> BuildAsync(CabinetIndexProviderExecutionContext context)
            {
                return Task.FromResult(new StorageCabinetIndexResolution
                {
                    ProviderName = ProviderName,
                    ProviderVersion = ProviderVersion,
                    CabinetName = context.CommonContext.NombreGabinete,
                    SourceModule = context.SourceModule ?? "RADICACION",
                    Fields = _fields
                });
            }
        }

        private sealed class FakeStorageGabineteMetadataProvider : IStorageGabineteMetadataProvider
        {
            private readonly IReadOnlyList<GabineteFieldMetadata> _fields;

            public FakeStorageGabineteMetadataProvider(IReadOnlyList<string> fieldNames)
            {
                _fields = fieldNames
                    .Select(name => new GabineteFieldMetadata
                    {
                        FieldName = name,
                        DeclaredType = "VARCHAR",
                        NormalizedType = "VARCHAR",
                        IsPhysicalColumnPresent = true
                    })
                    .ToList();
            }

            public Task<IReadOnlyList<GabineteFieldMetadata>> GetFieldsAsync(string nombreGabinete, string defaultDbAlias)
            {
                return Task.FromResult(_fields);
            }
        }

        private sealed class NullCabinetIndexProvider : IStorageCabinetIndexProvider
        {
            public string ProviderName => "RADICACION";
            public string ProviderVersion => "1.0.0";
            public string SupportedProviderKey => "RADICACION";

            public Task<StorageCabinetIndexResolution> BuildAsync(CabinetIndexProviderExecutionContext context)
            {
                return Task.FromResult<StorageCabinetIndexResolution>(null!);
            }
        }

        private sealed class IncompleteCabinetIndexProvider : IStorageCabinetIndexProvider
        {
            public string ProviderName => "RADICACION";
            public string ProviderVersion => "1.0.0";
            public string SupportedProviderKey => "RADICACION";

            public Task<StorageCabinetIndexResolution> BuildAsync(CabinetIndexProviderExecutionContext context)
            {
                return Task.FromResult(new StorageCabinetIndexResolution
                {
                    ProviderName = "RADICACION",
                    ProviderVersion = "1.0.0",
                    CabinetName = context.CommonContext.NombreGabinete,
                    SourceModule = "RADICACION",
                    Fields = []
                });
            }
        }
    }
}
