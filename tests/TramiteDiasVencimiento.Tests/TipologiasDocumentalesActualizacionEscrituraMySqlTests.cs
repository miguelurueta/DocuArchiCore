using System.Text.Json;
using Dapper;
using MiApp.Models.Models.GestorDocumental.TipologiasDocumentales.Actualizacion;
using MiApp.Repository.DataAccess;
using MiApp.Repository.Repositorio.DataAccess;
using MiApp.Repository.Repositorio.GestorDocumental.TipologiasDocumentales.Actualizacion;
using MiApp.Services.Service.GestorDocumental.TipologiasDocumentales.Actualizacion;
using Moq;
using MySql.Data.MySqlClient;
using Testcontainers.MySql;
using TramiteDiasVencimiento.Tests.Workflow.Terminar;
using Xunit;

namespace TramiteDiasVencimiento.Tests;

public sealed class TipologiasDocumentalesActualizacionEscrituraMySqlTests
{
    [DockerRequiredFact]
    public async Task Actualizacion_cambia_clasificacion_indices_y_auditorias_juntas_y_commit_lo_decide_el_llamador()
    {
        await using var fixture = await Fixture.CrearAsync();
        await fixture.Conexion.ExecuteAsync("ALTER TABLE gab_sintetico ADD Nombre_documento VARCHAR(100) DEFAULT 'Nombre original', ADD Folios INT DEFAULT 17; ALTER TABLE ra_cert_indice_expediente ADD valor_huella VARCHAR(100) DEFAULT 'huella original'; INSERT INTO ra_cert_indice_expediente VALUES (7,456,9,'Tipo previo','huella original'),(8,456,10,'Otro previo','otra huella')");
        using var transaccion = fixture.Conexion.BeginTransaction();
        var anterior = await fixture.LeerEstadoAsync(transaccion);
        var destino = anterior.Gabinete with { IdArea = 12, NombreArea = "Otra área", IdSerie = 18, NombreSerie = "Otra serie", IdSubSerie = null, NombreSubSerie = null, IdTipologiaDocumental = 55, DescripcionTipologia = "Tipología nueva" };
        var plan = new PlanificadorMutacionTipologiaDocumental().PrepararAsignacionWorkflowRadicacion(anterior,
            new() { IdRegla = 71, Clasificacion = destino });
        var expedientes = new[] { Asociacion(7, 9, "Tipo previo"), Asociacion(8, 10, "Otro previo") };
        var auditoria = CrearAuditoria("WORKFLOW");
        var resultado = await fixture.Escritor.AplicarCambiosTipologiaAsync(plan, expedientes, auditoria, false, fixture.Conexion, transaccion, default);
        Assert.True(resultado.CambioAplicado);
        Assert.True(resultado.Auditoria!.IdAuditoriaInventario > 0);
        Assert.Same(fixture.Conexion, transaccion.Connection);
        using (var observador = new MySqlConnection(fixture.Cadena))
        {
            await observador.OpenAsync();
            Assert.Equal(45, await observador.ExecuteScalarAsync<int>("SELECT ID_TIPODOCUMENTO FROM gab_sintetico WHERE ID=123"));
            Assert.Equal(0, await observador.ExecuteScalarAsync<int>("SELECT COUNT(*) FROM ra_log_inventario"));
        }
        transaccion.Commit();
        using var lectura = new MySqlConnection(fixture.Cadena);
        await lectura.OpenAsync();
        var documento = await lectura.QuerySingleAsync("SELECT * FROM gab_sintetico WHERE ID=123");
        Assert.Equal(12, (int)documento.ID_AREA);
        Assert.Equal(18, (int)documento.ID_SERIE);
        Assert.Null(documento.ID_SUB_SERIE);
        Assert.Equal(55, (int)documento.ID_TIPODOCUMENTO);
        Assert.Equal("Nombre original", (string)documento.Nombre_documento);
        Assert.Equal(17, (int)documento.Folios);
        Assert.Equal("RAD-SINTETICO", (string)documento.ENLASE);
        Assert.Equal(55, await lectura.ExecuteScalarAsync<int>("SELECT ID_TIPO_DOCUMENTO FROM registro_producion_documental WHERE ID_REGISTRO_PRODUCION_DOCUMENTAL=456"));
        Assert.Equal(2, await lectura.ExecuteScalarAsync<int>("SELECT COUNT(*) FROM ra_cert_indice_expediente WHERE Tipologia_documental='Tipología nueva'"));
        Assert.Equal("huella original", await lectura.ExecuteScalarAsync<string>("SELECT valor_huella FROM ra_cert_indice_expediente WHERE id_cert_indice_expediente=7"));
        var log = await lectura.QuerySingleAsync("SELECT * FROM logdocuarchi");
        Assert.Equal(123, (int)log.id_tran);
        Assert.Equal("WORKFLOW", (string)log.MODULO_REGISTRO);
        Assert.Null(log.RUT_DOCU);
        using var detalle = JsonDocument.Parse((string)log.CAMPOS);
        Assert.Equal(auditoria.IdOperacion, detalle.RootElement.GetProperty("IdOperacion").GetGuid());
        Assert.Equal(45, detalle.RootElement.GetProperty("Anterior").GetProperty("Gabinete").GetProperty("IdTipologiaDocumental").GetInt64());
        Assert.Equal(55, detalle.RootElement.GetProperty("Nuevo").GetProperty("Gabinete").GetProperty("IdTipologiaDocumental").GetInt64());
        using var verificacion = lectura.BeginTransaction();
        var evidencia = await new EvidenciaAuditoriaTipologiaRepository(fixture.Motor).ConsultarEvidenciaAuditoriaTipologiaAsync(resultado.Auditoria, lectura, verificacion, default);
        Assert.Equal(EstadoEvidenciaAuditoriaTipologia.Coincidente, evidencia.Estado);
        verificacion.Rollback();
    }

