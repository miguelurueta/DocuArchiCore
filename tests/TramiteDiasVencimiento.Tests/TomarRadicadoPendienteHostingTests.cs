using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using DocuArchi.Api.Controllers.Radicacion.Tramite;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Hosting.Server;
using Microsoft.AspNetCore.Hosting.Server.Features;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using MiApp.DTOs.DTOs.Radicacion.Tramite;
using MiApp.Repository.Repositorio.Radicador.Tramite;
using MiApp.Services.Service.Radicacion.Tramite;
using MiApp.Services.Service.Seguridad.Autorizacion.CurrentClaim;
using Moq;
using Xunit;

namespace TramiteDiasVencimiento.Tests;

public sealed partial class TomarRadicadoPendienteServiceTests
{
    [Theory]
    [InlineData("known")] [InlineData("unknown")] [InlineData("failed-result")] [InlineData("secondary")]
    public async Task ProductionHttpErrorsRetainAvailableCauseAndNeverLeakSentinels(string scenario)
    {
        var capture=new CloseRadicationHttpTests.CaptureProvider("TomarRadicadoPendienteService");
        using var logs=LoggerFactory.Create(b=>b.ClearProviders().AddProvider(capture));
        var service=BuildService(out _,out _,out var repo,out _,logger:logs.CreateLogger<TomarRadicadoPendienteService>());
        var secret=new string('x',500)+" password=private-sentinel SELECT patient@example.invalid C:\\private";
        if(scenario is "known" or "secondary")
        {
            var context=new MiApp.Repository.Repositorio.DataAccess.DatabaseOperationDiagnostics();
            context.Capture("read-pending-record",new TimeoutException(secret));
            if(scenario=="secondary")context.CaptureSecondary("rollback-wf-task",new Exception(secret));
            repo.Setup(x=>x.SolicitaRegistro(99,"DA")).ThrowsAsync(new MiApp.Repository.Repositorio.DataAccess.DatabaseOperationDiagnosticException(context));
        }
        else if(scenario=="unknown")repo.Setup(x=>x.SolicitaRegistro(99,"DA")).ThrowsAsync(new InvalidOperationException(secret));
        else repo.Setup(x=>x.SolicitaRegistro(99,"DA")).ReturnsAsync(new MiApp.DTOs.DTOs.Utilidades.AppResponses<TomarRadicadoPendienteRegistroRow>{success=false,message=secret,errors=[new MiApp.DTOs.DTOs.Errors.AppError{Message=secret,UserMessage=secret}]});
        var(app,client)=await TomarRadicadoPendienteHostingTests.Start(service,capture);
        await using var lifetime=app;using var http=client;
        using var response=await client.PostAsJsonAsync("/api/radicacion/pendientes/99/tomar",new{});
        Assert.Equal(HttpStatusCode.BadRequest,response.StatusCode);
        var json=await response.Content.ReadAsStringAsync();using var doc=JsonDocument.Parse(json);
        Assert.DoesNotContain("private-sentinel",json);Assert.DoesNotContain("patient@",json);Assert.DoesNotContain("SELECT",json);
        var root=doc.RootElement;var requestId=root.GetProperty("meta").GetProperty("RequestId").GetString();
        Assert.DoesNotContain("NOT_FOUND",root.GetProperty("message").GetString());
        Assert.False(string.IsNullOrWhiteSpace(root.GetProperty("errors")[0].GetProperty("UserMessage").GetString()));
        Assert.Contains(capture.Entries,x=>Equals(x.Fields.GetValueOrDefault("RequestId"),requestId));
        Assert.DoesNotContain("private-sentinel",string.Join("\n",capture.Messages));
        if(scenario=="known")Assert.EndsWith("DB_TIMEOUT",root.GetProperty("meta").GetProperty("Metadata").GetProperty("TechnicalCode").GetString());
        if(scenario=="secondary")Assert.Contains("DB_ROLLBACK_FAILED",json);
    }

