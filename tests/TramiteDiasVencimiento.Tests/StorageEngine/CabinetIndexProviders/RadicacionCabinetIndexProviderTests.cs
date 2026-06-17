using Microsoft.Extensions.Logging.Abstractions;
using MiApp.Models.Models.GestorDocumental.AlmacenamientoDocumental.CabinetIndexProviders;
using MiApp.Models.Models.GestorDocumental.AlmacenamientoDocumental.CabinetIndexProviders.Radicacion;
using MiApp.Models.Models.GestorDocumental.AlmacenamientoDocumental.Input;
using MiApp.Services.Service.GestorDocumental.AlmacenamientoDocumental.CabinetIndexProviders.Radicacion;
using Xunit;

namespace TramiteDiasVencimiento.Tests.StorageEngine.CabinetIndexProviders
{
    public sealed class RadicacionCabinetIndexProviderTests
    {
        [Fact]
        public async Task BuildAsync_ShouldUseSourceTrdAndFrontendDocumentType()
        {
            var sourceService = new FakeSourceService(new RadicacionTrdHerenciaResult
            {
                Status = RadicacionCabinetIndexSourceStatus.Found,
                SourceName = "expediente_archivo",
                IdExpediente = 57,
                IdTipoExpediente = 4,
                IdTipoUnidadDocumental = 6,
                Expediente = "EGRESOS 2026 ABRIL",
                IdArea = 11,
                IdSerie = 22,
                IdSubSerie = 33,
                NombreArea = "Gestion",
                NombreSerie = "Contratos",
                NombreSubSerie = "Prestacion",
                IndexFields = new Dictionary<string, string>
                {
                    ["ID_EXPEDIENTE"] = "57",
                    ["ID_CLASE_DOCUMENTO"] = "8",
                    ["CLASEDOCUMENTO"] = "Respuesta",
                    ["ID_TIPODOCUMENTO"] = "999"
                }
            });
            var sut = CreateSut(sourceService);

            var result = await sut.BuildAsync(BuildContext());

            Assert.Equal("RadicacionCabinetIndexProvider", result.ProviderName);
            Assert.Equal("RADICACION", result.SourceModule);
            Assert.Equal("11", ValueOf(result, "ID_AREA"));
            Assert.Equal("22", ValueOf(result, "ID_SERIE"));
            Assert.Equal("33", ValueOf(result, "ID_SUB_SERIE"));
            Assert.Equal("Gestion", ValueOf(result, "NOMBREAREA"));
            Assert.Equal("57", ValueOf(result, "ID_EXPEDIENTE"));
            Assert.Equal("Respuesta", ValueOf(result, "CLASEDOCUMENTO"));
            Assert.Equal("901", ValueOf(result, "ID_TIPODOCUMENTO"));
            Assert.Equal("Derecho de peticion", ValueOf(result, "TIPODOCUMENTO"));
            Assert.Equal("REQUEST_SEED", SourceOf(result, "ID_TIPODOCUMENTO"));
            Assert.NotNull(result.ResolvedExpediente);
            Assert.Equal(57, result.ResolvedExpediente!.IdExpediente);
            Assert.Equal(4, result.ResolvedExpediente.IdTipoExpediente);
            Assert.Equal(6, result.ResolvedExpediente.IdTipoUnidadDocumental);
            Assert.Equal(8, result.ResolvedExpediente.IdClaseDocumento);
            Assert.Equal("EGRESOS 2026 ABRIL", result.ResolvedExpediente.NombreExpediente);
            Assert.Equal("Respuesta", result.ResolvedExpediente.ClaseDocumento);
            Assert.Equal("expediente_archivo", result.SourceTrace);
        }

        [Fact]
        public async Task BuildAsync_ShouldUseSeedFallbackForMissingTrdFields()
        {
            var sourceService = new FakeSourceService(new RadicacionTrdHerenciaResult
            {
                Status = RadicacionCabinetIndexSourceStatus.NotFound,
                SourceName = "seed_frontend",
                Warnings = ["sin fuente"]
            });
            var sut = CreateSut(sourceService);

            var result = await sut.BuildAsync(BuildContext());

            Assert.Equal("101", ValueOf(result, "ID_AREA"));
            Assert.Equal("201", ValueOf(result, "ID_SERIE"));
            Assert.Equal("REQUEST_SEED", SourceOf(result, "ID_AREA"));
            Assert.Contains(result.Warnings, warning => warning.Contains("sin fuente"));
            Assert.Contains(result.Warnings, warning => warning.Contains("ID_AREA tomado desde seed frontend"));
        }

