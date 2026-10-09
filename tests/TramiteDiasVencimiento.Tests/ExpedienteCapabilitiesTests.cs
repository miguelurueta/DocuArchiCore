using System.Reflection;
using System.Security;
using DocuArchi.Api.Controllers.GestorDocumental.Expedientes;
using MiApp.DTOs.DTOs.Errors;
using MiApp.DTOs.DTOs.GestorDocumental.Expedientes;
using MiApp.DTOs.DTOs.Utilidades;
using MiApp.Repository.Repositorio.GestorDocumental.Expedientes;
using MiApp.Services.Service.GestorDocumental.Expedientes;
using MiApp.Services.Service.GestorDocumental.InstrumentosArchivisticos;
using MiApp.Services.Service.Seguridad.Autorizacion.CurrentClaim;
using MiApp.Services.Service.Seguridad.Autorizacion.Permisos;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Microsoft.Extensions.Logging.Abstractions;
using Moq;
using Xunit;

namespace TramiteDiasVencimiento.Tests;

public sealed class ExpedienteCapabilitiesTests
{
    private const string RequestId = "scrum-414-request";

    public static TheoryData<bool, bool, bool, bool, bool, bool> PermissionMatrix => new()
    {
        { false, false, false, false, false, false },
        { true, false, false, true, false, false },
        { false, true, false, false, true, false },
        { true, true, false, true, true, false },
        { false, false, true, false, true, true },
        { true, false, true, true, true, true }
    };

    [Theory]
    [MemberData(nameof(PermissionMatrix))]
    public async Task CapabilitiesAsync_ReflejaMatrizDeClaims(
        bool createPermission, bool editPermission, bool managerPermission,
        bool expectedCreate, bool expectedEdit, bool expectedGlobal)
    {
        var permissions = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        if (createPermission) permissions.Add(DocuArchiPermissionsGD.GA_REGISTRA_EXPEDIENTES);
        if (editPermission) permissions.Add(DocuArchiPermissionsGD.GA_EDITA_EXPEDIENTES);
        if (managerPermission) permissions.Add(DocuArchiPermissionsGD.GA_MANAGER_GESTION);
        var currentUser = CurrentUser(permissions);
        var scope = new Mock<IInstrumentoArchivisticoScopePolicy>(MockBehavior.Strict);
        scope.Setup(value => value.ResolveAsync("DA")).ReturnsAsync(
            new InstrumentoArchivisticoScope(expectedGlobal, expectedGlobal ? null : 10,
                expectedGlobal ? "GLOBAL" : "AREAS_AUTORIZADAS",
                expectedGlobal ? null : [20]));

        var response = await Service(currentUser.Object, scope.Object)
            .CapabilitiesAsync(RequestId, CancellationToken.None);

        Assert.True(response.success);
        Assert.True(response.data.PuedeConsultar);
        Assert.True(response.data.PuedeRelacionar);
        Assert.Equal(expectedCreate, response.data.PuedeCrear);
        Assert.Equal(expectedEdit, response.data.PuedeEditar);
        Assert.Equal(expectedGlobal, response.data.PuedeVerInstrumentosGlobales);
        Assert.Equal(expectedGlobal ? "GLOBAL" : "AREAS_AUTORIZADAS", response.data.ScopeInstrumentos);
        Assert.Equal(RequestId, response.meta?.RequestId);
        scope.Verify(value => value.ResolveAsync("DA"), Times.Once);
    }

    [Fact]
    public void Capabilities_PuenteLegado_DelegaEnImplementacionAsincrona()
    {
        var currentUser = CurrentUser(new HashSet<string>
        {
            DocuArchiPermissionsGD.GA_REGISTRA_EXPEDIENTES
        });
        var scope = new Mock<IInstrumentoArchivisticoScopePolicy>(MockBehavior.Strict);
        scope.Setup(value => value.ResolveAsync("DA")).ReturnsAsync(
            new InstrumentoArchivisticoScope(false, 10, "AREAS_AUTORIZADAS", [20]));
        IExpedienteService service = Service(currentUser.Object, scope.Object);

#pragma warning disable CS0618
        var response = service.Capabilities(RequestId);
#pragma warning restore CS0618

        Assert.True(response.success);
        Assert.True(response.data.PuedeCrear);
        Assert.Equal("AREAS_AUTORIZADAS", response.data.ScopeInstrumentos);
        scope.Verify(value => value.ResolveAsync("DA"), Times.Once);
    }

    [Fact]
    public async Task CapabilitiesAsync_ContextoInvalido_RetornaErrorSeguro()
    {
        var currentUser = new Mock<ICurrentUserService>(MockBehavior.Strict);
        currentUser.Setup(value => value.ResolveUsuarioIdOrThrow())
            .Throws(new SecurityException(@"Claim inválido C:\secrets\claims.txt"));
        var response = await Service(currentUser.Object, Mock.Of<IInstrumentoArchivisticoScopePolicy>())
            .CapabilitiesAsync(RequestId);

        AssertError(response, ExpedienteCapabilitiesErrorCatalog.ContextInvalid, "invalid_request");
        Assert.DoesNotContain(@"C:\secrets", Serialize(response), StringComparison.OrdinalIgnoreCase);
    }

