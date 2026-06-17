using System.Text.Json;
using Microsoft.Extensions.Logging.Abstractions;
using MiApp.Models.Models.GestorDocumental.AlmacenamientoDocumental.CabinetIndexProviders;
using MiApp.Models.Models.GestorDocumental.AlmacenamientoDocumental.CabinetIndexProviders.Radicacion;
using MiApp.Models.Models.GestorDocumental.AlmacenamientoDocumental.Input;
using MiApp.Repository.Repositorio.GestorDocumental.AlmacenamientoDocumental.CabinetIndexProviders.Radicacion;
using MiApp.Services.Service.GestorDocumental.AlmacenamientoDocumental.CabinetIndexProviders.Radicacion;
using Xunit;

namespace TramiteDiasVencimiento.Tests.StorageEngine.CabinetIndexProviders
{
    public sealed class RadicacionCabinetIndexSourceServiceTests
    {
        [Fact]
        public async Task ResolveAsync_ShouldPrioritizeExpedienteAndNotConsultDocumentOrigin()
        {
            var expedienteRepository = new FakeExpedienteRepository(
                Found("expediente_archivo", idArea: 1));
            var documentoRepository = new FakeDocumentoOrigenRepository(Found("documento_origen", idArea: 2));
            var legacyRepository = new FakeLegacySourceRepository();
            var sut = CreateSut(expedienteRepository, documentoRepository, legacyRepository);

            var result = await sut.ResolveAsync(ContextWithExpediente(57), "DA");

            Assert.Equal("expediente_archivo", result.SourceName);
            Assert.Equal(1, result.IdArea);
            Assert.Equal(0, documentoRepository.Calls);
            Assert.Equal(1, legacyRepository.PlantillaCalls);
        }

        [Fact]
        public async Task ResolveAsync_ShouldFallbackToDocumentOriginWhenExpedienteIsNotFound()
        {
            var expedienteRepository = new FakeExpedienteRepository(
                RadicacionTrdHerenciaResult.NotFound(57, "expediente_archivo", "no existe"));
            var documentoRepository = new FakeDocumentoOrigenRepository(Found("documento_origen", idArea: 2));
            var sut = CreateSut(expedienteRepository, documentoRepository);

            var result = await sut.ResolveAsync(ContextWithExpedienteAndPayload(57), "DA");

            Assert.Equal("documento_origen", result.SourceName);
            Assert.Equal(2, result.IdArea);
            Assert.Equal(1, documentoRepository.Calls);
            Assert.Contains("no existe", result.Warnings);
        }

        [Fact]
        public async Task ResolveAsync_ShouldAllowSeedFallbackWhenNoSourceIsAvailable()
        {
            var sut = CreateSut(
                new FakeExpedienteRepository(Found("unused", idArea: 1)),
                new FakeDocumentoOrigenRepository(Found("unused", idArea: 2)));

            var result = await sut.ResolveAsync(ContextWithoutSources(), "DA");

            Assert.Equal(RadicacionCabinetIndexSourceStatus.NotFound, result.Status);
            Assert.Equal("radicacion_legacy_context", result.SourceName);
        }

        [Fact]
        public async Task ResolveAsync_ShouldLocateExpedienteFromDocumentOriginIndex()
        {
            var expedienteRepository = new FakeExpedienteRepository(
                new RadicacionTrdHerenciaResult
                {
                    Status = RadicacionCabinetIndexSourceStatus.Found,
                    SourceName = "expediente_archivo",
                    IdExpediente = 77,
                    IdArea = 11,
                    IndexFields = new Dictionary<string, string>
                    {
                        ["ID_EXPEDIENTE"] = "77"
                    }
                });
            var documentoRepository = new FakeDocumentoOrigenRepository(
                new RadicacionTrdHerenciaResult
                {
                    Status = RadicacionCabinetIndexSourceStatus.Found,
                    SourceName = "documento_origen",
                    IdExpediente = 77,
                    IdArea = 2,
                    IndexFields = new Dictionary<string, string>
                    {
                        ["ID_EXPEDIENTE"] = "77",
                        ["CLASEDOCUMENTO"] = "Respuesta"
                    }
                });
            var sut = CreateSut(expedienteRepository, documentoRepository);

            var result = await sut.ResolveAsync(ContextWithDocumentOriginOnly(), "DA");

            Assert.Equal("expediente_archivo", result.SourceName);
            Assert.Equal(77, result.IdExpediente);
            Assert.Equal(11, result.IdArea);
            Assert.Equal("Respuesta", result.IndexFields["CLASEDOCUMENTO"]);
            Assert.Equal(1, expedienteRepository.Calls);
            Assert.Equal(77, expedienteRepository.RequestedIds.Single());
        }

