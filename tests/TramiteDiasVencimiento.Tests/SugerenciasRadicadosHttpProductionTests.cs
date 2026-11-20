using System.Collections.Concurrent;
using System.Data.Common;
using System.Net;
using System.Net.Http.Json;
using System.Reflection;
using System.Security.Claims;
using System.Text;
using System.Text.Encodings.Web;
using System.Text.Json;
using DocuArchi.Api.Controllers.Radicacion.Radicados.Autocomplete;
using DocuArchi.Api.Infrastructure.DependencyInjection;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc.ApplicationParts;
using Microsoft.AspNetCore.Mvc.Controllers;
using Microsoft.AspNetCore.TestHost;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using MiApp.DTOs.DTOs.Errors;
using MiApp.DTOs.DTOs.Radicacion.Radicados.Autocomplete;
using MiApp.DTOs.DTOs.Utilidades;
using MiApp.Models.Models.Radicacion.PlantillaRadicado;
using MiApp.Models.Models.Radicacion.Radicados.Autocomplete;
using MiApp.Models.Models.Radicacion.ResolucionDocumental;
using MiApp.Repository.Repositorio.DataAccess;
using MiApp.Repository.Repositorio.Radicador.Radicados.Autocomplete;
using MiApp.Services.Service.Radicacion.ResolucionDocumental;
using MiApp.Services.Service.Seguridad.Autorizacion.CurrentClaim;
using Moq;
using Xunit;

namespace TramiteDiasVencimiento.Tests;

// HTTP controlado con controller/DI/servicio reales en Production. La autenticación de prueba
// no es login real; las pruebas API/MySQL real se registran por separado en el runner SCRUM-495.
public sealed class SugerenciasRadicadosHttpProductionTests
{
    private const string Endpoint = "/api/radicacion/radicados/autocomplete";
    private const string Valida = """{"idPlantilla":67,"texto":" 00 ","tipo":" ENTRANTE "}""";

    public static IEnumerable<object[]> EntradasInvalidas()
    {
        foreach (var (campo, valor, codigo) in new[] {
            ("idPlantilla","null","PLANTILLA_INVALIDA"), ("idPlantilla","0","PLANTILLA_INVALIDA"),
            ("idPlantilla","1.5","PLANTILLA_INVALIDA"), ("idPlantilla","\"67\"","PLANTILLA_INVALIDA"),
            ("idPlantilla","9007199254740992","PLANTILLA_INVALIDA"),
            ("texto","null","TEXTO_INVALIDO"), ("texto","\" \"","TEXTO_INVALIDO"), ("texto","\"x\"","TEXTO_INVALIDO"),
            ("texto",JsonSerializer.Serialize(new string('x',61)),"TEXTO_INVALIDO"), ("texto","42","TEXTO_INVALIDO"),
            ("tipo","null","TIPO_INVALIDO"), ("tipo","\"interna\"","TIPO_INVALIDO"), ("tipo","true","TIPO_INVALIDO"),
            ("limite","null","LIMITE_INVALIDO"), ("limite","0","LIMITE_INVALIDO"), ("limite","21","LIMITE_INVALIDO"),
            ("limite","1.5","LIMITE_INVALIDO"), ("limite","\"10\"","LIMITE_INVALIDO") })
        {
            var valores = new Dictionary<string,string> { ["idPlantilla"]="67",["texto"]="\"00\"",["tipo"]="\"entrante\"",["limite"]="10" };
            valores[campo]=valor;
            yield return ["{"+string.Join(",",valores.Select(x=>JsonSerializer.Serialize(x.Key)+":"+x.Value))+"}", codigo];
        }
        yield return ["{", "SOLICITUD_INVALIDA"];
        yield return ["[]", "SOLICITUD_INVALIDA"];
        yield return ["null", "SOLICITUD_INVALIDA"];
        yield return ["{}", "PLANTILLA_INVALIDA"];
    }

    [Theory, MemberData(nameof(EntradasInvalidas))]
    public async Task BindingYValidacionDevuelvenContratoNuevoSinConsultarDocumentos(string body, string codigo)
    {
        await using var caso = await CasoHttp.Crear();
        var respuesta = await caso.Http.PostAsync(Endpoint,new StringContent(body,Encoding.UTF8,"application/json"));
        await ComprobarError(respuesta,400,codigo);
        Assert.Equal(0,caso.Lecturas);
        caso.Resolucion.VerifyNoOtherCalls();
    }

