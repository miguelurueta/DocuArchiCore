using System.Text.Json;
using MiApp.DTOs.DTOs.GestorDocumental.TipologiasDocumentales.Actualizacion;
using MiApp.Models.Models.GestorDocumental.TipologiasDocumentales.Actualizacion;
using MiApp.Services.Service.GestorDocumental.TipologiasDocumentales.Actualizacion;
using Moq;
using Xunit;

namespace TramiteDiasVencimiento.Tests;

public sealed class TipologiasDocumentalesActualizacionCoordinacionTests
{
    [Fact]
    public async Task Orden_preserva_auditoria_antes_de_xml_y_xml_antes_de_commit_y_bloqueos_hasta_comprobacion()
    {
        var caso = new Caso();
        var resultado = await caso.EjecutarAsync();
        Assert.True(resultado.CambioAplicado);
        Assert.Equal(2, resultado.Clasificacion.IdTipologiaDocumental);
        Antes(caso, "rollback1", "abrir-xml"); Antes(caso, "cerrar1", "abrir-xml");
        Antes(caso, "abrir-xml", "abrir2"); Antes(caso, "preparar", "escribir");
        Antes(caso, "auditoria", "reemplazar"); Antes(caso, "reemplazar", "commit2");
        Antes(caso, "cerrar2", "comprobar"); Antes(caso, "comprobar", "xml-Confirmada");
        Antes(caso, "finalizar-Confirmada", "cerrar-comprobacion"); Antes(caso, "cerrar-comprobacion", "liberar-xml");
        Assert.Equal(2, caso.Aperturas);
    }