        [Fact]
        public async Task ResolveAsync_ShouldLocateExpedienteFromLegacyProviderBeforeDocumentOriginPayload()
        {
            var expedienteRepository = new FakeExpedienteRepository(
                new RadicacionTrdHerenciaResult
                {
                    Status = RadicacionCabinetIndexSourceStatus.Found,
                    SourceName = "expediente_archivo",
                    IdExpediente = 88,
                    IdArea = 12,
                    IndexFields = new Dictionary<string, string>
                    {
                        ["ID_EXPEDIENTE"] = "88"
                    }
                });
            var documentoRepository = new FakeDocumentoOrigenRepository(Found("documento_origen", idArea: 2));
            var legacyRepository = new FakeLegacySourceRepository
            {
                ExpedienteId = 88,
                PlantillaFields = new Dictionary<string, string>
                {
                    ["RADICADO"] = "R-2026-001",
                    ["ENLASE"] = "R-2026-001"
                }
            };
            var sut = CreateSut(expedienteRepository, documentoRepository, legacyRepository);

            var result = await sut.ResolveAsync(ContextWithRadicadoOnly("R-2026-001"), "DA");

            Assert.Equal("expediente_archivo", result.SourceName);
            Assert.Equal(88, result.IdExpediente);
            Assert.Equal("R-2026-001", result.IndexFields["RADICADO"]);
            Assert.Equal("R-2026-001", result.IndexFields["ENLASE"]);
            Assert.Equal(0, documentoRepository.Calls);
            Assert.Equal(1, legacyRepository.InternalRadicadoCalls);
        }

        [Fact]
        public async Task ResolveAsync_ShouldUseProviderSpecificExternalStrategy()
        {
            var expedienteRepository = new FakeExpedienteRepository(
                new RadicacionTrdHerenciaResult
                {
                    Status = RadicacionCabinetIndexSourceStatus.Found,
                    SourceName = "expediente_archivo",
                    IdExpediente = 99,
                    IdArea = 13,
                    IndexFields = new Dictionary<string, string>
                    {
                        ["ID_EXPEDIENTE"] = "99"
                    }
                });
            var legacyRepository = new FakeLegacySourceRepository
            {
                ExternalExpedienteId = 99
            };
            var sut = CreateSut(
                expedienteRepository,
                new FakeDocumentoOrigenRepository(Found("documento_origen", idArea: 2)),
                legacyRepository);

            var result = await sut.ResolveAsync(
                ContextWithPayload(
                    null,
                    "{\"ProveedorExterno\":\"SII\",\"MatriculaSII\":\"50N-123\",\"RadicadoExterno\":\"EXT-1\"}"),
                "DA");

            Assert.Equal(RadicacionCabinetIndexSourceStatus.Found, result.Status);
            Assert.Equal(99, result.IdExpediente);
            Assert.Equal(13, result.IdArea);
            Assert.Equal(1, legacyRepository.ExternalCalls);
            Assert.Equal(0, legacyRepository.WorkflowCalls);
            Assert.Equal(0, legacyRepository.DocumentOriginCalls);
        }

        [Fact]
        public async Task ResolveAsync_ShouldKeepRadicadoAndEnlaseWhenLegacyPlantillaMappingFails()
        {
            var expedienteRepository = new FakeExpedienteRepository(
                new RadicacionTrdHerenciaResult
                {
                    Status = RadicacionCabinetIndexSourceStatus.Found,
                    SourceName = "expediente_archivo",
                    IdExpediente = 88,
                    IdArea = 12,
                    IndexFields = new Dictionary<string, string>
                    {
                        ["ID_EXPEDIENTE"] = "88"
                    }
                });
            var legacyRepository = new FakeLegacySourceRepository
            {
                ExpedienteId = 88,
                ThrowPlantilla = true
            };
            var sut = CreateSut(
                expedienteRepository,
                new FakeDocumentoOrigenRepository(Found("documento_origen", idArea: 2)),
                legacyRepository);

            var result = await sut.ResolveAsync(ContextWithRadicadoOnly("R-2026-001"), "DA");

            Assert.Equal(RadicacionCabinetIndexSourceStatus.Found, result.Status);
            Assert.Equal("R-2026-001", result.IndexFields["RADICADO"]);
            Assert.Equal("R-2026-001", result.IndexFields["ENLASE"]);
            Assert.Contains(result.Warnings, warning => warning.Contains("Campos plantilla-radicacion no aplicados"));
        }

