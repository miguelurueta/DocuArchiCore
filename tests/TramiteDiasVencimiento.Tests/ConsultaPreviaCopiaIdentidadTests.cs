using System.Data;
using System.Reflection;
using System.Text.Json;
using MiApp.DTOs.DTOs.Radicacion.ConsultaPrevia;
using MiApp.DTOs.DTOs.Utilidades;
using MiApp.Models.Models.GestorDocumental.usuario;
using MiApp.Models.Models.Radicacion.ConsultaPrevia;
using MiApp.Models.Models.Radicacion.PlantillaRadicado;
using MiApp.Models.Models.Radicacion.ResolucionDocumental;
using MiApp.Repository.DataAccess;
using MiApp.Repository.Repositorio.DataAccess;
using MiApp.Repository.Repositorio.Radicador.ConsultaPrevia.Acciones;
using MiApp.Repository.Repositorio.Radicador.ResolucionDocumental;
using MiApp.Services.Service.Radicacion.ConsultaPrevia.Acciones;
using MiApp.Services.Service.Radicacion.ConsultaPrevia.Detalle;
using MiApp.Services.Service.Radicacion.ConsultaPrevia.Errors;
using MiApp.Services.Service.Radicacion.ConsultaPrevia.Estructura;
using MiApp.Services.Service.Usuario;
using Moq;
using Xunit;

namespace TramiteDiasVencimiento.Tests;

// Pruebas controladas de interfaz; no sustituyen API completa, login real o MySQL.
public sealed class ConsultaPreviaCopiaIdentidadTests
{
    [Theory]
    [InlineData("RAD_GESTION")]
    [InlineData("DOCUMENTO_OTRA_PLANTILLA")]
    public async Task Repositorio_UsaFilaResueltaYRolesDelEscritorEntrante(string tabla)
    {
        var identidad = ConsultaPreviaCopiaPruebas.Identidad(tabla);
        var motor = new Mock<IDapperCrudEngine>(MockBehavior.Strict);
        QueryOptions? consulta = null;
        motor.Setup(x => x.GetAllAsync<ConsultaPreviaRadicadoReferenciasEspecialesOrigenModel>(It.IsAny<QueryOptions>()))
            .Callback<QueryOptions>(q => consulta = q)
            .ReturnsAsync(new QueryResult<ConsultaPreviaRadicadoReferenciasEspecialesOrigenModel> { Success = true, Data = [ConsultaPreviaCopiaPruebas.Fila()] });
        var repo = new ConsultaPreviaRadicadoActionRepository(motor.Object, Mock.Of<IDbConnectionFactory>(), Resolvedor(identidad).Object);
        var fila = await repo.GetReferenciasEspecialesOrigenAsync("RAD-494", 67, "entrante", "DA", "494:req", default);
        Assert.True(fila!.MapeoAcreditado);Assert.Same(identidad, fila.IdentidadDocumental);Assert.Equal("DA", fila.AliasDa);
        Assert.Equal(tabla + " AS r", consulta!.TableName);Assert.Equal(2, consulta.Limit);
        Assert.Equal(1049L, consulta.RawParameters["idDocumento"]);Assert.Equal("RAD-494", consulta.RawParameters["radicado"]);
        Assert.Contains("r.id_Radicado = @idDocumento", consulta.SubQuery);Assert.DoesNotContain("Tipo_radicado_plantilla", consulta.SubQuery);
        Assert.Contains("r.Remit_Dest_Interno_id_Remit_Dest_Int, 0) AS IdTerceroExterno", consulta.RawSelect);
        Assert.Contains("r.Destinatario_Externo_id_Dest_Ext, 0) AS IdRemitenteInterno", consulta.RawSelect);
    }

    [Fact]
    public async Task Repositorio_SalienteNoInfiereReferenciasDesdeExistenciaNumerica()
    {
        QueryOptions? consulta = null;var motor = new Mock<IDapperCrudEngine>();
        motor.Setup(x => x.GetAllAsync<ConsultaPreviaRadicadoReferenciasEspecialesOrigenModel>(It.IsAny<QueryOptions>()))
            .Callback<QueryOptions>(q => consulta=q)
            .ReturnsAsync(new QueryResult<ConsultaPreviaRadicadoReferenciasEspecialesOrigenModel> { Success=true, Data=[ConsultaPreviaCopiaPruebas.Fila()] });
        var identidad = ConsultaPreviaCopiaPruebas.Identidad(direccion: DireccionPlantillaRadicacion.Saliente);
        var repo = new ConsultaPreviaRadicadoActionRepository(motor.Object, Mock.Of<IDbConnectionFactory>(), Resolvedor(identidad).Object);
        var fila = await repo.GetReferenciasEspecialesOrigenAsync("RAD-494",67,"saliente","DA","494:req",default);
        Assert.False(fila!.MapeoAcreditado);Assert.Contains("NULL AS IdTerceroExterno",consulta!.RawSelect);Assert.Contains("NULL AS IdRemitenteInterno",consulta.RawSelect);
    }

