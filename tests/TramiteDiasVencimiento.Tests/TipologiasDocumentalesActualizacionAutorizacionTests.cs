using System.Data;
using System.Security.Claims;
using MiApp.DTOs.DTOs.GestorDocumental.TipologiasDocumentales.Actualizacion;
using MiApp.Models.Models.GestorDocumental.TipologiasDocumentales.Actualizacion;
using MiApp.Repository.DataAccess;
using MiApp.Repository.Repositorio.GestorDocumental.TipologiasDocumentales.Actualizacion;
using MiApp.Services.Service.GestorDocumental.TipologiasDocumentales.Actualizacion;
using MiApp.Services.Service.Seguridad.Autorizacion.CurrentClaim;
using Microsoft.AspNetCore.Http;
using Moq;
using Xunit;

namespace TramiteDiasVencimiento.Tests;

public sealed class TipologiasDocumentalesActualizacionAutorizacionTests
{
    [Theory]
    [InlineData("WORKFLOW", "ra.documentos.cambiar-tipologia")]
    [InlineData("WORKFLOW", "gd.produccion.documentos.cambiar-tipologia")]
    [InlineData("RADICACION", "wf.documentos.cambiar-tipologia")]
    [InlineData("RADICACION", "gd.mig.update.tipologia")]
    [InlineData("WORKFLOW", "")]
    [InlineData("RADICACION", "")]
    public void Capacidad_de_otro_modulo_no_autoriza_ni_consulta_SQL(string contexto, string permiso)
    {
        var servicio = CrearServicio(contexto, permiso, out var contextos, out var documentos);
        var fallo = Assert.Throws<FalloActualizacionTipologiaException>(() => servicio.ResolverActorAutorizado(contexto));
        Assert.Equal("TIPDOC-UPD-ACCESS-DENIED", fallo.Codigo);
        contextos.VerifyNoOtherCalls();
        documentos.VerifyNoOtherCalls();
    }

    [Theory]
    [InlineData("WORKFLOW", "usuarioid", "0")]
    [InlineData("RADICACION", "usuarioid", "-1")]
    [InlineData("WORKFLOW", "IdUsuarioWorkflow", "")]
    [InlineData("RADICACION", "IdUsuarioRadicador", "0")]
    [InlineData("WORKFLOW", "defaulalias", "")]
    [InlineData("RADICACION", "defaulalias", "")]
    [InlineData("WORKFLOW", "defaulaliaswf", "")]
    public void Claim_requerido_ausente_o_no_positivo_no_usa_otro_usuario_o_alias(string contexto, string claim, string valor)
    {
        var servicio = CrearServicio(contexto, Permiso(contexto), out _, out _, claim, valor);
        var fallo = Assert.Throws<FalloActualizacionTipologiaException>(() => servicio.ResolverActorAutorizado(contexto));
        Assert.Equal("TIPDOC-UPD-ACCESS-DENIED", fallo.Codigo);
    }

    [Theory]
    [InlineData("WORKFLOW", 71, "WF-FIXTURE")]
    [InlineData("RADICACION", 81, null)]
    public void Actor_y_alias_salen_del_principal_y_conservan_identidades_distintas(string contexto, int modulo, string? aliasWf)
    {
        var servicio = CrearServicio(contexto, Permiso(contexto), out _, out _);
        var actor = servicio.ResolverActorAutorizado(contexto);
        Assert.Equal(93, actor.UsuarioGestionId);
        Assert.Equal(modulo, actor.UsuarioModuloId);
        Assert.Equal("DOC-FIXTURE", actor.AliasDocumental);
        Assert.Equal(aliasWf, actor.AliasWorkflow);
    }

