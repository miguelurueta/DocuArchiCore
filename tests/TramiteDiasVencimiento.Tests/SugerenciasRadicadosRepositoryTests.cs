using System.Data;
using System.Reflection;
using MiApp.Models.Models.Radicacion.PlantillaRadicado;
using MiApp.Models.Models.Radicacion.Radicados.Autocomplete;
using MiApp.Models.Models.Radicacion.ResolucionDocumental;
using MiApp.Repository.DataAccess;
using MiApp.Repository.Repositorio.DataAccess;
using MiApp.Repository.Repositorio.Radicador.Radicados.Autocomplete;
using Moq;
using Xunit;

namespace TramiteDiasVencimiento.Tests;

public sealed class SugerenciasRadicadosRepositoryTests
{
    [Theory]
    [InlineData("RAD_OTRA",67,"00","%00%")]
    [InlineData("RAD_COMPARTIDA",69,"_%!\\[","%!_!%!!\\![%")]
    [InlineData("rad_gestion",67,"00","%00%")]
    [InlineData("rad_gestionsaliente",69,"00","%00%")]
    public async Task ConsultaPropiaParametrizaLiteralesYAislaAntesDelCorte(string tabla,int plantilla,string texto,string patron)
    {
        var caso=new CasoLectura(tabla,plantilla);var diagnostico=new DatabaseOperationDiagnostics();
        var resultado=await caso.Repositorio.ConsultarCoincidenciasRadicadosAsync(caso.Criterios(texto),"DA",diagnostico,default);
        Assert.Equal(MotivoResolucionDocumental.Ninguno,resultado.Motivo);Assert.Single(resultado.Coincidencias);
        Assert.Equal(2,caso.Motor.Consultas.Count);var opciones=caso.Motor.Consultas[1];
        Assert.Equal(3,opciones.Limit);Assert.Equal(plantilla,opciones.RawParameters["plantilla"]);Assert.Equal(patron,opciones.RawParameters["patron"]);
        var sql=new DapperCrudEngine(caso.Fabrica.Object).BuildSql(opciones,"mysql");Assert.Equal("YES",sql.ErrorCodes);
        Assert.Contains("FROM "+tabla+" AS r",sql.Sql);Assert.Contains("WHERE r.System_Plantilla_Radicado_id_Plantilla = @plantilla",sql.Sql);
        Assert.Contains("LIKE @patron ESCAPE '!'",sql.Sql);Assert.Contains("LIMIT 3",sql.Sql);
        Assert.DoesNotContain("FOR UPDATE",sql.Sql);Assert.False(opciones.EnableAudit);
        Assert.Equal(new[]{"r.Consecutivo_Rad","r.System_Plantilla_Radicado_id_Plantilla","r.id_Radicado"},opciones.OrderByFields.Select(x=>x.Column));
        Assert.All(caso.Motor.Transacciones,t=>Assert.Null(t));caso.Conexion.Verify(c=>c.Dispose(),Times.Once);
        if(Environment.GetEnvironmentVariable("SCRUM495_EXPORT_QUERY_PLAN")=="1"&&tabla.StartsWith("rad_",StringComparison.Ordinal))
        {
            var carpeta=Path.Combine(EncontrarCoordinador(),".tmp","scrum495-query-plans");Directory.CreateDirectory(carpeta);
            File.WriteAllText(Path.Combine(carpeta,plantilla+".json"),System.Text.Json.JsonSerializer.Serialize(new{sql=sql.Sql,parametros=opciones.RawParameters}));
        }
    }

    [Theory]
    [InlineData(2,1,1,1)]
    [InlineData(1,0,0,1)]
    [InlineData(1,2,1,1)]
    [InlineData(1,1,0,1)]
    [InlineData(1,1,1,9007199254740992L)]
    public async Task AmbiguedadReferenciaCruzadaYIdInseguroNoDevuelvenParciales(long identidades,long referencias,long concordantes,long id)
    {
        var caso=new CasoLectura("RAD_OTRA",67);caso.Motor.Fila.CantidadIdentidades=identidades;caso.Motor.Fila.CantidadReferencias=referencias;
        caso.Motor.Fila.ReferenciasConcordantes=concordantes;caso.Motor.Fila.IdDocumento=id;
        var resultado=await caso.Repositorio.ConsultarCoincidenciasRadicadosAsync(caso.Criterios(),"DA",new(),default);
        Assert.Equal(MotivoResolucionDocumental.IdentidadInconsistente,resultado.Motivo);Assert.Empty(resultado.Coincidencias);
    }

