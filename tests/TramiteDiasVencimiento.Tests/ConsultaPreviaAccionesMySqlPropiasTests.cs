using System.Data;
using System.Data.Common;
using System.Text.Json;
using Dapper;
using Microsoft.Extensions.Configuration;
using MiApp.Models.Models.Radicacion.ConsultaPrevia;
using MiApp.Repository.DataAccess;
using MiApp.Repository.Repositorio.DataAccess;
using MiApp.Repository.Repositorio.Radicador.ConsultaPrevia.Acciones;
using MiApp.Repository.Repositorio.Radicador.ResolucionDocumental;
using MiApp.Services.Service.Radicacion.ConsultaPrevia.Errors;
using MiApp.DTOs.DTOs.Radicacion.ConsultaPrevia;
using MySql.Data.MySqlClient;
using Xunit;

namespace TramiteDiasVencimiento.Tests;

// Integración controlada de repositorio sobre MySQL existente y fixtures propios.
// Los decoradores inducen fallos, pero las escrituras anteriores, rollback y oráculo usan la base real.
[Collection("SCRUM493_MYSQL_PROPIO")]
public sealed class ConsultaPreviaAccionesMySqlPropiasTests
{
    private readonly string _cadena;
    private readonly DocumentoPropio[] _documentos;
    private readonly ExpedientePropio[] _expedientes;
    private readonly long _usuario;
    private DocumentoPropio Origen => _documentos.First(d => d.Direccion == "IN");
    private DocumentoPropio Destino => _documentos.Last(d => d.Direccion == "OUT");

    public ConsultaPreviaAccionesMySqlPropiasTests()
    {
        _cadena = Environment.GetEnvironmentVariable("SCRUM493_MYSQL_CONNECTION_STRING") ?? throw new InvalidOperationException("CONTEXTO_LOCAL_REQUERIDO");
        var opciones = new MySqlConnectionStringBuilder(_cadena);
        if (opciones.Server is not ("localhost" or "127.0.0.1")) throw new InvalidOperationException("BASE_LOCAL_REQUERIDA");
        using var plan = JsonDocument.Parse(File.ReadAllText(Environment.GetEnvironmentVariable("SCRUM493_MANIFEST_PATH")!));
        var raiz = plan.RootElement;
        Assert.Equal("approved_bounded_fixture_scope", raiz.GetProperty("authorization").GetString());
        var marcador = raiz.GetProperty("marker").GetString()!;
        _documentos = raiz.GetProperty("documents").EnumerateArray().Select(d => new DocumentoPropio(
            d.GetProperty("table").GetString()!, d.GetProperty("templateId").GetInt32(), d.GetProperty("id").GetInt64(),
            d.GetProperty("indexId").GetInt64(), d.GetProperty("sequence").GetString()!, d.GetProperty("direction").GetString()!)).ToArray();
        _expedientes = raiz.GetProperty("files").EnumerateArray().Select(d => new ExpedientePropio(d.GetProperty("id").GetInt64(), d.GetProperty("code").GetString()!)).ToArray();
        Assert.Equal(6, _documentos.Length);Assert.Equal(2, _expedientes.Length);
        Assert.All(_documentos, d => { Assert.StartsWith(marcador + "-", d.Consecutivo);Assert.Contains(d.Tabla, new[] { "rad_gestion", "rad_gestionsaliente" }); });
        var privado = Environment.GetEnvironmentVariable("SCRUM493_PRIVATE_DIRECTORY")!;
        using var diario = JsonDocument.Parse(File.ReadAllText(Path.Combine(privado, "ownership.json")));
        Assert.True(diario.RootElement.GetProperty("seedCommitConfirmed").GetBoolean());Assert.Equal(marcador, diario.RootElement.GetProperty("marker").GetString());
        using var actor = JsonDocument.Parse(File.ReadAllText(Path.Combine(privado, "identity-private.json")));
        Assert.True(actor.RootElement.GetProperty("realLogin").GetBoolean());_usuario = actor.RootElement.GetProperty("usuarioid").GetInt64();Assert.True(_usuario > 0);
    }