    [Theory]
    [InlineData("WORKFLOW", "otro_gabinete", "RAD-SINTETICO", 12)]
    [InlineData("WORKFLOW", "gab_sintetico", "RAD-AJENO", 12)]
    [InlineData("WORKFLOW", "gab_sintetico", "RAD-SINTETICO", 99)]
    [InlineData("RADICACION", "otro_gabinete", "RAD-SINTETICO", null)]
    [InlineData("RADICACION", "gab_sintetico", "RAD-AJENO", null)]
    public async Task Hints_contradictorios_no_llegan_al_documento(string contexto, string gabinete, string radicado, int? ruta)
    {
        var servicio = CrearServicio(contexto, Permiso(contexto), out var contextos, out var documentos);
        var (doc, td) = Transaccion();
        var (wf, tw) = Transaccion();
        var canonico = Canonico(contexto);
        ConfigurarContexto(contextos, contexto, canonico);
        var fallo = await Assert.ThrowsAsync<FalloActualizacionTipologiaException>(() => servicio.AutorizarDocumentoAsync(new()
        {
            Contexto = contexto, NombreGabinete = gabinete, Radicado = radicado,
            IdTareaWf = contexto == "WORKFLOW" ? 177 : null, IdRutaWf = ruta, IdTipologiaDocumental = 45
        }, 123, doc, td, wf, tw, default));
        Assert.Equal("TIPDOC-UPD-CONTEXT-MISMATCH", fallo.Codigo);
        documentos.VerifyNoOtherCalls();
    }

    [Theory]
    [InlineData("WORKFLOW")]
    [InlineData("RADICACION")]
    public async Task Documento_se_resuelve_exclusivamente_por_contexto_canonico_y_transaccion_recibida(string contexto)
    {
        var servicio = CrearServicio(contexto, Permiso(contexto), out var contextos, out var documentos);
        var (doc, td) = Transaccion();
        var (wf, tw) = Transaccion();
        ConfigurarContexto(contextos, contexto, Canonico(contexto));
        var documento = new DocumentoInventarioTipologia { NombreGabinete = "gab_sintetico" };
        documentos.Setup(x => x.ResolverDocumentoInventarioAsync("gab_sintetico", 123, "RAD-SINTETICO", doc, td, It.IsAny<CancellationToken>())).ReturnsAsync(documento);
        var resultado = await servicio.AutorizarDocumentoAsync(new()
        {
            Contexto = contexto, NombreGabinete = "gab_sintetico", Radicado = contexto == "RADICACION" ? "RAD-SINTETICO" : null,
            IdTareaWf = contexto == "WORKFLOW" ? 177 : null, IdTipologiaDocumental = 45
        }, 123, doc, td, wf, tw, default);
        Assert.Same(documento, resultado.Documento);
        Assert.Equal(contexto, resultado.Contexto.Contexto);
        documentos.VerifyAll();
    }

    [Fact]
    public async Task Referencias_WF_en_RA_no_disparan_resolucion_Workflow()
    {
        var servicio = CrearServicio("RADICACION", Permiso("RADICACION"), out var contextos, out var documentos);
        var (doc, tx) = Transaccion();
        var fallo = await Assert.ThrowsAsync<FalloActualizacionTipologiaException>(() => servicio.AutorizarDocumentoAsync(new()
        {
            Contexto = "RADICACION", NombreGabinete = "gab_sintetico", Radicado = "RAD-SINTETICO", IdTareaWf = 177
        }, 123, doc, tx, null, null, default));
        Assert.Equal("TIPDOC-UPD-REQUEST-INVALID", fallo.Codigo);
        contextos.VerifyNoOtherCalls();
        documentos.VerifyNoOtherCalls();
    }

    [Fact]
    public async Task Error_de_contexto_no_se_convierte_en_un_documento_autorizado()
    {
        var servicio = CrearServicio("RADICACION", Permiso("RADICACION"), out var contextos, out var documentos);
        var causa = new InvalidOperationException("Detalle privado sintético");
        contextos.Setup(x => x.ResolverContextoRadicacionAsync(It.IsAny<ActorActualizacionTipologia>(), It.IsAny<string>(), It.IsAny<string?>(), It.IsAny<IDbConnection>(), It.IsAny<IDbTransaction>(), It.IsAny<CancellationToken>())).ThrowsAsync(causa);
        var (doc, tx) = Transaccion();
        var fallo = await Assert.ThrowsAsync<FalloActualizacionTipologiaException>(() => servicio.AutorizarDocumentoAsync(new()
        { Contexto = "RADICACION", NombreGabinete = "gab_sintetico", Radicado = "RAD-SINTETICO" }, 123, doc, tx, null, null, default));
        Assert.Same(causa, fallo.InnerException);
        Assert.Equal("TIPDOC-UPD-RESTRICTION-CHECK-FAILED", fallo.Codigo);
        documentos.VerifyNoOtherCalls();
    }