    [Fact]
    public async Task Ausencia_legitima_de_expediente_no_abre_registro_xml_y_confirma_sql()
    {
        var caso = new Caso(xml: false);
        Assert.True((await caso.EjecutarAsync()).CambioAplicado);
        Assert.DoesNotContain("abrir-xml", caso.Eventos);
        Assert.Contains("commit2", caso.Eventos);
        Assert.Contains("comprobar", caso.Eventos);
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public async Task No_op_comprueba_todo_sin_commit_ni_auditoria_ficticia(bool xml)
    {
        var caso = new Caso(xml, sinCambio: true);
        var resultado = await caso.EjecutarAsync();
        Assert.False(resultado.CambioAplicado);
        Assert.Equal(2, caso.Aperturas);
        Assert.Contains("escribir", caso.Eventos);
        Assert.DoesNotContain("commit2", caso.Eventos);
        Assert.DoesNotContain("auditoria", caso.Eventos);
        Assert.DoesNotContain("reemplazar", caso.Eventos);
        if (xml) Assert.Contains("finalizar-NoConfirmada", caso.Eventos);
    }

    [Theory]
    [InlineData("TIPDOC-UPD-ACCESS-DENIED")]
    [InlineData("TIPDOC-UPD-DOCUMENT-SIGNED")]
    [InlineData("TIPDOC-UPD-TYPOLOGY-REQUIRED")]
    public async Task Restriccion_revalidada_bajo_archivos_conserva_codigo_y_no_escribe(string codigo)
    {
        var causa = new FalloActualizacionTipologiaException(codigo, "restrictions", "ComprobarDocumentoSinFirmas", codigoTecnico: "1064");
        var caso = new Caso { FalloRevalidacion = causa };
        var error = await Assert.ThrowsAsync<FalloActualizacionTipologiaException>(() => caso.EjecutarAsync());
        Assert.Equal(codigo, error.Codigo);
        Assert.True(ContieneCausa(error, causa));
        Assert.DoesNotContain("preparar", caso.Eventos);
        Assert.DoesNotContain("escribir", caso.Eventos);
        Assert.Contains("liberar-xml", caso.Eventos);
    }

    [Fact]
    public async Task Cambio_de_asociaciones_rechaza_antes_de_preparar_o_escribir()
    {
        var caso = new Caso { CambiarAsociaciones = true };
        var error = await Assert.ThrowsAsync<FalloActualizacionTipologiaException>(() => caso.EjecutarAsync());
        Assert.Equal("TIPDOC-UPD-CONCURRENT-CHANGE", error.Codigo);
        Assert.DoesNotContain("preparar", caso.Eventos);
        Assert.Contains("rollback2", caso.Eventos);
    }

    [Fact]
    public async Task Pendiente_previo_impide_abrir_trabajo_definitivo()
    {
        var caso = new Caso { PendientePrevio = true };
        var error = await Assert.ThrowsAsync<FalloActualizacionTipologiaException>(() => caso.EjecutarAsync());
        Assert.Equal("TIPDOC-UPD-RECOVERY-PENDING", error.Codigo);
        Assert.Equal(1, caso.Aperturas);
        Assert.DoesNotContain("escribir", caso.Eventos);
    }

    [Fact]
    public async Task Reemplazo_parcial_fallido_espera_rollback_y_comprobacion_antes_de_restaurar()
    {
        var caso = new Caso { FalloReemplazo = new IOException("causa privada"), EstadoPrueba = EstadoConfirmacionSqlTipologia.NoConfirmada };
        var error = await Assert.ThrowsAsync<FalloActualizacionTipologiaException>(() => caso.EjecutarAsync());
        Assert.Equal("TIPDOC-UPD-PERSISTENCE-FAILED", error.Codigo);
        Assert.True(ContieneCausa(error, caso.FalloReemplazo));
        Antes(caso, "rollback2", "comprobar"); Antes(caso, "comprobar", "xml-NoConfirmada");
        Assert.DoesNotContain("commit2", caso.Eventos);
    }

    [Fact]
    public async Task Commit_con_respuesta_perdida_y_auditoria_confirmada_completa_sin_restaurar()
    {
        var causa = new TimeoutException("password=ficticio C:\\privado\\archivo.xml");
        var caso = new Caso { FalloCommit = causa };
        var resultado = await caso.EjecutarAsync();
        Assert.True(resultado.CambioAplicado);
        Assert.Same(causa, resultado.IncidenciaResuelta);
        Assert.DoesNotContain("rollback2", caso.Eventos);
        Assert.DoesNotContain("xml-NoConfirmada", caso.Eventos);
        Assert.DoesNotContain("privado", JsonSerializer.Serialize(resultado));
    }

    [Fact]
    public async Task Commit_fallido_con_auditoria_ausente_y_estado_anterior_restaurado_no_devuelve_exito()
    {
        var caso = new Caso { FalloCommit = new TimeoutException(), EstadoPrueba = EstadoConfirmacionSqlTipologia.NoConfirmada };
        var error = await Assert.ThrowsAsync<FalloActualizacionTipologiaException>(() => caso.EjecutarAsync());
        Assert.Equal("TIPDOC-UPD-PERSISTENCE-FAILED", error.Codigo);
        Assert.Contains("xml-NoConfirmada", caso.Eventos);
        Assert.DoesNotContain("rollback2", caso.Eventos);
    }

    [Fact]
    public async Task Commit_incierto_conserva_pendiente_y_no_toca_xml()
    {
        var caso = new Caso { FalloCommit = new TimeoutException(), EstadoPrueba = EstadoConfirmacionSqlTipologia.Indeterminada };
        var error = await Assert.ThrowsAsync<FalloActualizacionTipologiaException>(() => caso.EjecutarAsync());
        Assert.Equal("TIPDOC-UPD-RECOVERY-PENDING", error.Codigo);
        Assert.DoesNotContain(caso.Eventos, x => x.StartsWith("xml-") || x.StartsWith("finalizar-"));
    }

    [Fact]
    public async Task Fallo_secundario_de_rollback_se_conserva_aunque_lectura_nueva_acredite_reversion()
    {
        var primaria = new IOException("primaria");
        var secundaria = new IOException("rollback");
        var caso = new Caso { FalloReemplazo = primaria, FalloRollback = secundaria, EstadoPrueba = EstadoConfirmacionSqlTipologia.NoConfirmada };
        var error = await Assert.ThrowsAsync<FalloActualizacionTipologiaException>(() => caso.EjecutarAsync());
        Assert.True(ContieneCausa(error, primaria));
        Assert.Contains(secundaria, error.FallosSecundarios);
        Assert.Contains("xml-NoConfirmada", caso.Eventos);
    }

    [Fact]
    public async Task Estado_sql_ajeno_o_base_inaccesible_no_autorizan_restauracion()
    {
        var caso = new Caso { FalloReemplazo = new IOException("primaria"), FalloComprobacion = new IOException("base inaccesible") };
        var error = await Assert.ThrowsAsync<FalloActualizacionTipologiaException>(() => caso.EjecutarAsync());
        Assert.Equal("TIPDOC-UPD-RECOVERY-PENDING", error.Codigo);
        Assert.Contains(caso.FalloComprobacion, error.FallosSecundarios);
        Assert.DoesNotContain("xml-NoConfirmada", caso.Eventos);
    }

    [Fact]
    public async Task Tercer_hash_conserva_causa_principal_y_fallo_de_restauracion_separados()
    {
        var primaria = new IOException("reemplazo");
        var secundaria = new IOException("tercer hash");
        var caso = new Caso { FalloReemplazo = primaria, FalloRestauracion = secundaria, EstadoPrueba = EstadoConfirmacionSqlTipologia.NoConfirmada };
        var error = await Assert.ThrowsAsync<FalloActualizacionTipologiaException>(() => caso.EjecutarAsync());
        Assert.Equal("TIPDOC-UPD-RECOVERY-PENDING", error.Codigo);
        Assert.True(ContieneCausa(error, primaria)); Assert.Contains(secundaria, error.FallosSecundarios);
        Assert.DoesNotContain("finalizar-NoConfirmada", caso.Eventos);
    }

    [Fact]
    public async Task Cancelacion_tras_reemplazo_resuelve_sql_y_xml_con_token_independiente()
    {
        using var cancelacion = new CancellationTokenSource();
        var caso = new Caso { DespuesReemplazo = cancelacion.Cancel, EstadoPrueba = EstadoConfirmacionSqlTipologia.NoConfirmada };
        var error = await Assert.ThrowsAsync<FalloActualizacionTipologiaException>(() => caso.EjecutarAsync(cancelacion.Token));
        Assert.Equal("TIPDOC-UPD-PERSISTENCE-FAILED", error.Codigo);
        Assert.Contains("xml-NoConfirmada", caso.Eventos);
        Assert.DoesNotContain("commit2", caso.Eventos);
    }

    private static bool ContieneCausa(Exception? actual, Exception? esperada)
    {
        for (; actual is not null; actual = actual.InnerException) if (ReferenceEquals(actual, esperada)) return true;
        return false;
    }

    private static void Antes(Caso caso, string anterior, string posterior) => Assert.True(
        caso.Eventos.IndexOf(anterior) >= 0 && caso.Eventos.IndexOf(posterior) > caso.Eventos.IndexOf(anterior),
        string.Join(",", caso.Eventos));

    private sealed class Caso
    {
        public List<string> Eventos { get; } = [];
        public int Aperturas { get; private set; }
        public bool PendientePrevio { get; init; }
        public bool CambiarAsociaciones { get; init; }
        public Exception? FalloRevalidacion { get; init; }
        public Exception? FalloReemplazo { get; init; }
        public Exception? FalloCommit { get; init; }
        public Exception? FalloRollback { get; init; }
        public Exception? FalloComprobacion { get; init; }
        public Exception? FalloRestauracion { get; init; }
        public Action? DespuesReemplazo { get; init; }
        public EstadoConfirmacionSqlTipologia EstadoPrueba { get; init; } = EstadoConfirmacionSqlTipologia.Confirmada;
        private readonly bool _xml;
        private readonly bool _sinCambio;

        public Caso(bool xml = true, bool sinCambio = false) { _xml = xml; _sinCambio = sinCambio; }

        public Task<ResultadoCoordinacionTipologia> EjecutarAsync(CancellationToken cancelacion = default)
        {
            var unidad = new Mock<IUnidadSqlActualizacionTipologia>(MockBehavior.Strict);
            var registro = new Mock<IRegistroDurableXmlTipologia>(MockBehavior.Strict);
            var archivo = new Mock<ISesionRegistroDurableTipologia>(MockBehavior.Strict);
            PreparacionTransaccionalTipologia? vigente = null;
            unidad.Setup(x => x.AbrirTrabajoSqlAsync(It.IsAny<ActualizarTipologiaWorkflowRadicacionRequestDto>(), 123, It.IsAny<Guid>(), It.IsAny<CancellationToken>()))
                .Returns((ActualizarTipologiaWorkflowRadicacionRequestDto _, long _, Guid operacion, CancellationToken _) =>
                {
                    var numero = ++Aperturas; Eventos.Add("abrir" + numero);
                    if (numero == 2 && FalloRevalidacion is not null) throw FalloRevalidacion;
                    vigente = Preparar(operacion, numero == 2 && CambiarAsociaciones);
                    var trabajo = new Mock<ITrabajoSqlActualizacionTipologia>(MockBehavior.Strict);
                    trabajo.SetupGet(x => x.Preparacion).Returns(vigente);
                    trabajo.Setup(x => x.RevertirCambiosSql()).Callback(() => { Eventos.Add("rollback" + numero); if (numero == 2 && FalloRollback is not null) throw FalloRollback; });
                    trabajo.Setup(x => x.ConfirmarCambiosSql()).Callback(() => { Eventos.Add("commit" + numero); if (FalloCommit is not null) throw FalloCommit; });
                    trabajo.Setup(x => x.CerrarConexionesSql()).Returns(() => { Eventos.Add("cerrar" + numero); return Array.Empty<Exception>(); });
                    trabajo.Setup(x => x.AplicarCambiosSqlAsync(It.IsAny<bool>(), It.IsAny<CancellationToken>())).Returns(() =>
                    { Eventos.Add("escribir"); return Task.FromResult(new ResultadoEscrituraTipologia { CambioAplicado = !_sinCambio, Auditoria = _sinCambio ? null : Auditoria(operacion) }); });
                    return Task.FromResult(trabajo.Object);
                });
            unidad.Setup(x => x.AcreditarResultadoSqlAsync(It.IsAny<PreparacionTransaccionalTipologia>(), It.IsAny<ReferenciaAuditoriaTipologia?>(), It.IsAny<CancellationToken>()))
                .Returns((PreparacionTransaccionalTipologia _, ReferenciaAuditoriaTipologia? _, CancellationToken token) =>
                {
                    Assert.False(token.CanBeCanceled); Eventos.Add("comprobar"); if (FalloComprobacion is not null) throw FalloComprobacion;
                    var prueba = new Mock<IResultadoSqlActualizacionTipologia>(MockBehavior.Strict);
                    prueba.SetupGet(x => x.Estado).Returns(_sinCambio ? EstadoConfirmacionSqlTipologia.NoConfirmada : EstadoPrueba);
                    prueba.Setup(x => x.CerrarConexionesSql()).Returns(() => { Eventos.Add("cerrar-comprobacion"); return Array.Empty<Exception>(); });
                    return Task.FromResult(prueba.Object);
                });
            registro.Setup(x => x.AbrirRecursosXmlAsync(It.IsAny<IReadOnlyList<ExpedienteActualizacionTipologia>>(), It.IsAny<CancellationToken>()))
                .Returns(() => { Eventos.Add("abrir-xml"); return Task.FromResult(archivo.Object); });
            archivo.Setup(x => x.ConsultarOperacionesPendientes()).Returns(() => { Eventos.Add("pendientes"); return PendientePrevio ? [new ManifiestoRecuperacionTipologia()] : []; });
            archivo.Setup(x => x.PrepararMaterialOperacion(It.IsAny<IdentidadRecuperacionTipologia>(), It.IsAny<string?>(), It.IsAny<EstadoSqlRecuperacionTipologia?>()))
                .Returns((IdentidadRecuperacionTipologia id, string? texto, EstadoSqlRecuperacionTipologia? estado) =>
                { Eventos.Add("preparar"); return new() { Identidad = id, EstadoSql = estado, DescripcionTipologiaDestino = texto,
                    Archivos = [new() { HashOriginal = "ANTERIOR", HashNuevo = _sinCambio ? "ANTERIOR" : "NUEVO" }] }; });
            archivo.Setup(x => x.GuardarReferenciaAuditoria(It.IsAny<Guid>(), It.IsAny<ReferenciaAuditoriaTipologia>()))
                .Returns(() => { Eventos.Add("auditoria"); return new(); });
            archivo.Setup(x => x.AplicarReemplazosPreparados(It.IsAny<Guid>())).Callback(() =>
            { Eventos.Add("reemplazar"); if (FalloReemplazo is not null) throw FalloReemplazo; DespuesReemplazo?.Invoke(); });
            archivo.Setup(x => x.ReconciliarRepresentacionesXml(It.IsAny<Guid>(), It.IsAny<EstadoConfirmacionSqlTipologia>())).Callback((Guid _, EstadoConfirmacionSqlTipologia estado) =>
            { Eventos.Add("xml-" + estado); if (FalloRestauracion is not null) throw FalloRestauracion; });
            archivo.Setup(x => x.FinalizarOperacionXml(It.IsAny<Guid>(), It.IsAny<EstadoConfirmacionSqlTipologia>())).Returns((Guid _, EstadoConfirmacionSqlTipologia estado) =>
            { Eventos.Add("finalizar-" + estado); return true; });
            archivo.Setup(x => x.Dispose()).Callback(() => Eventos.Add("liberar-xml"));
            return new CoordinadorActualizacionTipologia(unidad.Object, registro.Object).CoordinarActualizacionTipologiaAsync(
                new() { Contexto = "RADICACION", NombreGabinete = "gab_prueba", Radicado = "RAD-TEST", IdTipologiaDocumental = 2 }, 123, cancelacion);
        }

        private PreparacionTransaccionalTipologia Preparar(Guid operacion, bool cambiar)
        {
            var destino = new ClasificacionActualizacionTipologia { IdArea = 1, IdSerie = 2, IdTipologiaDocumental = 2, DescripcionTipologia = "Nueva" };
            var anterior = _sinCambio ? destino : destino with { IdTipologiaDocumental = 1, DescripcionTipologia = "Anterior" };
            return new()
            {
                Actor = new() { AliasDocumental = "DA_TEST", UsuarioGestionId = 7, UsuarioModuloId = 8, Contexto = "RADICACION" },
                Contexto = new() { Contexto = "RADICACION", NombreGabinete = "gab_prueba", Radicado = "RAD-TEST", IdTramite = 3 },
                Plan = new() { Anterior = new() { IdDocumento = 123, IdRegistroProduccionDocumental = 456, NombreGabinete = "gab_prueba", Gabinete = anterior, Inventario = anterior },
                    GabineteDestino = destino, InventarioDestino = destino, RequiereCambioSql = !_sinCambio },
                Auditoria = new() { IdOperacion = operacion, UsuarioId = 7, LoginUsuario = "actor", Contexto = "RADICACION", Radicado = "RAD-TEST", FechaOperacion = DateTime.Now },
                Expedientes = !_xml ? [] : [new() { IdExpediente = cambiar ? 2 : 1, AplicaXml = true, RutaXml = Path.Combine(Path.GetTempPath(), "prueba.xml"),
                    Indice = new() { IdIndice = 11, IdInventario = 456, IdExpediente = cambiar ? 2 : 1, TipologiaDocumental = anterior.DescripcionTipologia } }]
            };
        }

        private static ReferenciaAuditoriaTipologia Auditoria(Guid operacion) => new()
        { IdOperacion = operacion, IdAuditoriaInventario = 801, IdDocumento = 123, IdRegistroProduccionDocumental = 456,
          NombreGabinete = "gab_prueba", UsuarioId = 7, Contexto = "RADICACION" };
    }
}
