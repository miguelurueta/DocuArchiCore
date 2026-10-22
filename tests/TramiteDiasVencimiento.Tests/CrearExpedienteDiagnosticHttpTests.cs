using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using DocuArchi.Api.Controllers.GestorDocumental.Expedientes;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Hosting.Server;
using Microsoft.AspNetCore.Hosting.Server.Features;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using MiApp.Repository.Repositorio.GestorDocumental.Expedientes;
using MiApp.Repository.Repositorio.GestorDocumental.InstrumentosArchivisticos;
using MiApp.Services.Service.GestorDocumental.Expedientes;
using Moq;
using Xunit;
using static TramiteDiasVencimiento.Tests.CrearExpedienteTests;

namespace TramiteDiasVencimiento.Tests;

/// <summary>Real Production HTTP with explicit context/persistence doubles; not live-record E2E.</summary>
public sealed class CrearExpedienteDiagnosticHttpTests
{
    internal static async Task<(WebApplication App,HttpClient Client)> StartHostAsync(
        CrearExpedienteDiagnosticFixture fixture,IExpedienteWriteRepository? repository=null)
    {
        var builder=WebApplication.CreateBuilder(new WebApplicationOptions{EnvironmentName=Environments.Production});
        builder.WebHost.UseKestrel().UseUrls("http://127.0.0.1:0");
        builder.Logging.ClearProviders();builder.Logging.AddProvider(fixture.Capture);
        builder.Services.AddControllers().AddApplicationPart(typeof(GestionExpedientesCreateModelController).Assembly)
            .AddJsonOptions(options=>options.JsonSerializerOptions.PropertyNamingPolicy=null);
        builder.Services.AddAuthentication("ContractTest").AddScheme<AuthenticationSchemeOptions,CloseRadicationHttpTests.ContractAuthentication>("ContractTest",_=>{});
        builder.Services.AddAuthorization();
        builder.Services.AddSingleton(Mock.Of<IExpedienteCreateModelService>());
        builder.Services.AddSingleton(Mock.Of<IExpedienteCatalogService>());
        builder.Services.AddSingleton(Mock.Of<IExpedienteService>());
        builder.Services.AddSingleton(Mock.Of<IExpedienteEditModelService>());
        builder.Services.AddSingleton(Mock.Of<IEditarExpedienteUseCase>());
        builder.Services.AddScoped<ICrearExpedienteUseCase>(services=>fixture.Create(repository,services.GetRequiredService<ILogger<CrearExpedienteUseCase>>()));
        var app=builder.Build();app.UseAuthentication();app.UseAuthorization();app.MapControllers();await app.StartAsync();
        Assert.True(app.Environment.IsProduction());
        var address=app.Services.GetRequiredService<IServer>().Features.Get<IServerAddressesFeature>()!.Addresses.Single();
        var client=new HttpClient{BaseAddress=new Uri(address)};client.DefaultRequestHeaders.Add("Authorization","ContractTest");
        return(app,client);
    }