    [Fact]
    public async Task ColumnaObligatoriaAusenteEsConfiguracionInvalida()
    {
        var caso=new CasoLectura("RAD_OTRA",67);caso.Motor.OmitirFecha=true;
        var resultado=await caso.Repositorio.ConsultarCoincidenciasRadicadosAsync(caso.Criterios(),"DA",new(),default);
        Assert.Equal(MotivoResolucionDocumental.EsquemaIncompatible,resultado.Motivo);Assert.Single(caso.Motor.Consultas);
    }

    [Theory]
    [InlineData(true,MotivoResolucionDocumental.EsquemaIncompatible)]
    [InlineData(false,MotivoResolucionDocumental.IdentidadInconsistente)]
    public async Task LiberacionFallidaNoSustituyeRechazoLogico(bool esquema,MotivoResolucionDocumental esperado)
    {
        var caso=new CasoLectura("RAD_OTRA",67);caso.Motor.OmitirFecha=esquema;if(!esquema)caso.Motor.Fila.CantidadIdentidades=2;
        caso.Conexion.Setup(c=>c.Dispose()).Throws(new InvalidOperationException("SECUNDARIA_PRIVADA"));var diagnostico=new DatabaseOperationDiagnostics();
        var resultado=await caso.Repositorio.ConsultarCoincidenciasRadicadosAsync(caso.Criterios(),"DA",diagnostico,default);
        Assert.Equal(esperado,resultado.Motivo);Assert.Null(diagnostico.Cause);Assert.Single(diagnostico.Secondary);Assert.Empty(resultado.Coincidencias);
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public async Task FalloConOSinCausaConservaSecundariaDeLiberacion(bool causaDisponible)
    {
        var caso=new CasoLectura("RAD_OTRA",67);var principal=causaDisponible?new InvalidOperationException("PRINCIPAL_PRIVADA"):null;
        caso.Motor.Fallo=true;caso.Motor.Causa=principal;caso.Conexion.Setup(c=>c.Dispose()).Throws(new InvalidOperationException("SECUNDARIA_PRIVADA"));
        var diagnostico=new DatabaseOperationDiagnostics();var resultado=await caso.Repositorio.ConsultarCoincidenciasRadicadosAsync(caso.Criterios(),"DA",diagnostico,default);
        Assert.Equal(MotivoResolucionDocumental.FalloConsulta,resultado.Motivo);Assert.True(diagnostico.Failed);Assert.Same(principal,diagnostico.Cause);
        Assert.Single(diagnostico.Secondary);Assert.Equal("SECUNDARIA_PRIVADA",diagnostico.Secondary[0].Cause.Message);
    }

    [Fact]
    public async Task CancelacionEntreLecturasSePropagaYLiberaConexion()
    {
        using var token=new CancellationTokenSource();var caso=new CasoLectura("RAD_OTRA",67);caso.Motor.DespuesConsulta=()=>token.Cancel();
        await Assert.ThrowsAnyAsync<OperationCanceledException>(()=>caso.Repositorio.ConsultarCoincidenciasRadicadosAsync(caso.Criterios(),"DA",new(),token.Token));
        Assert.Single(caso.Motor.Consultas);caso.Conexion.Verify(c=>c.Dispose(),Times.Once);
    }

    [Fact]
    public async Task CancelacionPreviaNoAbreConexion()
    {
        var caso=new CasoLectura("RAD_OTRA",67);using var token=new CancellationTokenSource();token.Cancel();
        await Assert.ThrowsAnyAsync<OperationCanceledException>(()=>caso.Repositorio.ConsultarCoincidenciasRadicadosAsync(caso.Criterios(),"DA",new(),token.Token));
        caso.Fabrica.Verify(f=>f.GetOpenConnectionAsync(It.IsAny<string>()),Times.Never);Assert.Empty(caso.Motor.Consultas);
    }

    [Fact]
    public async Task CancelacionAlAbrirConexionLaLiberaSinConsultar()
    {
        var caso=new CasoLectura("RAD_OTRA",67);using var token=new CancellationTokenSource();
        caso.Fabrica.Setup(f=>f.GetOpenConnectionAsync("DA")).ReturnsAsync(()=>{token.Cancel();return caso.Conexion.Object;});
        await Assert.ThrowsAnyAsync<OperationCanceledException>(()=>caso.Repositorio.ConsultarCoincidenciasRadicadosAsync(caso.Criterios(),"DA",new(),token.Token));
        Assert.Empty(caso.Motor.Consultas);caso.Conexion.Verify(c=>c.Dispose(),Times.Once);
    }

    private static string EncontrarCoordinador()
    {
        for(var ruta=new DirectoryInfo(AppContext.BaseDirectory);ruta is not null;ruta=ruta.Parent)
            if(File.Exists(Path.Combine(ruta.FullName,"Tools","jira-open","local-delivery.cjs")))return ruta.FullName;
        throw new InvalidOperationException("No se encontró el coordinador para la evidencia SQL local.");
    }

    private sealed class CasoLectura
    {
        public readonly Mock<IDbConnection> Conexion=new();
        public readonly Mock<IDbConnectionFactory> Fabrica=new();
        public readonly MotorGrabado Motor;
        public readonly BusquedaRadicadosRepository Repositorio;
        private readonly string _tabla;private readonly int _id;
        public CasoLectura(string tabla,int id)
        {
            _tabla=tabla;_id=id;var motor=DispatchProxy.Create<IDapperCrudEngine,MotorGrabado>();Motor=(MotorGrabado)motor;
            Motor.Tabla=tabla;Motor.Fila.IdPlantilla=id;
            Fabrica.Setup(f=>f.ProviderBsd()).Returns("mysql");Fabrica.Setup(f=>f.GetAvailableAliases()).Returns(new[]{"DA"});
            Fabrica.Setup(f=>f.GetOpenConnectionAsync("DA")).ReturnsAsync(Conexion.Object);Repositorio=new(motor,Fabrica.Object);
        }
        public CriteriosBusquedaRadicados Criterios(string texto="00")=>new(){Plantilla=new(){IdPlantilla=_id,Tabla=_tabla,Direccion=DireccionPlantillaRadicacion.Entrante,Activa=true},TextoConsecutivo=texto,LimiteResultados=2};
    }

    public class MotorGrabado : DispatchProxy
    {
        public string Tabla="RAD_OTRA";public bool OmitirFecha,Fallo;public Exception? Causa;public Action? DespuesConsulta;
        public List<QueryOptions> Consultas=new();public List<object?> Transacciones=new();
        public SugerenciaDocumentalRadicado Fila=new(){IdDocumento=1,IdPlantilla=67,ConsecutivoRadicado="0001",CantidadIdentidades=1,CantidadReferencias=1,ReferenciasConcordantes=1};
        protected override object? Invoke(MethodInfo? metodo,object?[]? args)
        {
            if(metodo?.Name!="GetAllBeginTransAsync"||args is null)throw new InvalidOperationException("No se permite una operación de escritura ni otra sobrecarga.");
            var opciones=(QueryOptions)args[0]!;Consultas.Add(opciones);Transacciones.Add(args[2]);Assert.Equal(false,args[3]);
            var tipo=metodo.GetGenericArguments()[0];var tipoResultado=typeof(QueryResult<>).MakeGenericType(tipo);var resultado=Activator.CreateInstance(tipoResultado)!;
            tipoResultado.GetProperty("Success")!.SetValue(resultado,!Fallo);
            if(Fallo)tipoResultado.GetProperty("Cause",BindingFlags.NonPublic|BindingFlags.Instance)!.SetValue(resultado,Causa);
            else
            {
                object filas;
                if(tipo==typeof(SugerenciaDocumentalRadicado))filas=new[]{Fila};
                else
                {
                    var columnas=new List<(string,string)>();
                    columnas.AddRange(new[]{"id_Radicado","System_Plantilla_Radicado_id_Plantilla","Consecutivo_Rad","Asunto","Remitente_Cor","Fecha_Radicado"}.Where(c=>!OmitirFecha||c!="Fecha_Radicado").Select(c=>(Tabla,c)));
                    columnas.AddRange(new[]{"System_Plantilla_Radicado_id_Plantilla","id_Radicado_plantilla","Consecutivo_Rad","Nombre_plantilla_radicado"}.Select(c=>("ra_registro_general_radicacion",c)));
                    var array=Array.CreateInstance(tipo,columnas.Count);
                    for(var i=0;i<columnas.Count;i++){var item=Activator.CreateInstance(tipo,true)!;tipo.GetProperty("Tabla")!.SetValue(item,columnas[i].Item1);tipo.GetProperty("Columna")!.SetValue(item,columnas[i].Item2);array.SetValue(item,i);}filas=array;
                }
                tipoResultado.GetProperty("Data")!.SetValue(resultado,filas);
            }
            DespuesConsulta?.Invoke();return typeof(Task).GetMethod(nameof(Task.FromResult))!.MakeGenericMethod(tipoResultado).Invoke(null,new[]{resultado});
        }
    }
}
