using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using DocuArchi.Api.Controllers.GestorDocumental.AlmacenamientoDocumental;
using DocuArchi.Api.Infrastructure.Features;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Hosting.Server;
using Microsoft.AspNetCore.Hosting.Server.Features;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using MiApp.DTOs.DTOs.GestorDocumental.AlmacenamientoDocumental;
using MiApp.Models.Models.GestorDocumental.AlmacenamientoDocumental.Core;
using MiApp.Models.Models.GestorDocumental.AlmacenamientoDocumental.Exceptions;
using MiApp.Models.Models.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud;
using MiApp.Services.Service.GestorDocumental.AlmacenamientoDocumental;
using MiApp.Services.Service.GestorDocumental.AlmacenamientoDocumental.Errors;
using MiApp.Services.Service.GestorDocumental.AlmacenamientoDocumental.TemporaryUpload;
using MiApp.Services.Service.Seguridad.Autorizacion.CurrentClaim;
using MiApp.Services.Service.SessionHelper;
using Moq;
using Xunit;

namespace TramiteDiasVencimiento.Tests;

// Kestrel Production y serialización reales; autenticación y orquestador doblados.
// La persistencia y el login reales se comprueban en el runner E2E separado.
public sealed class StorageAnexoRespuestaHttpProductionTests
{
    [Theory]
    [InlineData("STORAGE_ANEXO_RESPUESTA_NOT_FOUND")]
    [InlineData("STORAGE_ANEXO_RESPUESTA_INACTIVE")]
    [InlineData("STORAGE_ANEXO_RESPUESTA_DUPLICATED")]
    [InlineData("conocida")]
    [InlineData("desconocida")]
    [InlineData("compensacion")]
    public async Task HttpProduction_ConservaContratoCausaYCorrelacion(string caso)
    {
        const string privado = "password=PRIVATE_PASSWORD C:\\private\\PRIVATE_PATH SELECT secret FROM PRIVATE_TABLE";
        var causa = caso == "conocida" || caso == "compensacion"
            ? (Exception)new StorageProcessingException("STORAGE_PROCESSING_DUPLICATE")
            : new InvalidOperationException(privado);
        var fallo = new StorageTransactionException(privado, causa);
        if (caso.StartsWith("STORAGE_ANEXO_", StringComparison.Ordinal))
            fallo.Data["StorageAnexoRespuestaErrorCode"] = caso;
        if (caso == "compensacion") fallo.Data["StorageCompensationSecondary"] = true;
        var orquestador = new Mock<IDocumentStorageOrchestrator>();
        orquestador.Setup(o => o.ExecuteAsync(It.IsAny<StorageContext>())).ThrowsAsync(fallo);
        var (app, cliente, logs) = await IniciarHost(orquestador.Object);
        await using var servidor = app;
        using var http = cliente;
        var requestId = "scrum498-http-" + Guid.NewGuid().ToString("N");
        using var respuesta = await http.PostAsJsonAsync("/api/gestor-documental/almacenamiento", Solicitud(requestId));
        var contenido = await respuesta.Content.ReadAsStringAsync();
        using var json = JsonDocument.Parse(contenido);
        var cuerpo = json.RootElement;
        Assert.Equal(HttpStatusCode.InternalServerError, respuesta.StatusCode); // H-01, comportamiento vigente.
        Assert.False(cuerpo.GetProperty("success").GetBoolean());
        Assert.Equal(JsonValueKind.Null, cuerpo.GetProperty("data").ValueKind);
        var error = cuerpo.GetProperty("errors")[0];
        var codigo = caso.StartsWith("STORAGE_ANEXO_", StringComparison.Ordinal) ? caso : StorageErrorCatalog.TransactionFailed;
        Assert.Equal(codigo, error.GetProperty("Code").GetString());
        Assert.False(string.IsNullOrWhiteSpace(error.GetProperty("UserMessage").GetString()));
        Assert.Equal(requestId, cuerpo.GetProperty("meta").GetProperty("RequestId").GetString());
        Assert.DoesNotContain("PRIVATE_", contenido);
        Assert.DoesNotContain("SELECT secret", contenido);
        Assert.DoesNotContain("System.InvalidOperationException", contenido);
        var evento = Assert.Single(logs.Entries, e => e.Fields.ContainsKey("ErrorCode"));
        Assert.Equal(requestId, evento.Fields["RequestId"]);
        Assert.Equal(25, evento.Fields["UsuarioId"]);
        Assert.Null(evento.Exception);
        Assert.DoesNotContain("PRIVATE_", string.Join(" ", logs.Messages));
        if (!caso.StartsWith("STORAGE_ANEXO_", StringComparison.Ordinal))
        {
            var metadata = cuerpo.GetProperty("meta").GetProperty("Metadata");
            Assert.Equal("transaction", metadata.GetProperty("Stage").GetString());
            Assert.Equal("StoreDocument", metadata.GetProperty("Operation").GetString());
            if (caso == "desconocida") Assert.Equal(JsonValueKind.Null, metadata.GetProperty("TechnicalCode").ValueKind);
            else Assert.Equal("STORAGE_PROCESSING_DUPLICATE", metadata.GetProperty("TechnicalCode").GetString());
            Assert.Equal(caso == "compensacion", metadata.GetProperty("CompensationFailed").GetBoolean());
        }
        orquestador.Verify(o => o.ExecuteAsync(It.IsAny<StorageContext>()), Times.Once);
    }