    [MySqlPropio493Theory]
    [InlineData("anexo", 1)]
    [InlineData("anexo", 2)]
    [InlineData("relacion", 1)]
    public async Task FalloDeCadaEscritura_ReviertePersistenciaReal(string accion, int escritura)
    {
        var (repo, fabrica) = CrearRepositorio();
        var anexo = await PrepararAnexo(repo);var relacion = await PrepararRelacion(repo, Origen, Destino);
        var antes = await EstadoDestino();fabrica.Armar();fabrica.FallarEscritura = escritura;
        var error = await Assert.ThrowsAsync<DatabaseOperationDiagnosticException>(() => accion == "anexo"
            ? repo.AnexarExpedienteAsync(anexo, "DA", "493:mysql", default)
            : repo.RelacionarRadicadosAsync(relacion, "DA", "493:mysql", default));
        Assert.Same(fabrica.CausaPrincipal, error.Diagnostic.Cause);Assert.Equal(1, fabrica.Reversiones);
        Assert.Equal(0, fabrica.Commits);Assert.Equal(1, fabrica.ConexionesArmadas);Assert.Equal(1, fabrica.ConexionesLiberadas);
        Assert.Equal(antes, await EstadoDestino());
    }

    [MySqlPropio493Fact]
    public async Task FkRealTrasActualizarDocumento_ConservaCausaYRevierteAmbasTablas()
    {
        await using var oracle = new MySqlConnection(_cadena);await oracle.OpenAsync();
        Assert.Equal(0, await oracle.ExecuteScalarAsync<int>("SELECT COUNT(*) FROM expediente_archivo WHERE ID_EXPEDIENTE=4294967294"));
        var (repo, fabrica) = CrearRepositorio();var comando = await PrepararAnexo(repo);var antes = await EstadoDestino();
        fabrica.Armar();fabrica.ViolarFkEnEscritura = 2;
        var error = await Assert.ThrowsAsync<DatabaseOperationDiagnosticException>(() => repo.AnexarExpedienteAsync(comando, "DA", "493:mysql", default));
        var causa = Assert.IsType<MySqlException>(error.Diagnostic.Cause);Assert.Equal(1452, causa.Number);
        Assert.Equal("consulta-previa-accion-insertar-expediente", error.Diagnostic.Operation);
        var respuesta = new ConsultaPreviaRadicadoErrorResponseFactory().CrearFalloAccionConsultaPrevia<ConsultaPreviaRadicadoAnexarExpedienteResponseDto>(
            ConsultaPreviaRadicadoErrorCatalog.RelacionRepositoryError, "repository", "493:mysql", "anexar-expediente", error);
        Assert.Equal("MYSQL_1452", respuesta.meta.Metadata!["TechnicalCode"]);
        Assert.Contains("escritura", (string)respuesta.meta.Metadata["TechnicalDetail"]!);
        Assert.Equal(500, ConsultaPreviaRadicadoErrorResponseFactory.ResolveHttpStatus(ConsultaPreviaRadicadoErrorCatalog.RelacionRepositoryError));
        Assert.Equal(1, fabrica.Reversiones);Assert.Equal(antes, await EstadoDestino());
    }

    [MySqlPropio493Fact]
    public async Task FalloCommitAntesDeConfirmar_RevierteCambiosReales()
    {
        var (repo, fabrica) = CrearRepositorio();var comando = await PrepararAnexo(repo);var antes = await EstadoDestino();
        fabrica.Armar();fabrica.FalloCommit = "antes";
        var error = await Assert.ThrowsAsync<DatabaseOperationDiagnosticException>(() => repo.AnexarExpedienteAsync(comando, "DA", "493:mysql", default));
        Assert.Equal("consulta-previa-accion-commit", error.Diagnostic.Operation);Assert.True(error.Diagnostic.CommitAttempted);Assert.False(error.Diagnostic.CommitConfirmed);
        Assert.Equal(1, fabrica.Reversiones);Assert.Equal(antes, await EstadoDestino());
    }

