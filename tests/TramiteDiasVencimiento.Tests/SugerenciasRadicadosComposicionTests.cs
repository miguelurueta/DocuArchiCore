using System.Reflection;
using DocuArchi.Api.Controllers.Radicacion.Radicados.Autocomplete;
using DocuArchi.Api.Infrastructure.DependencyInjection;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.ApplicationParts;
using Microsoft.AspNetCore.Mvc.Controllers;
using Microsoft.AspNetCore.TestHost;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using MiApp.Repository.DataAccess;
using MiApp.Repository.Repositorio.DataAccess;
using MiApp.Repository.Repositorio.Radicador.Radicados.Autocomplete;
using MiApp.Services.Service.Radicacion.Radicados.Autocomplete;
using MiApp.Services.Service.Radicacion.ResolucionDocumental;
using MiApp.Services.Service.Seguridad.Autorizacion.CurrentClaim;
using Moq;
using Swashbuckle.AspNetCore.Swagger;
using Xunit;

namespace TramiteDiasVencimiento.Tests;

public sealed class SugerenciasRadicadosComposicionTests
{
    [Fact]
    public void ModuloResuelveImplementacionesSinDoblesDelCasoDeUso()
    {
        var servicios=new ServiceCollection();servicios.AddLogging();servicios.AddSingleton(Mock.Of<IDbConnectionFactory>());
        servicios.AddSingleton(Mock.Of<IDapperCrudEngine>());servicios.AddSingleton(Mock.Of<IResolucionDocumentoRadicacionService>());
        servicios.AddSingleton(Mock.Of<IClaimValidationService>());servicios.AddTransient<SugerenciasRadicadosController>();
        servicios.AddBusquedaRadicados(new ConfigurationBuilder().Build());
        using var provider=servicios.BuildServiceProvider(new ServiceProviderOptions{ValidateOnBuild=true,ValidateScopes=true});using var scope=provider.CreateScope();
        Assert.IsType<BusquedaRadicadosRepository>(scope.ServiceProvider.GetRequiredService<IBusquedaRadicadosRepository>());
        Assert.IsType<BusquedaRadicadosService>(scope.ServiceProvider.GetRequiredService<IBusquedaRadicadosService>());
        Assert.NotNull(scope.ServiceProvider.GetRequiredService<SugerenciasRadicadosController>());
    }

    [Fact]
    public async Task OpenApiDescribeRutaContratoYEstadosSinUniformarSeguridad()
    {
        var builder=WebApplication.CreateBuilder(new WebApplicationOptions{EnvironmentName=Environments.Production});builder.WebHost.UseTestServer();
        builder.Services.AddControllers().AddApplicationPart(typeof(SugerenciasRadicadosController).Assembly)
            .ConfigureApplicationPartManager(p=>{p.FeatureProviders.Clear();p.FeatureProviders.Add(new SoloController());})
            .AddJsonOptions(o=>o.JsonSerializerOptions.PropertyNamingPolicy=null);
        builder.Services.AddEndpointsApiExplorer();builder.Services.AddSwaggerGen();await using var app=builder.Build();app.MapControllers();
        var document=app.Services.GetRequiredService<ISwaggerProvider>().GetSwagger("v1");
        var post=Assert.Single(document.Paths["/api/radicacion/radicados/autocomplete"].Operations).Value;
        foreach(var codigo in new[]{"200","400","404","409","500","503","401","403"})Assert.True(post.Responses.ContainsKey(codigo));
        Assert.Equal(new[]{"idPlantilla","limite","texto","tipo"},document.Components.Schemas["SolicitudSugerenciasRadicadosDto"].Properties.Keys.OrderBy(x=>x));
        var solicitud=document.Components.Schemas["SolicitudSugerenciasRadicadosDto"];
        Assert.Equal(new[]{"idPlantilla","texto","tipo"},solicitud.Required.OrderBy(x=>x));Assert.True(post.RequestBody!.Required);
        Assert.DoesNotContain("Null",solicitud.Properties["limite"].Type.ToString(),StringComparison.OrdinalIgnoreCase);
        Assert.Equal(new[]{"asunto","fechaRadicacion","idPlantilla","idRadicado","label","radicado","remitente","tipo"},document.Components.Schemas["SugerenciaRadicadoDto"].Properties.Keys.OrderBy(x=>x));
        Assert.Empty(post.Responses["401"].Content);Assert.Empty(post.Responses["403"].Content);
    }
    private sealed class SoloController:IApplicationFeatureProvider<ControllerFeature>
    {public void PopulateFeature(IEnumerable<ApplicationPart> parts,ControllerFeature feature)=>feature.Controllers.Add(typeof(SugerenciasRadicadosController).GetTypeInfo());}
}