    [Fact]
    public async Task HttpProduction_SinAnexoConservaExito()
    {
        var orquestador = new Mock<IDocumentStorageOrchestrator>();
        orquestador.Setup(o => o.ExecuteAsync(It.IsAny<StorageContext>())).ReturnsAsync(new AlmacenarDocumentoResult { IdAlmacen = 1 });
        var (app, cliente, _) = await IniciarHost(orquestador.Object);
        await using var servidor = app;
        using var http = cliente;
        using var respuesta = await http.PostAsJsonAsync("/api/gestor-documental/almacenamiento", Solicitud("scrum498-sin-anexo"));
        Assert.Equal(HttpStatusCode.OK, respuesta.StatusCode);
        using var json = JsonDocument.Parse(await respuesta.Content.ReadAsStringAsync());
        Assert.True(json.RootElement.GetProperty("success").GetBoolean());
        Assert.Equal("OK", json.RootElement.GetProperty("message").GetString());
        orquestador.Verify(o => o.ExecuteAsync(It.Is<StorageContext>(c => c.Command!.StorageAnexoRespuesta == null)), Times.Once);
    }

    private static AlmacenarDocumentoRequest Solicitud(string requestId) => new()
    {
        NombreGabinete = "S498HTTP", RutaTemporalId = "synthetic", NombreDocumento = "sintetico.pdf", RequestId = requestId,
        Documentos = [new() { IdDocumento = "synthetic", ArchivoTemporalId = "synthetic.pdf", NombreOriginal = "sintetico.pdf", Extension = ".pdf", NumeroPaginas = 1 }]
    };

    internal static async Task<(WebApplication, HttpClient, CloseRadicationHttpTests.CaptureProvider)> IniciarHost(IDocumentStorageOrchestrator orquestador)
    {
        var builder = WebApplication.CreateBuilder(new WebApplicationOptions { EnvironmentName = Environments.Production });
        builder.WebHost.UseKestrel().UseUrls("http://127.0.0.1:0");
        var logs = new CloseRadicationHttpTests.CaptureProvider(nameof(AlmacenarDocumentoUseCase));
        builder.Logging.ClearProviders(); builder.Logging.AddProvider(logs);
        builder.Services.AddControllers().AddApplicationPart(typeof(AlmacenamientoDocumentalController).Assembly)
            .AddJsonOptions(o => o.JsonSerializerOptions.PropertyNamingPolicy = null);
        builder.Services.AddAuthentication("ContractTest").AddScheme<AuthenticationSchemeOptions, CloseRadicationHttpTests.ContractAuthentication>("ContractTest", _ => { });
        builder.Services.AddAuthorization();
        var claims = new Mock<IClaimValidationService>();
        claims.Setup(c => c.ValidateClaim<string>("defaulalias")).Returns(new ClaimValidationResult<string> { Success = true, ClaimValue = "DA" });
        var usuario = new Mock<ICurrentUserService>();
        usuario.Setup(u => u.ResolveUsuarioIdOrThrow()).Returns(25); usuario.Setup(u => u.ResolveLoginOrThrow()).Returns("scrum498_synthetic");
        builder.Services.AddSingleton(claims.Object); builder.Services.AddSingleton(usuario.Object);
        var ip = new Mock<IIpHelper>();
        ip.Setup(i => i.ObtenerDireccionIP(It.IsAny<HttpContext>())).Returns("127.0.0.1");
        builder.Services.AddSingleton(ip.Object);
        builder.Services.AddSingleton(Mock.Of<IFeatureToggleService>(f => f.IsEnabledAsync("StorageEngineV2") == Task.FromResult(true)));
        builder.Services.AddSingleton(Mock.Of<IStorageLargeUploadService>());
        builder.Services.AddScoped<IAlmacenarDocumentoUseCase>(p => new AlmacenarDocumentoUseCase(orquestador, p.GetRequiredService<ILogger<AlmacenarDocumentoUseCase>>(), new StorageAnexoRespuestaErrorFactory()));
        var app = builder.Build(); app.UseAuthentication(); app.UseAuthorization(); app.MapControllers(); await app.StartAsync();
        Assert.True(app.Environment.IsProduction());
        var url = app.Services.GetRequiredService<IServer>().Features.Get<IServerAddressesFeature>()!.Addresses.Single();
        var cliente = new HttpClient { BaseAddress = new Uri(url) }; cliente.DefaultRequestHeaders.Add("Authorization", "ContractTest");
        return (app, cliente, logs);
    }
}
