using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using Microsoft.AspNetCore.Http;
using MiApp.DTOs.DTOs.Errors;
using MiApp.DTOs.DTOs.Radicacion.Tramite;
using MiApp.DTOs.DTOs.Utilidades;
using MiApp.Repository.Repositorio.DataAccess;
using MiApp.Repository.Repositorio.Radicador.Tramite;
using Moq;
using Xunit;

namespace TramiteDiasVencimiento.Tests;

public sealed partial class RegistrarRadicacionEntranteServiceTests
{
    private static async Task<Fixture> PrepararFixtureRelacionadoAsync()
    {
        var fx=BuildFixture(RespuestaAltaPrueba());
        var config=await fx.ConfiguracionPlantillaService.Object.SolicitaConfiguracionPlantillaAsync(100,1,"DA");
        fx.ConfiguracionPlantillaService.Setup(r=>r.SolicitaConfiguracionPlantillaAsync(100,3,"DA")).ReturnsAsync(config);
        fx.ConfiguracionPlantillaService.Invocations.Clear();
        fx.RegistrarRepo.As<IConsultaRadicadosRelacionados>().Setup(r=>r.ConsultarIdentidadRadicadoRelacionadoAsync("REF-1","DA",It.IsAny<DatabaseOperationDiagnostics>()))
            .ReturnsAsync(new AppResponses<RadicadoRelacionadoDto?>{success=true,data=new(){consecutivoRelacionadohijo="REF-1",idplantillahijo=100,idregistroradicadohijo=200}});
        return fx;
    }

    [Theory]
    [InlineData(1)] [InlineData(2)] [InlineData(3)]
    public async Task RelacionadosServicio_ListaValidaFijaTresSinCambiarInternaExternaNiSolicitudOriginal(int tipoRecibido)
    {
        var fx=await PrepararFixtureRelacionadoAsync();var request=BuildRequest();
        request.TipoPlantillaRadicado.IdTipoPlantillaRdicado=tipoRecibido;
        var tipoRadicado=request.TipoRadicado.IdTipoRadicado;
        request.radicadoRelacionados=[new(){consecutivoRelacionadohijo=" REF-1 "},new(){consecutivoRelacionadohijo="REF-1",idregistroradicadohijo=200,idplantillahijo=100}];
        var result=await fx.Service.RegistrarRadicacionEntranteAsync(request,10,"DA","127.0.0.1",1);
        Assert.True(result.success,result.message);
        var alta=Assert.Single(fx.RegistrarRepo.Invocations.Where(i=>i.Method.Name=="RegistrarRadicacionEntranteAsync"));
        var canonico=Assert.IsType<RegistrarRadicacionEntranteRequestDto>(alta.Arguments[0]);
        Assert.Equal(3,canonico.TipoPlantillaRadicado.IdTipoPlantillaRdicado);Assert.Equal(tipoRadicado,canonico.TipoRadicado.IdTipoRadicado);
        Assert.Equal(200,Assert.Single(canonico.radicadoRelacionados).idregistroradicadohijo);
        Assert.Equal(tipoRecibido,request.TipoPlantillaRadicado.IdTipoPlantillaRdicado);Assert.Equal(0,request.radicadoRelacionados[0].idregistroradicadohijo);
        fx.ConfiguracionPlantillaService.Verify(r=>r.SolicitaConfiguracionPlantillaAsync(100,1,"DA"),Times.Once);
        fx.RegistrarRepo.As<IConsultaRadicadosRelacionados>().Verify(r=>r.ConsultarIdentidadRadicadoRelacionadoAsync("REF-1","DA",It.IsAny<DatabaseOperationDiagnostics>()),Times.Once);
    }

