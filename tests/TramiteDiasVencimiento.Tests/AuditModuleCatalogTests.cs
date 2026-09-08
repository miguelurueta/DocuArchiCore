using MiApp.Models.Models.GestorDocumental.Common.Audit;
using Xunit;

namespace TramiteDiasVencimiento.Tests
{
    public sealed class AuditModuleCatalogTests
    {
        [Theory]
        [InlineData("DOCUARCHI", "DOCUARCHI")]
        [InlineData("DA_CONSULTA_LIBRE", "DOCUARCHI")]
        [InlineData("DOCUARCHI CONTENEDOR", "DOCUARCHI")]
        [InlineData("WORKFLOW", "WORKFLOW")]
        [InlineData("Workflow", "WORKFLOW")]
        [InlineData("workflow", "WORKFLOW")]
        [InlineData("WORKFLOW DOCUMENTAL", "WORKFLOW")]
        [InlineData("WF", "WORKFLOW")]
        [InlineData("PRODUCCION", "PRODUCCION")]
        [InlineData("Produccion", "PRODUCCION")]
        [InlineData("produccion", "PRODUCCION")]
        [InlineData("GD_PRODUCCION", "PRODUCCION")]
        [InlineData("GD PRODUCCION", "PRODUCCION")]
        [InlineData("-GD PRODUCCION", "PRODUCCION")]
        [InlineData("RADICACION", "RADICACION")]
        [InlineData("Radicacion", "RADICACION")]
        [InlineData("radicacion", "RADICACION")]
        [InlineData("RADICACIÓN", "RADICACION")]
        [InlineData("RADICACION SIMPLIFICADA", "RADICACION")]
        [InlineData("RADICACION INTERNA", "RADICACION")]
        [InlineData("RADICACION PUBLICA", "RADICACION")]
        [InlineData("RADICACIÓN SIMPLIFICADA", "RADICACION")]
        [InlineData("RADICACIÓN INTERNA", "RADICACION")]
        [InlineData("RADICACIÓN PUBLICA", "RADICACION")]
        public void TryNormalize_ShouldReturnOfficialModule(string input, string expected)
        {
            var result = AuditModuleCatalog.TryNormalize(input, out var normalized);

            Assert.True(result);
            Assert.Equal(expected, normalized);
        }

        [Theory]
        [InlineData(null)]
        [InlineData("")]
        [InlineData("   ")]
        [InlineData("INVALIDO")]
        public void TryNormalize_ShouldRejectInvalidModule(string? input)
        {
            var result = AuditModuleCatalog.TryNormalize(input, out var normalized);

            Assert.False(result);
            Assert.Equal(string.Empty, normalized);
        }

        [Theory]
        [InlineData("GD_PRODUCCION", "PRODUCCION")]
        [InlineData("DA_CONSULTA_LIBRE", "DOCUARCHI")]
        [InlineData("WORKFLOW DOCUMENTAL", "WORKFLOW")]
        [InlineData("WF", "WORKFLOW")]
        public void TryNormalizeDeleteSource_ShouldAcceptLegacyDeleteAliases(string input, string expected)
        {
            var result = AuditModuleCatalog.TryNormalizeDeleteSource(input, out var normalized);

            Assert.True(result);
            Assert.Equal(expected, normalized);
        }

        [Fact]
        public void TryNormalizeDeleteSource_ShouldRejectRadicacion()
        {
            var result = AuditModuleCatalog.TryNormalizeDeleteSource("RADICACION", out var normalized);

            Assert.False(result);
            Assert.Equal(string.Empty, normalized);
        }
    }
}
