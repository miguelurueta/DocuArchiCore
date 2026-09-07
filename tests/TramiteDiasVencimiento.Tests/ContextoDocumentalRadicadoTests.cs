using System.Reflection;
using System.Text.Json;
using DocuArchi.Api.Controllers.GestorDocumental.ContextoDocumental;
using DocuArchi.Api.Infrastructure.DependencyInjection;
using MiApp.DTOs.DTOs.GestorDocumental.ContextoDocumental;
using MiApp.Models.Models.GestorDocumental.ContextoDocumental;
using MiApp.Repository.Repositorio.GestorDocumental.ContextoDocumental;
using MiApp.Services.Service.GestorDocumental.ContextoDocumental;
using MiApp.Services.Service.Seguridad.Autorizacion.CurrentClaim;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging.Abstractions;
using Moq;
using Xunit;

namespace TramiteDiasVencimiento.Tests;

public sealed class ContextoDocumentalRadicadoTests
{
    [Theory]
    [InlineData("RADICADO")]
    [InlineData("ENLASE")]
    [InlineData("NUMERORADICA")]
    [InlineData("RECIBOCAJA")]
    public void CatalogoCampoRadicado_AceptaNombresV2YLegacyVerificados(string field)
    {
        Assert.True(ContextoDocumentalPolicyCatalog.IsAllowedRadicadoField(field));
    }

    [Fact]
    public void CatalogoCampoRadicado_RechazaNombreNoControlado()
    {
        Assert.False(ContextoDocumentalPolicyCatalog.IsAllowedRadicadoField("OTRO_CAMPO"));
    }

    [Fact]
    public async Task Service_InvocaUnicamenteResolverSeleccionado()
    {
        var radicacion = Resolver(ContextoDocumentalResolutionSource.Radicacion,
            new ContextoDocumentalQueryResult(ContextoDocumentalQueryStatus.Ready,
            [Candidate()]));
        var workflow = Resolver(ContextoDocumentalResolutionSource.Workflow,
            new ContextoDocumentalQueryResult(ContextoDocumentalQueryStatus.NotFound, []));
        var service = Service(radicacion.Object, workflow.Object);

        var result = await service.ResolveAsync(Request("RADICACION"), CancellationToken.None);

        Assert.True(result.Success);
        radicacion.Verify(x => x.ResolveAsync(It.IsAny<ContextoDocumentalRequest>(), It.IsAny<CancellationToken>()), Times.Once);
        workflow.Verify(x => x.ResolveAsync(It.IsAny<ContextoDocumentalRequest>(), It.IsAny<CancellationToken>()), Times.Never);
    }

    [Theory]
    [InlineData(ContextoDocumentalQueryStatus.NotFound, 404, ContextoDocumentalErrorCatalog.NotFound)]
    [InlineData(ContextoDocumentalQueryStatus.Ambiguous, 409, ContextoDocumentalErrorCatalog.Ambiguous)]
    [InlineData(ContextoDocumentalQueryStatus.WorkflowMismatch, 409, ContextoDocumentalErrorCatalog.WorkflowMismatch)]
    [InlineData(ContextoDocumentalQueryStatus.InvalidConfiguration, 500, ContextoDocumentalErrorCatalog.ConfigurationInvalid)]
    public async Task Service_MapeaEstadoRepositorio(ContextoDocumentalQueryStatus status, int http, string code)
    {
        var selected = Resolver(ContextoDocumentalResolutionSource.Radicacion,
            new ContextoDocumentalQueryResult(status, []));
        var result = await Service(selected.Object).ResolveAsync(Request("RADICACION"), CancellationToken.None);

        Assert.False(result.Success);
        Assert.Equal(http, result.HttpStatus);
        Assert.Equal(code, result.Code);
    }

    [Fact]
    public void ContratoDto_SerializaCamelCaseExplicito()
    {
        var json = JsonSerializer.Serialize(new ContextoDocumentalRadicadoDto
        {
            Radicado = "R-1", NombreGabinete = "GAB", SourceModule = "CONSULTA", CodigoImpl = "consulta"
        }, new JsonSerializerOptions { PropertyNamingPolicy = null });

        Assert.Contains("\"radicado\"", json);
        Assert.Contains("\"nombreGabinete\"", json);
        Assert.Contains("\"sourceModule\"", json);
        Assert.DoesNotContain("\"Radicado\"", json);
    }