    [Theory]
    [InlineData(0,1,false)]
    [InlineData(1,1,false)]
    [InlineData(2,1,true)]
    [InlineData(10,10,false)]
    [InlineData(11,10,true)]
    [InlineData(21,20,true)]
    public async Task SerializaPaginaContextoCompletoYFechaCivil(int cantidad,int limite,bool mas)
    {
        await using var caso = await CasoHttp.Crear();
        caso.Lote = Enumerable.Range(1,cantidad).Select(i => new SugerenciaDocumentalRadicado {
            IdDocumento=i,IdPlantilla=67,ConsecutivoRadicado="000"+i,AsuntoDocumental=i==1?new string('a',3000):" ",
            RemitenteDocumental=i==1?"Nombre de prueba":null, FechaRadicacion=i==1?new DateTime(2026,11,18,23,59,59,DateTimeKind.Local):null }).ToArray();
        using var respuesta=await caso.Http.PostAsJsonAsync(Endpoint,new { idPlantilla=67,texto=" 00 ",tipo=" ENTRANTE ",limite });
        Assert.Equal(HttpStatusCode.OK,respuesta.StatusCode);
        using var doc=JsonDocument.Parse(await respuesta.Content.ReadAsStringAsync());var raiz=doc.RootElement;
        Assert.True(raiz.GetProperty("success").GetBoolean());Assert.Equal("Consulta de radicados realizada.",raiz.GetProperty("message").GetString());
        var data=raiz.GetProperty("data");Assert.Equal(mas,data.GetProperty("hasMore").GetBoolean());
        var items=data.GetProperty("items");Assert.Equal(Math.Min(cantidad,limite),items.GetArrayLength());
        foreach(var item in items.EnumerateArray())
        {
            Assert.Equal(8,item.EnumerateObject().Count());Assert.True(item.GetProperty("idRadicado").GetInt64()>0);
            Assert.Equal(67,item.GetProperty("idPlantilla").GetInt32());Assert.Equal("entrante",item.GetProperty("tipo").GetString());
            Assert.Equal(item.GetProperty("radicado").GetString(),item.GetProperty("label").GetString());
            Assert.True(item.TryGetProperty("asunto",out _));Assert.True(item.TryGetProperty("remitente",out _));Assert.True(item.TryGetProperty("fechaRadicacion",out _));
        }
        if(cantidad>0) { Assert.Equal(3000,items[0].GetProperty("asunto").GetString()!.Length);Assert.Equal("2026-11-18",items[0].GetProperty("fechaRadicacion").GetString()); }
        if(items.GetArrayLength()>1)Assert.Equal(JsonValueKind.Null,items[1].GetProperty("asunto").ValueKind);
        var meta=raiz.GetProperty("meta");Assert.Equal(items.GetArrayLength(),meta.GetProperty("Total").GetInt32());Assert.Equal(limite,meta.GetProperty("PageSize").GetInt32());
        Assert.Equal(1,meta.GetProperty("Page").GetInt32());Assert.Equal("ok",meta.GetProperty("Status").GetString());Assert.Equal("1.0",meta.GetProperty("ResponseVersion").GetString());
        Assert.Equal(JsonValueKind.Null,meta.GetProperty("Metadata").ValueKind);Assert.Equal(JsonValueKind.Null,meta.GetProperty("RetryAfterMs").ValueKind);
        Assert.Equal("495-controlado",meta.GetProperty("RequestId").GetString());Assert.Empty(raiz.GetProperty("errors").EnumerateArray());
        Assert.Equal("00",caso.Criterios!.TextoConsecutivo);Assert.Equal(limite,caso.Criterios.LimiteResultados);
    }

    [Fact]
    public async Task LimiteOmitidoEsDiezYNoSeSustituyeSeleccion()
    {
        await using var caso=await CasoHttp.Crear();using var respuesta=await caso.Http.PostAsync(Endpoint,new StringContent(Valida,Encoding.UTF8,"application/json"));
        Assert.Equal(HttpStatusCode.OK,respuesta.StatusCode);Assert.Equal(10,caso.Criterios!.LimiteResultados);
        caso.IdOperativa=68;using var incompatible=await caso.Http.PostAsync(Endpoint,new StringContent(Valida,Encoding.UTF8,"application/json"));
        await ComprobarError(incompatible,400,"TIPO_INVALIDO");Assert.Equal(1,caso.Lecturas);
    }