    [Theory]
    [InlineData(MotivoResolucionDocumental.ReferenciaAmbigua)]
    [InlineData(MotivoResolucionDocumental.EsquemaIncompatible)]
    [InlineData(MotivoResolucionDocumental.TablaNoPermitida)]
    public async Task Repositorio_RechazoDeIdentidadNoLlegaALaProyeccion(MotivoResolucionDocumental motivo)
    {
        var motor = new Mock<IDapperCrudEngine>(MockBehavior.Strict);
        var repo = new ConsultaPreviaRadicadoActionRepository(motor.Object,Mock.Of<IDbConnectionFactory>(),Resolvedor(null,motivo).Object);
        var error = await Assert.ThrowsAsync<DatabaseOperationDiagnosticException>(()=>repo.GetReferenciasEspecialesOrigenAsync("RAD-494",67,"entrante","DA","494:req",default));
        Assert.EndsWith(motivo.ToString(),error.Diagnostic.Operation);motor.VerifyNoOtherCalls();
    }

    [Theory]
    [InlineData(0)]
    [InlineData(2)]
    [InlineData(3)]
    public async Task Repositorio_FilaDesaparecidaDuplicadaOContradictoriaNoDevuelveId(int variante)
    {
        var fila=ConsultaPreviaCopiaPruebas.Fila();if(variante==3)fila.IdRadicado++;
        var motor=new Mock<IDapperCrudEngine>();
        motor.Setup(x=>x.GetAllAsync<ConsultaPreviaRadicadoReferenciasEspecialesOrigenModel>(It.IsAny<QueryOptions>()))
            .ReturnsAsync(new QueryResult<ConsultaPreviaRadicadoReferenciasEspecialesOrigenModel>{Success=true,Data=variante==0?[]:variante==2?[fila,fila]:[fila]});
        var repo=new ConsultaPreviaRadicadoActionRepository(motor.Object,Mock.Of<IDbConnectionFactory>(),Resolvedor(ConsultaPreviaCopiaPruebas.Identidad()).Object);
        await Assert.ThrowsAsync<DatabaseOperationDiagnosticException>(()=>repo.GetReferenciasEspecialesOrigenAsync("RAD-494",67,"entrante","DA","494:req",default));
    }

    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public async Task Repositorio_FalloSinExcepcionConservaCausaONula(bool disponible)
    {
        var original=disponible?new TimeoutException("password=NO_PUBLICAR_494"):null;
        var resultado=new QueryResult<ConsultaPreviaRadicadoReferenciasEspecialesOrigenModel>{Success=false,ErrorMessage="NO_PUBLICAR_494"};
        typeof(QueryResult<ConsultaPreviaRadicadoReferenciasEspecialesOrigenModel>).GetProperty("Cause",BindingFlags.Instance|BindingFlags.NonPublic)!.SetValue(resultado,original);
        var motor=new Mock<IDapperCrudEngine>();motor.Setup(x=>x.GetAllAsync<ConsultaPreviaRadicadoReferenciasEspecialesOrigenModel>(It.IsAny<QueryOptions>())).ReturnsAsync(resultado);
        var repo=new ConsultaPreviaRadicadoActionRepository(motor.Object,Mock.Of<IDbConnectionFactory>(),Resolvedor(ConsultaPreviaCopiaPruebas.Identidad()).Object);
        var error=await Assert.ThrowsAsync<DatabaseOperationDiagnosticException>(()=>repo.GetReferenciasEspecialesOrigenAsync("RAD-494",67,"entrante","DA","494:req",default));
        Assert.True(error.Diagnostic.Failed);Assert.Same(original,error.Diagnostic.Cause);Assert.DoesNotContain("NO_PUBLICAR_494",error.Message);
    }

