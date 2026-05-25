using MiApp.Models.Models.GestorDocumental.EliminarDocumento;
using MiApp.Services.Service.GestorDocumental.EliminarDocumento.Restriction.Rules;
using Xunit;

namespace TramiteDiasVencimiento.Tests
{
    public class DeleteExpedienteStateRuleTests
    {
        [Fact]
        public async Task ShouldAllow_WhenSnapshotIsNull()
        {
            var rule = new DeleteExpedienteStateRule();

            var result = await rule.EvaluateAsync(new StorageDeleteRestrictionContext
            {
                IdAlmacen = 1,
                NombreGabinete = "GAB1",
                UsuarioId = 99,
                DefaultDbAlias = "DA",
                RequestId = "req-1",
                Snapshot = null
            });

            Assert.True(result.CanDelete);
            Assert.Empty(result.Errors);
        }

        [Fact]
        public async Task ShouldAllow_WhenHasExpedienteLinkButNotClosed()
        {
            var rule = new DeleteExpedienteStateRule();

            var result = await rule.EvaluateAsync(new StorageDeleteRestrictionContext
            {
                Snapshot = new StorageDeleteSnapshot
                {
                    IdAlmacen = 1,
                    NombreGabinete = "GAB1",
                    Disco = 1,
                    Carpeta = 1,
                    Paginas = 1,
                    HasExpedienteLink = true,
                    IsExpedienteClosed = false
                }
            });

            Assert.True(result.CanDelete);
            Assert.Empty(result.Errors);
        }

        [Fact]
        public async Task ShouldBlock_WhenExpedienteIsClosedOrInactive()
        {
            var rule = new DeleteExpedienteStateRule();

            var result = await rule.EvaluateAsync(new StorageDeleteRestrictionContext
            {
                Snapshot = new StorageDeleteSnapshot
                {
                    IdAlmacen = 1,
                    NombreGabinete = "GAB1",
                    Disco = 1,
                    Carpeta = 1,
                    Paginas = 1,
                    HasExpedienteLink = true,
                    IsExpedienteClosed = true
                }
            });

            Assert.False(result.CanDelete);
            Assert.Contains(result.Errors, e => e.Code == "DELETE_EXPEDIENTE_BLOCKED");
        }
    }
}
