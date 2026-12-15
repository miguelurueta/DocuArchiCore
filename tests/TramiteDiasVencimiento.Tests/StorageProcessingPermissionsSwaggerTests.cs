using DocuArchi.Api.Controllers.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud;
using DocuArchi.Api.Infrastructure.DependencyInjection;
using DocuArchi.Api.Infrastructure.Swagger;
using Microsoft.AspNetCore.Mvc.ApiExplorer;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;
using Microsoft.OpenApi;
using Moq;
using Swashbuckle.AspNetCore.SwaggerGen;
using Xunit;

namespace TramiteDiasVencimiento.Tests;

public sealed class StorageProcessingPermissionsSwaggerTests
{
    [Theory]
    [InlineData("ConsultarPoliticaAsync", "CONSULTAR")]
    [InlineData("ActualizarPoliticaAsync", "CONFIGURAR")]
    [InlineData("ActualizarPausaAsync", "OPERAR")]
    [InlineData("ConsultarIntencionesAsync", "CONSULTAR")]
    [InlineData("ConsultarIntencionAsync", "CONSULTAR")]
    [InlineData("SolicitarReintentoIntencionAsync", "OPERAR")]
    [InlineData("IniciarBackfillAsync", "OPERAR")]
    [InlineData("ConsultarOperacionAsync", "CONSULTAR")]
    [InlineData("ReanudarOperacionAsync", "OPERAR")]
    public void Swagger_publica_capacidad_exacta_sin_reemplazar_descripcion(string metodo, string sufijo)
    {
        var operation = new OpenApiOperation { Description = "CONTRATO_EXISTENTE" };
        new StorageProcessingPermissionsOperationFilter().Apply(operation, Contexto(metodo));
        Assert.Contains("CONTRATO_EXISTENTE", operation.Description);
        Assert.Contains("ADM_PROCESAMIENTO_ALMACENAMIENTO_" + sufijo, operation.Description);
    }

    [Theory]
    [InlineData("ConsultarTextoDocumentoAsync")]
    [InlineData("BuscarTextoGabineteAsync")]
    public void Lecturas_documentales_no_reciben_capacidad_administrativa(string metodo)
    {
        var operation = new OpenApiOperation { Description = "ACL_DOCUMENTAL" };
        new StorageProcessingPermissionsOperationFilter().Apply(operation, Contexto(metodo));
        Assert.Equal("ACL_DOCUMENTAL", operation.Description);
    }

    [Fact]
    public void Modulo_registra_el_filtro_en_las_opciones_Swagger()
    {
        var services = new ServiceCollection();
        services.AddLogging();
        services.AddDocumentProcessing(new ConfigurationBuilder().Build());
        using var provider = services.BuildServiceProvider();
        var options = provider.GetRequiredService<IOptions<SwaggerGenOptions>>().Value;
        Assert.Contains(options.OperationFilterDescriptors, descriptor => descriptor.Type == typeof(StorageProcessingPermissionsOperationFilter));
    }

    private static OperationFilterContext Contexto(string metodo) => new(new ApiDescription(),
        Mock.Of<ISchemaGenerator>(), new SchemaRepository(), new OpenApiDocument(), typeof(StorageProcessingController).GetMethod(metodo)!);
}
