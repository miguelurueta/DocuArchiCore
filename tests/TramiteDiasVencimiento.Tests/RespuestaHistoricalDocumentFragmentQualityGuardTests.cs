using MiApp.Services.Service.GestionCorrespondencia.GestionRespuesta.AgentContext.ContextoHistorico.DocumentExtraction.DocumentProcessing.Persistence;
using Xunit;

namespace TramiteDiasVencimiento.Tests;

public sealed class RespuestaHistoricalDocumentFragmentQualityGuardTests
{
    [Fact]
    public void Evaluate_AceptaTextoUtil()
    {
        var guard = new RespuestaHistoricalDocumentFragmentQualityGuard();

        var result = guard.Evaluate("Solicitud de respuesta con contenido documental util para indexacion historica.");

        Assert.True(result.IsAccepted);
        Assert.Null(result.RejectionCode);
        Assert.False(result.LooksBinary);
    }

    [Theory]
    [InlineData("", "CTX_HIST_DOC_TEXT_EMPTY")]
    [InlineData("corto", "CTX_HIST_DOC_TEXT_TOO_SHORT")]
    public void Evaluate_RechazaTextoSinUtilidad(string text, string expectedCode)
    {
        var guard = new RespuestaHistoricalDocumentFragmentQualityGuard();

        var result = guard.Evaluate(text);

        Assert.False(result.IsAccepted);
        Assert.Equal(expectedCode, result.RejectionCode);
    }

    [Fact]
    public void Evaluate_RechazaTextoBinario()
    {
        var guard = new RespuestaHistoricalDocumentFragmentQualityGuard();

        var result = guard.Evaluate("texto valido antes\0texto despues");

        Assert.False(result.IsAccepted);
        Assert.Equal("CTX_HIST_DOC_TEXT_BINARY", result.RejectionCode);
        Assert.True(result.LooksBinary);
    }

    [Fact]
    public void Evaluate_RechazaRuidoRepetitivo()
    {
        var guard = new RespuestaHistoricalDocumentFragmentQualityGuard();

        var result = guard.Evaluate(new string('x', 120));

        Assert.False(result.IsAccepted);
        Assert.Equal("CTX_HIST_DOC_TEXT_REPETITIVE_NOISE", result.RejectionCode);
    }
}