    [Theory]
    [InlineData(false, 71, 0, true)]
    [InlineData(true, 71, 0, true)]
    [InlineData(true, null, 71, true)]
    [InlineData(false, 71, 71, true)]
    [InlineData(true, 71, 72, false)]
    [InlineData(false, 72, 0, false)]
    [InlineData(false, null, 0, false)]
    [InlineData(true, 0, 72, false)]
    [InlineData(true, 71, null, false)]
    public async Task Workflow_acepta_ambas_selecciones_solo_para_propietario_efectivo_coherente(bool seleccionada, int? directo, int? flujo, bool permitido)
    {
        var escenario = new EscenarioWorkflow(seleccionada, directo, flujo);
        var operacion = escenario.ResolverAsync();
        if (permitido)
        {
            var resultado = await operacion;
            Assert.Equal(177, resultado.IdTareaWorkflow);
            Assert.Equal(12, resultado.IdRutaWorkflow);
            Assert.Equal(3, resultado.IdTramite);
            Assert.True(resultado.EsEntrante);
            var consultaTarea = Assert.Single(escenario.Consultas, x => x.TableName == "estados_tarea_workflow e");
            Assert.DoesNotContain(consultaTarea.RawConditions, x => x.Contains("FECHA_SELECCION", StringComparison.OrdinalIgnoreCase));
        }
        else Assert.Equal("TIPDOC-UPD-ACCESS-DENIED", (await Assert.ThrowsAsync<FalloActualizacionTipologiaException>(() => operacion)).Codigo);
    }

    [Theory]
    [InlineData("estado")]
    [InlineData("actividad")]
    [InlineData("ruta")]
    [InlineData("fin")]
    [InlineData("radicacion")]
    public async Task Estado_operativo_o_actividad_incompatible_no_autoriza(string alteracion)
    {
        var escenario = new EscenarioWorkflow(false, 71, 0) { Alteracion = alteracion };
        var fallo = await Assert.ThrowsAsync<FalloActualizacionTipologiaException>(() => escenario.ResolverAsync());
        Assert.Equal("TIPDOC-UPD-ACCESS-DENIED", fallo.Codigo);
    }

    [Theory]
    [InlineData("campo")]
    [InlineData("nombre-ruta")]
    [InlineData("Data-null")]
    [InlineData("motor")]
    public async Task Configuracion_dinamica_invalida_o_lectura_indeterminada_no_se_interpreta_como_acceso(string alteracion)
    {
        var escenario = new EscenarioWorkflow(false, 71, 0) { Alteracion = alteracion };
        var fallo = await Assert.ThrowsAsync<FalloActualizacionTipologiaException>(() => escenario.ResolverAsync());
        Assert.Equal(alteracion == "Data-null" ? "TIPDOC-UPD-RESTRICTION-CHECK-FAILED" : "TIPDOC-UPD-CONFIGURATION-INVALID", fallo.Codigo);
        Assert.DoesNotContain(escenario.Consultas, x => x.TableName.StartsWith("DAT_ADIC_TAR"));
    }

    [Theory]
    [InlineData("enlase-conocido", true, null)]
    [InlineData("modulo-no-operativo", false, "TIPDOC-UPD-ACCESS-DENIED")]
    [InlineData("enlase-desconocido", false, "TIPDOC-UPD-CONFIGURATION-INVALID")]
    public async Task Enlase_respeta_estado_modulo_conocido_sin_convertir_valores_desconocidos_en_permiso(string alteracion, bool permitido, string? codigo)
    {
        var escenario = new EscenarioWorkflow(true, 71, 0) { Alteracion = alteracion };
        if (permitido) Assert.Equal(177, (await escenario.ResolverAsync()).IdTareaWorkflow);
        else Assert.Equal(codigo, (await Assert.ThrowsAsync<FalloActualizacionTipologiaException>(() => escenario.ResolverAsync())).Codigo);
    }

    private static ContextoAutorizadoTipologia Canonico(string contexto) => new()
    {
        Contexto = contexto, NombreGabinete = "gab_sintetico", Radicado = "RAD-SINTETICO", IdTramite = 3, EsEntrante = true,
        IdTareaWorkflow = contexto == "WORKFLOW" ? 177 : null, IdRutaWorkflow = contexto == "WORKFLOW" ? 12 : null
    };

