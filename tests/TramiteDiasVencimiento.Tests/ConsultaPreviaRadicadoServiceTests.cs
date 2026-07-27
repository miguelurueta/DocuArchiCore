using DocuArchi.Api.Controllers.Radicacion.ConsultaPrevia;
using DocuArchi.Api.Infrastructure.DependencyInjection;
using MiApp.DTOs.DTOs.Radicacion.ConsultaPrevia;
using MiApp.DTOs.DTOs.Utilidades;
using MiApp.Models.Models.Radicacion.ConsultaPrevia;
using MiApp.Repository.Repositorio.Radicador.ConsultaPrevia.Estructura;
using MiApp.Services.Service.Radicacion.ConsultaPrevia.Core;
using MiApp.Services.Service.Radicacion.ConsultaPrevia.Errors;
using MiApp.Services.Service.Radicacion.ConsultaPrevia.Estructura;
using MiApp.Services.Service.Seguridad.Autorizacion.CurrentClaim;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Moq;
using Xunit;

namespace TramiteDiasVencimiento.Tests;

public sealed class ConsultaPreviaRadicadoServiceTests
{
    [Fact]
    public async Task GetEstructuraAsync_CuandoMetadataLegacy_RetornaCamposCanonicos()
    {
        var repository = new Mock<IConsultaPreviaRadicadoEstructuraRepository>();
        repository
            .Setup(r => r.GetCamposEstructuraAsync(
                It.IsAny<ConsultaPreviaRadicadoEstructuraQuery>(),
                "DA",
                "req-350",
                It.IsAny<CancellationToken>()))
            .ReturnsAsync([
                new ConsultaPreviaRadicadoCampoMetadata
                {
                    IdPlantilla = 10,
                    NombreCampo = "CONSECUTIVO_RADICADO",
                    Etiqueta = "CONSECUTIVO RADICADO",
                    TipoCampo = "VARCHAR",
                    Orden = 1,
                    Visible = true,
                    Requerido = false,
                    LongitudMaxima = 50
                },
                new ConsultaPreviaRadicadoCampoMetadata
                {
                    IdPlantilla = 10,
                    NombreCampo = "FECHALIMITERESPUESTA",
                    Etiqueta = "FECHA LIMITE RESPUESTA",
                    TipoCampo = "DATE",
                    Orden = 2,
                    Visible = true,
                    Requerido = true,
                    LongitudMaxima = 20
                }
            ]);

        var service = new ConsultaPreviaRadicadoEstructuraService(
            repository.Object,
            new ConsultaPreviaRadicadoErrorResponseFactory());

        var result = await service.GetEstructuraAsync(10, "Entrante", "DA", 5, "req-350", CancellationToken.None);

        Assert.True(result.success);
        Assert.Equal("entrante", result.data.Tipo);
        Assert.Equal(11, result.data.Campos.Count);
        Assert.Contains(result.data.Campos, c => c.NombreCampo == "CONSECUTIVO_RADICADO" && c.NombreCanonico == "radicado" && c.EsFijo && c.Origen == "constante");
        Assert.Contains(result.data.Campos, c => c.NombreCampo == "CODIGO_BARRAS" && c.NombreCanonico == "codigoBarras" && c.EsFijo);
        Assert.Contains(result.data.Campos, c => c.NombreCampo == "FECHA_RADICACION" && c.NombreCanonico == "fechaRadicacion" && c.EsFijo && c.PermiteRango);
        Assert.Contains(result.data.Campos, c => c.NombreCampo == "FECHALIMITERESPUESTA" && c.NombreCanonico == "fechaLimiteRespuesta" && c.PermiteRango && !c.EsFijo && c.Origen == "plantilla");
        Assert.Equal(1, result.data.Campos.Count(c => c.NombreCanonico == "radicado"));
        Assert.All(result.data.Campos, c => Assert.NotNull(c.Opciones));
    }

    [Theory]
    [InlineData(0, "entrante", ConsultaPreviaRadicadoErrorCatalog.IdPlantillaInvalido)]
    [InlineData(10, "interno", ConsultaPreviaRadicadoErrorCatalog.TipoInvalido)]
    public async Task GetEstructuraAsync_CuandoRequestInvalido_RetornaCodigoCatalogado(
        long idPlantilla,
        string tipo,
        string expectedCode)
    {
        var service = new ConsultaPreviaRadicadoEstructuraService(
            Mock.Of<IConsultaPreviaRadicadoEstructuraRepository>(),
            new ConsultaPreviaRadicadoErrorResponseFactory());

        var result = await service.GetEstructuraAsync(idPlantilla, tipo, "DA", 5, "req-350", CancellationToken.None);

        Assert.False(result.success);
        Assert.Equal(expectedCode, result.meta?.Status);
    }