        [Fact]
        public async Task ResolveAsync_ShouldEmitRadicadoAndEnlaseEvenWithoutPlantillaMappings()
        {
            var expedienteRepository = new FakeExpedienteRepository(
                new RadicacionTrdHerenciaResult
                {
                    Status = RadicacionCabinetIndexSourceStatus.Found,
                    SourceName = "expediente_archivo",
                    IdExpediente = 88,
                    IdArea = 12,
                    IndexFields = new Dictionary<string, string>
                    {
                        ["ID_EXPEDIENTE"] = "88"
                    }
                });
            var legacyRepository = new FakeLegacySourceRepository
            {
                ExpedienteId = 88
            };
            var sut = CreateSut(
                expedienteRepository,
                new FakeDocumentoOrigenRepository(Found("documento_origen", idArea: 2)),
                legacyRepository);

            var result = await sut.ResolveAsync(ContextWithRadicadoOnly("R-2026-002"), "DA");

            Assert.Equal("R-2026-002", result.IndexFields["RADICADO"]);
            Assert.Equal("R-2026-002", result.IndexFields["ENLASE"]);
        }

        [Fact]
        public async Task ResolveAsync_ShouldPreferLegacyMappedRadicadoFieldOverFallback()
        {
            var expedienteRepository = new FakeExpedienteRepository(
                new RadicacionTrdHerenciaResult
                {
                    Status = RadicacionCabinetIndexSourceStatus.Found,
                    SourceName = "expediente_archivo",
                    IdExpediente = 88,
                    IdArea = 12,
                    IndexFields = new Dictionary<string, string>
                    {
                        ["ID_EXPEDIENTE"] = "88"
                    }
                });
            var legacyRepository = new FakeLegacySourceRepository
            {
                ExpedienteId = 88,
                PlantillaFields = new Dictionary<string, string>
                {
                    ["RADICADO"] = "R-LEGACY",
                    ["ENLASE"] = "R-LEGACY",
                    ["NUMERORADICA"] = "R-LEGACY"
                }
            };
            var sut = CreateSut(
                expedienteRepository,
                new FakeDocumentoOrigenRepository(Found("documento_origen", idArea: 2)),
                legacyRepository);

            var result = await sut.ResolveAsync(ContextWithRadicadoOnly("R-FALLBACK"), "DA");

            Assert.Equal("R-LEGACY", result.IndexFields["RADICADO"]);
            Assert.Equal("R-LEGACY", result.IndexFields["ENLASE"]);
            Assert.Equal("R-LEGACY", result.IndexFields["NUMERORADICA"]);
        }

        [Fact]
        public async Task ResolveAsync_ShouldNotEmitRadicadoOrEnlaseWithoutRadicado()
        {
            var expedienteRepository = new FakeExpedienteRepository(
                new RadicacionTrdHerenciaResult
                {
                    Status = RadicacionCabinetIndexSourceStatus.Found,
                    SourceName = "expediente_archivo",
                    IdExpediente = 88,
                    IdArea = 12,
                    IndexFields = new Dictionary<string, string>
                    {
                        ["ID_EXPEDIENTE"] = "88"
                    }
                });
            var legacyRepository = new FakeLegacySourceRepository
            {
                ExpedienteId = 88
            };
            var sut = CreateSut(
                expedienteRepository,
                new FakeDocumentoOrigenRepository(Found("documento_origen", idArea: 2)),
                legacyRepository);

            var result = await sut.ResolveAsync(ContextWithRadicadoOnly(" "), "DA");

            Assert.False(result.IndexFields.ContainsKey("RADICADO"));
            Assert.False(result.IndexFields.ContainsKey("ENLASE"));
        }

        [Fact]
        public async Task ResolveAsync_ShouldUseLegacyDocumentOriginWhenResponseContextExists()
        {
            var expedienteRepository = new FakeExpedienteRepository(
                RadicacionTrdHerenciaResult.NotFound(57, "expediente_archivo", "no existe"));
            var documentoRepository = new FakeDocumentoOrigenRepository(Found("documento_origen", idArea: 2));
            var legacyRepository = new FakeLegacySourceRepository
            {
                DocumentoOrigen = new RadicacionDocumentoOrigenResolution
                {
                    Found = true,
                    SourceName = "ra_respuesta_radicado",
                    NombreGabineteOrigen = "RAD_ENTRADA",
                    IdImagenOrigen = 991
                }
            };
            var sut = CreateSut(expedienteRepository, documentoRepository, legacyRepository);

            var result = await sut.ResolveAsync(ContextWithRespuestaRadicado(1001), "DA");

            Assert.Equal("documento_origen", result.SourceName);
            Assert.Equal(2, result.IdArea);
            Assert.Equal(1, documentoRepository.Calls);
            Assert.Equal(1, legacyRepository.DocumentOriginCalls);
        }

