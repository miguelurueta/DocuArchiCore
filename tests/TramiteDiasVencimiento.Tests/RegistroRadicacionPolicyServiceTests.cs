using MiApp.DTOs.DTOs.Radicacion.Tramite;
using MiApp.Models.Models.Radicacion.TipoTramite;
using MiApp.Repository.Repositorio.Radicador.Tramite;
using Xunit;

namespace TramiteDiasVencimiento.Tests
{
    public sealed class RegistroRadicacionPolicyServiceTests
    {
        [Theory]
        [InlineData(2, 1, true)]
        [InlineData(3, 1, true)]
        [InlineData(1, 2, false)]
        [InlineData(0, 2, true)]
        [InlineData(0, 1, false)]
        public void Evaluate_DeterminaQ08_PriorizandoTipoModuloEnvioBackend(
            int utilTipoModuloEnvio,
            int tipoModuloRadicacionRequest,
            bool ejecutaQ08Esperado)
        {
            var service = new RegistroRadicacionPolicyService();
            var request = BuildRequest(tipoModuloRadicacionRequest);
            var tipoDocEntrante = BuildTipoDocEntrante(utilTipoModuloEnvio);

            var decision = service.Evaluate(request, tipoDocEntrante);

            Assert.Equal(ejecutaQ08Esperado, decision.EjecutaQ08);
        }

        [Fact]
        public void Evaluate_CuandoTipoDocEntranteEsNull_UsaTipoModuloRadicacionComoFallback()
        {
            var service = new RegistroRadicacionPolicyService();
            var request = BuildRequest(2);

            var decision = service.Evaluate(request, null!);

            Assert.True(decision.EjecutaQ08);
        }

        [Fact]
        public void Evaluate_CuandoRequestEsNull_UsaTipoModuloEnvioBackend()
        {
            var service = new RegistroRadicacionPolicyService();
            var tipoDocEntrante = BuildTipoDocEntrante(2);

            var decision = service.Evaluate(null!, tipoDocEntrante);

            Assert.True(decision.EjecutaQ08);
        }

        private static RegistrarRadicacionEntranteRequestDto BuildRequest(int tipoModuloRadicacion)
        {
            return new RegistrarRadicacionEntranteRequestDto
            {
                tipoModuloRadicacion = tipoModuloRadicacion,
                TipoRadicado = new TipoRadicadoEntradaDto
                {
                    TipoRadicacion = "ENTRANTE"
                }
            };
        }

        private static TipoDocEntrante BuildTipoDocEntrante(int utilTipoModuloEnvio)
        {
            return new TipoDocEntrante
            {
                Descripcion_Doc = "Documento prueba SCRUM-329",
                util_tipo_modulo_envio = utilTipoModuloEnvio,
                requiere_respuesta = 0
            };
        }
    }
}