    [Theory]
    [InlineData(7,136)]
    [InlineData(32,190)]
    [InlineData(int.MaxValue,int.MaxValue)]
    public async Task Servicio_ConservaParesLogicosConIdsDelDominioCorrecto(int externo,int interno)
    {
        var escenario=ConsultaPreviaCopiaPruebas.Crear();escenario.Fila.IdTerceroExterno=externo;escenario.Fila.IdRemitenteInterno=interno;
        escenario.Repo.Setup(x=>x.TerceroExternoExistsAsync(externo,"DA",It.IsAny<string>(),It.IsAny<CancellationToken>())).ReturnsAsync(true);
        escenario.Interno.Setup(x=>x.SolicitaEstructuraIdUsuarioGestion(interno,"DA",It.IsAny<DatabaseOperationDiagnostics>()))
            .ReturnsAsync(new AppResponses<RemitDestInterno>{success=true,data=ConsultaPreviaCopiaPruebas.UsuarioInterno(1)});
        var r=await escenario.Servicio.CopiarDatosAsync(ConsultaPreviaCopiaPruebas.Request(),"DA",5,"494:req",default);
        Assert.True(r.success);var sender=r.data.Campos.Single(c=>c.NombreCanonico=="remitente");var recipient=r.data.Campos.Single(c=>c.NombreCanonico=="destinatario");
        Assert.Equal(externo,sender.Referencia!.Id);Assert.Equal("tercero_externo",sender.Referencia.Tipo);Assert.Equal("Destinatario_Externo_id_Dest_Ext",sender.Referencia.NombreCampoIdDestino);
        Assert.Equal(interno,recipient.Referencia!.Id);Assert.Equal("remitente_interno",recipient.Referencia.Tipo);Assert.Equal("Remit_Dest_Interno_id_Remit_Dest_Int",recipient.Referencia.NombreCampoIdDestino);
        Assert.All(r.data.Campos,c=>Assert.Equal("copiar",c.Estrategia));
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-1)]
    [InlineData(2147483648L)]
    [InlineData(7)]
    public async Task Servicio_ReferenciaNoDisponibleSugiereSinCambiarCamposOrdinarios(long id)
    {
        var s=ConsultaPreviaCopiaPruebas.Crear();s.Fila.IdTerceroExterno=id;s.Fila.IdRemitenteInterno=id;
        s.Repo.Setup(x=>x.TerceroExternoExistsAsync(It.IsAny<long>(),"DA",It.IsAny<string>(),It.IsAny<CancellationToken>())).ReturnsAsync(false);
        s.Interno.Setup(x=>x.SolicitaEstructuraIdUsuarioGestion(It.IsAny<int>(),"DA",It.IsAny<DatabaseOperationDiagnostics>()))
            .ReturnsAsync(new AppResponses<RemitDestInterno>{success=true,data=ConsultaPreviaCopiaPruebas.UsuarioInterno(0)});
        var r=await s.Servicio.CopiarDatosAsync(ConsultaPreviaCopiaPruebas.Request(),"DA",5,"494:req",default);
        Assert.True(r.success);
        Assert.All(r.data.Campos.Where(c=>c.NombreCanonico!="asunto"),c=>{Assert.Null(c.Referencia);Assert.Equal("sugerir",c.Estrategia);Assert.Equal(c.NombreCanonico=="remitente"?"Persona externa":"Persona interna",c.Valor);});
        Assert.Equal("copiar",r.data.Campos.Single(c=>c.NombreCanonico=="asunto").Estrategia);
        Assert.DoesNotContain("Referencia",JsonSerializer.Serialize(r.data.Campos.Where(c=>c.NombreCanonico!="asunto")));
        if(id<=0||id>int.MaxValue){s.Repo.Verify(x=>x.TerceroExternoExistsAsync(It.IsAny<long>(),It.IsAny<string>(),It.IsAny<string>(),It.IsAny<CancellationToken>()),Times.Never);s.Interno.VerifyNoOtherCalls();}
    }

    [Theory]
    [InlineData("texto")]
    [InlineData("documento")]
    [InlineData("alias")]
    [InlineData("plantilla")]
    public async Task Servicio_OrigenIncoherenteRechazaAntesDeConsultarCatalogos(string cambio)
    {
        var s=ConsultaPreviaCopiaPruebas.Crear();
        if(cambio=="texto")s.Fila.RemitenteTexto="Otro estado documental";
        if(cambio=="documento")s.Fila.IdRadicado++;
        if(cambio=="alias")s.Fila.AliasDa="OTRO";
        if(cambio=="plantilla")s.Fila.IdPlantilla++;
        var r=await s.Servicio.CopiarDatosAsync(ConsultaPreviaCopiaPruebas.Request(),"DA",5,"494:req",default);
        Assert.False(r.success);Assert.Equal(ConsultaPreviaRadicadoErrorCatalog.CopiarRepositoryError,r.meta.Status);
        Assert.Equal("DOCUMENTAL_IDENTIDAD_INCONSISTENTE",r.meta.Metadata!["TechnicalCode"]);
        s.Interno.VerifyNoOtherCalls();s.Repo.Verify(x=>x.TerceroExternoExistsAsync(It.IsAny<long>(),It.IsAny<string>(),It.IsAny<string>(),It.IsAny<CancellationToken>()),Times.Never);
    }

    [Fact]
    public async Task Servicio_MapeoNoAcreditadoNoConsultaPersonasAunqueCoincidanIds()
    {
        var s=ConsultaPreviaCopiaPruebas.Crear();s.Fila.MapeoAcreditado=false;
        var r=await s.Servicio.CopiarDatosAsync(ConsultaPreviaCopiaPruebas.Request(),"DA",5,"494:req",default);
        Assert.True(r.success);Assert.All(r.data.Campos.Where(c=>c.NombreCanonico!="asunto"),c=>{Assert.Null(c.Referencia);Assert.Equal("sugerir",c.Estrategia);});
        s.Interno.VerifyNoOtherCalls();s.Repo.Verify(x=>x.TerceroExternoExistsAsync(It.IsAny<long>(),It.IsAny<string>(),It.IsAny<string>(),It.IsAny<CancellationToken>()),Times.Never);
    }

    [Theory]
    [InlineData("externo")]
    [InlineData("interno")]
    public async Task Servicio_CatalogoContradiceTextoConservaSugerenciaSinBuscarOtroId(string dominio)
    {
        var s=ConsultaPreviaCopiaPruebas.Crear();var usuario=ConsultaPreviaCopiaPruebas.UsuarioInterno(1);
        if(dominio=="externo")s.Fila.NombreTerceroExterno="Otra persona externa";
        else usuario.Nombre_Remitente="Persona renombrada o distinta";
        s.Repo.Setup(x=>x.TerceroExternoExistsAsync(7,"DA",It.IsAny<string>(),It.IsAny<CancellationToken>())).ReturnsAsync(true);
        s.Interno.Setup(x=>x.SolicitaEstructuraIdUsuarioGestion(136,"DA",It.IsAny<DatabaseOperationDiagnostics>()))
            .ReturnsAsync(new AppResponses<RemitDestInterno>{success=true,data=usuario});
        var r=await s.Servicio.CopiarDatosAsync(ConsultaPreviaCopiaPruebas.Request(),"DA",5,"494:req",default);
        Assert.True(r.success);var campo=r.data.Campos.Single(c=>c.NombreCanonico==(dominio=="externo"?"remitente":"destinatario"));
        Assert.Null(campo.Referencia);Assert.Equal("sugerir",campo.Estrategia);
        s.Repo.Verify(x=>x.TerceroExternoExistsAsync(It.Is<long>(n=>n!=7),It.IsAny<string>(),It.IsAny<string>(),It.IsAny<CancellationToken>()),Times.Never);
        s.Interno.Verify(x=>x.SolicitaEstructuraIdUsuarioGestion(It.Is<int>(n=>n!=136),It.IsAny<string>(),It.IsAny<DatabaseOperationDiagnostics>()),Times.Never);
    }

    [Fact]
    public async Task Servicio_ConservaDiagnosticoDeDetalleAlMapearCodigoDeDependencia()
    {
        var deps=ConsultaPreviaCopiaPruebas.Dependencias();var factory=new ConsultaPreviaRadicadoErrorResponseFactory();var causa=new TimeoutException("SQL secreto");
        var fallo=factory.CrearFalloLecturaConsultaPrevia<ConsultaPreviaRadicadoDetalleDto>(ConsultaPreviaRadicadoErrorCatalog.DetalleRepositoryError,"repository","494:req","detalle",causa);
        deps.Detalle.Setup(x=>x.GetDetalleAsync("RAD-494",67,"entrante","DA",5,It.IsAny<string>(),It.IsAny<CancellationToken>())).ReturnsAsync(fallo);
        var servicio=new ConsultaPreviaRadicadoActionService(deps.Detalle.Object,deps.Estructura.Object,factory);
        var r=await servicio.CopiarDatosAsync(ConsultaPreviaCopiaPruebas.Request(),"DA",5,"494:req",default);
        Assert.False(r.success);Assert.Equal(ConsultaPreviaRadicadoErrorCatalog.CopiarRepositoryError,r.meta.Status);
        Assert.Same(causa,factory.ObtenerDiagnosticoCopiaConsultaPrevia(r)!.Diagnostic.Cause);Assert.DoesNotContain("secreto",JsonSerializer.Serialize(r));
        deps.Estructura.VerifyNoOtherCalls();
    }

    [Fact]
    public async Task Servicio_FalloInternoConservaCausaYNoSeConvierteEnAusencia()
    {
        var s=ConsultaPreviaCopiaPruebas.Crear();var causa=new TimeoutException("secreto SQL");
        s.Repo.Setup(x=>x.TerceroExternoExistsAsync(7,"DA",It.IsAny<string>(),It.IsAny<CancellationToken>())).ReturnsAsync(true);
        s.Interno.Setup(x=>x.SolicitaEstructuraIdUsuarioGestion(136,"DA",It.IsAny<DatabaseOperationDiagnostics>()))
            .Callback<int,string,DatabaseOperationDiagnostics>((_,_,d)=>d.Capture("read-da-user",causa))
            .ReturnsAsync(new AppResponses<RemitDestInterno>{success=false});
        var r=await s.Servicio.CopiarDatosAsync(ConsultaPreviaCopiaPruebas.Request(),"DA",5,"494:req",default);
        Assert.False(r.success);Assert.Same(causa,s.Factory.ObtenerDiagnosticoCopiaConsultaPrevia(r)!.Diagnostic.Cause);
        Assert.Equal("DOCUMENTAL_CONSULTA_TIMEOUT",r.meta.Metadata!["TechnicalCode"]);Assert.DoesNotContain("secreto",JsonSerializer.Serialize(r));
    }

    [Fact]
    public async Task Servicio_CancelacionTrasReferenciasSePropagaSinConsultarPersonas()
    {
        using var c=new CancellationTokenSource();var s=ConsultaPreviaCopiaPruebas.Crear();
        s.Repo.Setup(x=>x.GetReferenciasEspecialesOrigenAsync("RAD-494",67,"entrante","DA",It.IsAny<string>(),It.IsAny<CancellationToken>()))
            .Callback(c.Cancel).ReturnsAsync(s.Fila);
        await Assert.ThrowsAnyAsync<OperationCanceledException>(()=>s.Servicio.CopiarDatosAsync(ConsultaPreviaCopiaPruebas.Request(),"DA",5,"494:req",c.Token));
        s.Interno.VerifyNoOtherCalls();
    }

    [Fact]
    public void Fabrica_FalloDeLoggingNoConvierteExitoEnError()
    {
        var factory=new ConsultaPreviaRadicadoErrorResponseFactory();
        var r=new AppResponses<ConsultaPreviaRadicadoCopiarDatosResponseDto>{success=true,message="OK",data=new(),meta=new(){RequestId="494:success",Status="ok"}};
        var completed=factory.CompletarDiagnosticoCopiaConsultaPrevia(r,"494:success",new LoggerFallido(),5,3);
        Assert.Same(r,completed);Assert.True(completed.success);Assert.Equal("OK",completed.message);
        Assert.Equal("consulta-previa-copia-logging",factory.ObtenerDiagnosticoCopiaConsultaPrevia(completed)!.Diagnostic.Operation);
    }

    private sealed class LoggerFallido : Microsoft.Extensions.Logging.ILogger
    {
        public IDisposable? BeginScope<TState>(TState state) where TState:notnull=>null;
        public bool IsEnabled(Microsoft.Extensions.Logging.LogLevel level)=>true;
        public void Log<TState>(Microsoft.Extensions.Logging.LogLevel level,Microsoft.Extensions.Logging.EventId id,TState state,Exception? exception,Func<TState,Exception?,string> formatter)
            =>throw new InvalidOperationException("LOGGER_SECUNDARIO_CONTROLADO_494");
    }

    private static Mock<IResolucionDocumentoRadicacionRepository> Resolvedor(IdentidadDocumentalRadicacion? identidad,MotivoResolucionDocumental motivo=MotivoResolucionDocumental.Ninguno)
    {
        var r=new Mock<IResolucionDocumentoRadicacionRepository>();
        r.Setup(x=>x.ConsultarIdentidadDocumentoRadicacionAsync("RAD-494","DA",It.IsAny<DatabaseOperationDiagnostics>(),null,null,null,null,false,It.IsAny<CancellationToken>()))
            .ReturnsAsync(new ResultadoResolucionDocumental<IdentidadDocumentalRadicacion>{Valor=identidad,Motivo=motivo});return r;
    }
}

