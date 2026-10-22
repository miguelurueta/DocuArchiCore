using System.Net;
using System.Net.Http.Json;
using System.Security.Claims;
using System.Text;
using System.Text.Encodings.Web;
using System.Text.Json;
using DocuArchi.Api.Controllers.Radicacion.Terminar;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Hosting.Server;
using Microsoft.AspNetCore.Hosting.Server.Features;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using MiApp.Models.Models.Radicacion.Terminar;
using MiApp.Repository.Repositorio.Radicacion.Terminar;
using MiApp.Services.Service.Radicacion.Terminar;
using MiApp.Services.Service.Seguridad.Autorizacion.CurrentClaim;
using Moq;
using Xunit;

namespace TramiteDiasVencimiento.Tests;

/// <summary>Real HTTP contract in Production with a persistence double; not live-record E2E.</summary>
public sealed class CloseRadicationHttpTests
{
    [Fact]
    public async Task ProductionHttp_UsesPublicContract_RejectsMalformedBody_AndCorrelatesSanitizedErrors()
    {
        var repo = new Mock<ICloseRadicationRepository>();
        repo.Setup(x => x.CloseAsync(It.IsAny<CloseRadicationCommand>(),It.IsAny<Func<RadicationCompletionPolicyRecord,bool>>(),It.IsAny<CancellationToken>()))
            .Returns((CloseRadicationCommand command,Func<RadicationCompletionPolicyRecord,bool> _,CancellationToken _) => command.IdEstadoRadicado switch
            {
                1 => Task.FromResult(new CloseRadicationResult(1,0,2,new DateTime(2026,10,21,12,0,0,DateTimeKind.Utc),false,7)),
                2 => Task.FromException<CloseRadicationResult>(new CloseRadicationException(CloseRadicationFailureKind.Unexpected,"audit","DATABASE_OPERATION_FAILED",new Exception("password=do-not-leak; SELECT private"))),
                _ => Task.FromException<CloseRadicationResult>(new Exception("C:\\private\\secret do-not-leak"))
            });
        var (app,client,capture)=await StartHostAsync(repo.Object);
        await using var appLifetime=app;
        using var clientLifetime=client;
        try
        {
            const string route="/api/radicacion/estados/1/cierre";
            Assert.Equal(HttpStatusCode.Unauthorized,(await client.PostAsJsonAsync(route,new {policyVersion="1.0",confirmed=true})).StatusCode);
            client.DefaultRequestHeaders.Add("Authorization","ContractTest");
            var missingKey=await client.PostAsJsonAsync(route,new {policyVersion="1.0",confirmed=true});
            Assert.Equal(HttpStatusCode.BadRequest,missingKey.StatusCode);
            using(var json=JsonDocument.Parse(await missingKey.Content.ReadAsStringAsync()))
                Assert.Equal("RADICATION_CLOSE_INVALID_REQUEST",json.RootElement.GetProperty("message").GetString());
            client.DefaultRequestHeaders.Add("Idempotency-Key","contract-only-key");
            var success=await client.PostAsJsonAsync(route,new {policyVersion="1.0",confirmed=true});
            Assert.Equal(HttpStatusCode.OK,success.StatusCode);
            using(var json=JsonDocument.Parse(await success.Content.ReadAsStringAsync()))
            { Assert.Equal("RADICATION_CLOSED",json.RootElement.GetProperty("message").GetString());
              Assert.Equal(7,json.RootElement.GetProperty("data").GetProperty("AuditId").GetInt64()); }
            foreach(var id in new[]{2,3})
            {
                var response=await client.PostAsJsonAsync($"/api/radicacion/estados/{id}/cierre",new {policyVersion="1.0",confirmed=true});
                Assert.Equal(HttpStatusCode.InternalServerError,response.StatusCode);
                var text=await response.Content.ReadAsStringAsync(); Assert.DoesNotContain("do-not-leak",text);
                using var json=JsonDocument.Parse(text); var root=json.RootElement;
                Assert.Equal("RADICATION_CLOSE_UNEXPECTED_ERROR",root.GetProperty("errors")[0].GetProperty("Code").GetString());
                Assert.False(string.IsNullOrWhiteSpace(root.GetProperty("errors")[0].GetProperty("UserMessage").GetString()));
                var meta=root.GetProperty("meta"); var requestId=meta.GetProperty("RequestId").GetString()!;
                var detail=meta.GetProperty("Metadata"); Assert.Equal("CloseRadication",detail.GetProperty("Operation").GetString());
                Assert.Equal(id==2 ? "DATABASE_OPERATION_FAILED" : "UNEXPECTED_FAILURE",detail.GetProperty("TechnicalCode").GetString());
                Assert.Contains(capture.Messages,message=>message.Contains(requestId)&&message.Contains("RADICATION_CLOSE_UNEXPECTED_ERROR"));
            }
            foreach(var body in new[]{"{bad-json", "{\"policyVersion\":\"1.0\",\"confirmed\":true,\"usuarioid\":999}"})
            {
                var invalid=await client.PostAsync(route,new StringContent(body,Encoding.UTF8,"application/json"));
                Assert.Equal(HttpStatusCode.BadRequest,invalid.StatusCode);
                using var json=JsonDocument.Parse(await invalid.Content.ReadAsStringAsync());
                Assert.Equal("RADICATION_CLOSE_INVALID_REQUEST",json.RootElement.GetProperty("message").GetString());
                Assert.True(json.RootElement.GetProperty("meta").TryGetProperty("Metadata",out _));
            }
            Assert.DoesNotContain(capture.Messages,message=>message.Contains("do-not-leak")||message.Contains("contract-only-key"));
        }
        finally { await app.StopAsync(); }
    }

