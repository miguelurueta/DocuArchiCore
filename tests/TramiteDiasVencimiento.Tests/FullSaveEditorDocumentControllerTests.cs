using DocuArchi.Api.Controllers.GestorDocumental.Editor;
using MiApp.DTOs.DTOs.GestorDocumental.Editor;
using MiApp.DTOs.DTOs.Utilidades;
using MiApp.Models.Models.GestorDocumental.Editor;
using MiApp.Services.Service.GestorDocumental.Editor;
using MiApp.Services.Service.Seguridad.Autorizacion.CurrentClaim;
using Microsoft.AspNetCore.Mvc;
using Moq;
using Xunit;

namespace TramiteDiasVencimiento.Tests;

public sealed class FullSaveEditorDocumentControllerTests
{
    [Fact]
    public async Task FullSave_CuandoAliasInvalido_RetornaUnauthorized()
    {
        var claims = new Mock<IClaimValidationService>();
        claims.Setup(c => c.ValidateClaim<string>("defaulalias"))
            .Returns(new ClaimValidationResult<string> { Success = false, ClaimValue = null });
        var service = new Mock<IServiceFullSaveEditorDocument>(MockBehavior.Strict);

        var action = await new FullSaveEditorDocumentController(service.Object, claims.Object)
            .FullSave(ValidRequest());

        Assert.IsType<UnauthorizedObjectResult>(action.Result);
        service.VerifyNoOtherCalls();
    }

    [Fact]
    public async Task FullSave_CuandoUsuarioInvalido_RetornaUnauthorized()
    {
        var claims = ValidAliasClaims();
        claims.Setup(c => c.ValidateClaim<string>("usuarioid"))
            .Returns(new ClaimValidationResult<string> { Success = false, ClaimValue = null });
        var service = new Mock<IServiceFullSaveEditorDocument>(MockBehavior.Strict);

        var action = await new FullSaveEditorDocumentController(service.Object, claims.Object)
            .FullSave(ValidRequest());

        Assert.IsType<UnauthorizedObjectResult>(action.Result);
        service.VerifyNoOtherCalls();
    }

    [Fact]
    public async Task FullSave_UsaUsuarioIdComoActor_EIgnoraAuditoriaDelBody()
    {
        var claims = ValidAliasClaims();
        claims.Setup(c => c.ValidateClaim<string>("usuarioid"))
            .Returns(new ClaimValidationResult<string> { Success = true, ClaimValue = "1001" });
        var service = new Mock<IServiceFullSaveEditorDocument>();
        service.Setup(s => s.FullSaveAsync(
                It.IsAny<FullSaveEditorDocumentRequestDto>(),
                "db1",
                "1001",
                It.IsAny<string?>(),
                It.IsAny<CancellationToken>()))
            .ReturnsAsync(new AppResponses<RaEditorDocument?>
            {
                success = true,
                message = "OK",
                data = new RaEditorDocument { DocumentId = 10, CreatedBy = "1001", UpdatedBy = "1001" },
                errors = []
            });
        var request = ValidRequest();
#pragma warning disable CS0618
        request.CreatedBy = "attacker";
        request.UpdatedBy = "attacker";
#pragma warning restore CS0618

        var action = await new FullSaveEditorDocumentController(service.Object, claims.Object)
            .FullSave(request);

        Assert.IsType<OkObjectResult>(action.Result);
        service.VerifyAll();
    }

    [Fact]
    public async Task FullSave_CuandoParejaPlantillaInvalida_RetornaBadRequest()
    {
        var claims = ValidAliasClaims();
        claims.Setup(c => c.ValidateClaim<string>("usuarioid"))
            .Returns(new ClaimValidationResult<string> { Success = true, ClaimValue = "1001" });
        var service = new Mock<IServiceFullSaveEditorDocument>();
        service.Setup(s => s.FullSaveAsync(
                It.IsAny<FullSaveEditorDocumentRequestDto>(),
                "db1",
                "1001",
                It.IsAny<string?>(),
                It.IsAny<CancellationToken>()))
            .ReturnsAsync(EditorDocumentErrorResponseFactory.Build<RaEditorDocument?>(
                EditorDocumentErrorCatalog.TemplatePairInvalid,
                "req-1"));

        var action = await new FullSaveEditorDocumentController(service.Object, claims.Object)
            .FullSave(ValidRequest());

        var result = Assert.IsType<ObjectResult>(action.Result);
        Assert.Equal(400, result.StatusCode);
    }

    private static Mock<IClaimValidationService> ValidAliasClaims()
    {
        var claims = new Mock<IClaimValidationService>();
        claims.Setup(c => c.ValidateClaim<string>("defaulalias"))
            .Returns(new ClaimValidationResult<string> { Success = true, ClaimValue = "db1" });
        return claims;
    }

    private static FullSaveEditorDocumentRequestDto ValidRequest() => new()
    {
        DocumentHtml = "<p>x</p>",
        ContextCode = "RAD",
        EntityId = 911,
        TemplateId = 45,
        TemplateVersion = 3,
        ImageUids = []
    };
}
