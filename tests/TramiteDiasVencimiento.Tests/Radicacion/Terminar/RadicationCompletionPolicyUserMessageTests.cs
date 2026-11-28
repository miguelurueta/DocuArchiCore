using MiApp.Models.Models.Radicacion.Terminar;
using MiApp.Models.Models.Workflow.Terminar;
using MiApp.Services.Service.Radicacion.Terminar.Errors;
using Xunit;

namespace TramiteDiasVencimiento.Tests.Radicacion.Terminar;

public sealed class RadicationCompletionPolicyUserMessageTests
{
    [Fact]
    public void SinDiagnostico_ConservaMensajeDelCatalogoHistorico()
    {
        var code = RadicationCompletionPolicyErrorCatalog.WorkflowTaskNotActive;
        var result = RadicationCompletionPolicyErrorResponseFactory.Create<object>(code, "host:123");
        var error = Assert.IsType<MiApp.DTOs.DTOs.Errors.AppError>(Assert.Single(result.errors));
        Assert.Equal(RadicationCompletionPolicyErrorCatalog.Get(code).UserMessage, error.UserMessage);
        Assert.Equal(code, error.Code);
    }

    [Fact]
    public void MotivoDesconocido_ConservaMensajeGenericoSinInventarCausa()
    {
        var code = RadicationCompletionPolicyErrorCatalog.Unexpected;
        var result = RadicationCompletionPolicyErrorResponseFactory.CrearRespuestaError<object>(
            code, "host:123", diagnostico: new((RadicationCompletionPolicyFailure)int.MaxValue));
        var error = Assert.IsType<MiApp.DTOs.DTOs.Errors.AppError>(Assert.Single(result.errors));
        Assert.Equal(RadicationCompletionPolicyErrorCatalog.Get(code).UserMessage, error.UserMessage);
    }

    [Theory]
    [InlineData(WorkflowFailureCause.Timeout, "La consulta tardó más de lo esperado. Vuelva a consultar y, si el problema persiste, contacte a soporte.")]
    [InlineData(WorkflowFailureCause.ConnectionUnavailable, "No fue posible completar la consulta en este momento. Intente nuevamente y, si el problema persiste, contacte a soporte.")]
    [InlineData(WorkflowFailureCause.AccessDenied, "El sistema no pudo acceder a la información necesaria para esta consulta. Solicite una revisión a soporte.")]
    [InlineData(WorkflowFailureCause.MissingSchemaObject, "No fue posible consultar la información necesaria para continuar. Solicite a soporte revisar la configuración del sistema.")]
    public void CausaTipada_OrientaAlUsuarioSinCambiarContrato(WorkflowFailureCause cause, string expected)
    {
        var code = RadicationCompletionPolicyErrorCatalog.RecordUnavailable;
        var result = RadicationCompletionPolicyErrorResponseFactory.CrearRespuestaError<object>(code, "host:123",
            diagnostico: new(RadicationCompletionPolicyFailure.RecordReadFailed,
                new WorkflowTerminationDiagnostic(WorkflowFailureOperation.ReadRadicacion, cause)));
        var descriptor = RadicationCompletionPolicyErrorCatalog.Get(code);
        var error = Assert.IsType<MiApp.DTOs.DTOs.Errors.AppError>(Assert.Single(result.errors));
        Assert.Equal(expected, error.UserMessage);
        Assert.Equal(code, error.Code);
        Assert.Equal(descriptor.TechnicalMessage, error.Message);
        Assert.Equal($"{descriptor.TechnicalMessage} Code={code}; requestId=host:123", result.message);
        Assert.Equal("host:123", result.meta.RequestId);
    }
}
