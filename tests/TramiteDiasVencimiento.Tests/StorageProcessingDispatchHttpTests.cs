extern alias DocuArchiApi;
using System.Net;
using System.Text.Json;
using DocuArchi.Api.Controllers.DocumentProcessing.Core;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Logging.Abstractions;
using Microsoft.Extensions.Options;
using MiApp.Models.Models.DocumentProcessing.Core;
using MiApp.Models.Models.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud;
using MiApp.Repository.DataAccess;
using MiApp.Repository.Repositorio.DataAccess;
using MiApp.Repository.Repositorio.DocumentProcessing.Core;
using MiApp.Services.Service.DocumentProcessing.Core;
using MiApp.Services.Service.DocumentProcessing.Ocr.Workers;
using MiApp.Services.Service.GestionCorrespondencia.GestionRespuesta.AgentContext.ContextoHistorico.DocumentExtraction.Ocr;
using MiApp.Services.Service.GestorDocumental.AlmacenamientoDocumental.Errors;
using MiApp.Services.Service.Seguridad.Autorizacion.CurrentClaim;
using Moq;
using Xunit;

namespace TramiteDiasVencimiento.Tests;

public sealed class StorageProcessingDispatchHttpTests
{
    [Theory]
    [InlineData("known","STORAGE_PROCESSING_REVISION_CONFLICT")]
    [InlineData("unknown",null)]
    [InlineData("failed_result","STORAGE_PROCESSING_DUPLICATE")]
    [InlineData("secondary","STORAGE_PROCESSING_REVISION_CONFLICT")]
    public async Task ProductionGet_PreservesHttpContract_CauseAndSafeCorrelatedLogs(string scenario,string? technicalCode)
    {
        await using var factory=new DispatchHttpFactory(scenario);using var client=factory.CreateClient(new(){BaseAddress=new("https://localhost")});
        using var response=await client.GetAsync("/api/document-processing/jobs/17");
        var json=await response.Content.ReadAsStringAsync();using var parsed=JsonDocument.Parse(json);var root=parsed.RootElement;
        Assert.Equal(HttpStatusCode.InternalServerError,response.StatusCode);
        Assert.False(root.GetProperty("success").GetBoolean());
        const string message="No fue posible consultar el job de procesamiento documental.";
        Assert.Equal(message,root.GetProperty("message").GetString());
        Assert.Equal(message,root.GetProperty("errors")[0].GetProperty("UserMessage").GetString());
        Assert.Equal("DOCPROC_GET_FAILED",root.GetProperty("errors")[0].GetProperty("Code").GetString());
        var meta=root.GetProperty("meta");var diagnostic=meta.GetProperty("Metadata");
        Assert.Equal("lookup",diagnostic.GetProperty("Stage").GetString());Assert.Equal("GetJob",diagnostic.GetProperty("Operation").GetString());
        Assert.Equal(technicalCode,diagnostic.GetProperty("TechnicalCode").GetString());
        if(technicalCode is null)Assert.Equal(JsonValueKind.Null,diagnostic.GetProperty("TechnicalDetail").ValueKind);
        else Assert.False(string.IsNullOrWhiteSpace(diagnostic.GetProperty("TechnicalDetail").GetString()));
        Assert.Equal(scenario=="secondary",diagnostic.GetProperty("SecondaryFailure").GetBoolean());
        var request=meta.GetProperty("RequestId").GetString();Assert.False(string.IsNullOrWhiteSpace(request));Assert.Contains(request!,factory.Capture.Text);
        Assert.Contains("stage=lookup",factory.Capture.Text);Assert.Contains("operation=GetJob",factory.Capture.Text);
        Assert.Contains("errorCode=DOCPROC_GET_FAILED",factory.Capture.Text);Assert.Contains("metaStatus=error",factory.Capture.Text);
        Assert.Contains("usuarioId=7",factory.Capture.Text);Assert.Matches(@"durationMs=\d+",factory.Capture.Text);
        AssertSafe(json+factory.Capture.Text);
    }

