using MiApp.DTOs.DTOs.Errors;
using MiApp.Models.Models.GestorDocumental.Editor;
using MiApp.Services.Service.GestorDocumental.Editor;
using Xunit;

namespace TramiteDiasVencimiento.Tests;

public sealed class EditorDocumentErrorResponseFactoryTests
{
    [Fact]
    public void Build_ProducesSafeFunctionalContractWithRequestId()
    {
        var response = EditorDocumentErrorResponseFactory.Build<RaEditorDocument?>(
            EditorDocumentErrorCatalog.Unexpected,
            " request-413 ");

        var error = Assert.IsType<AppError>(Assert.Single(response.errors!));
        Assert.False(response.success);
        Assert.Null(response.data);
        Assert.Equal(EditorDocumentErrorCatalog.Unexpected, error.Code);
        Assert.Equal("No fue posible completar la operación del editor.", error.UserMessage);
        Assert.Equal(error.UserMessage, response.message);
        Assert.Equal("unexpected_error", response.meta?.Status);
        Assert.Equal("request-413", response.meta?.RequestId);
        Assert.DoesNotContain("SQL", response.message, StringComparison.OrdinalIgnoreCase);
        Assert.DoesNotContain("Exception", response.message, StringComparison.OrdinalIgnoreCase);
    }

    [Theory]
    [InlineData(EditorDocumentErrorCatalog.RequestInvalid, 400)]
    [InlineData(EditorDocumentErrorCatalog.ContextNotFound, 404)]
    [InlineData(EditorDocumentErrorCatalog.DocumentContextMismatch, 409)]
    [InlineData(EditorDocumentErrorCatalog.Unexpected, 500)]
    public void ResolveHttpStatus_UsesCatalog(string code, int expectedStatus)
    {
        var response = EditorDocumentErrorResponseFactory.Build<RaEditorDocument?>(code, "request-413");

        Assert.Equal(expectedStatus, EditorDocumentErrorResponseFactory.ResolveHttpStatus(response));
    }
}