        [Fact]
        public async Task ResolveAsync_ShouldRejectFoundResultWithoutTrdFields()
        {
            var expedienteRepository = new FakeExpedienteRepository(new RadicacionTrdHerenciaResult
            {
                Status = RadicacionCabinetIndexSourceStatus.Found,
                SourceName = "expediente_archivo"
            });
            var sut = CreateSut(
                expedienteRepository,
                new FakeDocumentoOrigenRepository(Found("documento_origen", idArea: 2)));

            await Assert.ThrowsAsync<InvalidOperationException>(
                () => sut.ResolveAsync(ContextWithExpediente(57), "DA"));
        }

        private static IRadicacionCabinetIndexSourceService CreateSut(
            IRadicacionExpedienteValueRepository expedienteRepository,
            IRadicacionDocumentoOrigenIndexRepository documentoRepository,
            IRadicacionLegacySourceRepository? legacyRepository = null)
        {
            return new RadicacionCabinetIndexSourceService(
                expedienteRepository,
                documentoRepository,
                legacyRepository ?? new FakeLegacySourceRepository(),
                NullLogger<RadicacionCabinetIndexSourceService>.Instance);
        }

        private static CabinetIndexProviderExecutionContext ContextWithExpediente(int idExpediente)
        {
            return new CabinetIndexProviderExecutionContext
            {
                RequestId = "req-1",
                CommonContext = new CabinetIndexCommonContext
                {
                    RequestId = "req-1",
                    NombreGabinete = "RAD_ENTRADA",
                    StorageExpediente = new StorageExpedienteInputModel
                    {
                        IdExpediente = idExpediente
                    }
                }
            };
        }

        private static CabinetIndexProviderExecutionContext ContextWithExpedienteAndPayload(int idExpediente)
        {
            return ContextWithPayload(
                idExpediente,
                "{\"nombreGabineteOrigen\":\"RAD_ENTRADA\",\"idImagenOrigen\":991,\"ID_TIPODOCUMENTO\":3}");
        }

        private static CabinetIndexProviderExecutionContext ContextWithoutSources()
        {
            return new CabinetIndexProviderExecutionContext
            {
                RequestId = "req-1",
                CommonContext = new CabinetIndexCommonContext
                {
                    RequestId = "req-1",
                    NombreGabinete = "RAD_ENTRADA"
                }
            };
        }

        private static CabinetIndexProviderExecutionContext ContextWithRadicadoOnly(string radicado)
        {
            return new CabinetIndexProviderExecutionContext
            {
                RequestId = "req-1",
                CommonContext = new CabinetIndexCommonContext
                {
                    RequestId = "req-1",
                    NombreGabinete = "RAD_ENTRADA",
                    StorageInventario = new StorageInventoryInputModel
                    {
                        Radicado = radicado
                    }
                }
            };
        }

        private static CabinetIndexProviderExecutionContext ContextWithRespuestaRadicado(long idRespuestaRadicado)
        {
            return new CabinetIndexProviderExecutionContext
            {
                RequestId = "req-1",
                CommonContext = new CabinetIndexCommonContext
                {
                    RequestId = "req-1",
                    NombreGabinete = "RAD_ENTRADA",
                    StorageAnexoRespuesta = new StorageAnexoRespuestaInputModel
                    {
                        IdRespuestaRadicado = idRespuestaRadicado
                    }
                }
            };
        }

        private static CabinetIndexProviderExecutionContext ContextWithDocumentOriginOnly()
        {
            return ContextWithPayload(
                null,
                "{\"nombreGabineteOrigen\":\"RAD_ENTRADA\",\"idImagenOrigen\":991}");
        }

        private static CabinetIndexProviderExecutionContext ContextWithPayload(int? idExpediente, string json)
        {
            using var document = JsonDocument.Parse(json);
            return new CabinetIndexProviderExecutionContext
            {
                RequestId = "req-1",
                CommonContext = new CabinetIndexCommonContext
                {
                    RequestId = "req-1",
                    NombreGabinete = "RAD_ENTRADA",
                    StorageExpediente = idExpediente.HasValue
                        ? new StorageExpedienteInputModel
                        {
                            IdExpediente = idExpediente.Value
                        }
                        : null
                },
                SpecializedPayload = document.RootElement.Clone()
            };
        }

