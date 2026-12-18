using System.Reflection;
using DocuArchi.Api.Controllers.Account.Preferencias.Sidebar;
using DocuArchi.Api.Controllers.GestionCorrespondencia.GestionSolicitud.AgentContext;
using DocuArchi.Api.Infrastructure.DependencyInjection;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Authorization.Policy;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc.Controllers;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Xunit;

namespace TramiteDiasVencimiento.Tests;

public sealed class SolicitudDocumentalCompositionTests
{
    [Theory]
    [InlineData("instance", true)]
    [InlineData("instance", false)]
    [InlineData("factory", true)]
    [InlineData("factory", false)]
    [InlineData("type", true)]
    [InlineData("type", false)]
    public async Task Modulo_conserva_handler_anterior_en_exitos_y_rutas_ajenas(string registro, bool exito)
    {
        var servicios = new ServiceCollection();
        servicios.AddLogging();
        if (registro == "instance") servicios.AddSingleton<IAuthorizationMiddlewareResultHandler>(new Anterior431());
        else if (registro == "factory") servicios.AddScoped<IAuthorizationMiddlewareResultHandler>(_ => new Anterior431());
        else servicios.AddScoped<IAuthorizationMiddlewareResultHandler, Anterior431>();
        servicios.AgregarContextoDocumentalSolicitud(new ConfigurationBuilder().Build());
        using var proveedor = servicios.BuildServiceProvider(new ServiceProviderOptions { ValidateScopes = true });
        using var scope = proveedor.CreateScope();
        var handler = scope.ServiceProvider.GetRequiredService<IAuthorizationMiddlewareResultHandler>();
        var contexto = new DefaultHttpContext { RequestServices = scope.ServiceProvider };
        var tipo = exito ? typeof(SolicitudDocumentalContextController) : typeof(PreferenciaSidebarController);
        contexto.SetEndpoint(new Endpoint(_ => Task.CompletedTask,
            new EndpointMetadataCollection(new ControllerActionDescriptor { ControllerTypeInfo = tipo.GetTypeInfo() }), "contrato-preservado"));
        var politica = new AuthorizationPolicyBuilder().RequireAuthenticatedUser().Build();
        await handler.HandleAsync(c => { c.Items["continuo"] = true; return Task.CompletedTask; }, contexto,
            politica, exito ? PolicyAuthorizationResult.Success() : PolicyAuthorizationResult.Challenge());
        Assert.Equal(1, contexto.Items["anterior"]);
        Assert.Equal(true, contexto.Items["continuo"]);
        Assert.Single(servicios, d => d.ServiceType == typeof(IAuthorizationMiddlewareResultHandler));
    }

    private sealed class Anterior431 : IAuthorizationMiddlewareResultHandler
    {
        public async Task HandleAsync(RequestDelegate next, HttpContext context, AuthorizationPolicy policy, PolicyAuthorizationResult authorizeResult)
        { context.Items["anterior"] = 1; await next(context); }
    }
}