    [Fact]
    public async Task DireccionSalienteMantieneIdentidadYContrato()
    {
        await using var caso=await CasoHttp.Crear();caso.Direccion=DireccionPlantillaRadicacion.Saliente;
        caso.Lote=[new(){IdDocumento=4,IdPlantilla=67,ConsecutivoRadicado="SAL-0004"}];
        using var respuesta=await caso.Http.PostAsJsonAsync(Endpoint,new{idPlantilla=67,texto="00",tipo="saliente"});
        Assert.Equal(HttpStatusCode.OK,respuesta.StatusCode);using var doc=JsonDocument.Parse(await respuesta.Content.ReadAsStringAsync());
        Assert.Equal("saliente",doc.RootElement.GetProperty("data").GetProperty("items")[0].GetProperty("tipo").GetString());
    }

    [Theory]
    [InlineData("PLANTILLA_SIN_ACTIVA")]
    [InlineData("PLANTILLA_ACTIVAS_MULTIPLES")]
    [InlineData("PLANTILLA_MARCA_INCOHERENTE")]
    public async Task ConfiguracionInvalidaNoSeConvierteEnVacio(string motivo)
    {
        await using var caso=await CasoHttp.Crear();caso.ConfiguracionInvalida=motivo;
        using var respuesta=await caso.Http.PostAsync(Endpoint,new StringContent(Valida,Encoding.UTF8,"application/json"));
        await ComprobarError(respuesta,500,"CONFIGURACION_INVALIDA");Assert.Equal(0,caso.Lecturas);
        using var doc=JsonDocument.Parse(await respuesta.Content.ReadAsStringAsync());
        Assert.Equal(motivo,doc.RootElement.GetProperty("meta").GetProperty("Metadata").GetProperty("TechnicalCode").GetString());
        Assert.DoesNotContain("No se dispone",doc.RootElement.GetProperty("meta").GetProperty("Metadata").GetProperty("TechnicalDetail").GetString());
    }

    [Theory]
    [InlineData(MotivoResolucionDocumental.IdentidadInconsistente,409,"IDENTIDAD_INCONSISTENTE")]
    [InlineData(MotivoResolucionDocumental.EsquemaIncompatible,500,"CONFIGURACION_INVALIDA")]
    [InlineData(MotivoResolucionDocumental.FalloConsulta,500,"CONSULTA_FALLIDA")]
    [InlineData(MotivoResolucionDocumental.ContextoInvalido,400,"CONTEXTO_INVALIDO")]
    public async Task MotivosInternosConservanEstadoYCatalogo(MotivoResolucionDocumental motivo,int estado,string codigo)
    {
        await using var caso=await CasoHttp.Crear();caso.Motivo=motivo;
        using var respuesta=await caso.Http.PostAsync(Endpoint,new StringContent(Valida,Encoding.UTF8,"application/json"));await ComprobarError(respuesta,estado,codigo);
    }

