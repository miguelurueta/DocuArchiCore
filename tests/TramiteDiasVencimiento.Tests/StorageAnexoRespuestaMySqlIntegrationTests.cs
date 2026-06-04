using Xunit;

namespace TramiteDiasVencimiento.Tests
{
    public sealed class StorageAnexoRespuestaMySqlIntegrationTests
    {
        [Fact(Skip = "SCRUM-250: Docker Desktop/Testcontainers no disponible en esta estacion. `docker version` devuelve cliente instalado pero daemon dockerDesktopLinuxEngine inexistente.")]
        public void ShouldValidateRaAnexosRespuestaWithMySqlTestcontainers()
        {
            // Evidence-only skipped test. Real DB coverage is executed through E2E when the local API
            // and fixtures are available; unit tests cover QueryOptions, transaction participation and rollback.
        }
    }
}