    private static void ConfigurarContexto(Mock<IContextoActualizacionTipologiaRepository> contexto, string modulo, ContextoAutorizadoTipologia resultado)
    {
        if (modulo == "WORKFLOW") contexto.Setup(x => x.ResolverContextoWorkflowAsync(It.IsAny<ActorActualizacionTipologia>(), 177, It.IsAny<IDbConnection>(), It.IsAny<IDbTransaction>(), It.IsAny<IDbConnection>(), It.IsAny<IDbTransaction>(), It.IsAny<CancellationToken>())).ReturnsAsync(resultado);
        else contexto.Setup(x => x.ResolverContextoRadicacionAsync(It.IsAny<ActorActualizacionTipologia>(), It.IsAny<string>(), It.IsAny<string?>(), It.IsAny<IDbConnection>(), It.IsAny<IDbTransaction>(), It.IsAny<CancellationToken>())).ReturnsAsync(resultado);
    }

    private static string Permiso(string contexto) => contexto == "WORKFLOW" ? "wf.documentos.cambiar-tipologia" : "ra.documentos.cambiar-tipologia";

    internal static CurrentUserService Usuario(string permiso, string? claim = null, string? valor = null)
    {
        var claims = new Dictionary<string, string> { ["usuarioid"] = "93", ["IdUsuarioWorkflow"] = "71", ["IdUsuarioRadicador"] = "81", ["defaulalias"] = "DOC-FIXTURE", ["defaulaliaswf"] = "WF-FIXTURE" };
        if (claim is not null) claims[claim] = valor!;
        var identidad = new ClaimsIdentity(claims.Select(x => new Claim(x.Key, x.Value)).Append(new Claim("perm", permiso)), "fixture");
        return new(new HttpContextAccessor { HttpContext = new DefaultHttpContext { User = new ClaimsPrincipal(identidad) } });
    }

    private static AutorizacionActualizacionTipologiaService CrearServicio(string contexto, string permiso,
        out Mock<IContextoActualizacionTipologiaRepository> contextos, out Mock<IDocumentoInventarioTipologiaRepository> documentos,
        string? claim = null, string? valor = null)
    {
        contextos = new(MockBehavior.Strict);
        documentos = new(MockBehavior.Strict);
        return new(Usuario(permiso, claim, valor), contextos.Object, documentos.Object);
    }

    private static (IDbConnection, IDbTransaction) Transaccion()
    {
        var conexion = new Mock<IDbConnection>(MockBehavior.Strict);
        conexion.SetupGet(x => x.State).Returns(ConnectionState.Open);
        var transaccion = new Mock<IDbTransaction>(MockBehavior.Strict);
        transaccion.SetupGet(x => x.Connection).Returns(conexion.Object);
        return (conexion.Object, transaccion.Object);
    }

    private sealed class EscenarioWorkflow
    {
        private readonly bool _seleccionada;
        private readonly int? _directo;
        private readonly int? _flujo;
        private readonly Mock<IDapperCrudEngine> _motor = new(MockBehavior.Strict);
        private readonly (IDbConnection Conexion, IDbTransaction Transaccion) _doc = Transaccion();
        private readonly (IDbConnection Conexion, IDbTransaction Transaccion) _wf = Transaccion();
        public string? Alteracion { get; init; }
        public List<QueryOptions> Consultas { get; } = [];