    [MySqlPropio493Fact]
    public async Task CommitConfirmadoPorMotorPeroRespuestaFallida_NoReintentaNiDeclaraRollbackExitoso()
    {
        var (repo, fabrica) = CrearRepositorio();var comando = await PrepararAnexo(repo);var antes = await EstadoDestino();
        fabrica.Armar();fabrica.FalloCommit = "despues";
        try
        {
            var error = await Assert.ThrowsAsync<DatabaseOperationDiagnosticException>(() => repo.AnexarExpedienteAsync(comando, "DA", "493:mysql", default));
            Assert.True(error.Diagnostic.CommitAttempted);Assert.False(error.Diagnostic.CommitConfirmed);Assert.NotEmpty(error.Diagnostic.Secondary);
            var respuesta = new ConsultaPreviaRadicadoErrorResponseFactory().CrearFalloAccionConsultaPrevia<ConsultaPreviaRadicadoAnexarExpedienteResponseDto>(
                ConsultaPreviaRadicadoErrorCatalog.RelacionRepositoryError, "repository", "493:mysql", "anexar-expediente", error);
            Assert.Equal("commit", respuesta.meta.Metadata!["Stage"]);
            Assert.Contains("comprobar el estado persistido", (string)respuesta.meta.Metadata["TechnicalDetail"]!);
            Assert.Equal(1, fabrica.Commits);Assert.Equal(2, fabrica.Escrituras);
            await using var oracle = new MySqlConnection(_cadena);await oracle.OpenAsync();
            Assert.Equal(_expedientes[0].Id, await oracle.ExecuteScalarAsync<long>($"SELECT id_Expediente FROM `{Destino.Tabla}` WHERE id_Radicado=@id AND System_Plantilla_Radicado_id_Plantilla=@plantilla AND Consecutivo_Rad=@consecutivo", Parametros(Destino)));
            Assert.Equal(1, await oracle.ExecuteScalarAsync<int>("SELECT COUNT(*) FROM ra_relacion_radicado_externo_expediente WHERE RadicadoExterno=@consecutivo AND expediente_archivo_ID_EXPEDIENTE=@expediente", new { consecutivo = Destino.Consecutivo, expediente = _expedientes[0].Id }));
        }
        finally { await RestaurarDestinoSinExpediente(); }
        Assert.Equal(antes, await EstadoDestino());
    }

    [MySqlPropio493Fact]
    public async Task FallanRollbackDisposeYConexion_NoSustituyenCausaDeEscritura()
    {
        var (repo, fabrica) = CrearRepositorio();var comando = await PrepararAnexo(repo);var antes = await EstadoDestino();
        fabrica.Armar();fabrica.FallarEscritura = 2;fabrica.FallarRollbackDespues = true;fabrica.FallarDisposeTransaccion = true;fabrica.FallarDisposeConexion = true;
        var error = await Assert.ThrowsAsync<DatabaseOperationDiagnosticException>(() => repo.AnexarExpedienteAsync(comando, "DA", "493:mysql", default));
        Assert.Same(fabrica.CausaPrincipal, error.Diagnostic.Cause);
        Assert.Contains(error.Diagnostic.Secondary, s => s.Operation == "consulta-previa-accion-rollback");
        Assert.Contains(error.Diagnostic.Secondary, s => s.Operation == "consulta-previa-accion-dispose-transaccion");
        Assert.Contains(error.Diagnostic.Secondary, s => s.Operation == "consulta-previa-accion-dispose-conexion");
        Assert.Equal(1, fabrica.ConexionesLiberadas);Assert.Equal(antes, await EstadoDestino());
    }

    [MySqlPropio493Fact]
    public async Task CancelacionTrasPrimeraEscritura_RevierteAntesDePropagar()
    {
        var (repo, fabrica) = CrearRepositorio();var comando = await PrepararAnexo(repo);var antes = await EstadoDestino();
        using var cancelacion = new CancellationTokenSource();fabrica.Armar();fabrica.CancelarDespuesPrimera = cancelacion;
        var error = await Assert.ThrowsAnyAsync<OperationCanceledException>(() => repo.AnexarExpedienteAsync(comando, "DA", "493:mysql", cancelacion.Token));
        var diagnostico = Assert.IsType<DatabaseOperationDiagnostics>(error.Data[typeof(DatabaseOperationDiagnostics)]);
        Assert.Same(error, diagnostico.Cause);Assert.Equal(1, fabrica.Reversiones);Assert.Equal(0, fabrica.Commits);
        Assert.Equal(antes, await EstadoDestino());
    }