    [Theory]
    [InlineData("ready","ready",null)]
    [InlineData("job_failed","failed","OCR_TIMEOUT")]
    public async Task ProductionGet_JobFailureRemainsSuccessfulLookup_WithOriginalDataAndSafeDiagnostic(string scenario,string state,string? technicalCode)
    {
        await using var factory=new DispatchHttpFactory(scenario);using var client=factory.CreateClient(new(){BaseAddress=new("https://localhost")});
        using var response=await client.GetAsync("/api/document-processing/jobs/17");
        var json=await response.Content.ReadAsStringAsync();using var parsed=JsonDocument.Parse(json);var root=parsed.RootElement;
        Assert.Equal(HttpStatusCode.OK,response.StatusCode);Assert.True(root.GetProperty("success").GetBoolean());Assert.Equal("OK",root.GetProperty("message").GetString());
        Assert.Equal(0,root.GetProperty("errors").GetArrayLength());
        var data=root.GetProperty("data");Assert.Equal(17,data.GetProperty("JobId").GetInt64());Assert.Equal(state,data.GetProperty("Status").GetString());
        Assert.Equal("OCR",data.GetProperty("ProcessorType").GetString());Assert.Equal(18,data.GetProperty("ProcessorJobId").GetInt64());
        Assert.Equal("stable-source",data.GetProperty("StableSourceId").GetString());
        Assert.Equal(1,data.GetProperty("Artifacts").GetArrayLength());Assert.False(data.GetProperty("Artifacts")[0].TryGetProperty("ArtifactPath",out _));
        Assert.Equal("success",root.GetProperty("meta").GetProperty("Status").GetString());
        Assert.Equal(technicalCode,root.GetProperty("meta").GetProperty("Metadata").GetProperty("TechnicalCode").GetString());
        if(scenario=="job_failed") {
            Assert.Equal("OCR_TIMEOUT",data.GetProperty("Errors")[0].GetProperty("Code").GetString());
            Assert.Equal("El procesamiento documental no finalizo correctamente.",data.GetProperty("Errors")[0].GetProperty("UserMessage").GetString());
        }
        AssertSafe(json+factory.Capture.Text);
    }

    [Theory]
    [InlineData("no_alias",400,"DOCPROC_ALIAS_REQUIRED","Claim defaulalias requerido.")]
    [InlineData("not_found",404,"DOCPROC_JOB_NOT_FOUND","Job de procesamiento documental no encontrado.")]
    public async Task ProductionGet_ValidationAndNotFoundKeepExistingStatusCodeAndMessage(string scenario,int status,string code,string message)
    {
        await using var factory=new DispatchHttpFactory(scenario);using var client=factory.CreateClient(new(){BaseAddress=new("https://localhost")});
        using var response=await client.GetAsync("/api/document-processing/jobs/17");using var json=JsonDocument.Parse(await response.Content.ReadAsStringAsync());
        Assert.Equal(status,(int)response.StatusCode);Assert.Equal(message,json.RootElement.GetProperty("message").GetString());
        Assert.Equal(code,json.RootElement.GetProperty("errors")[0].GetProperty("Code").GetString());
        Assert.Equal(JsonValueKind.Null,json.RootElement.GetProperty("meta").GetProperty("Metadata").GetProperty("TechnicalCode").ValueKind);
    }

    [Fact]
    public void Sanitizer_ReusedByDiagnosticFactory_CleansBeforeTruncating()
    {
        // Cleaning first retains the suffix; truncating the raw credential first
        // would lose it even if the truncated prefix were then redacted.
        var detail="password="+new string('s',400)+" SAFE_SUFFIX";
        var sanitized=StorageErrorResponseFactory.Sanitize(detail);
        Assert.True(sanitized.Length<=300);Assert.Contains("SAFE_SUFFIX",sanitized);Assert.DoesNotContain(new string('s',10),sanitized);
    }

    private static void AssertSafe(string value)
    {
        foreach(var secret in new[]{"private-sentinel","SELECT confidential","password=",@"C:\private","Bearer private","person@example.test"})
            Assert.DoesNotContain(secret,value);
    }

