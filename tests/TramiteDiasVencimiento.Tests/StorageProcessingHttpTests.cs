extern alias DocuArchiApi;
using System.Net.Http.Json;
using System.Text.Json;
using DocuArchi.Api.Infrastructure.Features;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using MiApp.DTOs.DTOs.GestorDocumental.AlmacenamientoDocumental;
using MiApp.Models.Models.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud;
using MiApp.Models.Models.GestorDocumental.AlmacenamientoDocumental.Core;
using MiApp.Models.Models.GestorDocumental.AlmacenamientoDocumental.Exceptions;
using MiApp.Services.Service.GestorDocumental.AlmacenamientoDocumental;
using MiApp.Services.Service.GestorDocumental.AlmacenamientoDocumental.Errors;
using MiApp.Services.Service.Seguridad.Autorizacion.CurrentClaim;
using Moq;
using Xunit;

namespace TramiteDiasVencimiento.Tests;

public sealed class StorageProcessingHttpTests
{
    [Theory]
    [InlineData("known")]
    [InlineData("unknown")]
    [InlineData("secondary")]
    [InlineData("failed_result")]
    public async Task ProductionHttp_PreservesPublicContractAndAvailableCauseWithSafeCorrelatedLogs(string scenario)
    {
        await using var factory = new StorageProcessingHttpFactory(scenario);
        using var client = factory.CreateClient(new() { BaseAddress = new Uri("https://localhost") });
        using var response = await client.PostAsJsonAsync("/api/gestor-documental/almacenamiento", new AlmacenarDocumentoRequest {
            RequestId = "scrum451-http", NombreGabinete = "G", RutaTemporalId = "temporary", NombreDocumento = "document.pdf",
            Documentos = [new() { IdDocumento = "1", ArchivoTemporalId = "temporary-file", Extension = ".pdf", NumeroPaginas = 1 }]
        });
        var json = await response.Content.ReadAsStringAsync();
        Assert.Equal(StorageErrorResponseFactory.ResolveHttpStatus(StorageErrorCatalog.TransactionFailed), (int)response.StatusCode);
        using var parsed = JsonDocument.Parse(json);
        var root = parsed.RootElement; var meta = root.GetProperty("meta"); var diagnostics = meta.GetProperty("Metadata");
        Assert.False(root.GetProperty("success").GetBoolean());
        Assert.Equal("scrum451-http", meta.GetProperty("RequestId").GetString());
        Assert.Equal(StorageErrorCatalog.TransactionFailed, root.GetProperty("errors")[0].GetProperty("Code").GetString());
        Assert.Equal(StorageErrorCatalog.Resolve(StorageErrorCatalog.TransactionFailed).UserMessage, root.GetProperty("errors")[0].GetProperty("UserMessage").GetString());
        Assert.Contains("code=" + StorageErrorCatalog.TransactionFailed, root.GetProperty("message").GetString());
        Assert.Equal("transaction", diagnostics.GetProperty("Stage").GetString());
        Assert.Equal("StoreDocument", diagnostics.GetProperty("Operation").GetString());
        if (scenario is "known" or "secondary") {
            Assert.Equal("STORAGE_PROCESSING_REVISION_CONFLICT", diagnostics.GetProperty("TechnicalCode").GetString());
            Assert.False(string.IsNullOrWhiteSpace(diagnostics.GetProperty("TechnicalDetail").GetString()));
        }
        else {
            Assert.Equal(JsonValueKind.Null, diagnostics.GetProperty("TechnicalCode").ValueKind);
            Assert.Equal(JsonValueKind.Null, diagnostics.GetProperty("TechnicalDetail").ValueKind);
        }
        Assert.Equal(scenario == "secondary", diagnostics.GetProperty("CompensationFailed").GetBoolean());
        Assert.Contains("scrum451-http", factory.Capture.Text);
        Assert.Contains("usuarioId=1", factory.Capture.Text);
        Assert.Contains("operation=StoreDocument", factory.Capture.Text);
        Assert.Contains("stage=" + StorageErrorCatalog.Resolve(StorageErrorCatalog.TransactionFailed).Phase, factory.Capture.Text);
        Assert.Contains("errorCode=" + StorageErrorCatalog.TransactionFailed, factory.Capture.Text);
        Assert.Contains("metaStatus=error", factory.Capture.Text);
        Assert.Matches(@"durationMs=\d+", factory.Capture.Text);
        Assert.DoesNotContain("private-sentinel", json + factory.Capture.Text);
        Assert.DoesNotContain("SELECT", json + factory.Capture.Text);
        Assert.DoesNotContain("password=", json + factory.Capture.Text);
        Assert.DoesNotContain(@"C:\private", json + factory.Capture.Text);
        Assert.DoesNotContain("Bearer ", json + factory.Capture.Text);
    }