    [Fact]
    public void ErrorResponseFactory_SanitizaSqlPathsYSecretos()
    {
        var factory = new ConsultaPreviaRadicadoErrorResponseFactory();

        var result = factory.Repository<ConsultaPreviaRadicadoEstructuraDto>(
            "req-350",
            "SELECT * FROM tabla; password=abc C:\\temp\\file.txt at Namespace.Type.Method()");

        Assert.False(result.success);
        Assert.DoesNotContain("SELECT *", result.message, StringComparison.OrdinalIgnoreCase);
        Assert.DoesNotContain("password=abc", result.message, StringComparison.OrdinalIgnoreCase);
        Assert.DoesNotContain("C:\\temp", result.message, StringComparison.OrdinalIgnoreCase);
    }

    [Fact]
    public async Task Controller_CuandoTipoInvalido_RetornaBadRequestCatalogado()
    {
        var controller = new ConsultaPreviaRadicadoController(
            BuildClaimService("DA", "5").Object,
            new ConsultaPreviaRadicadoService(new ConsultaPreviaRadicadoEstructuraService(
                Mock.Of<IConsultaPreviaRadicadoEstructuraRepository>(),
                new ConsultaPreviaRadicadoErrorResponseFactory())),
            new ConsultaPreviaRadicadoErrorResponseFactory());

        var result = await controller.GetEstructuraAsync(10, "interno", CancellationToken.None);

        var badRequest = Assert.IsType<ObjectResult>(result.Result);
        Assert.Equal(400, badRequest.StatusCode);
        var payload = Assert.IsType<AppResponses<ConsultaPreviaRadicadoEstructuraDto>>(badRequest.Value);
        Assert.False(payload.success);
        Assert.Equal(ConsultaPreviaRadicadoErrorCatalog.TipoInvalido, payload.meta?.Status);
    }

    [Fact]
    public void AddConsultaPreviaRadicado_RegistraServiceRepositoryFactory()
    {
        var services = new ServiceCollection();
        var configuration = new ConfigurationBuilder().Build();

        services.AddConsultaPreviaRadicado(configuration);

        Assert.Contains(services, x =>
            x.ServiceType == typeof(IConsultaPreviaRadicadoEstructuraRepository) &&
            x.ImplementationType == typeof(ConsultaPreviaRadicadoEstructuraRepository) &&
            x.Lifetime == ServiceLifetime.Scoped);
        Assert.Contains(services, x =>
            x.ServiceType == typeof(IConsultaPreviaRadicadoEstructuraService) &&
            x.ImplementationType == typeof(ConsultaPreviaRadicadoEstructuraService) &&
            x.Lifetime == ServiceLifetime.Scoped);
        Assert.Contains(services, x =>
            x.ServiceType == typeof(IConsultaPreviaRadicadoService) &&
            x.ImplementationType == typeof(ConsultaPreviaRadicadoService) &&
            x.Lifetime == ServiceLifetime.Scoped);
        Assert.Contains(services, x =>
            x.ServiceType == typeof(ConsultaPreviaRadicadoErrorResponseFactory) &&
            x.Lifetime == ServiceLifetime.Scoped);
    }

    private static Mock<IClaimValidationService> BuildClaimService(string alias, string usuarioId)
    {
        var claimService = new Mock<IClaimValidationService>();
        claimService
            .Setup(c => c.ValidateClaim<string>("defaulalias"))
            .Returns(new ClaimValidationResult<string>
            {
                Success = true,
                ClaimValue = alias,
                Response = new AppResponses<string> { success = true, message = "OK", data = alias }
            });
        claimService
            .Setup(c => c.ValidateClaim<string>("usuarioid"))
            .Returns(new ClaimValidationResult<string>
            {
                Success = true,
                ClaimValue = usuarioId,
                Response = new AppResponses<string> { success = true, message = "OK", data = usuarioId }
            });

        return claimService;
    }
}