    internal static async Task<(WebApplication App,HttpClient Client,CaptureProvider Capture)> StartHostAsync(ICloseRadicationRepository repository)
    {
        var capture=new CaptureProvider();
        var builder = WebApplication.CreateBuilder(new WebApplicationOptions { EnvironmentName="Production" });
        builder.WebHost.UseKestrel().UseUrls("http://127.0.0.1:0");
        builder.Logging.ClearProviders(); builder.Logging.AddProvider(capture);
        builder.Services.AddControllers().AddApplicationPart(typeof(CloseRadicationController).Assembly)
            .AddJsonOptions(options=>options.JsonSerializerOptions.PropertyNamingPolicy=null);
        builder.Services.AddAuthentication("ContractTest").AddScheme<AuthenticationSchemeOptions,ContractAuthentication>("ContractTest", _=>{});
        builder.Services.AddAuthorization(); builder.Services.AddHttpContextAccessor();
        builder.Services.AddScoped<IClaimValidationService,ContractClaims>();
        builder.Services.AddSingleton(repository); builder.Services.AddScoped<ICloseRadicationService,CloseRadicationService>();
        var app=builder.Build();
        app.UseAuthentication(); app.UseAuthorization(); app.MapControllers();
        await app.StartAsync();
        var address=app.Services.GetRequiredService<IServer>().Features.Get<IServerAddressesFeature>()!.Addresses.Single();
        return (app,new HttpClient { BaseAddress=new Uri(address) },capture);
    }

    private sealed class ContractClaims(IHttpContextAccessor accessor) : IClaimValidationService
    {
        public ClaimValidationResult<T> ValidateClaim<T>(string name)
        { var value=accessor.HttpContext?.User.FindFirstValue(name); return new(){Success=value!=null,ClaimValue=value}; }
    }
    internal sealed class ContractAuthentication(IOptionsMonitor<AuthenticationSchemeOptions> options,ILoggerFactory logger,UrlEncoder encoder)
        : AuthenticationHandler<AuthenticationSchemeOptions>(options,logger,encoder)
    {
        protected override Task<AuthenticateResult> HandleAuthenticateAsync()=>Task.FromResult(Request.Headers.Authorization=="ContractTest"
            ? AuthenticateResult.Success(new AuthenticationTicket(new ClaimsPrincipal(new ClaimsIdentity(new[]{new Claim("usuarioid","1"),new Claim("defaulalias","da")},Scheme.Name)),Scheme.Name))
            : AuthenticateResult.NoResult());
    }
    internal sealed class CaptureProvider(string categoryFilter = "CloseRadication") : ILoggerProvider
    {
        public System.Collections.Concurrent.ConcurrentBag<string> Messages { get; }=[];
        public System.Collections.Concurrent.ConcurrentBag<LogEntry> Entries { get; }=[];
        public sealed record LogEntry(string Message, Exception? Exception, IReadOnlyDictionary<string, object?> Fields);
        public ILogger CreateLogger(string category)=>new CaptureLogger(Messages,Entries,category,categoryFilter);
        public void Dispose(){}
        private sealed class CaptureLogger(System.Collections.Concurrent.ConcurrentBag<string> messages,
            System.Collections.Concurrent.ConcurrentBag<LogEntry> entries,string category,string filter):ILogger
        {
            public IDisposable? BeginScope<TState>(TState state) where TState:notnull=>null;
            public bool IsEnabled(LogLevel level)=>true;
            public void Log<TState>(LogLevel level,EventId id,TState state,Exception? ex,Func<TState,Exception?,string> formatter)
            {
                if(!category.Contains(filter,StringComparison.Ordinal))return;
                var message=formatter(state,ex);messages.Add(message);
                var fields=state is IEnumerable<KeyValuePair<string,object?>> pairs
                    ? pairs.ToDictionary(x=>x.Key,x=>x.Value) : new Dictionary<string,object?>();
                entries.Add(new(message,ex,fields));
            }
        }
    }
}