    [DockerRequiredFact]
    public async Task Retirada_radica_sin_expediente_y_conserva_separadamente_clasificacion_y_nombres()
    {
        await using var fixture = await Fixture.CrearAsync();
        await fixture.Conexion.ExecuteAsync("UPDATE registro_producion_documental SET ID_SERIE_DOCUMENTO=99,SERIE_DOCUMENTO='Nombre distinto',NOMBRE_AREA_DEPARTAMENTO='Área propia'");
        using var transaccion = fixture.Conexion.BeginTransaction();
        var anterior = await fixture.LeerEstadoAsync(transaccion);
        var plan = new PlanificadorMutacionTipologiaDocumental().PrepararRetiradaTipologia(anterior, false);
        var resultado = await fixture.Escritor.AplicarCambiosTipologiaAsync(plan, [], CrearAuditoria("RADICACION"), false, fixture.Conexion, transaccion, default);
        Assert.True(resultado.CambioAplicado);
        transaccion.Commit();
        using var lectura = new MySqlConnection(fixture.Cadena);
        await lectura.OpenAsync();
        var gabinete = await lectura.QuerySingleAsync("SELECT * FROM gab_sintetico");
        var inventario = await lectura.QuerySingleAsync("SELECT * FROM registro_producion_documental");
        Assert.Null(gabinete.ID_TIPODOCUMENTO);
        Assert.Null(gabinete.TIPODOCUMENTO);
        Assert.Equal(8, (int)gabinete.ID_SERIE);
        Assert.Null(inventario.ID_TIPO_DOCUMENTO);
        Assert.Null(inventario.DESCRIPCION_TIPO_DOCUMENTO);
        Assert.Equal(99, (int)inventario.ID_SERIE_DOCUMENTO);
        Assert.Equal("Nombre distinto", (string)inventario.SERIE_DOCUMENTO);
        Assert.Equal("Área propia", (string)inventario.NOMBRE_AREA_DEPARTAMENTO);
        Assert.Equal(0, await lectura.ExecuteScalarAsync<int>("SELECT COUNT(*) FROM ra_cert_indice_expediente"));
        Assert.Equal(1, await lectura.ExecuteScalarAsync<int>("SELECT COUNT(*) FROM ra_log_inventario WHERE MODULO_REGISTRO='RADICACION'"));
    }