    private sealed class DispatchHttpFactory(string scenario):WebApplicationFactory<DocuArchiApi::Program>
    {
        public DispatchCapture Capture {get;}=new();
        protected override void ConfigureWebHost(IWebHostBuilder builder)
        {
            builder.UseEnvironment(Environments.Production);builder.ConfigureLogging(logging=>logging.ClearProviders());
            var runtime=Path.Combine(Path.GetTempPath(),"scrum452-http-"+Guid.NewGuid().ToString("N"));
            builder.ConfigureAppConfiguration((_,config)=>config.AddInMemoryCollection(new Dictionary<string,string?>{
                ["DbEngine"]="mysql",["EmailDispatch:EnableDispatchService"]="false",["RuntimePaths:Root"]=runtime,
                ["StoragePaths:Logs"]=Path.Combine(runtime,"logs"),["DataProtection:KeysPath"]=Path.Combine(runtime,"keys")
            }));
            builder.ConfigureServices(services=>{
                services.RemoveAll<IHostedService>();
                const string secret=@"private-sentinel password=private-sentinel SELECT confidential FROM docs C:\private\secret Bearer private person@example.test";
                var diagnostic=new DatabaseOperationDiagnostics();diagnostic.Capture("query",new StorageProcessingException("STORAGE_PROCESSING_REVISION_CONFLICT",new Exception(secret)));
                diagnostic.CaptureSecondary("rollback",new Exception(secret));
                Exception? cause=scenario switch{
                    "known"=>new StorageProcessingException("STORAGE_PROCESSING_REVISION_CONFLICT",new Exception(secret)),
                    "secondary"=>new DatabaseOperationDiagnosticException(diagnostic),
                    "failed_result"=>null,
                    _=>new InvalidOperationException(secret)
                };
                var engine=new Mock<IDapperCrudEngine>(MockBehavior.Strict);
                var success=scenario is "ready" or "job_failed" or "not_found";
                var queryResult=new QueryResult<DocumentProcessingJob>{
                    Success=success,ErrorKind=scenario=="failed_result"?DatabaseErrorKind.DuplicateKey:DatabaseErrorKind.Unexpected,
                    ErrorMessage=secret,Data=scenario=="not_found"?[]:new[]{new DocumentProcessingJob{Id=17,Status=scenario=="job_failed"?"failed":"ready",ProcessorType="OCR",ProcessorJobId=18,
                        StoredAlias="da",StoredGabinete="G",StoredIdDocumento=1,StableSourceId="stable-source",ErrorCode=scenario=="job_failed"?"OCR_TIMEOUT":null,ErrorMessage=secret}}
                };
                // Cause intentionally remains internal to the repository assembly.
                // Inject a provider result without adding it to any public DTO.
                typeof(QueryResult<DocumentProcessingJob>).GetProperty("Cause",System.Reflection.BindingFlags.Instance|System.Reflection.BindingFlags.NonPublic)!.SetValue(queryResult,cause);
                engine.Setup(x=>x.GetAllAsync<DocumentProcessingJob>(It.IsAny<QueryOptions>())).ReturnsAsync(queryResult);
                engine.Setup(x=>x.GetAllAsync<DocumentProcessingArtifact>(It.IsAny<QueryOptions>())).ReturnsAsync(new QueryResult<DocumentProcessingArtifact>{
                    Success=true,Data=new[]{new DocumentProcessingArtifact{Id=19,DocprocJobId=17,ProcessorType="OCR",ArtifactType="plain_text",ArtifactPath=@"C:\private\artifact.txt",AccessPolicy="owner"}}
                });
                var service=new DocumentProcessingService(new DocumentProcessingRepository(engine.Object),[],Mock.Of<IOcrDocumentProcessorAdapter>(),Mock.Of<IOfficeDocumentProcessorAdapter>(),
                    Mock.Of<IOcrJobWorker>(),Mock.Of<IOcrArtifactReflectionService>(),Options.Create(new RespuestaHistoricalOcrOptions()),NullLogger<DocumentProcessingService>.Instance);
                services.RemoveAll<IDocumentProcessingService>();services.AddSingleton<IDocumentProcessingService>(service);
                var claims=new Mock<IClaimValidationService>();claims.Setup(x=>x.ValidateClaim<string>("defaulalias")).Returns(new ClaimValidationResult<string>{Success=scenario!="no_alias",ClaimValue=scenario=="no_alias"?null:"da"});
                services.RemoveAll<IClaimValidationService>();services.AddSingleton(claims.Object);
                var user=new Mock<ICurrentUserService>();user.SetupGet(x=>x.UsuarioIdInt).Returns(7);
                services.RemoveAll<ICurrentUserService>();services.AddSingleton(user.Object);
                services.RemoveAll<ILogger<DocumentProcessingController>>();services.AddSingleton<ILogger<DocumentProcessingController>>(Capture);
                services.AddAuthentication(options=>{options.DefaultAuthenticateScheme="Scrum452";options.DefaultChallengeScheme="Scrum452";})
                    .AddScheme<AuthenticationSchemeOptions,Workflow.Terminar.Scrum428Authentication>("Scrum452",_=>{});
            });
        }
    }
    private sealed class DispatchCapture:ILogger<DocumentProcessingController>
    {
        private readonly List<string> lines=[];public string Text=>string.Join("\n",lines);
        public IDisposable? BeginScope<TState>(TState state)where TState:notnull=>null;
        public bool IsEnabled(LogLevel level)=>true;
        public void Log<TState>(LogLevel level,EventId id,TState state,Exception? error,Func<TState,Exception?,string> formatter)
            =>lines.Add(formatter(state,error)+(error is null?"":" "+error));
    }
}