    [Fact]
    public async Task CapabilitiesAsync_ScopeNoResuelto_NoInventaOrganigrama()
    {
        var currentUser = CurrentUser(new HashSet<string>());
        var scope = new Mock<IInstrumentoArchivisticoScopePolicy>();
        scope.Setup(value => value.ResolveAsync("DA"))
            .ThrowsAsync(new UnauthorizedAccessException("INSTRUMENTO_SCOPE_UNRESOLVED"));

        var response = await Service(currentUser.Object, scope.Object).CapabilitiesAsync(RequestId);

        AssertError(response, ExpedienteCapabilitiesErrorCatalog.ScopeUnresolved, "forbidden");
        Assert.Null(response.data);
    }

    [Fact]
    public async Task CapabilitiesAsync_ErrorInesperado_NoExponeDetalleTecnico()
    {
        var currentUser = CurrentUser(new HashSet<string>());
        var scope = new Mock<IInstrumentoArchivisticoScopePolicy>();
        scope.Setup(value => value.ResolveAsync("DA"))
            .ThrowsAsync(new InvalidOperationException("SELECT * FROM users; password=secret"));

        var response = await Service(currentUser.Object, scope.Object).CapabilitiesAsync(RequestId);

        AssertError(response, ExpedienteCapabilitiesErrorCatalog.UnexpectedError, "error");
        var json = Serialize(response);
        Assert.DoesNotContain("SELECT", json, StringComparison.OrdinalIgnoreCase);
        Assert.DoesNotContain("secret", json, StringComparison.OrdinalIgnoreCase);
    }

    [Fact]
    public async Task CapabilitiesAsync_CancelacionSePropaga()
    {
        using var cancellation = new CancellationTokenSource();
        cancellation.Cancel();
        await Assert.ThrowsAnyAsync<OperationCanceledException>(() =>
            Service(CurrentUser(new HashSet<string>()).Object, Mock.Of<IInstrumentoArchivisticoScopePolicy>())
                .CapabilitiesAsync(RequestId, cancellation.Token));
    }

    [Fact]
    public void ErrorCatalog_EsCompletoYNoTieneCodigosDuplicados()
    {
        var descriptors = ExpedienteCapabilitiesErrorCatalog.All;
        Assert.Equal(3, descriptors.Count);
        Assert.Equal(descriptors.Count, descriptors.Select(value => value.Code).Distinct().Count());
        Assert.All(descriptors, descriptor =>
        {
            Assert.False(string.IsNullOrWhiteSpace(descriptor.Code));
            Assert.False(string.IsNullOrWhiteSpace(descriptor.Type));
            Assert.False(string.IsNullOrWhiteSpace(descriptor.Phase));
            Assert.False(string.IsNullOrWhiteSpace(descriptor.TechnicalMessage));
            Assert.False(string.IsNullOrWhiteSpace(descriptor.UserMessage));
            Assert.False(string.IsNullOrWhiteSpace(descriptor.ProbableCause));
            Assert.False(string.IsNullOrWhiteSpace(descriptor.SuggestedAction));
            Assert.InRange(descriptor.HttpStatus, 400, 599);
        });
    }

    [Fact]
    public void ErrorFactory_SanitizaSecretosYRutas()
    {
        var value = ExpedienteCapabilitiesErrorResponseFactory.Sanitize(
            @"SELECT * FROM users WHERE password=secret at Namespace.Type(C:\src\File.cs:line 8)");
        Assert.DoesNotContain("SELECT", value, StringComparison.OrdinalIgnoreCase);
        Assert.DoesNotContain("secret", value, StringComparison.OrdinalIgnoreCase);
        Assert.DoesNotContain(@"C:\src", value, StringComparison.OrdinalIgnoreCase);
    }

    [Fact]
    public async Task Controller_PropagaCancellationTokenYMapeaRespuestaExitosa()
    {
        var expected = Success();
        var service = new Mock<IExpedienteService>();
        using var cancellation = new CancellationTokenSource();
        service.Setup(value => value.CapabilitiesAsync(RequestId, cancellation.Token))
            .ReturnsAsync(expected);
        var controller = Controller(service.Object);

        var result = await controller.Get(cancellation.Token);

        var ok = Assert.IsType<OkObjectResult>(result.Result);
        Assert.Same(expected, ok.Value);
        service.Verify(value => value.CapabilitiesAsync(RequestId, cancellation.Token), Times.Once);
    }