    [DockerRequiredFact]
    public async Task Mismo_estado_no_genera_auditoria_pero_un_indice_desactualizado_se_corrige_y_audita()
    {
        await using var fixture = await Fixture.CrearAsync();
        using (var transaccion = fixture.Conexion.BeginTransaction())
        {
            var anterior = await fixture.LeerEstadoAsync(transaccion);
            var plan = new PlanificadorMutacionTipologiaDocumental().PrepararCambioSoloTipologia(anterior, 45, "Tipologia sintetica");
            var resultado = await fixture.Escritor.AplicarCambiosTipologiaAsync(plan, [], CrearAuditoria("RADICACION"), false, fixture.Conexion, transaccion, default);
            Assert.False(resultado.CambioAplicado);
            Assert.Null(resultado.Auditoria);
            Assert.Equal(0, await fixture.Conexion.ExecuteScalarAsync<int>("SELECT COUNT(*) FROM logdocuarchi", transaction: transaccion));
            Assert.Equal(0, await fixture.Conexion.ExecuteScalarAsync<int>("SELECT COUNT(*) FROM ra_log_inventario", transaction: transaccion));
            transaccion.Commit();
        }
        await fixture.Conexion.ExecuteAsync("INSERT INTO ra_cert_indice_expediente VALUES (7,456,9,'Descripción anterior')");
        using var segunda = fixture.Conexion.BeginTransaction();
        var actual = await fixture.LeerEstadoAsync(segunda);
        var mismo = new PlanificadorMutacionTipologiaDocumental().PrepararCambioSoloTipologia(actual, 45, "Tipologia sintetica");
        var reparado = await fixture.Escritor.AplicarCambiosTipologiaAsync(mismo, [Asociacion(7, 9, "Descripción anterior")], CrearAuditoria("RADICACION"), false, fixture.Conexion, segunda, default);
        Assert.True(reparado.CambioAplicado);
        segunda.Commit();
        Assert.Equal("Tipologia sintetica", await fixture.Conexion.ExecuteScalarAsync<string>("SELECT Tipologia_documental FROM ra_cert_indice_expediente WHERE id_cert_indice_expediente=7"));
        Assert.Equal(1, await fixture.Conexion.ExecuteScalarAsync<int>("SELECT COUNT(*) FROM ra_log_inventario"));
    }

    [DockerRequiredFact]
    public async Task Fallo_en_segunda_auditoria_conserva_causa_y_rollback_revierte_todos_los_efectos()
    {
        await using var fixture = await Fixture.CrearAsync();
        await fixture.Conexion.ExecuteAsync("ALTER TABLE ra_log_inventario ADD CONSTRAINT fallo_sintetico CHECK (ID_USER < 0)");
        using (var transaccion = fixture.Conexion.BeginTransaction())
        {
            var anterior = await fixture.LeerEstadoAsync(transaccion);
            var plan = new PlanificadorMutacionTipologiaDocumental().PrepararCambioSoloTipologia(anterior, 56, "Otro tipo");
            var fallo = await Assert.ThrowsAsync<FalloActualizacionTipologiaException>(() => fixture.Escritor.AplicarCambiosTipologiaAsync(plan, [], CrearAuditoria("RADICACION"), false, fixture.Conexion, transaccion, default));
            Assert.Equal("TIPDOC-UPD-PERSISTENCE-FAILED", fallo.Codigo);
            Assert.Equal("3819", fallo.CodigoTecnico);
            Assert.IsType<MySqlException>(fallo.InnerException);
            Assert.Equal(1, await fixture.Conexion.ExecuteScalarAsync<int>("SELECT COUNT(*) FROM logdocuarchi", transaction: transaccion));
            transaccion.Rollback();
        }
        using var observador = new MySqlConnection(fixture.Cadena);
        await observador.OpenAsync();
        Assert.Equal(45, await observador.ExecuteScalarAsync<int>("SELECT ID_TIPODOCUMENTO FROM gab_sintetico"));
        Assert.Equal(45, await observador.ExecuteScalarAsync<int>("SELECT ID_TIPO_DOCUMENTO FROM registro_producion_documental"));
        Assert.Equal(0, await observador.ExecuteScalarAsync<int>("SELECT COUNT(*) FROM logdocuarchi"));
        Assert.Equal(0, await observador.ExecuteScalarAsync<int>("SELECT COUNT(*) FROM ra_log_inventario"));
    }