    [Theory]
    [InlineData("success",201,"EXPEDIENTE_CREATED")]
    [InlineData("no-auth",401,null)]
    [InlineData("bad-request",400,null)]
    [InlineData("permission",403,"EXPEDIENTE_CREATE_FORBIDDEN")]
    [InlineData("scope",403,"EXPEDIENTE_SCOPE_FORBIDDEN")]
    [InlineData("instrument",404,"EXPEDIENTE_INSTRUMENT_NOT_FOUND")]
    [InlineData("reference",422,"EXPEDIENTE_REFERENCE_INVALID")]
    [InlineData("classification",422,"EXPEDIENTE_CLASSIFICATION_INVALID")]
    [InlineData("retention",422,"EXPEDIENTE_RETENTION_NOT_CONFIGURED")]
    public async Task Http_StatusMatrixPreservesPublicContract(string scenario,int status,string? code)
    {
        var fixture=new CrearExpedienteDiagnosticFixture();
        if(scenario=="permission")fixture.User.Setup(x=>x.HasPermission(It.IsAny<string>())).Returns(false);
        if(scenario=="scope")fixture.Scope.Setup(x=>x.ResolveAsync("da")).ThrowsAsync(new UnauthorizedAccessException("private-sentinel"));
        if(scenario=="instrument")fixture.Retention.Setup(x=>x.GetInstrumentAsync(1,"da")).ReturnsAsync((InstrumentoRetencionInstrumentRow?)null);
        if(scenario=="classification")fixture.Retention.Setup(x=>x.GetSeriesRetentionAsync(1,1,"da")).ReturnsAsync((InstrumentoRetencionConfigurationRow?)null);
        if(scenario=="retention")fixture.Retention.Setup(x=>x.GetSeriesRetentionAsync(1,1,"da")).ReturnsAsync(new InstrumentoRetencionConfigurationRow{IdSerie=1});
        if(scenario=="reference")fixture.Repository.Setup(x=>x.ResolveLookupAsync(1,1,1,1,null,1,1,1,null,null,1,1,"da",It.IsAny<CancellationToken>())).ReturnsAsync((ExpedienteCreateLookup?)null);
        var(app,client)=await StartHostAsync(fixture);await using var lifetime=app;using var http=client;
        try
        {
            if(scenario=="no-auth")client.DefaultRequestHeaders.Remove("Authorization");
            using var response=scenario=="bad-request"
                ? await client.PostAsJsonAsync("/api/gestion-expedientes",new{nombreExpediente=new string('x',500)})
                : await client.PostAsJsonAsync("/api/gestion-expedientes",CrearExpedienteDiagnosticFixture.Request());
            Assert.Equal(status,(int)response.StatusCode);
            if(code is null)return;
            using var json=JsonDocument.Parse(await response.Content.ReadAsStringAsync());var root=json.RootElement;
            Assert.Equal(code,root.GetProperty("message").GetString());Assert.Equal(scenario=="success",root.GetProperty("success").GetBoolean());
            Assert.False(root.GetProperty("meta").TryGetProperty("requestId",out _));
            Assert.False(string.IsNullOrWhiteSpace(root.GetProperty("meta").GetProperty("RequestId").GetString()));
            Assert.True(!root.GetProperty("meta").TryGetProperty("Metadata",out var metadata)||metadata.ValueKind==JsonValueKind.Null);
            if(scenario!="success")Assert.Equal(code,root.GetProperty("errors")[0].GetProperty("Code").GetString());
        }
        finally{await app.StopAsync();}
    }