    [Fact]
    public async Task Controller_Exito_RetornaEnvelopeCanonicoYPropagaRequestId()
    {
        var claims = ValidClaims();
        var service = new Mock<IContextoDocumentalRadicadoService>();
        service.Setup(x => x.ResolveAsync(It.IsAny<ContextoDocumentalRequest>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(new ContextoDocumentalServiceResult(true, 200, string.Empty,
                new ContextoDocumentalRadicadoDto { Radicado = "R-1", NombreGabinete = "GAB", SourceModule = "CONSULTA", CodigoImpl = "consulta" }));
        var controller = new ContextoDocumentalRadicadoController(claims.Object, service.Object)
        {
            ControllerContext = new ControllerContext { HttpContext = new DefaultHttpContext { TraceIdentifier = "req-392" } }
        };

        var action = await controller.Get("R-1", new ContextoDocumentalRadicadoQueryDto
        {
            ResolutionSource = "RADICACION"
        }, CancellationToken.None);

        var ok = Assert.IsType<OkObjectResult>(action.Result);
        var response = Assert.IsType<MiApp.DTOs.DTOs.Utilidades.AppResponses<ContextoDocumentalRadicadoDto?>>(ok.Value);
        Assert.True(response.success);
        Assert.Equal("OK", response.message);
        Assert.Equal("ok", response.meta?.Status);
        Assert.Equal("req-392", response.meta?.RequestId);
        Assert.Equal("1.0", response.meta?.ResponseVersion);
        Assert.Empty(response.errors!);
    }

    [Fact]
    public void ControllerYDi_CumplenFronteraArquitectonica()
    {
        var type = typeof(ContextoDocumentalRadicadoController);
        Assert.NotNull(type.GetCustomAttribute<AuthorizeAttribute>());
        Assert.NotNull(type.GetCustomAttribute<ApiControllerAttribute>());
        Assert.Equal("api/gestor-documental/radicados/{radicado}/contexto-documental",
            type.GetCustomAttribute<RouteAttribute>()?.Template);

        var services = new ServiceCollection();
        services.AddGestorDocumental(new ConfigurationBuilder().Build());
        Assert.Contains(services, x => x.ServiceType == typeof(IContextoDocumentalRadicadoService));
        Assert.Equal(2, services.Count(x => x.ServiceType == typeof(IContextoDocumentalResolver)));
        Assert.Contains(services, x => x.ServiceType == typeof(IContextoDocumentalRepository));
    }

    private static ContextoDocumentalRadicadoService Service(params IContextoDocumentalResolver[] resolvers) =>
        new(resolvers, NullLogger<ContextoDocumentalRadicadoService>.Instance);

    private static Mock<IContextoDocumentalResolver> Resolver(
        ContextoDocumentalResolutionSource source, ContextoDocumentalQueryResult result)
    {
        var resolver = new Mock<IContextoDocumentalResolver>();
        resolver.SetupGet(x => x.Source).Returns(source);
        resolver.Setup(x => x.ResolveAsync(It.IsAny<ContextoDocumentalRequest>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(result);
        return resolver;
    }

    private static ContextoDocumentalRequest Request(string source) =>
        new("R-1", "CONSULTA", source, null, null, null, 7, "DA", null, "req-392");

    private static ContextoDocumentalCandidate Candidate() => new()
    {
        Radicado = "R-1", Tipo = "entrante", NombreGabinete = "GAB", CampoRadicado = "RADICADO", BusinessKey = "R-1"
    };

    private static Mock<IClaimValidationService> ValidClaims()
    {
        var claims = new Mock<IClaimValidationService>();
        claims.Setup(x => x.ValidateClaim<string>("defaulalias"))
            .Returns(new ClaimValidationResult<string> { Success = true, ClaimValue = "DA" });
        claims.Setup(x => x.ValidateClaim<string>("usuarioid"))
            .Returns(new ClaimValidationResult<string> { Success = true, ClaimValue = "7" });
        return claims;
    }
}