internal static class ConsultaPreviaCopiaPruebas
{
    internal static RemitDestInterno UsuarioInterno(int estado)
    {
        var usuario=new Mock<RemitDestInterno>().Object;usuario.Estado_Usuario=estado;usuario.Nombre_Remitente="Persona interna";return usuario;
    }
    internal static IdentidadDocumentalRadicacion Identidad(string tabla="DOCUMENTO_PRUEBA",DireccionPlantillaRadicacion direccion=DireccionPlantillaRadicacion.Entrante)
        =>new(){IdDocumento=1049,IdPlantilla=67,Consecutivo="RAD-494",Tabla=tabla,Direccion=direccion};
    internal static ConsultaPreviaRadicadoReferenciasEspecialesOrigenModel Fila()=>new()
    {
        IdRadicado=1049,IdPlantilla=67,Radicado="RAD-494",AliasDa="DA",IdentidadDocumental=Identidad(),MapeoAcreditado=true,
        RemitenteTexto="Persona externa",DestinatarioTexto="Persona interna",NombreTerceroExterno="Persona externa",IdTerceroExterno=7,IdRemitenteInterno=136
    };
    internal static ConsultaPreviaRadicadoCopiarDatosRequestDto Request()=>new(){RadicadoOrigen="RAD-494",IdPlantillaOrigen=67,IdPlantillaDestino=67,TipoDestino="entrante",Modo="agrega"};
    internal static (Mock<IConsultaPreviaRadicadoDetalleService> Detalle,Mock<IConsultaPreviaRadicadoEstructuraService> Estructura) Dependencias()
    {
        var detalle=new Mock<IConsultaPreviaRadicadoDetalleService>();var estructura=new Mock<IConsultaPreviaRadicadoEstructuraService>();
        string[] canonicos=["remitente","destinatario","asunto"];
        detalle.Setup(x=>x.GetDetalleAsync("RAD-494",67,"entrante","DA",5,It.IsAny<string>(),It.IsAny<CancellationToken>()))
            .ReturnsAsync(new AppResponses<ConsultaPreviaRadicadoDetalleDto>{success=true,data=new(){IdRadicado=1049,IdPlantilla=67,Radicado="RAD-494",Tipo="entrante",Campos=canonicos.Select((c,i)=>new ConsultaPreviaRadicadoDetalleCampoDto{NombreCampo=c+"_Cor",NombreCanonico=c,Visible=true,Orden=i,Valor=c=="remitente"?"Persona externa":c=="destinatario"?"Persona interna":"Asunto visible"}).ToArray()}});
        estructura.Setup(x=>x.GetEstructuraAsync(67,"entrante","DA",5,It.IsAny<string>(),It.IsAny<CancellationToken>()))
            .ReturnsAsync(new AppResponses<ConsultaPreviaRadicadoEstructuraDto>{success=true,data=new(){IdPlantilla=67,Tipo="entrante",Campos=canonicos.Select(c=>new ConsultaPreviaRadicadoCampoDto{NombreCampo=c+"_Cor",NombreCanonico=c,Visible=true}).ToArray()}});
        return(detalle,estructura);
    }
    internal static Escenario Crear()
    {
        var deps=Dependencias();var fila=Fila();var repo=new Mock<IConsultaPreviaRadicadoActionRepository>();var interno=new Mock<IRemitDestInternoR>();var factory=new ConsultaPreviaRadicadoErrorResponseFactory();
        repo.Setup(x=>x.GetReferenciasEspecialesOrigenAsync("RAD-494",67,"entrante","DA",It.IsAny<string>(),It.IsAny<CancellationToken>())).ReturnsAsync(fila);
        return new(new ConsultaPreviaRadicadoActionService(deps.Detalle.Object,deps.Estructura.Object,factory,repo.Object,remitDestInternoRepository:interno.Object),repo,interno,fila,factory);
    }
    internal sealed record Escenario(ConsultaPreviaRadicadoActionService Servicio,Mock<IConsultaPreviaRadicadoActionRepository> Repo,Mock<IRemitDestInternoR> Interno,ConsultaPreviaRadicadoReferenciasEspecialesOrigenModel Fila,ConsultaPreviaRadicadoErrorResponseFactory Factory);
}