    [DockerRequiredFact]
    public async Task Sql_permisivo_no_trunca_tipologia_ni_auditoria_y_rechaza_antes_de_modificar()
    {
        await using var fixture = await Fixture.CrearAsync();
        await fixture.Conexion.ExecuteAsync("SET SESSION sql_mode=''; ALTER TABLE logdocuarchi MODIFY TIPOLOGIA_DOCUMENTAL VARCHAR(5) NULL");
        using var transaccion = fixture.Conexion.BeginTransaction();
        var plan = new PlanificadorMutacionTipologiaDocumental().PrepararCambioSoloTipologia(await fixture.LeerEstadoAsync(transaccion), 56, "Descripción que no cabe");
        var fallo = await Assert.ThrowsAsync<FalloActualizacionTipologiaException>(() => fixture.Escritor.AplicarCambiosTipologiaAsync(plan, [], CrearAuditoria("RADICACION"), false, fixture.Conexion, transaccion, default));
        Assert.Equal("TIPDOC-UPD-CONFIGURATION-INVALID", fallo.Codigo);
        Assert.Equal(45, await fixture.Conexion.ExecuteScalarAsync<int>("SELECT ID_TIPODOCUMENTO FROM gab_sintetico", transaction: transaccion));
        Assert.Equal(0, await fixture.Conexion.ExecuteScalarAsync<int>("SELECT COUNT(*) FROM logdocuarchi", transaction: transaccion));
        transaccion.Rollback();
    }

    [DockerRequiredFact]
    public async Task Estado_o_conjunto_de_indices_distinto_rechaza_sin_sobrescribir_ni_crear_auditoria()
    {
        await using var fixture = await Fixture.CrearAsync();
        using var transaccion = fixture.Conexion.BeginTransaction();
        var anterior = await fixture.LeerEstadoAsync(transaccion);
        var plan = new PlanificadorMutacionTipologiaDocumental().PrepararCambioSoloTipologia(anterior, 56, "Otro tipo");
        await fixture.Conexion.ExecuteAsync("UPDATE gab_sintetico SET TIPODOCUMENTO='Cambio ajeno'", transaction: transaccion);
        var conflicto = await Assert.ThrowsAsync<FalloActualizacionTipologiaException>(() => fixture.Escritor.AplicarCambiosTipologiaAsync(plan, [], CrearAuditoria("RADICACION"), false, fixture.Conexion, transaccion, default));
        Assert.Equal("TIPDOC-UPD-CONCURRENT-CHANGE", conflicto.Codigo);
        await fixture.Conexion.ExecuteAsync("UPDATE gab_sintetico SET TIPODOCUMENTO='Tipologia sintetica'; INSERT INTO ra_cert_indice_expediente VALUES (7,456,9,'Tipo previo')", transaction: transaccion);
        var indices = await Assert.ThrowsAsync<FalloActualizacionTipologiaException>(() => fixture.Escritor.AplicarCambiosTipologiaAsync(plan, [], CrearAuditoria("RADICACION"), false, fixture.Conexion, transaccion, default));
        Assert.Equal("TIPDOC-UPD-CONCURRENT-CHANGE", indices.Codigo);
        Assert.Equal(0, await fixture.Conexion.ExecuteScalarAsync<int>("SELECT COUNT(*) FROM ra_log_inventario", transaction: transaccion));
        transaccion.Rollback();
    }

    [DockerRequiredFact]
    public async Task Retirada_incompatible_con_nullabilidad_fisica_rechaza_sin_modificar()
    {
        await using var fixture = await Fixture.CrearAsync();
        await fixture.Conexion.ExecuteAsync("ALTER TABLE gab_sintetico MODIFY ID_TIPODOCUMENTO INT NOT NULL; SET SESSION sql_mode=''");
        using var transaccion = fixture.Conexion.BeginTransaction();
        var plan = new PlanificadorMutacionTipologiaDocumental().PrepararRetiradaTipologia(await fixture.LeerEstadoAsync(transaccion), false);
        var fallo = await Assert.ThrowsAsync<FalloActualizacionTipologiaException>(() => fixture.Escritor.AplicarCambiosTipologiaAsync(plan, [], CrearAuditoria("RADICACION"), false, fixture.Conexion, transaccion, default));
        Assert.Equal("TIPDOC-UPD-CONFIGURATION-INVALID", fallo.Codigo);
        Assert.Equal(45, await fixture.Conexion.ExecuteScalarAsync<int>("SELECT ID_TIPODOCUMENTO FROM gab_sintetico", transaction: transaccion));
        Assert.Equal(45, await fixture.Conexion.ExecuteScalarAsync<int>("SELECT ID_TIPO_DOCUMENTO FROM registro_producion_documental", transaction: transaccion));
        Assert.Equal(0, await fixture.Conexion.ExecuteScalarAsync<int>("SELECT COUNT(*) FROM ra_log_inventario", transaction: transaccion));
        transaccion.Rollback();
    }

