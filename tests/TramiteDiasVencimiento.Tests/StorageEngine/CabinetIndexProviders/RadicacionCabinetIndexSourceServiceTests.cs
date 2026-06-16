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
            var sut = CreateSut(expedienteRepository, documentoRepository);

            var result = await sut.ResolveAsync(ContextWithExpediente(57), "DA");

            Assert.Equal("expediente_archivo", result.SourceName);
            Assert.Equal(1, result.IdArea);
            Assert.Equal(0, documentoRepository.Calls);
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
            Assert.Equal("seed_frontend", result.SourceName);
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
            IRadicacionDocumentoOrigenIndexRepository documentoRepository)
        {
            return new RadicacionCabinetIndexSourceService(
                expedienteRepository,
                documentoRepository,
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

        private static CabinetIndexProviderExecutionContext ContextWithPayload(int idExpediente, string json)
        {
            using var document = JsonDocument.Parse(json);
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
                },
                SpecializedPayload = document.RootElement.Clone()
            };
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

            public Task<RadicacionTrdHerenciaResult> TryGetTrdHeredableAsync(long idExpediente, string defaultDbAlias)
            {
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
    }
}