    [MySqlPropio493Fact]
    public async Task IndiceEliminadoDespuesDePreparar_NoEscribeDestino()
    {
        var (repo, fabrica) = CrearRepositorio();var comando = await PrepararAnexo(repo);var antes = await EstadoDestino();
        fabrica.Armar();fabrica.AntesTransaccion = () =>
        {
            using var oracle = new MySqlConnection(_cadena);oracle.Open();
            Assert.Equal(1, oracle.Execute("DELETE FROM ra_registro_general_radicacion WHERE id_registro_general_radicado=@indice AND System_Plantilla_Radicado_id_Plantilla=@plantilla AND id_Radicado_plantilla=@id AND Consecutivo_Rad=@consecutivo", Parametros(Destino)));
        };
        try
        {
            var error = await Assert.ThrowsAsync<DatabaseOperationDiagnosticException>(() => repo.AnexarExpedienteAsync(comando, "DA", "493:mysql", default));
            Assert.Equal("consulta-previa-accion-documental-ReferenciaNoEncontrada", error.Diagnostic.Operation);
            Assert.Equal(0, fabrica.Escrituras);Assert.Equal(antes, await EstadoDestino());
        }
        finally
        {
            await using var oracle = new MySqlConnection(_cadena);await oracle.OpenAsync();
            Assert.Equal(1, await oracle.ExecuteAsync("INSERT INTO ra_registro_general_radicacion (id_registro_general_radicado,System_Plantilla_Radicado_id_Plantilla,id_Radicado_plantilla,Nombre_plantilla_radicado,Consecutivo_Rad,Consecutivo_CodBarra,Flag_Flow) VALUES (@indice,@plantilla,@id,@tabla,@consecutivo,@consecutivo,0)",
                new { indice = Destino.Indice, plantilla = Destino.Plantilla, id = Destino.Id, tabla = comando.IdentidadDestino!.Tabla, consecutivo = Destino.Consecutivo }));
        }
    }

    [MySqlPropio493Fact]
    public async Task ExpedienteOrigenCambiaDespuesDePreparar_NoCopiaPreparacionObsoleta()
    {
        var (repo, fabrica) = CrearRepositorio();var comando = await PrepararAnexo(repo);var antes = await EstadoDestino();
        fabrica.Armar();fabrica.AntesTransaccion = () => CambiarExpedienteOrigen(_expedientes[1]);
        try
        {
            var error = await Assert.ThrowsAsync<DatabaseOperationDiagnosticException>(() => repo.AnexarExpedienteAsync(comando, "DA", "493:mysql", default));
            Assert.Equal("consulta-previa-accion-documental-IdentidadInconsistente", error.Diagnostic.Operation);
            Assert.Equal(0, fabrica.Escrituras);Assert.Equal(antes, await EstadoDestino());
        }
        finally { CambiarExpedienteOrigen(_expedientes[0]); }
    }

    [MySqlPropio493Fact]
    public async Task UseAffectedRowsVerdadero_RepeticionCeroCambiosSigueSiendoValida()
    {
        var (repo, fabrica) = CrearRepositorio(affectedRows: true);var comando = await PrepararAnexo(repo);var antes = await EstadoDestino();fabrica.Armar();
        try
        {
            Assert.True((await repo.AnexarExpedienteAsync(comando, "DA", "493:mysql", default)).Aplicado);
            Assert.True((await repo.AnexarExpedienteAsync(comando, "DA", "493:mysql", default)).Aplicado);
            Assert.True(fabrica.EscriturasCero > 0);Assert.Equal(2, fabrica.Commits);
        }
        finally { await RestaurarDestinoSinExpediente(); }
        Assert.Equal(antes, await EstadoDestino());
    }