    [DockerRequiredFact]
    public async Task Respuesta_de_actualizacion_sin_fila_unica_o_Data_no_se_convierte_en_exito()
    {
        await using var fixture = await Fixture.CrearAsync();
        using var transaccion = fixture.Conexion.BeginTransaction();
        var plan = new PlanificadorMutacionTipologiaDocumental().PrepararCambioSoloTipologia(await fixture.LeerEstadoAsync(transaccion), 56, "Otro tipo");
        foreach (var filas in new int?[] { 0, 2, null })
        {
            var motor = new Mock<IDapperCrudTransactionalEngine>(MockBehavior.Strict);
            motor.Setup(x => x.UpdateExactBeginTransV2Async(It.IsAny<QueryOptions>(), fixture.Conexion, transaccion, It.IsAny<CancellationToken>()))
                .ReturnsAsync(new QueryResult<bool> { Success = true, TotalRecords = filas, Data = [true] });
            var escritor = new EscrituraActualizacionTipologiaRepository(fixture.Motor, motor.Object, new DocumentoInventarioTipologiaRepository(fixture.Motor));
            var fallo = await Assert.ThrowsAsync<FalloActualizacionTipologiaException>(() => escritor.AplicarCambiosTipologiaAsync(plan, [], CrearAuditoria("RADICACION"), false, fixture.Conexion, transaccion, default));
            Assert.Equal("TIPDOC-UPD-CONCURRENT-CHANGE", fallo.Codigo);
        }
        var indeterminado = new Mock<IDapperCrudTransactionalEngine>(MockBehavior.Strict);
        indeterminado.Setup(x => x.UpdateExactBeginTransV2Async(It.IsAny<QueryOptions>(), fixture.Conexion, transaccion, It.IsAny<CancellationToken>()))
            .ReturnsAsync(new QueryResult<bool> { Success = true, TotalRecords = 1, Data = null! });
        var escritorIndeterminado = new EscrituraActualizacionTipologiaRepository(fixture.Motor, indeterminado.Object, new DocumentoInventarioTipologiaRepository(fixture.Motor));
        var respuesta = await Assert.ThrowsAsync<FalloActualizacionTipologiaException>(() => escritorIndeterminado.AplicarCambiosTipologiaAsync(plan, [], CrearAuditoria("RADICACION"), false, fixture.Conexion, transaccion, default));
        Assert.Equal("TIPDOC-UPD-PERSISTENCE-FAILED", respuesta.Codigo);
        Assert.Equal(0, await fixture.Conexion.ExecuteScalarAsync<int>("SELECT COUNT(*) FROM ra_log_inventario", transaction: transaccion));
        transaccion.Rollback();
    }

    [DockerRequiredFact]
    public async Task Auditoria_convertida_por_charset_incompatible_no_se_acepta_como_exacta()
    {
        await using var fixture = await Fixture.CrearAsync();
        // Solo el fixture: provoca conversión silenciosa real en la auditoría con sql_mode permisivo.
        await fixture.Conexion.ExecuteAsync("ALTER TABLE logdocuarchi CONVERT TO CHARACTER SET ascii; SET SESSION sql_mode=''");
        using (var transaccion = fixture.Conexion.BeginTransaction())
        {
            var anterior = await fixture.LeerEstadoAsync(transaccion);
            var plan = new PlanificadorMutacionTipologiaDocumental().PrepararCambioSoloTipologia(anterior, 56, "Otro tipo 😀");
            var fallo = await Assert.ThrowsAsync<FalloActualizacionTipologiaException>(() => fixture.Escritor.AplicarCambiosTipologiaAsync(plan, [], CrearAuditoria("RADICACION"), false, fixture.Conexion, transaccion, default));
            Assert.Equal("TIPDOC-UPD-PERSISTENCE-FAILED", fallo.Codigo);
            Assert.Equal(1, await fixture.Conexion.ExecuteScalarAsync<int>("SELECT COUNT(*) FROM logdocuarchi", transaction: transaccion));
            Assert.Equal(1, await fixture.Conexion.ExecuteScalarAsync<int>("SELECT COUNT(*) FROM ra_log_inventario", transaction: transaccion));
            Assert.NotEqual("Otro tipo 😀", await fixture.Conexion.ExecuteScalarAsync<string>("SELECT TIPOLOGIA_DOCUMENTAL FROM logdocuarchi", transaction: transaccion));
            transaccion.Rollback();
        }
        Assert.Equal(45, await fixture.Conexion.ExecuteScalarAsync<int>("SELECT ID_TIPODOCUMENTO FROM gab_sintetico"));
        Assert.Equal(0, await fixture.Conexion.ExecuteScalarAsync<int>("SELECT COUNT(*) FROM logdocuarchi"));
        Assert.Equal(0, await fixture.Conexion.ExecuteScalarAsync<int>("SELECT COUNT(*) FROM ra_log_inventario"));
    }