    [Theory]
    [InlineData(2,55,200)] [InlineData(3,55,200)]
    [InlineData(0,55,400)] [InlineData(2,56,403)]
    public async Task ProductionHttpPreservesWireAndOwnershipStatus(int module,int owner,int status)
    {
        var service=BuildService(out _,out _,out var repo,out _,module:module,idUsuarioRegistro:owner);
        repo.Setup(x=>x.TomaPendiente(99,100,55,It.IsAny<long?>(),"DA"))
            .ReturnsAsync(new MiApp.DTOs.DTOs.Utilidades.AppResponses<int>{success=true,data=1});
        var(app,client)=await TomarRadicadoPendienteHostingTests.Start(service,workflowAlias:module!=3);
        await using var lifetime=app;using var http=client;
        using var response=await client.PostAsJsonAsync("/api/radicacion/pendientes/99/tomar",new{IdTareaWorkflow=999});
        Assert.Equal(status,(int)response.StatusCode);
        var json=await response.Content.ReadAsStringAsync();using var doc=JsonDocument.Parse(json);
        if(status==200)
        {
            var task=doc.RootElement.GetProperty("data").GetProperty("IdTareaWorkflow");
            if(module==3)Assert.Equal(JsonValueKind.Null,task.ValueKind);else Assert.Equal(123,task.GetInt64());
        }
        else
        {
            Assert.False(string.IsNullOrWhiteSpace(doc.RootElement.GetProperty("errors")[0].GetProperty("UserMessage").GetString()));
            Assert.False(string.IsNullOrWhiteSpace(doc.RootElement.GetProperty("meta").GetProperty("RequestId").GetString()));
        }
    }
}

public sealed class TomarRadicadoPendienteHostingTests
{
    internal static async Task<(WebApplication App,HttpClient Client)> Start(
        ITomarRadicadoPendienteService service,CloseRadicationHttpTests.CaptureProvider? capture=null,bool workflowAlias=true,
        IRadicacionPendienteEstadoActivoService? activoService=null)
    {
        var builder=WebApplication.CreateBuilder(new WebApplicationOptions{EnvironmentName=Environments.Production});
        builder.WebHost.UseKestrel().UseUrls("http://127.0.0.1:0");
        builder.Logging.ClearProviders();if(capture!=null)builder.Logging.AddProvider(capture);
        builder.Services.AddControllers().AddApplicationPart(typeof(RadicacionPendientesController).Assembly)
            .AddJsonOptions(options=>options.JsonSerializerOptions.PropertyNamingPolicy=null);
        builder.Services.AddAuthentication("ContractTest")
            .AddScheme<AuthenticationSchemeOptions,CloseRadicationHttpTests.ContractAuthentication>("ContractTest",_=>{});
        builder.Services.AddAuthorization();
        var claims=new Mock<IClaimValidationService>();
        claims.Setup(x=>x.ValidateClaim<string>("defaulalias")).Returns(new ClaimValidationResult<string>{Success=true,ClaimValue="DA"});
        claims.Setup(x=>x.ValidateClaim<string>("usuarioid")).Returns(new ClaimValidationResult<string>{Success=true,ClaimValue="10"});
        claims.Setup(x=>x.ValidateClaim<string>("defaulaliaswf")).Returns(new ClaimValidationResult<string>{Success=workflowAlias,ClaimValue=workflowAlias?"WF":null});
        builder.Services.AddSingleton(claims.Object);
        builder.Services.AddSingleton(activoService ?? Mock.Of<IRadicacionPendienteEstadoActivoService>());
        builder.Services.AddSingleton(Mock.Of<IRadicacionPendientesContadorService>());
        builder.Services.AddSingleton(Mock.Of<IEnviarRadicadoPendienteService>());
        builder.Services.AddSingleton(service);
        var app=builder.Build();app.UseAuthentication();app.UseAuthorization();app.MapControllers();await app.StartAsync();
        Assert.True(app.Environment.IsProduction());
        var address=app.Services.GetRequiredService<IServer>().Features.Get<IServerAddressesFeature>()!.Addresses.Single();
        var client=new HttpClient{BaseAddress=new Uri(address)};client.DefaultRequestHeaders.Add("Authorization","ContractTest");
        return(app,client);
    }
}