    [Theory]
    [InlineData("conocida",500,"CONSULTA_FALLIDA",false)]
    [InlineData("desconocida",500,"CONSULTA_FALLIDA",false)]
    [InlineData("nula",500,"CONSULTA_FALLIDA",false)]
    [InlineData("indisponible",503,"DEPENDENCIA_NO_DISPONIBLE",false)]
    [InlineData("otro_proveedor",500,"CONSULTA_FALLIDA",false)]
    [InlineData("timeout",500,"CONSULTA_FALLIDA",false)]
    [InlineData("conocida",500,"CONSULTA_FALLIDA",true)]
    public async Task CausaPrincipalSecundariaYLogsSonSegurosEnProduction(string tipo,int estado,string codigo,bool lanza)
    {
        const string secreto="SECRETO_495_NO_PUBLICAR";
        var sensible=new string('x',4000)+" password="+secreto+" SELECT * FROM tabla_privada C:\\privado\\documento.pdf persona@privado.invalid";
        await using var caso=await CasoHttp.Crear();caso.Fallo=true;caso.LanzaDiagnostico=lanza;
        caso.Causa=tipo switch {"conocida"=>new ProveedorPrueba(1234,sensible),
            "indisponible"=>new InvalidOperationException(sensible,new System.Net.Sockets.SocketException((int)System.Net.Sockets.SocketError.ConnectionRefused)),
            "otro_proveedor"=>new ProveedorPrueba(1042,sensible),
            "timeout"=>new TimeoutException(sensible),"desconocida"=>new InvalidOperationException(sensible),_=>null};
        using var respuesta=await caso.Http.PostAsync(Endpoint,new StringContent(Valida,Encoding.UTF8,"application/json"));await ComprobarError(respuesta,estado,codigo);
        var raw=await respuesta.Content.ReadAsStringAsync();var logs=string.Join("\n",caso.Logs.Mensajes);
        foreach(var texto in new[]{raw,logs})foreach(var prohibido in new[]{secreto,"tabla_privada","privado.invalid","C:\\privado","SELECT *"})Assert.DoesNotContain(prohibido,texto);
        Assert.Contains("requestId=495-controlado",logs);Assert.Contains("durationMs=",logs);Assert.Contains("usuarioId=5",logs);
        Assert.Same(caso.Causa,caso.Diagnostico!.Cause);Assert.Single(caso.Diagnostico.Secondary);
        using var doc=JsonDocument.Parse(raw);var tecnico=doc.RootElement.GetProperty("meta").GetProperty("Metadata").GetProperty("TechnicalCode");
        if(tipo is "nula" or "desconocida")Assert.Equal(JsonValueKind.Null,tecnico.ValueKind);
        if(tipo=="conocida")Assert.Equal("DB_1234",tecnico.GetString());
    }

    [Fact]
    public async Task FalloDeLoggingNoSustituyeCausaPrincipal()
    {
        await using var caso=await CasoHttp.Crear();caso.Fallo=true;caso.Causa=new ProveedorPrueba(1234,"PRINCIPAL_PRIVADA");caso.Logs.Falla=true;
        using var respuesta=await caso.Http.PostAsync(Endpoint,new StringContent(Valida,Encoding.UTF8,"application/json"));
        await ComprobarError(respuesta,500,"CONSULTA_FALLIDA");Assert.Same(caso.Causa,caso.Diagnostico!.Cause);Assert.Equal(2,caso.Diagnostico.Secondary.Count);
    }

    [Fact]
    public async Task SeguridadYContextoNoConsultanOtraBase()
    {
        await using var caso=await CasoHttp.Crear();caso.Http.DefaultRequestHeaders.Remove("X-495-Auth");
        using var anonima=await caso.Http.PostAsync(Endpoint,new StringContent(Valida,Encoding.UTF8,"application/json"));Assert.Equal(HttpStatusCode.Unauthorized,anonima.StatusCode);
        caso.Http.DefaultRequestHeaders.Add("X-495-Auth","sin-contexto");using var contexto=await caso.Http.PostAsync(Endpoint,new StringContent(Valida,Encoding.UTF8,"application/json"));
        await ComprobarError(contexto,400,"CONTEXTO_INVALIDO");Assert.Equal(0,caso.Lecturas);
    }

    [Theory]
    [InlineData(2147483648L)]
    [InlineData(9007199254740991L)]
    public async Task PlantillaSeguraFueraDeIntNoSeTrunca(long id)
    {
        await using var caso=await CasoHttp.Crear();using var respuesta=await caso.Http.PostAsJsonAsync(Endpoint,new {idPlantilla=id,texto="00",tipo="entrante"});
        await ComprobarError(respuesta,404,"PLANTILLA_NO_ENCONTRADA");caso.Resolucion.VerifyNoOtherCalls();
    }