        [Fact]
        public async Task BuildAsync_ShouldFailWhenFrontendDocumentTypeIsMissing()
        {
            var sut = CreateSut(new FakeSourceService(SourceFound()));
            var context = BuildContext(new StorageTrdInputModel
            {
                IdArea = 101,
                IdSerie = 201,
                IdSubSerie = 301,
                NombreArea = "Area Seed",
                NombreSerie = "Serie Seed",
                NombreSubSerie = "Subserie Seed",
                IdTipoDocumento = 0,
                NombreTipoDocumento = "Derecho de peticion"
            });

            await Assert.ThrowsAnyAsync<Exception>(() => sut.BuildAsync(context));
        }

        [Fact]
        public async Task BuildAsync_ShouldFailWhenSourceFoundHasNoTrdFields()
        {
            var sut = CreateSut(new FakeSourceService(new RadicacionTrdHerenciaResult
            {
                Status = RadicacionCabinetIndexSourceStatus.Found,
                SourceName = "expediente_archivo"
            }));

            await Assert.ThrowsAnyAsync<Exception>(() => sut.BuildAsync(BuildContext()));
        }

        [Fact]
        public async Task BuildAsync_ShouldPassDefaultDbAliasToSourceService()
        {
            var sourceService = new FakeSourceService(SourceFound());
            var sut = CreateSut(sourceService);

            await sut.BuildAsync(BuildContext());

            Assert.Equal("DA", sourceService.LastAlias);
        }

        private static RadicacionCabinetIndexProvider CreateSut(IRadicacionCabinetIndexSourceService sourceService)
        {
            return new RadicacionCabinetIndexProvider(
                sourceService,
                NullLogger<RadicacionCabinetIndexProvider>.Instance);
        }

        private static CabinetIndexProviderExecutionContext BuildContext(StorageTrdInputModel? trd = null)
        {
            return new CabinetIndexProviderExecutionContext
            {
                RequestId = "req-1",
                DefaultDbAlias = "DA",
                SourceModule = "RADICACION",
                ProviderKey = "RADICACION",
                PayloadVersion = "1.0.0",
                Policy = new StorageCabinetIndexProviderPolicy
                {
                    ProviderKey = "RADICACION",
                    ProviderName = "RadicacionCabinetIndexProvider",
                    ProviderVersion = "1.0.0",
                    SourceModule = "RADICACION"
                },
                CommonContext = new CabinetIndexCommonContext
                {
                    RequestId = "req-1",
                    NombreGabinete = "RAD_ENTRADA",
                    StorageTrd = trd ?? new StorageTrdInputModel
                    {
                        IdArea = 101,
                        IdSerie = 201,
                        IdSubSerie = 301,
                        NombreArea = "Area Seed",
                        NombreSerie = "Serie Seed",
                        NombreSubSerie = "Subserie Seed",
                        IdTipoDocumento = 901,
                        NombreTipoDocumento = "Derecho de peticion"
                    }
                }
            };
        }

        private static RadicacionTrdHerenciaResult SourceFound()
        {
            return new RadicacionTrdHerenciaResult
            {
                Status = RadicacionCabinetIndexSourceStatus.Found,
                SourceName = "expediente_archivo",
                IdArea = 11
            };
        }

        private static string? ValueOf(StorageCabinetIndexResolution resolution, string logicalName)
        {
            return resolution.Fields.Single(field => field.LogicalName == logicalName).Value;
        }

        private static string? SourceOf(StorageCabinetIndexResolution resolution, string logicalName)
        {
            return resolution.Fields.Single(field => field.LogicalName == logicalName).Source;
        }

        private sealed class FakeSourceService : IRadicacionCabinetIndexSourceService
        {
            private readonly RadicacionTrdHerenciaResult _result;

            public FakeSourceService(RadicacionTrdHerenciaResult result)
            {
                _result = result;
            }

            public string? LastAlias { get; private set; }

            public Task<RadicacionTrdHerenciaResult> ResolveAsync(
                CabinetIndexProviderExecutionContext context,
                string defaultDbAlias)
            {
                LastAlias = defaultDbAlias;
                return Task.FromResult(_result);
            }
        }
    }
}