    [Theory]
    [InlineData("vacio","REQUIRED")]
    [InlineData("negativo","INVALID")]
    [InlineData("sin-consecutivo","INVALID")]
    [InlineData("plantilla-cruzada","INCONSISTENT")]
    [InlineData("documento-cruzado","INCONSISTENT")]
    [InlineData("inexistente","NOT_FOUND")]
    [InlineData("ambiguo","AMBIGUOUS")]
    public async Task RelacionadosServicio_RechazaAntesDePersistir(string caso,string motivo)
    {
        var fx=await PrepararFixtureRelacionadoAsync();var request=BuildRequest();
        request.radicadoRelacionados=[new(){consecutivoRelacionadohijo="REF-1"}];
        if(caso=="vacio"){request.radicadoRelacionados=[];request.TipoPlantillaRadicado.IdTipoPlantillaRdicado=3;}
        if(caso=="negativo")request.radicadoRelacionados[0].idplantillahijo=-1;
        if(caso=="sin-consecutivo"){request.radicadoRelacionados[0].consecutivoRelacionadohijo="";request.radicadoRelacionados[0].idregistroradicadohijo=200;}
        if(caso=="plantilla-cruzada")request.radicadoRelacionados[0].idplantillahijo=99;
        if(caso=="documento-cruzado")request.radicadoRelacionados[0].idregistroradicadohijo=99;
        if(caso is "inexistente" or "ambiguo")fx.RegistrarRepo.As<IConsultaRadicadosRelacionados>().Setup(r=>r.ConsultarIdentidadRadicadoRelacionadoAsync("REF-1","DA",It.IsAny<DatabaseOperationDiagnostics>()))
            .ReturnsAsync(new AppResponses<RadicadoRelacionadoDto?>{success=caso=="inexistente",data=null,errors=caso=="ambiguo"?[new AppError{Code="AMBIGUOUS"}]:[]});
        var result=await fx.Service.RegistrarRadicacionEntranteAsync(request,10,"DA","127.0.0.1",1);
        Assert.False(result.success);Assert.Equal("RADICACION_RELACION_"+motivo,Assert.IsType<AppError>(Assert.Single(result.errors!)).Code);
        Assert.Empty(fx.ParametrosService.Invocations);ComprobarSinEscrituras(fx);
    }

    [Theory]
    [InlineData("timeout")][InlineData("desconocida")][InlineData("sin-causa")][InlineData("secundaria")]
    public async Task RelacionadosHttpProduction_ConservaCausaYCorrelacionSinTextoSensible(string caso)
    {
        var fx=await PrepararFixtureRelacionadoAsync();
        const string secreto="SELECT password FROM private_table; token=private-token C:\\private\\secreto.txt PRIVATE_DOCUMENT";
        Exception? causa=caso=="sin-causa"?null:caso=="desconocida"?new InvalidOperationException(new string('x',1400)+secreto):new TimeoutException(secreto);
        DatabaseOperationDiagnostics? observado=null;
        fx.RegistrarRepo.As<IConsultaRadicadosRelacionados>().Setup(r=>r.ConsultarIdentidadRadicadoRelacionadoAsync("REF-1","DA",It.IsAny<DatabaseOperationDiagnostics>()))
            .Callback<string,string,DatabaseOperationDiagnostics>((_,_,d)=>{observado=d;d.Capture("consultar-radicado-relacionado",causa);if(caso=="secundaria")d.CaptureSecondary("liberar-lectura",new InvalidOperationException(secreto));})
            .ReturnsAsync(new AppResponses<RadicadoRelacionadoDto?>{success=false,data=null});
        var (app,cliente,logs)=await IniciarHostPropietario(fx);await using var lifetime=app;using var http=cliente;
        var request=BuildRequest();request.radicadoRelacionados=[new(){consecutivoRelacionadohijo="REF-1"}];
        using var response=await http.PostAsJsonAsync("/api/radicacion/registrar-entrante?tipoModuloRadicacion=1",request);
        Assert.Equal(HttpStatusCode.BadRequest,response.StatusCode);var text=await response.Content.ReadAsStringAsync();using var json=JsonDocument.Parse(text);
        Assert.Same(causa,observado!.Cause);
        var root=json.RootElement;Assert.Equal("RADICACION_RELACION_QUERY_FAILED",root.GetProperty("errors")[0].GetProperty("Code").GetString());
        var meta=root.GetProperty("meta");var metadata=meta.GetProperty("Metadata");
        if(caso is "desconocida" or "sin-causa")Assert.Contains("causa más precisa",metadata.GetProperty("TechnicalDetail").GetString());
        if(caso=="secundaria")Assert.Equal(1,metadata.GetProperty("SecondaryErrors").GetArrayLength());
        var log=Assert.Single(logs.Entries);Assert.Null(log.Exception);Assert.Equal(meta.GetProperty("RequestId").GetString(),log.Fields["RequestId"]);
        Assert.Equal(metadata.GetProperty("Stage").GetString(),log.Fields["Stage"]);Assert.Equal(metadata.GetProperty("Operation").GetString(),log.Fields["Operation"]);
        Assert.Equal("RADICACION_RELACION_QUERY_FAILED",log.Fields["ErrorCode"]);Assert.Equal(10,log.Fields["UsuarioId"]);Assert.True(Convert.ToInt64(log.Fields["DurationMs"])>=0);
        foreach(var value in new[]{"private_table","private-token","secreto.txt","PRIVATE_DOCUMENT","System.TimeoutException"}){Assert.DoesNotContain(value,text);Assert.DoesNotContain(value,log.Message);}
        ComprobarSinEscrituras(fx);
    }
}