        private static CabinetIndexProviderExecutionContext ContextWithPayload(int idExpediente, string json)
        {
            return ContextWithPayload((int?)idExpediente, json);
        }

        private static RadicacionTrdHerenciaResult Found(string sourceName, int idArea)
        {
            return new RadicacionTrdHerenciaResult
            {
                Status = RadicacionCabinetIndexSourceStatus.Found,
                SourceName = sourceName,
                IdArea = idArea
            };
        }

        private sealed class FakeExpedienteRepository : IRadicacionExpedienteValueRepository
        {
            private readonly RadicacionTrdHerenciaResult _result;

            public FakeExpedienteRepository(RadicacionTrdHerenciaResult result)
            {
                _result = result;
            }

            public int Calls { get; private set; }
            public List<long> RequestedIds { get; } = new();

            public Task<RadicacionTrdHerenciaResult> TryGetTrdHeredableAsync(
                long idExpediente,
                string nombreGabineteDestino,
                string defaultDbAlias)
            {
                Calls++;
                RequestedIds.Add(idExpediente);
                return Task.FromResult(_result);
            }
        }

        private sealed class FakeDocumentoOrigenRepository : IRadicacionDocumentoOrigenIndexRepository
        {
            private readonly RadicacionTrdHerenciaResult _result;

            public FakeDocumentoOrigenRepository(RadicacionTrdHerenciaResult result)
            {
                _result = result;
            }

            public int Calls { get; private set; }

            public Task<RadicacionTrdHerenciaResult> TryGetTrdHeredableAsync(
                string nombreGabineteOrigen,
                long idImagenOrigen,
                string defaultDbAlias)
            {
                Calls++;
                return Task.FromResult(_result);
            }
        }

        private sealed class FakeLegacySourceRepository : IRadicacionLegacySourceRepository
        {
            public IReadOnlyDictionary<string, string> PlantillaFields { get; init; }
                = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);

            public long? ExpedienteId { get; init; }
            public long? InternalRadicadoExpedienteId { get; init; }
            public long? ExternalExpedienteId { get; init; }
            public long? WorkflowExpedienteId { get; init; }
            public bool ThrowPlantilla { get; init; }

            public RadicacionDocumentoOrigenResolution DocumentoOrigen { get; init; }
                = RadicacionDocumentoOrigenResolution.NotFound("fake_legacy");

            public int PlantillaCalls { get; private set; }
            public int ExpedienteCalls { get; private set; }
            public int InternalRadicadoCalls { get; private set; }
            public int ExternalCalls { get; private set; }
            public int WorkflowCalls { get; private set; }
            public int DocumentOriginCalls { get; private set; }

            public Task<IReadOnlyDictionary<string, string>> TryGetPlantillaGabineteIndexFieldsAsync(
                string nombreGabineteDestino,
                string? radicado,
                string defaultDbAlias)
            {
                PlantillaCalls++;
                if (ThrowPlantilla)
                {
                    throw new InvalidOperationException("mapping legacy roto");
                }

                return Task.FromResult(PlantillaFields);
            }

            public Task<long?> TryResolveExpedienteVinculanteAsync(
                string nombreGabinete,
                string? radicado,
                long? idTareaWorkflow,
                int? idRutaWorkflow,
                string? matriculaSii,
                string defaultDbAlias)
            {
                ExpedienteCalls++;
                return Task.FromResult(ExpedienteId);
            }

            public Task<long?> TryResolveExpedienteFromInternalRadicadoAsync(
                string? radicado,
                string defaultDbAlias)
            {
                InternalRadicadoCalls++;
                return Task.FromResult(InternalRadicadoExpedienteId ?? ExpedienteId);
            }

            public Task<long?> TryResolveExpedienteFromProviderExternalAsync(
                string nombreGabinete,
                string? proveedorExterno,
                string? radicado,
                string? radicadoExterno,
                string? matriculaSii,
                string defaultDbAlias)
            {
                ExternalCalls++;
                return Task.FromResult(ExternalExpedienteId);
            }

            public Task<long?> TryResolveExpedienteFromWorkflowRelationAsync(
                long? idTareaWorkflow,
                int? idRutaWorkflow,
                string defaultDbAlias)
            {
                WorkflowCalls++;
                return Task.FromResult(WorkflowExpedienteId);
            }

            public Task<RadicacionDocumentoOrigenResolution> TryResolveDocumentoOrigenAsync(
                long? idRespuestaRadicado,
                long? idTareaWorkflow,
                string defaultDbAlias)
            {
                DocumentOriginCalls++;
                return Task.FromResult(DocumentoOrigen);
            }
        }
    }
}