    [MySqlPropio493Theory]
    [InlineData(1)]
    [InlineData(2)]
    public async Task RemplazaFallaAlEliminarOActualizar_RecuperaConjuntoCompleto(int escritura)
    {
        var (repo, fabrica) = CrearRepositorio();
        await repo.RelacionarRadicadosAsync(await PrepararRelacion(repo, Origen, Destino), "DA", "493:mysql", default);
        await repo.RelacionarRadicadosAsync(await PrepararRelacion(repo, _documentos.First(d => d.Direccion == "OUT"), Destino), "DA", "493:mysql", default);
        var cambio = await PrepararRelacion(repo, _documentos.Last(d => d.Direccion == "IN"), Destino);cambio.Modo = "remplaza";
        var antes = await EstadoDestino();fabrica.Armar();fabrica.FallarEscritura = escritura;
        try
        {
            await Assert.ThrowsAsync<DatabaseOperationDiagnosticException>(() => repo.RelacionarRadicadosAsync(cambio, "DA", "493:mysql", default));
            Assert.Equal(1, fabrica.Reversiones);Assert.Equal(antes, await EstadoDestino());
        }
        finally { await BorrarRelacionesPropiasDestino(); }
    }

    private (ConsultaPreviaRadicadoActionRepository, FabricaObservada) CrearRepositorio(bool affectedRows = false)
    {
        var opciones = new MySqlConnectionStringBuilder(_cadena) { UseAffectedRows = affectedRows };
        var configuration = new ConfigurationBuilder().AddInMemoryCollection(new Dictionary<string, string?> { ["DbEngine"] = "mysql", ["ConnectionStrings:MySqlConnection_DA"] = opciones.ConnectionString }).Build();
        var fabrica = new FabricaObservada(opciones.ConnectionString);var motor = new DapperCrudEngine(fabrica);
        return (new(motor, fabrica, new ResolucionDocumentoRadicacionRepository(fabrica, motor, configuration)), fabrica);
    }
    private async Task<ConsultaPreviaRadicadoAnexarExpedienteCommand> PrepararAnexo(ConsultaPreviaRadicadoActionRepository repo)
    {
        var origen = await repo.GetRadicadoAsync(Origen.Consecutivo, "DA", "493:mysql", default);var destino = await repo.GetRadicadoAsync(Destino.Consecutivo, "DA", "493:mysql", default);
        Assert.NotNull(origen);Assert.NotNull(destino);Assert.Equal(_expedientes[0].Id, origen.IdExpediente);
        return new() { RadicadoOrigen = Origen.Consecutivo, RadicadoDestino = Destino.Consecutivo, AliasDa = "DA", IdentidadOrigen = origen.IdentidadDocumental,
            IdentidadDestino = destino.IdentidadDocumental, IdExpediente = origen.IdExpediente!.Value, CodigoExpediente = origen.CodigoExpediente!, Confirmar = true, Modo = "agrega", UsuarioId = _usuario };
    }
    private async Task<ConsultaPreviaRadicadoRelacionCommand> PrepararRelacion(ConsultaPreviaRadicadoActionRepository repo, DocumentoPropio padre, DocumentoPropio hijo)
    {
        var origen = await repo.GetRadicadoAsync(padre.Consecutivo, "DA", "493:mysql", default);var destino = await repo.GetRadicadoAsync(hijo.Consecutivo, "DA", "493:mysql", default);
        return new() { RadicadoOrigen = padre.Consecutivo, RadicadoDestino = hijo.Consecutivo, AliasDa = "DA", IdentidadOrigen = origen!.IdentidadDocumental,
            IdentidadDestino = destino!.IdentidadDocumental, Confirmar = true, Modo = "agrega", TipoRelacion = "relacionado", UsuarioId = _usuario };
    }
    private static object Parametros(DocumentoPropio doc) => new { id = doc.Id, plantilla = doc.Plantilla, consecutivo = doc.Consecutivo, indice = doc.Indice };
    private async Task<string> EstadoDestino()
    {
        await using var oracle = new MySqlConnection(_cadena);await oracle.OpenAsync();
        var cabecera = await oracle.QuerySingleAsync<CabeceraPropia>($"SELECT id_Expediente AS Expediente,Expediente AS Codigo FROM `{Destino.Tabla}` WHERE id_Radicado=@id AND System_Plantilla_Radicado_id_Plantilla=@plantilla AND Consecutivo_Rad=@consecutivo", Parametros(Destino));
        var enlaces = (await oracle.QueryAsync<EnlacePropio>("SELECT id_relacion_radicado_externo_expediente AS Id,expediente_archivo_ID_EXPEDIENTE AS Expediente FROM ra_relacion_radicado_externo_expediente WHERE RadicadoExterno=@consecutivo ORDER BY id_relacion_radicado_externo_expediente", Parametros(Destino))).ToArray();
        var relaciones = (await oracle.QueryAsync("SELECT * FROM ra_entr_relacion_radicados WHERE ID_PLANTILLA_RADICACION_HIJO=@plantilla AND ID_RADICADO_PLANTILLA_HIJO=@id AND ID_RADICADO_GENERAL_HIJO=@consecutivo ORDER BY ID_RELACION", Parametros(Destino))).Select(r => (IDictionary<string, object>)r).ToArray();
        return JsonSerializer.Serialize(new { cabecera, enlaces, relaciones });
    }
    private async Task RestaurarDestinoSinExpediente()
    {
        await using var oracle = new MySqlConnection(_cadena);await oracle.OpenAsync();await using var tx = await oracle.BeginTransactionAsync();
        var enlaces = (await oracle.QueryAsync<EnlacePropio>("SELECT id_relacion_radicado_externo_expediente AS Id,expediente_archivo_ID_EXPEDIENTE AS Expediente FROM ra_relacion_radicado_externo_expediente WHERE RadicadoExterno=@consecutivo", Parametros(Destino), tx)).ToArray();
        foreach (var e in enlaces) { Assert.Contains(e.Expediente, _expedientes.Select(x => x.Id));Assert.Equal(1, await oracle.ExecuteAsync("DELETE FROM ra_relacion_radicado_externo_expediente WHERE id_relacion_radicado_externo_expediente=@id AND RadicadoExterno=@consecutivo AND expediente_archivo_ID_EXPEDIENTE=@expediente", new { id = e.Id, consecutivo = Destino.Consecutivo, expediente = e.Expediente }, tx)); }
        Assert.Equal(1, await oracle.ExecuteAsync($"UPDATE `{Destino.Tabla}` SET id_Expediente=0,Expediente=NULL WHERE id_Radicado=@id AND System_Plantilla_Radicado_id_Plantilla=@plantilla AND Consecutivo_Rad=@consecutivo", Parametros(Destino), tx));await tx.CommitAsync();
    }
    private void CambiarExpedienteOrigen(ExpedientePropio expediente)
    {
        using var oracle = new MySqlConnection(_cadena);oracle.Open();
        Assert.Equal(1, oracle.Execute($"UPDATE `{Origen.Tabla}` SET id_Expediente=@expediente,Expediente=@codigo WHERE id_Radicado=@id AND System_Plantilla_Radicado_id_Plantilla=@plantilla AND Consecutivo_Rad=@consecutivo", new { expediente = expediente.Id, codigo = expediente.Codigo, id = Origen.Id, plantilla = Origen.Plantilla, consecutivo = Origen.Consecutivo }));
    }
    private async Task BorrarRelacionesPropiasDestino()
    {
        await using var oracle = new MySqlConnection(_cadena);await oracle.OpenAsync();
        var filas = (await oracle.QueryAsync("SELECT * FROM ra_entr_relacion_radicados WHERE ID_PLANTILLA_RADICACION_HIJO=@plantilla AND ID_RADICADO_PLANTILLA_HIJO=@id AND ID_RADICADO_GENERAL_HIJO=@consecutivo", Parametros(Destino))).ToArray();
        foreach (var fila in filas)
        {
            var r = (IDictionary<string, object>)fila;
            Assert.Contains(_documentos, d => d.Plantilla == Convert.ToInt32(r["ID_PLANTILLA_RADICACION_PADRE"]) && d.Id == Convert.ToInt64(r["ID_RADICADO_PLANTILLA_PADRE"]) && d.Consecutivo == (string)r["ID_RADICADO_GENERAL_PADRE"]);
            Assert.Equal(1, await oracle.ExecuteAsync("DELETE FROM ra_entr_relacion_radicados WHERE ID_RELACION=@relacion AND ID_PLANTILLA_RADICACION_HIJO=@plantilla AND ID_RADICADO_PLANTILLA_HIJO=@id AND ID_RADICADO_GENERAL_HIJO=@consecutivo", new { relacion = Convert.ToInt64(r["ID_RELACION"]), plantilla = Destino.Plantilla, id = Destino.Id, consecutivo = Destino.Consecutivo }));
        }
    }
    private sealed record DocumentoPropio(string Tabla, int Plantilla, long Id, long Indice, string Consecutivo, string Direccion);
    private sealed record ExpedientePropio(long Id, string Codigo);
    private sealed class CabeceraPropia { public long Expediente { get; set; } public string? Codigo { get; set; } }
    private sealed class EnlacePropio { public long Id { get; set; } public long Expediente { get; set; } }