        public EscenarioWorkflow(bool seleccionada, int? directo, int? flujo)
        {
            _seleccionada = seleccionada; _directo = directo; _flujo = flujo;
            _motor.Setup(x => x.GetAllBeginTransAsync<TablaContextoTipologiaRow>(It.IsAny<QueryOptions>(), It.IsAny<IDbConnection>(), It.IsAny<IDbTransaction>(), false))
                .Returns((QueryOptions consulta, IDbConnection conexion, IDbTransaction transaccion, bool bloquear) =>
                {
                    var tablas = consulta.RawParameters.Values.Cast<string>().ToArray();
                    var esperada = tablas.Contains("remit_dest_interno") ? _doc : _wf;
                    Assert.Same(esperada.Conexion, conexion); Assert.Same(esperada.Transaccion, transaccion);
                    Assert.False(bloquear); Assert.Equal(QueryLockMode.None, consulta.LockMode); Consultas.Add(consulta);
                    return Task.FromResult(new QueryResult<TablaContextoTipologiaRow>
                    {
                        Success = true, Data = Alteracion == "Data-null" ? null! : tablas.Select(x => new TablaContextoTipologiaRow { Nombre = x, Motor = Alteracion == "motor" ? "MyISAM" : "InnoDB" }).ToArray()
                    });
                });
            Configurar<RelacionActorTipologiaRow>(_ => [new() { IdGestion = 93, IdWorkflow = 71, IdRadicador = 81 }], documental: true);
            Configurar<IdentidadWorkflowTipologiaRow>(_ => [new() { IdUsuario = 71, IdGrupo = 7, IdRuta = 12, IdActividad = 21, EstadoGrupo = 1, EstadoRuta = 1, NombreRuta = Alteracion == "nombre-ruta" ? "ruta;libre" : "RutaSintetica" }]);
            Configurar<TareaWorkflowTipologiaRow>(q => q.TableName == "inicio_tareas_workflow"
                ? [new() { IdTarea = 177, IdRuta = 12 }]
                : [new() { IdEstado = 2, IdTarea = 177, IdRuta = Alteracion == "ruta" ? 99 : 12, IdActividad = Alteracion == "actividad" ? 99 : 21,
                    IdUsuarioDirecto = _directo, IdUsuarioFlujo = _flujo, Estado = Alteracion == "estado" ? 1 : 0,
                    EstadoActividadRadicacion = Alteracion == "radicacion" ? 1 : 0, FechaFin = Alteracion == "fin" ? DateTime.Today : null,
                    FechaSeleccion = _seleccionada ? DateTime.Today : null, TipoActividad = Alteracion is "enlase-conocido" or "enlase-desconocido" ? "ENLASE" : "ACTIVIDAD" }]);
            Configurar<CampoTramiteTipologiaRow>(_ => [new() { Nombre = Alteracion == "campo" ? "tipo;libre" : "TRAMITE" }]);
            Configurar<DatosTareaTipologiaRow>(_ => [new() { Radicado = "RAD-SINTETICO", IdGabinete = 7,
                EstadoModuloRadicado = Alteracion == "enlase-desconocido" ? 7 : Alteracion is "enlase-conocido" or "modulo-no-operativo" ? 1 : 0, NombreTramite = "Tramite" }]);
            Configurar<GabineteRegistradoTipologiaRow>(_ => [new() { Id = 7, Nombre = "gab_sintetico" }]);
            Configurar<TramiteContextoTipologiaRow>(_ => [new() { IdTramite = 3, Direccion = 1 }], documental: true);
        }

        private void Configurar<T>(Func<QueryOptions, T[]> filas, bool documental = false) where T : class
        {
            _motor.Setup(x => x.GetAllBeginTransAsync<T>(It.IsAny<QueryOptions>(), It.IsAny<IDbConnection>(), It.IsAny<IDbTransaction>(), true))
                .Returns((QueryOptions consulta, IDbConnection conexion, IDbTransaction transaccion, bool bloquear) =>
                {
                    var esperada = documental ? _doc : _wf;
                    Assert.Same(esperada.Conexion, conexion);
                    Assert.Same(esperada.Transaccion, transaccion);
                    Assert.True(bloquear);
                    Assert.Equal(QueryLockMode.ForUpdate, consulta.LockMode);
                    Consultas.Add(consulta);
                    return Task.FromResult(new QueryResult<T> { Success = true, Data = Alteracion == "Data-null" ? null! : filas(consulta) });
                });
        }

        public Task<ContextoAutorizadoTipologia> ResolverAsync() => new ContextoActualizacionTipologiaRepository(_motor.Object).ResolverContextoWorkflowAsync(
            new() { Contexto = "WORKFLOW", UsuarioGestionId = 93, UsuarioModuloId = 71, AliasDocumental = "DOC-FIXTURE", AliasWorkflow = "WF-FIXTURE" },
            177, _doc.Conexion, _doc.Transaccion, _wf.Conexion, _wf.Transaccion, default);
    }
}