    private static async Task ComprobarError(HttpResponseMessage respuesta,int estado,string codigo)
    {
        Assert.Equal(estado,(int)respuesta.StatusCode);using var doc=JsonDocument.Parse(await respuesta.Content.ReadAsStringAsync());var raiz=doc.RootElement;
        Assert.False(raiz.GetProperty("success").GetBoolean());Assert.Equal(JsonValueKind.Null,raiz.GetProperty("data").ValueKind);
        var error=raiz.GetProperty("errors")[0];Assert.Equal("RADICADOS_AUTOCOMPLETE_"+codigo,error.GetProperty("Code").GetString());
        Assert.Equal(estado==400?"Validation":estado is 404 or 409?"Business":"Technical",error.GetProperty("Type").GetString());
        var campoEsperado=codigo switch{"SOLICITUD_INVALIDA"=>"request","PLANTILLA_INVALIDA" or "PLANTILLA_NO_ENCONTRADA"=>"idPlantilla","TEXTO_INVALIDO"=>"texto","TIPO_INVALIDO"=>"tipo","LIMITE_INVALIDO"=>"limite","CONTEXTO_INVALIDO"=>"contexto",_=>null};
        Assert.Equal(campoEsperado,error.GetProperty("Field").GetString());
        Assert.Equal(error.GetProperty("Message").GetString(),error.GetProperty("UserMessage").GetString());Assert.Equal(raiz.GetProperty("message").GetString(),error.GetProperty("Message").GetString());
        var meta=raiz.GetProperty("meta");foreach(var campo in new[]{"Total","Page","PageSize"})Assert.Equal(0,meta.GetProperty(campo).GetInt32());
        Assert.Equal("495-controlado",meta.GetProperty("RequestId").GetString());Assert.Equal("1.0",meta.GetProperty("ResponseVersion").GetString());
        Assert.Equal(estado==503?"dependency-unavailable":"error",meta.GetProperty("Status").GetString());Assert.Equal(JsonValueKind.Null,meta.GetProperty("RetryAfterMs").ValueKind);
        foreach(var campo in new[]{"Stage","Operation","TechnicalCode","TechnicalDetail"})Assert.True(meta.GetProperty("Metadata").TryGetProperty(campo,out _));
    }

    private sealed class CasoHttp : IAsyncDisposable
    {
        private WebApplication _app=null!;
        public HttpClient Http=null!;
        public readonly RegistroLogs Logs=new();
        public readonly Mock<IResolucionDocumentoRadicacionService> Resolucion=new();
        public IReadOnlyList<SugerenciaDocumentalRadicado> Lote=[];
        public int Lecturas,IdOperativa=67;
        public DireccionPlantillaRadicacion Direccion=DireccionPlantillaRadicacion.Entrante;
        public string? ConfiguracionInvalida;
        public MotivoResolucionDocumental Motivo;
        public bool Fallo,LanzaDiagnostico;
        public Exception? Causa;
        public DatabaseOperationDiagnostics? Diagnostico;
        public CriteriosBusquedaRadicados? Criterios;