    [Theory]
    [InlineData("failed-result","lookup","resolve-lookup","EXPEDIENTE_LOOKUP_FAILED")]
    [InlineData("known","lookup","resolve-lookup","EXPEDIENTE_LOOKUP_FAILED")]
    [InlineData("unknown","transaction","create-expediente","EXPEDIENTE_TECHNICAL_FAILURE")]
    [InlineData("xml-denied","transaction","initialize-xml","EXPEDIENTE_XML_FAILED")]
    [InlineData("cleanup","transaction","commit","EXPEDIENTE_COMMIT_FAILED")]
    public async Task Http_KnownUnknownFailedResultAndCleanup(string scenario,string stage,string operation,string technicalCode)
    {
        var fixture=new CrearExpedienteDiagnosticFixture();IExpedienteWriteRepository? repository=null;
        if(scenario is "failed-result" or "known")repository=new ExpedienteWriteRepository(new ExpedienteFakeCrudEngine(1)
            {LookupException=scenario=="known"?new IOException("C:\\private-sentinel\\document.xml password=private-sentinel"):null},
            new ExpedienteFakeTransactionalEngine(),new ExpedienteFakeConnectionFactory(new()));
        if(scenario=="unknown")fixture.Repository.Setup(x=>x.CreateAsync(It.IsAny<ExpedienteWriteCommand>(),It.IsAny<string>(),
            It.IsAny<Func<ExpedienteWriteResult,CancellationToken,Task<string>>>(),It.IsAny<Func<string,CancellationToken,Task>>(),It.IsAny<CancellationToken>()))
            .ThrowsAsync(new Exception("SELECT private-sentinel password=private-sentinel"));
        if(scenario is "xml-denied" or "cleanup")
        {
            var connection=new ExpedienteFakeConnection{Transaction=new(){ThrowOnCommit=scenario=="cleanup",ThrowOnRollback=scenario=="cleanup"}};
            var realCreate=new ExpedienteWriteRepository(new ExpedienteFakeCrudEngine(40),new ExpedienteFakeTransactionalEngine(),new ExpedienteFakeConnectionFactory(connection));
            // Context/lookup doubles remain explicit; creation delegates to the actual transaction coordinator.
            fixture.Repository.Setup(x=>x.CreateAsync(It.IsAny<ExpedienteWriteCommand>(),It.IsAny<string>(),
                It.IsAny<Func<ExpedienteWriteResult,CancellationToken,Task<string>>>(),It.IsAny<Func<string,CancellationToken,Task>>(),It.IsAny<CancellationToken>()))
                .Returns((ExpedienteWriteCommand command,string alias,Func<ExpedienteWriteResult,CancellationToken,Task<string>> initialize,
                    Func<string,CancellationToken,Task> compensate,CancellationToken token)=>realCreate.CreateAsync(command,alias,initialize,compensate,token));
            if(scenario=="xml-denied")fixture.Xml.Setup(x=>x.InitializeAsync(It.IsAny<ExpedienteWriteResult>(),It.IsAny<ExpedienteCreateLookup>(),It.IsAny<CancellationToken>()))
                .ThrowsAsync(new UnauthorizedAccessException("/private-sentinel/secret password=private-sentinel"));
            else fixture.Xml.Setup(x=>x.CompensateAsync(It.IsAny<string>(),It.IsAny<CancellationToken>())).ThrowsAsync(new IOException("cleanup-private-sentinel"));
        }
        var(app,client)=await StartHostAsync(fixture,repository);await using var lifetime=app;using var http=client;
        try
        {
            using var response=await client.PostAsJsonAsync("/api/gestion-expedientes",CrearExpedienteDiagnosticFixture.Request());
            Assert.Equal(HttpStatusCode.InternalServerError,response.StatusCode);var text=await response.Content.ReadAsStringAsync();Assert.DoesNotContain("private-sentinel",text);
            using var json=JsonDocument.Parse(text);var root=json.RootElement;var error=root.GetProperty("errors")[0];
            Assert.Equal("EXPEDIENTE_CREATE_FAILED",root.GetProperty("message").GetString());Assert.Equal("EXPEDIENTE_CREATE_FAILED",error.GetProperty("Code").GetString());
            Assert.Equal("No fue posible crear el expediente.",error.GetProperty("UserMessage").GetString());
            var meta=root.GetProperty("meta");var diagnostic=meta.GetProperty("Metadata");
            Assert.Equal(stage,diagnostic.GetProperty("Stage").GetString());Assert.Equal(operation,diagnostic.GetProperty("Operation").GetString());
            Assert.Equal(technicalCode,diagnostic.GetProperty("TechnicalCode").GetString());Assert.InRange(diagnostic.GetProperty("TechnicalDetail").GetString()!.Length,1,300);
            var entry=Assert.Single(fixture.Capture.Entries.Where(x=>Equals(x.Fields.GetValueOrDefault("ErrorCode"),"EXPEDIENTE_CREATE_FAILED")));
            Assert.Null(entry.Exception);Assert.Equal(meta.GetProperty("RequestId").GetString(),entry.Fields["RequestId"]);
            Assert.Equal(stage,entry.Fields["Stage"]);Assert.Equal(operation,entry.Fields["Operation"]);Assert.Equal(technicalCode,entry.Fields["TechnicalCode"]);
            Assert.DoesNotContain("private-sentinel",entry.Message);
            Assert.Equal(scenario=="cleanup",diagnostic.TryGetProperty("RollbackFailed",out _));
            Assert.Equal(scenario=="cleanup",diagnostic.TryGetProperty("CompensationFailed",out _));
            SaveEvidence($"http-{scenario}.json",new{scenario,response=root.Clone(),log=new{entry.Message,entry.Fields},environment="Production",consoleLogging=false,persistence="explicit doubles"});
        }
        finally{await app.StopAsync();}
    }

    internal static void SaveEvidence(string name,object value)
    {
        var folder=Environment.GetEnvironmentVariable("SCRUM426_EVIDENCE_DIR");if(string.IsNullOrWhiteSpace(folder))return;
        Directory.CreateDirectory(folder);File.WriteAllText(Path.Combine(folder,name),JsonSerializer.Serialize(value,new JsonSerializerOptions{WriteIndented=true}));
    }
}