    private static ExpedienteActualizacionTipologia Asociacion(long indice, long expediente, string tipologia) => new()
    {
        IdExpediente = expediente, Indice = new() { IdIndice = indice, IdInventario = 456, IdExpediente = expediente, TipologiaDocumental = tipologia }
    };

    private static ContextoAuditoriaTipologia CrearAuditoria(string contexto) => new()
    {
        IdOperacion = Guid.NewGuid(), UsuarioId = 93, LoginUsuario = "actor-sintetico", Contexto = contexto, Radicado = "RAD-SINTETICO",
        IdTareaWorkflow = contexto == "WORKFLOW" ? 7 : 0, IdRutaWorkflow = contexto == "WORKFLOW" ? 8 : 0,
        FechaOperacion = new DateTime(2026, 11, 21, 12, 0, 0)
    };

    internal sealed class Fixture : IAsyncDisposable
    {
        private readonly MySqlContainer _contenedor;
        public MySqlConnection Conexion { get; }
        public string Cadena => _contenedor.GetConnectionString();
        public DapperCrudEngine Motor { get; }
        public EscrituraActualizacionTipologiaRepository Escritor { get; }
        private readonly DocumentoInventarioTipologiaRepository _lector;

        private Fixture(MySqlContainer contenedor, MySqlConnection conexion)
        {
            _contenedor = contenedor;
            Conexion = conexion;
            var fabrica = new Mock<IDbConnectionFactory>(MockBehavior.Strict);
            fabrica.Setup(x => x.ProviderBsd()).Returns("mysql");
            Motor = new DapperCrudEngine(fabrica.Object);
            _lector = new DocumentoInventarioTipologiaRepository(Motor);
            Escritor = new EscrituraActualizacionTipologiaRepository(Motor, Motor, _lector);
        }

        public static async Task<Fixture> CrearAsync()
        {
            var contenedor = new MySqlBuilder().WithImage("mysql:8.0.36").Build();
            MySqlConnection? conexion = null;
            try
            {
                using var limite = new CancellationTokenSource(TimeSpan.FromMinutes(3));
                await contenedor.StartAsync(limite.Token);
                conexion = new MySqlConnection(contenedor.GetConnectionString());
                await conexion.OpenAsync(limite.Token);
                var carpeta = Path.Combine(AppContext.BaseDirectory, "Database", "ActualizacionTipologia500");
                await conexion.ExecuteAsync(await File.ReadAllTextAsync(Path.Combine(carpeta, "schema.sql")));
                await conexion.ExecuteAsync(await File.ReadAllTextAsync(Path.Combine(carpeta, "seed.sql")));
                return new Fixture(contenedor, conexion);
            }
            catch
            {
                if (conexion is not null) await conexion.DisposeAsync();
                await contenedor.DisposeAsync();
                throw;
            }
        }

        public async Task<EstadoDocumentoActualizacionTipologia> LeerEstadoAsync(MySqlTransaction transaccion)
        {
            var documento = await _lector.ResolverDocumentoInventarioAsync("gab_sintetico", 123, "RAD-SINTETICO", Conexion, transaccion, default);
            return new() { IdDocumento = 123, IdRegistroProduccionDocumental = 456, NombreGabinete = "gab_sintetico", Gabinete = Proyectar(documento.Documento), Inventario = Proyectar(documento.Inventario) };
        }

        private static ClasificacionActualizacionTipologia Proyectar(ClasificacionPersistidaTipologiaRow fila) => new()
        {
            IdArea = fila.IdArea, NombreArea = fila.NombreArea, IdSerie = fila.IdSerie, NombreSerie = fila.NombreSerie,
            IdSubSerie = fila.IdSubSerie, NombreSubSerie = fila.NombreSubSerie, IdTipologiaDocumental = fila.IdTipologiaDocumental, DescripcionTipologia = fila.DescripcionTipologia
        };

        public async ValueTask DisposeAsync()
        {
            await Conexion.DisposeAsync();
            await _contenedor.DisposeAsync();
        }
    }
}