    private sealed class FabricaObservada(string cadena) : IDbConnectionFactory
    {
        public bool Armada;public int FallarEscritura, ViolarFkEnEscritura, Escrituras, EscriturasCero, Commits, Reversiones, ConexionesArmadas, ConexionesLiberadas;
        public string? FalloCommit;public bool FallarRollbackDespues, FallarDisposeTransaccion, FallarDisposeConexion;
        public Action? AntesTransaccion;public CancellationTokenSource? CancelarDespuesPrimera;
        public Exception CausaPrincipal { get; } = new InvalidOperationException("FALLO_CONTROLADO_493 password=NO_PUBLICAR SELECT prueba");
        public void Armar() { Armada = true;Escrituras = EscriturasCero = Commits = Reversiones = ConexionesArmadas = ConexionesLiberadas = 0; }
        public IDbConnection GetOpenConnection(string? dbAlias = null) { var c = new ConexionObservada(new MySqlConnection(cadena), this, Armada);c.Open();return c; }
        public async Task<IDbConnection> GetOpenConnectionAsync(string? dbAlias = null) { var c = new ConexionObservada(new MySqlConnection(cadena), this, Armada);await c.OpenAsync();return c; }
        public string ProviderBsd() => "mysql";
        public IEnumerable<string> GetAvailableAliases() => ["DA"];
        public int AntesEscribir(DbCommand command)
        {
            if (!Armada || !new[] { "INSERT", "UPDATE", "DELETE" }.Any(x => command.CommandText.TrimStart().StartsWith(x, StringComparison.OrdinalIgnoreCase))) return 0;
            var numero = ++Escrituras;if (numero == FallarEscritura) throw CausaPrincipal;
            if (numero == ViolarFkEnEscritura) foreach (DbParameter p in command.Parameters) if (p.ParameterName.TrimStart('@') == "idExpediente") p.Value = 4294967294u;
            return numero;
        }
        public void DespuesEscribir(int numero, int filas) { if (numero == 0) return;if (filas == 0) EscriturasCero++;if (numero == 1) CancelarDespuesPrimera?.Cancel(); }
    }
    private sealed class ConexionObservada(MySqlConnection inner, FabricaObservada owner, bool armada) : DbConnection
    {
        private bool _disposed;
        public override string ConnectionString { get => inner.ConnectionString;set => inner.ConnectionString = value; }
        public override string Database => inner.Database;public override string DataSource => inner.DataSource;
        public override string ServerVersion => inner.ServerVersion;public override ConnectionState State => inner.State;
        public override void Open() { inner.Open();if (armada) owner.ConexionesArmadas++; }
        public override async Task OpenAsync(CancellationToken cancellationToken) { await inner.OpenAsync(cancellationToken);if (armada) owner.ConexionesArmadas++; }
        public override void Close() => inner.Close();public override void ChangeDatabase(string databaseName) => inner.ChangeDatabase(databaseName);
        protected override DbTransaction BeginDbTransaction(IsolationLevel isolationLevel)
        {
            var antes = owner.AntesTransaccion;owner.AntesTransaccion = null;antes?.Invoke();
            return new TransaccionObservada(inner.BeginTransaction(isolationLevel), this, owner);
        }
        protected override DbCommand CreateDbCommand() => new ComandoObservado(inner.CreateCommand(), this, owner);
        protected override void Dispose(bool disposing)
        {
            if (disposing && !_disposed) { _disposed = true;inner.Dispose();if (armada) { owner.ConexionesLiberadas++;if (owner.FallarDisposeConexion) throw new InvalidOperationException("SECUNDARIO_CONEXION_493"); } }
            base.Dispose(disposing);
        }
    }
    private sealed class TransaccionObservada(MySqlTransaction inner, ConexionObservada conexion, FabricaObservada owner) : DbTransaction
    {
        public MySqlTransaction Real => inner;
        protected override DbConnection DbConnection => conexion;public override IsolationLevel IsolationLevel => inner.IsolationLevel;
        public override void Commit() { owner.Commits++;if (owner.FalloCommit == "antes") throw owner.CausaPrincipal;inner.Commit();if (owner.FalloCommit == "despues") throw owner.CausaPrincipal; }
        public override void Rollback() { owner.Reversiones++;inner.Rollback();if (owner.FallarRollbackDespues) throw new InvalidOperationException("SECUNDARIO_ROLLBACK_493"); }
        protected override void Dispose(bool disposing) { if (disposing) { inner.Dispose();if (owner.FallarDisposeTransaccion) throw new InvalidOperationException("SECUNDARIO_TRANSACCION_493"); }base.Dispose(disposing); }
    }
    private sealed class ComandoObservado(DbCommand inner, ConexionObservada conexion, FabricaObservada owner) : DbCommand
    {
        private DbTransaction? _tx;
        public override string CommandText { get => inner.CommandText;set => inner.CommandText = value; }
        public override int CommandTimeout { get => inner.CommandTimeout;set => inner.CommandTimeout = value; }
        public override CommandType CommandType { get => inner.CommandType;set => inner.CommandType = value; }
        public override bool DesignTimeVisible { get => inner.DesignTimeVisible;set => inner.DesignTimeVisible = value; }
        public override UpdateRowSource UpdatedRowSource { get => inner.UpdatedRowSource;set => inner.UpdatedRowSource = value; }
        protected override DbConnection? DbConnection { get => conexion;set { } }
        protected override DbTransaction? DbTransaction { get => _tx;set { _tx = value;inner.Transaction = value is TransaccionObservada t ? t.Real : value; } }
        protected override DbParameterCollection DbParameterCollection => inner.Parameters;
        protected override DbParameter CreateDbParameter() => inner.CreateParameter();
        public override void Cancel() => inner.Cancel();public override void Prepare() => inner.Prepare();
        public override object? ExecuteScalar() => inner.ExecuteScalar();public override Task<object?> ExecuteScalarAsync(CancellationToken cancellationToken) => inner.ExecuteScalarAsync(cancellationToken);
        protected override DbDataReader ExecuteDbDataReader(CommandBehavior behavior) => inner.ExecuteReader(behavior);
        protected override Task<DbDataReader> ExecuteDbDataReaderAsync(CommandBehavior behavior, CancellationToken cancellationToken) => inner.ExecuteReaderAsync(behavior, cancellationToken);
        public override int ExecuteNonQuery() { var n = owner.AntesEscribir(inner);var rows = inner.ExecuteNonQuery();owner.DespuesEscribir(n, rows);return rows; }
        public override async Task<int> ExecuteNonQueryAsync(CancellationToken cancellationToken) { var n = owner.AntesEscribir(inner);var rows = await inner.ExecuteNonQueryAsync(cancellationToken);owner.DespuesEscribir(n, rows);return rows; }
        protected override void Dispose(bool disposing) { if (disposing) inner.Dispose();base.Dispose(disposing); }
    }
}

[CollectionDefinition("SCRUM493_MYSQL_PROPIO", DisableParallelization = true)]
public sealed class ColeccionMySqlPropia493 { }
public sealed class MySqlPropio493FactAttribute : FactAttribute
{
    public MySqlPropio493FactAttribute() { if (Environment.GetEnvironmentVariable("SCRUM493_MYSQL_OWNED_INTEGRATION") != "1") Skip = "Requiere fixtures propios aprobados del runner SCRUM-493; no usa Docker ni históricos."; }
}
public sealed class MySqlPropio493TheoryAttribute : TheoryAttribute
{
    public MySqlPropio493TheoryAttribute() { if (Environment.GetEnvironmentVariable("SCRUM493_MYSQL_OWNED_INTEGRATION") != "1") Skip = "Requiere fixtures propios aprobados del runner SCRUM-493; no usa Docker ni históricos."; }
}