    [Fact]
    public void Sanitization_CleansBeforeTruncatingAcrossSensitiveBoundary()
    {
        var input = new string('x', 290) + " password=private-sentinel SELECT confidential FROM docs";
        var sanitized = StorageErrorResponseFactory.Sanitize(input);
        Assert.True(sanitized.Length <= 300);
        Assert.DoesNotContain("private-sentinel", sanitized);
        Assert.DoesNotContain("confidential", sanitized);
        Assert.DoesNotContain("SELECT", sanitized);
    }
}

public sealed class StorageProcessingHttpFactory(string scenario) : WebApplicationFactory<DocuArchiApi::Program>
{
    public StorageProcessingCapture Capture { get; } = new();
    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        var runtime = Path.Combine(Path.GetTempPath(), "scrum451-http-" + Guid.NewGuid().ToString("N"));
        builder.UseEnvironment(Environments.Production);
        builder.ConfigureLogging(logging => logging.ClearProviders());
        builder.ConfigureAppConfiguration((_, config) => config.AddInMemoryCollection(new Dictionary<string,string?> {
            ["DbEngine"]="mysql", ["EmailDispatch:EnableDispatchService"]="false", ["RuntimePaths:Root"]=runtime,
            ["StoragePaths:Logs"]=Path.Combine(runtime,"logs"), ["DataProtection:KeysPath"]=Path.Combine(runtime,"keys")
        }));
        builder.ConfigureServices(services => {
            services.RemoveAll<IHostedService>();
            var orchestrator = new Mock<IDocumentStorageOrchestrator>();
            Exception primary = scenario is "known" or "secondary"
                ? new StorageProcessingException("STORAGE_PROCESSING_REVISION_CONFLICT")
                : scenario == "failed_result" ? new StorageProcessingException("STORAGE_PROCESSING_DATABASE_FAILED")
                : new InvalidOperationException(@"private-sentinel password=private-sentinel SELECT private FROM docs C:\private\secret Bearer private-sentinel");
            var failure = new StorageTransactionException("Error ejecutando transacción", primary);
            if (scenario == "secondary") failure.Data["StorageCompensationSecondary"] = new Exception("private-sentinel");
            orchestrator.Setup(x => x.ExecuteAsync(It.IsAny<StorageContext>())).ThrowsAsync(failure);
            services.RemoveAll<IAlmacenarDocumentoUseCase>();
            services.AddSingleton<IAlmacenarDocumentoUseCase>(new AlmacenarDocumentoUseCase(orchestrator.Object, Capture));
            var claims = new Mock<IClaimValidationService>();
            claims.Setup(x => x.ValidateClaim<string>("defaulalias")).Returns(new ClaimValidationResult<string> { Success=true, ClaimValue="da" });
            services.RemoveAll<IClaimValidationService>(); services.AddSingleton(claims.Object);
            var user = new Mock<ICurrentUserService>(); user.Setup(x=>x.ResolveUsuarioIdOrThrow()).Returns(1); user.Setup(x=>x.ResolveLoginOrThrow()).Returns("tester");
            services.RemoveAll<ICurrentUserService>(); services.AddSingleton(user.Object);
            var features = new Mock<IFeatureToggleService>(); features.Setup(x=>x.IsEnabledAsync("StorageEngineV2")).ReturnsAsync(true);
            services.RemoveAll<IFeatureToggleService>(); services.AddSingleton(features.Object);
            services.AddAuthentication(options => {options.DefaultAuthenticateScheme="Scrum451";options.DefaultChallengeScheme="Scrum451";})
                .AddScheme<AuthenticationSchemeOptions, Workflow.Terminar.Scrum428Authentication>("Scrum451", _=>{});
        });
    }
}
public sealed class StorageProcessingCapture : ILogger<AlmacenarDocumentoUseCase>
{
    private readonly List<string> lines=[];
    public string Text => string.Join("\n",lines);
    public IDisposable? BeginScope<TState>(TState state) where TState:notnull => null;
    public bool IsEnabled(LogLevel level)=>true;
    public void Log<TState>(LogLevel level,EventId id,TState state,Exception? error,Func<TState,Exception?,string> formatter)
    {
        lines.Add(formatter(state,error));
        if(error is not null) lines.Add(error.Message); // Exposes accidental raw logging to assertions.
    }
}