        public static async Task<CasoHttp> Crear()
        {
            var caso=new CasoHttp();
            caso.Resolucion.Setup(x=>x.ResolverTablaPlantillaRadicacionAsync(67,"DA",5,It.IsAny<string>(),null,null,false,It.IsAny<CancellationToken>(),It.IsAny<DatabaseOperationDiagnostics>()))
                .ReturnsAsync(()=>new AppResponses<PlantillaDocumentalRadicacion?> {success=true,data=new(){IdPlantilla=67,Tabla="rad_prueba",Direccion=caso.Direccion,Activa=true}});
            caso.Resolucion.Setup(x=>x.ResolverPlantillaOperativaRadicacionAsync("DA",It.IsAny<DireccionPlantillaRadicacion>(),5,It.IsAny<string>(),null,null,null,It.IsAny<CancellationToken>(),It.IsAny<DatabaseOperationDiagnostics>()))
                .ReturnsAsync(()=>caso.ConfiguracionInvalida is null ? new AppResponses<SystemPlantillaRadicado?> {success=true,data=new(){id_Plantilla=caso.IdOperativa,Nombre_Plantilla_Radicado="rad_prueba",Tipo_Plantilla="RADICACION ENTRANTE"}} :
                    new AppResponses<SystemPlantillaRadicado?> {success=false,data=null,meta=new(){Metadata=new(){["TechnicalCode"]=caso.ConfiguracionInvalida}}});
            var repo=new Mock<IBusquedaRadicadosRepository>();
            repo.Setup(x=>x.ConsultarCoincidenciasRadicadosAsync(It.IsAny<CriteriosBusquedaRadicados>(),"DA",It.IsAny<DatabaseOperationDiagnostics>(),It.IsAny<CancellationToken>()))
                .Returns((CriteriosBusquedaRadicados c,string _,DatabaseOperationDiagnostics d,CancellationToken ct)=>{
                    caso.Lecturas++;caso.Criterios=c;caso.Diagnostico=d;
                    if(caso.Fallo){d.Capture("lectura-controlada",caso.Causa);d.CaptureSecondary("liberacion-controlada",new InvalidOperationException("SECUNDARIA_PRIVADA"));
                        if(caso.LanzaDiagnostico)throw new DatabaseOperationDiagnosticException(d);}
                    return Task.FromResult(new ResultadoBusquedaRadicados{Coincidencias=caso.Lote,Motivo=caso.Motivo});
                });
            var builder=WebApplication.CreateBuilder(new WebApplicationOptions{EnvironmentName=Environments.Production});
            builder.WebHost.UseTestServer();builder.Logging.ClearProviders();builder.Logging.AddProvider(caso.Logs);
            builder.Services.AddControllers().AddApplicationPart(typeof(SugerenciasRadicadosController).Assembly)
                .ConfigureApplicationPartManager(p=>{p.FeatureProviders.Clear();p.FeatureProviders.Add(new SoloSugerencias());})
                .AddJsonOptions(o=>o.JsonSerializerOptions.PropertyNamingPolicy=null);
            builder.Services.AddAuthentication("Control495").AddScheme<AuthenticationSchemeOptions,AutenticacionControlada>("Control495",_=>{});
            builder.Services.AddAuthorization();builder.Services.AddHttpContextAccessor();
            builder.Services.AddScoped<ICurrentUserService,CurrentUserService>();builder.Services.AddScoped<IClaimValidationService,ClaimValidationService>();
            builder.Services.AddBusquedaRadicados(new ConfigurationBuilder().Build());
            builder.Services.AddSingleton(caso.Resolucion.Object);builder.Services.AddSingleton(repo.Object);
            caso._app=builder.Build();caso._app.Use(async(ctx,next)=>{ctx.TraceIdentifier="495-controlado";await next();});
            caso._app.UseAuthentication();caso._app.UseAuthorization();caso._app.MapControllers();Assert.True(caso._app.Environment.IsProduction());
            await caso._app.StartAsync();caso.Http=caso._app.GetTestClient();caso.Http.DefaultRequestHeaders.Add("X-495-Auth","valido");return caso;
        }
        public async ValueTask DisposeAsync(){Http.Dispose();await _app.DisposeAsync();}
    }
    private sealed class SoloSugerencias : IApplicationFeatureProvider<ControllerFeature>
    {public void PopulateFeature(IEnumerable<ApplicationPart> parts,ControllerFeature feature)=>feature.Controllers.Add(typeof(SugerenciasRadicadosController).GetTypeInfo());}
    private sealed class AutenticacionControlada(IOptionsMonitor<AuthenticationSchemeOptions> options,ILoggerFactory logger,UrlEncoder encoder)
        : AuthenticationHandler<AuthenticationSchemeOptions>(options,logger,encoder)
    {
        protected override Task<AuthenticateResult> HandleAuthenticateAsync()
        {
            if(!Request.Headers.ContainsKey("X-495-Auth"))return Task.FromResult(AuthenticateResult.NoResult());
            var claims=Request.Headers["X-495-Auth"]=="valido"?new[]{new Claim("usuarioid","5"),new Claim("defaulalias","DA")}:Array.Empty<Claim>();
            return Task.FromResult(AuthenticateResult.Success(new AuthenticationTicket(new ClaimsPrincipal(new ClaimsIdentity(claims,Scheme.Name)),Scheme.Name)));
        }
    }
    private sealed class ProveedorPrueba(int codigo,string mensaje):DbException(mensaje)
    {public override int ErrorCode=>codigo;}
    private sealed class RegistroLogs : ILoggerProvider
    {
        public bool Falla;
        public ConcurrentQueue<string> Mensajes=new();
        public ILogger CreateLogger(string categoria)=>new EntradaLogger(this,categoria);
        public void Dispose(){}
        private sealed class EntradaLogger(RegistroLogs registro,string categoria):ILogger
        {
            public IDisposable? BeginScope<TState>(TState state) where TState:notnull=>null;
            public bool IsEnabled(LogLevel level)=>true;
            public void Log<TState>(LogLevel level,EventId id,TState state,Exception? exception,Func<TState,Exception?,string> formatter)
            {if(registro.Falla&&categoria.EndsWith("ErroresSugerenciasRadicados"))throw new InvalidOperationException("LOGGER_PRIVADO");registro.Mensajes.Enqueue(formatter(state,exception));}
        }
    }
}
