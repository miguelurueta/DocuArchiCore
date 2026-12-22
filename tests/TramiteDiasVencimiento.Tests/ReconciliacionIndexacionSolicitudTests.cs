using System.Security.Claims;
using System.Text.Json;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Logging.Abstractions;
using Microsoft.Extensions.Options;
using MiApp.DTOs.DTOs.GestionCorrespondencia.GestionSolicitud.AgentContext;
using MiApp.Models.Models.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud;
using MiApp.Models.Models.GestionCorrespondencia.GestionSolicitud.AgentContext;
using MiApp.Repository.Repositorio.GestionCorrespondencia.GestionSolicitud.AgentContext;
using MiApp.Services.Service.GestionCorrespondencia.GestionSolicitud.AgentContext.Indexing;
using Moq;
using Xunit;

namespace TramiteDiasVencimiento.Tests;

public sealed class ReconciliacionIndexacionSolicitudTests
{
    [Fact]
    public async Task Sin_pendientes_no_consulta_actores_ni_inicia_indexacion()
    {
        var f = new Escenario();
        f.Trabajos.Setup(r => r.ReservarSiguienteAsync(It.IsAny<StorageProcessingScope>(), It.IsAny<string>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync((SolicitudTrabajoIndexacion?)null);
        Assert.Equal(0, await f.Servicio.ReconciliarPendientesAsync("DA"));
        f.Actores.VerifyNoOtherCalls(); f.Indexador.VerifyNoOtherCalls();
    }

    [Theory]
    [InlineData(false, "DA")]
    [InlineData(true, "AJENA")]
    public async Task Deshabilitado_o_alias_no_configurado_no_admite_trabajo(bool habilitado, string alias)
    {
        var f = new Escenario(); f.Opciones.Enabled = habilitado;
        Assert.Equal(0, await f.Servicio.ReconciliarPendientesAsync(alias));
        f.Trabajos.VerifyNoOtherCalls(); f.Actores.VerifyNoOtherCalls();
    }

    [Fact]
    public async Task Una_lectura_HTTP_no_puede_ejecutar_el_reconciliador()
    {
        var f = new Escenario(); var original = new DefaultHttpContext(); f.Http.HttpContext = original;
        var error = await Assert.ThrowsAsync<StorageProcessingException>(() => f.Servicio.ReconciliarPendientesAsync("DA"));
        Assert.Equal("SOLICITUD_INDEXACION_SOLO_SEGUNDO_PLANO", error.Code);
        Assert.Same(original, f.Http.HttpContext);
        f.Trabajos.VerifyNoOtherCalls();
    }

    [Theory]
    [InlineData("RADICACION", false)]
    [InlineData("WORKFLOW", false)]
    [InlineData("GESTION_RESPUESTA", true)]
    public async Task Reconstituye_identidad_actual_y_conserva_reserva_sin_token_retenido(string origen, bool respuesta)
    {
        var f = new Escenario(); f.Datos = CrearDatos(origen, respuesta);
        ClaimsPrincipal? recibido = null; SolicitudDocumentalContextRequestDto? entrada = null; SolicitudLeaseIndexacion? lease = null;
        f.Indexador.Setup(i => i.ReconciliarContextoSolicitudAsync(It.IsAny<SolicitudDocumentalContextRequestDto>(), It.IsAny<ClaimsPrincipal>(),
            It.IsAny<string>(), It.IsAny<string>(), It.IsAny<SolicitudLeaseIndexacion>(), It.IsAny<CancellationToken>()))
            .Callback((SolicitudDocumentalContextRequestDto e, ClaimsPrincipal a, string evento, string requestId, SolicitudLeaseIndexacion l, CancellationToken _) =>
            { entrada = e; recibido = a; lease = l; Assert.Same(a, f.Http.HttpContext!.User); Assert.Equal(evento, requestId); })
            .ReturnsAsync(new SolicitudContextoFila { ContextVersion = 2 });
        Assert.Equal(1, await f.Servicio.ReconciliarPendientesAsync("DA"));
        Assert.Equal("solicitud-worker", recibido!.Identity!.AuthenticationType);
        Assert.Equal("LOGIN_ACTUAL", recibido.FindFirst("login")!.Value);
        Assert.Equal("da", recibido.FindFirst("defaulalias")!.Value);
        Assert.Equal("WF_CONFIGURADO", recibido.FindFirst("defaulaliaswf")!.Value);
        Assert.Equal("30", recibido.FindFirst("IdUsuarioRadicador")!.Value);
        Assert.Equal(origen, entrada!.ResolutionSource);
        Assert.Equal("2300466700003", entrada.Radicado);
        Assert.Equal(respuesta ? 586L : null, entrada.IdRespuestaRadicado);
        Assert.Equal(55, lease!.EventoId); Assert.Equal(3, lease.Ciclo); Assert.Equal("reserva-vigente", lease.Propietario);
        Assert.Null(f.Http.HttpContext);
        f.Trabajos.Verify(t => t.RegistrarFalloAsync(It.IsAny<StorageProcessingScope>(), It.IsAny<SolicitudTrabajoIndexacion>(), It.IsAny<bool>(), It.IsAny<CancellationToken>()), Times.Never);
        Assert.DoesNotContain(recibido.Claims, c => c.Type is "token" or "password" or "Authorization");
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public async Task Cuenta_ausente_o_revocada_invalida_seguimiento_sin_invocar_indexador(bool ausente)
    {
        var f = new Escenario();
        f.Actores.Setup(a => a.ConsultarActorVigenteAsync(It.IsAny<StorageProcessingScope>(), It.IsAny<SolicitudSeguimientoIndexacion>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(ausente ? null : new SolicitudActorIndexacion { Login = "inactivo", CuentaVigente = false });
        Assert.Equal(1, await f.Servicio.ReconciliarPendientesAsync("DA"));
        f.Trabajos.Verify(t => t.RegistrarFalloAsync(It.Is<StorageProcessingScope>(s => s.ScopeKey == "scope433"), It.IsAny<SolicitudTrabajoIndexacion>(), true, It.IsAny<CancellationToken>()), Times.Once);
        f.Indexador.VerifyNoOtherCalls(); Assert.Null(f.Http.HttpContext);
    }

    [Fact]
    public async Task Permiso_actual_revocado_no_se_reconstruye_desde_la_admision()
    {
        var f = new Escenario(); f.Datos = CrearDatos("GESTION_RESPUESTA", true);
        f.Actores.Setup(a => a.ConsultarActorVigenteAsync(It.IsAny<StorageProcessingScope>(), It.IsAny<SolicitudSeguimientoIndexacion>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(new SolicitudActorIndexacion { Login = "actual", CuentaVigente = true, PermiteGestionRespuesta = false });
        f.Indexador.Setup(i => i.ReconciliarContextoSolicitudAsync(It.IsAny<SolicitudDocumentalContextRequestDto>(), It.IsAny<ClaimsPrincipal>(), It.IsAny<string>(), It.IsAny<string>(),
            It.IsAny<SolicitudLeaseIndexacion>(), It.IsAny<CancellationToken>()))
            .Callback((SolicitudDocumentalContextRequestDto _, ClaimsPrincipal a, string _, string _, SolicitudLeaseIndexacion _, CancellationToken _) =>
                Assert.DoesNotContain(a.Claims, c => c.Type == "perm"))
            .ThrowsAsync(new StorageProcessingException("SOL_CTX_FORBIDDEN"));
        await f.Servicio.ReconciliarPendientesAsync("DA");
        f.Trabajos.Verify(t => t.RegistrarFalloAsync(It.IsAny<StorageProcessingScope>(), It.IsAny<SolicitudTrabajoIndexacion>(), true, It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task Fallo_de_consulta_con_causa_no_se_confunde_con_revocacion_o_vacio()
    {
        var f = new Escenario();
        f.Actores.Setup(a => a.ConsultarActorVigenteAsync(It.IsAny<StorageProcessingScope>(), It.IsAny<SolicitudSeguimientoIndexacion>(), It.IsAny<CancellationToken>()))
            .ThrowsAsync(new StorageProcessingException("SOLICITUD_INDEXACION_ACTOR_CONSULTA_FALLIDA", new TimeoutException("CANARY password=privado")));
        await f.Servicio.ReconciliarPendientesAsync("DA");
        f.Trabajos.Verify(t => t.RegistrarFalloAsync(It.IsAny<StorageProcessingScope>(), It.IsAny<SolicitudTrabajoIndexacion>(), false, It.IsAny<CancellationToken>()), Times.Once);
        f.Indexador.VerifyNoOtherCalls(); Assert.Null(f.Http.HttpContext);
    }

    [Fact]
    public async Task Cancelacion_despues_de_reservar_no_cuenta_fallo_y_deja_lease_recuperable()
    {
        var f = new Escenario(); using var cancelacion = new CancellationTokenSource();
        f.Indexador.Setup(i => i.ReconciliarContextoSolicitudAsync(It.IsAny<SolicitudDocumentalContextRequestDto>(), It.IsAny<ClaimsPrincipal>(), It.IsAny<string>(), It.IsAny<string>(),
            It.IsAny<SolicitudLeaseIndexacion>(), It.IsAny<CancellationToken>()))
            .Returns(() => { cancelacion.Cancel(); return Task.FromCanceled<SolicitudContextoFila>(cancelacion.Token); });
        await Assert.ThrowsAnyAsync<OperationCanceledException>(() => f.Servicio.ReconciliarPendientesAsync("DA", cancelacion.Token));
        f.Trabajos.Verify(t => t.RegistrarFalloAsync(It.IsAny<StorageProcessingScope>(), It.IsAny<SolicitudTrabajoIndexacion>(), It.IsAny<bool>(), It.IsAny<CancellationToken>()), Times.Never);
        Assert.Null(f.Http.HttpContext);
    }

    [Fact]
    public async Task Ciclo_acota_trabajos_y_revalida_actor_en_cada_reserva()
    {
        var f = new Escenario(); var id = 0;
        f.Trabajos.Setup(t => t.ReservarSiguienteAsync(It.IsAny<StorageProcessingScope>(), It.IsAny<string>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(() => new SolicitudTrabajoIndexacion { Evento = new() { Id = ++id, LeaseOwner = "reserva" + id },
                IdentidadResuelta = "contexto", Seguimiento = f.Datos, Ciclo = 1 });
        Assert.Equal(5, await f.Servicio.ReconciliarPendientesAsync("DA"));
        f.Actores.Verify(a => a.ConsultarActorVigenteAsync(It.IsAny<StorageProcessingScope>(), It.IsAny<SolicitudSeguimientoIndexacion>(), It.IsAny<CancellationToken>()), Times.Exactly(5));
        Assert.Equal(5, id); Assert.Null(f.Http.HttpContext);
    }

    [Fact]
    public void Sobre_de_proyeccion_sin_seguimiento_conserva_JSON_historico_y_lease_no_se_serializa()
    {
        var basico = new SolicitudContextoProyeccion { IdentidadResuelta = "contexto", EventoOrigen = "evento" };
        var json = JsonSerializer.Serialize(basico);
        Assert.DoesNotContain("Seguimiento", json);
        var conLease = new SolicitudContextoProyeccion { IdentidadResuelta = "contexto", EventoOrigen = "evento",
            Seguimiento = CrearDatos(), ReservaSeguimiento = new() { EventoId = 55, Ciclo = 3, Propietario = "CANARY_LEASE" } };
        var actual = JsonSerializer.Serialize(conLease);
        Assert.DoesNotContain("CANARY", actual); Assert.DoesNotContain("ReservaSeguimiento", actual);
        using var documento = JsonDocument.Parse(actual);
        Assert.Equal(136, documento.RootElement.GetProperty("Seguimiento").GetProperty("UsuarioGestion").GetInt32());
    }

    private static SolicitudSeguimientoIndexacion CrearDatos(string origen = "WORKFLOW", bool respuesta = false) => new()
    {
        UsuarioGestion = 136, UsuarioDocumental = 6, Empresa = 1, Modulo = 2, Origen = origen,
        Radicado = "2300466700003", RutaWorkflow = origen == "WORKFLOW" ? 9 : null,
        TareaWorkflow = origen == "WORKFLOW" ? 832 : null, RespuestaRadicado = respuesta ? 586 : null
    };

    private sealed class Escenario
    {
        public readonly Mock<ISeguimientoIndexacionSolicitudRepository> Trabajos = new();
        public readonly Mock<IActorIndexacionSolicitudRepository> Actores = new();
        public readonly Mock<ISolicitudDocumentalContextIndexingService> Indexador = new();
        public readonly IHttpContextAccessor Http = new HttpContextAccessor();
        public readonly StorageProcessingOptions Opciones = new() { Enabled = true, BaseScopes = new(StringComparer.OrdinalIgnoreCase) { ["DA"] = "scope433" } };
        public SolicitudSeguimientoIndexacion Datos = CrearDatos();
        public ReconciliacionIndexacionSolicitudService Servicio { get; }
        public Escenario()
        {
            var reservas = 0;
            Trabajos.Setup(t => t.ReservarSiguienteAsync(It.IsAny<StorageProcessingScope>(), It.IsAny<string>(), It.IsAny<CancellationToken>()))
                .ReturnsAsync(() => ++reservas == 1 ? new SolicitudTrabajoIndexacion { Evento = new() { Id = 55, LeaseOwner = "reserva-vigente" },
                    IdentidadResuelta = "contexto433", Seguimiento = Datos, Ciclo = 3 } : null);
            Trabajos.Setup(t => t.RegistrarFalloAsync(It.IsAny<StorageProcessingScope>(), It.IsAny<SolicitudTrabajoIndexacion>(), It.IsAny<bool>(), It.IsAny<CancellationToken>())).ReturnsAsync(true);
            Actores.Setup(a => a.ConsultarActorVigenteAsync(It.IsAny<StorageProcessingScope>(), It.IsAny<SolicitudSeguimientoIndexacion>(), It.IsAny<CancellationToken>()))
                .ReturnsAsync(new SolicitudActorIndexacion { Login = "LOGIN_ACTUAL", AliasWorkflow = "WF_CONFIGURADO", Radicador = 30,
                    CuentaVigente = true, PermiteGestionRespuesta = true });
            Indexador.Setup(i => i.ReconciliarContextoSolicitudAsync(It.IsAny<SolicitudDocumentalContextRequestDto>(), It.IsAny<ClaimsPrincipal>(), It.IsAny<string>(), It.IsAny<string>(),
                It.IsAny<SolicitudLeaseIndexacion>(), It.IsAny<CancellationToken>())).ReturnsAsync(new SolicitudContextoFila { ContextVersion = 2 });
            Servicio = new(Trabajos.Object, Actores.Object, Indexador.Object, Options.Create(Opciones), Http, NullLogger<ReconciliacionIndexacionSolicitudService>.Instance);
        }
    }
}