    [Theory]
    [InlineData(ExpedienteCapabilitiesErrorCatalog.ContextInvalid, 400)]
    [InlineData(ExpedienteCapabilitiesErrorCatalog.ScopeUnresolved, 403)]
    [InlineData(ExpedienteCapabilitiesErrorCatalog.UnexpectedError, 500)]
    public async Task Controller_MapeaErroresCatalogados(string code, int expectedStatus)
    {
        var response = ExpedienteCapabilitiesErrorResponseFactory.Build(code, RequestId);
        var service = new Mock<IExpedienteService>();
        service.Setup(value => value.CapabilitiesAsync(RequestId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(response);

        var result = await Controller(service.Object).Get(CancellationToken.None);

        var status = Assert.IsType<ObjectResult>(result.Result);
        Assert.Equal(expectedStatus, status.StatusCode);
        Assert.Same(response, status.Value);
    }

    [Fact]
    public void Controller_ConservaRutaAuthorizeYFirmaAsync()
    {
        var type = typeof(CapacidadesExpedientesController);
        Assert.NotNull(type.GetCustomAttribute<ApiControllerAttribute>());
        Assert.NotNull(type.GetCustomAttribute<AuthorizeAttribute>());
        Assert.Equal("api/gestion-expedientes",
            type.GetCustomAttribute<RouteAttribute>()?.Template);
        var method = type.GetMethod(nameof(CapacidadesExpedientesController.Get));
        Assert.Equal("capabilities", method?.GetCustomAttribute<HttpGetAttribute>()?.Template);
        Assert.Equal(typeof(CancellationToken), Assert.Single(method!.GetParameters()).ParameterType);
        Assert.Equal(typeof(Task<ActionResult<AppResponses<ExpedienteCapabilitiesDto>>>), method.ReturnType);
    }

    [Fact]
    public void AddGestionExpedientes_ResuelveServicioYControllerConGrafoReal()
    {
        var services = new ServiceCollection();
        services.AddLogging();
        services.AddGestionExpedientes(new ConfigurationBuilder().Build());
        services.Replace(ServiceDescriptor.Scoped(_ => Mock.Of<IExpedienteRepository>()));
        services.AddScoped<ICurrentUserService>(_ => CurrentUser(new HashSet<string>()).Object);
        services.AddScoped<IInstrumentoArchivisticoScopePolicy>(
            _ => Mock.Of<IInstrumentoArchivisticoScopePolicy>());
        using var provider = services.BuildServiceProvider(new ServiceProviderOptions
        {
            ValidateScopes = true
        });
        using var scope = provider.CreateScope();

        var service = scope.ServiceProvider.GetRequiredService<IExpedienteService>();
        var controller = ActivatorUtilities.CreateInstance<CapacidadesExpedientesController>(
            scope.ServiceProvider);

        Assert.IsType<ExpedienteService>(service);
        Assert.NotNull(controller);
    }

    private static Mock<ICurrentUserService> CurrentUser(IReadOnlySet<string> permissions)
    {
        var currentUser = new Mock<ICurrentUserService>(MockBehavior.Strict);
        currentUser.Setup(value => value.ResolveUsuarioIdOrThrow()).Returns(77);
        currentUser.Setup(value => value.ResolveAliasOrThrow()).Returns("DA");
        currentUser.Setup(value => value.HasPermission(It.IsAny<string>()))
            .Returns((string permission) => permissions.Contains(permission));
        return currentUser;
    }

    private static ExpedienteService Service(
        ICurrentUserService currentUser, IInstrumentoArchivisticoScopePolicy scopePolicy) =>
        new(Mock.Of<IExpedienteRepository>(), currentUser, scopePolicy,
            NullLogger<ExpedienteService>.Instance);

    private static CapacidadesExpedientesController Controller(IExpedienteService service) =>
        new(service)
        {
            ControllerContext = new ControllerContext
            {
                HttpContext = new DefaultHttpContext { TraceIdentifier = RequestId }
            }
        };

    private static AppResponses<ExpedienteCapabilitiesDto> Success() => new()
    {
        success = true,
        message = "OK",
        data = new ExpedienteCapabilitiesDto { ScopeInstrumentos = "AREAS_AUTORIZADAS" },
        meta = new AppMeta { Status = "success", RequestId = RequestId },
        errors = []
    };

    private static void AssertError(
        AppResponses<ExpedienteCapabilitiesDto> response, string code, string status)
    {
        Assert.False(response.success);
        Assert.Equal(status, response.meta?.Status);
        Assert.Equal(RequestId, response.meta?.RequestId);
        var error = Assert.IsType<AppError>(Assert.Single(response.errors!));
        Assert.Equal(code, error.Code);
        Assert.False(string.IsNullOrWhiteSpace(error.UserMessage));
    }

    private static string Serialize(AppResponses<ExpedienteCapabilitiesDto> response) =>
        System.Text.Json.JsonSerializer.Serialize(response);
}
