using System.Data;
using System.Diagnostics;
using System.Text;
using System.Text.Json;
using System.Xml.Linq;
using Dapper;
using MiApp.DTOs.DTOs.GestorDocumental.TipologiasDocumentales.Actualizacion;
using MiApp.Models.Models.GestorDocumental.TipologiasDocumentales.Actualizacion;
using MiApp.Repository.DataAccess;
using MiApp.Repository.Repositorio.DataAccess;
using MiApp.Repository.Repositorio.GestorDocumental.TipologiasDocumentales.Actualizacion;
using MiApp.Services.Service.GestorDocumental.TipologiasDocumentales.Actualizacion;
using Moq;
using MySql.Data.MySqlClient;
using TramiteDiasVencimiento.Tests.Workflow.Terminar;
using Xunit;
using Fixture = TramiteDiasVencimiento.Tests.TipologiasDocumentalesActualizacionEscrituraMySqlTests.Fixture;

namespace TramiteDiasVencimiento.Tests;

public sealed class TipologiasDocumentalesActualizacionRecuperacionMySqlTests
{
    private const string VariableCadena = "TIPDOC_TEST_RECOVERY_CONNECTION";
    private const string VariableRaiz = "TIPDOC_TEST_RECOVERY_ROOT";
    private const string VariableModo = "TIPDOC_TEST_RECOVERY_MODE";
    private const string Original = "<indice><DocumentoIndizado><Id>456</Id><Tipologia_Documental>Anterior</Tipologia_Documental><Folios>7</Folios></DocumentoIndizado><DocumentoIndizado><Id>999</Id><Tipologia_Documental>Ajena</Tipologia_Documental></DocumentoIndizado></indice>";

    [DockerRequiredFact]
    public async Task Procesos_nuevos_restauran_o_completan_y_conservan_pendientes_con_evidencia_indeterminada()
    {
        await using var fixture = await Fixture.CrearAsync();
        await fixture.Conexion.ExecuteAsync(await File.ReadAllTextAsync(Path.Combine(AppContext.BaseDirectory, "Database", "ActualizacionTipologia500", "autorizacion-schema.sql")));
        foreach (var escenario in new[] { "preparada", "copia", "sql_sin_xml", "parcial", "xml_sin_commit", "publicacion", "confirmada", "completar", "cierre", "tercero", "auditoria", "respaldo", "bloqueada" })
        {
            using var archivos = new Archivos();
            await fixture.Conexion.ExecuteAsync("UPDATE gab_sintetico SET ID_TIPODOCUMENTO=45,TIPODOCUMENTO='Tipologia sintetica'; UPDATE registro_producion_documental SET ID_TIPO_DOCUMENTO=45,DESCRIPCION_TIPO_DOCUMENTO='Tipologia sintetica'; DELETE FROM ra_log_inventario; DELETE FROM logdocuarchi; DELETE FROM ra_cert_indice_expediente; DELETE FROM expediente_archivo; DELETE FROM ra_ruta_expediente; INSERT INTO expediente_archivo VALUES (9,1,2,1),(10,1,2,1); INSERT INTO ra_cert_indice_expediente VALUES (7,456,9,'Anterior'),(8,456,10,'Anterior'); INSERT INTO ra_ruta_expediente VALUES ('1',@raiz)", new { raiz = archivos.Raiz });
            var modoEscritor = escenario is "preparada" or "copia" ? "preparada" : escenario is "confirmada" or "completar" or "auditoria" or "cierre" ? "confirmada" : escenario == "bloqueada" ? "viva" : escenario is "sql_sin_xml" or "xml_sin_commit" ? escenario : "parcial";
            using var escritor = IniciarSonda(fixture.Cadena, archivos.Raiz, modoEscritor);
            try
            {
            if (escenario == "bloqueada")
            {
                await EsperarMarcaAsync(Path.Combine(archivos.Raiz, "escritor-preparado"), escritor);
                await EjecutarLectorAsync(fixture.Cadena, archivos, pendiente: true);
                Assert.Null(await fixture.Conexion.ExecuteScalarAsync<int?>("SELECT NULLIF(ID_TIPODOCUMENTO,45) FROM gab_sintetico WHERE ID=123"));
                Assert.Equal(0, await fixture.Conexion.ExecuteScalarAsync<int>("SELECT COUNT(*) FROM ra_log_inventario"));
                escritor.Kill(entireProcessTree: true);
            }
            await EsperarProcesoAsync(escritor);
            Assert.NotEqual(0, escritor.ExitCode);
            Assert.True(File.Exists(Path.Combine(archivos.Raiz, "escritor-preparado")));
            if (escenario is "sql_sin_xml" or "xml_sin_commit")
            {
                Assert.Equal(45, await fixture.Conexion.ExecuteScalarAsync<int>("SELECT ID_TIPODOCUMENTO FROM gab_sintetico WHERE ID=123"));
                Assert.Equal(0, await fixture.Conexion.ExecuteScalarAsync<int>("SELECT COUNT(*) FROM ra_log_inventario"));
                foreach (var ruta in archivos.Rutas)
                {
                    if (escenario == "sql_sin_xml") Assert.Equal(Encoding.UTF8.GetBytes(Original), File.ReadAllBytes(ruta));
                    else Assert.Equal(string.Empty, XDocument.Load(ruta).Descendants("DocumentoIndizado").Single(x => x.Element("Id")!.Value == "456").Element("Tipologia_Documental")!.Value);
                }
            }
            if (escenario == "copia") File.Delete(Directory.GetFiles(archivos.Raiz, "*.json", SearchOption.AllDirectories)[0]);
            if (escenario == "publicacion")
            {
                var ruta = Directory.GetFiles(archivos.Raiz, "*.json", SearchOption.AllDirectories)[0];
                var json = System.Text.Json.Nodes.JsonNode.Parse(File.ReadAllText(ruta))!;
                json["Auditoria"] = null; json["Estado"] = 1;
                File.WriteAllText(ruta, json.ToJsonString());
            }
            if (escenario == "cierre")
            {
                var rutas = Directory.GetFiles(archivos.Raiz, "*.json", SearchOption.AllDirectories);
                foreach (var ruta in rutas)
                {
                    var json = System.Text.Json.Nodes.JsonNode.Parse(File.ReadAllText(ruta))!;
                    json["Estado"] = 3; File.WriteAllText(ruta, json.ToJsonString());
                }
                File.Move(rutas[0], Path.ChangeExtension(rutas[0], ".finalizada"));
            }
            if (escenario == "completar") File.WriteAllBytes(archivos.Rutas[0], Encoding.UTF8.GetBytes(Original));
            if (escenario == "tercero") File.WriteAllText(archivos.Rutas[0], "<indice>cambio externo</indice>");
            if (escenario == "respaldo") File.WriteAllText(Directory.GetFiles(archivos.Raiz, "*.anterior.xml", SearchOption.AllDirectories)[0], "<indice>respaldo roto</indice>");
            if (escenario == "auditoria") await fixture.Conexion.ExecuteAsync("UPDATE ra_log_inventario SET CAMPOS=JSON_SET(CAMPOS,'$.Nuevo.Gabinete.IdSerie',999)");
            var pendiente = escenario is "tercero" or "auditoria" or "respaldo";
            await EjecutarLectorAsync(fixture.Cadena, archivos, pendiente);
            if (pendiente)
            {
                Assert.NotEmpty(Directory.GetFiles(archivos.Raiz, "*.json", SearchOption.AllDirectories));
                Assert.NotEmpty(Directory.GetFiles(archivos.Raiz, "*.anterior.xml", SearchOption.AllDirectories));
                if (escenario == "tercero") Assert.Equal("<indice>cambio externo</indice>", File.ReadAllText(archivos.Rutas[0]));
            }
            else
            {
                var confirmada = escenario is "confirmada" or "completar" or "cierre";
                foreach (var ruta in archivos.Rutas)
                {
                    if (!confirmada) Assert.Equal(Encoding.UTF8.GetBytes(Original), File.ReadAllBytes(ruta));
                    else Assert.Equal(string.Empty, XDocument.Load(ruta).Descendants("DocumentoIndizado").Single(x => x.Element("Id")!.Value == "456").Element("Tipologia_Documental")!.Value);
                    Assert.Equal("Ajena", XDocument.Load(ruta).Descendants("DocumentoIndizado").Single(x => x.Element("Id")!.Value == "999").Element("Tipologia_Documental")!.Value);
                }
                Assert.Equal(confirmada ? 1 : 0, await fixture.Conexion.ExecuteScalarAsync<int>("SELECT COUNT(*) FROM ra_log_inventario"));
                Assert.Empty(Directory.GetFiles(archivos.Raiz, "*.json", SearchOption.AllDirectories));
                Assert.Empty(Directory.GetFiles(archivos.Raiz, "*.anterior.xml", SearchOption.AllDirectories));
            }
            }
            finally
            {
                if (!escritor.HasExited) escritor.Kill(entireProcessTree: true);
                await EsperarProcesoAsync(escritor);
            }
        }
    }

    [Fact]
    public async Task Sonda_proceso_aislado_de_recuperacion()
    {
        var cadena = Environment.GetEnvironmentVariable(VariableCadena);
        if (cadena is null)
        {
            var ubicaciones = new Mock<IUbicacionesRecuperacionTipologiaRepository>(MockBehavior.Strict);
            ubicaciones.Setup(x => x.ConsultarAliasesConfigurados()).Returns(Array.Empty<string>());
            var recuperador = new RecuperadorActualizacionTipologia(ubicaciones.Object, Mock.Of<IExploradorManifiestosTipologia>(),
                Mock.Of<IRegistroDurableXmlTipologia>(), Mock.Of<IUnidadSqlActualizacionTipologia>());
            var vacio = await recuperador.RecuperarUbicacionesConfiguradasAsync(default);
            Assert.Equal(0, vacio.Revisadas); Assert.Equal(0, vacio.Pendientes);
            return;
        }
        var raiz = Environment.GetEnvironmentVariable(VariableRaiz)!;
        var modo = Environment.GetEnvironmentVariable(VariableModo)!;
        Assert.StartsWith("scrum500-reinicio-", Path.GetFileName(raiz));
        var conexiones = new Mock<IDbConnectionFactory>(MockBehavior.Strict);
        conexiones.Setup(x => x.ProviderBsd()).Returns("mysql");
        conexiones.Setup(x => x.GetAvailableAliases()).Returns(["DOC-FIXTURE"]);
        conexiones.Setup(x => x.GetOpenConnectionAsync(It.IsAny<string?>())).Returns(async (string? _) =>
        {
            var conexion = new MySqlConnection(cadena);
            await conexion.OpenAsync();
            if (modo == "leer") await conexion.ExecuteAsync("SET SESSION innodb_lock_wait_timeout=1");
            return (IDbConnection)conexion;
        });
        var motor = new DapperCrudEngine(conexiones.Object);
        var documentos = new DocumentoInventarioTipologiaRepository(motor);
        var expedientes = new ExpedienteActualizacionTipologiaRepository(motor);
        var usuario = TipologiasDocumentalesActualizacionAutorizacionTests.Usuario("ra.documentos.cambiar-tipologia", "login", "actor-sintetico");
        var autorizacion = new AutorizacionActualizacionTipologiaService(usuario, new ContextoActualizacionTipologiaRepository(motor), documentos);
        var preparador = new PreparadorTransaccionalTipologia(autorizacion, new RestriccionesFirmaTipologiaRepository(motor), expedientes,
            new ReglaActualizacionTipologiaRepository(motor), new PoliticaRetiradaTipologiaRepository(motor), new UnicidadActualizacionTipologiaRepository(motor),
            new PlanificadorMutacionTipologiaDocumental(), usuario);
        var sql = new UnidadSqlActualizacionTipologia(conexiones.Object, autorizacion, preparador,
            new EscrituraActualizacionTipologiaRepository(motor, motor, documentos), documentos, expedientes, new EvidenciaAuditoriaTipologiaRepository(motor));
        var registro = new RegistroDurableXmlTipologia(new PreparadorXmlTipologiaDocumental(), TimeSpan.Zero);
        if (modo == "leer")
        {
            var recuperador = new RecuperadorActualizacionTipologia(new UbicacionesRecuperacionTipologiaRepository(conexiones.Object, motor),
                new ExploradorManifiestosTipologia(), registro, sql);
            var resultado = await recuperador.RecuperarUbicacionesConfiguradasAsync(default);
            File.WriteAllText(Path.Combine(raiz, "lector-resultado"), JsonSerializer.Serialize(new { resultado.Revisadas, resultado.Recuperadas, resultado.Pendientes }));
            return;
        }
        IRegistroDurableXmlTipologia archivos = modo is "parcial" or "preparada" or "sql_sin_xml" ? new RegistroConCaida(registro, raiz, modo) : registro;
        var coordinador = new CoordinadorActualizacionTipologia(new UnidadConCaida(sql, raiz, modo), archivos);
        await coordinador.CoordinarActualizacionTipologiaAsync(new()
        { Contexto = "RADICACION", NombreGabinete = "gab_sintetico", Radicado = "RAD-SINTETICO", IdTipologiaDocumental = null }, 123, default);
        Assert.Fail("La sonda escritora debe terminar antes del cierre normal.");
    }

    private static async Task EjecutarLectorAsync(string cadena, Archivos archivos, bool pendiente)
    {
        var marca = Path.Combine(archivos.Raiz, "lector-resultado");
        if (File.Exists(marca)) File.Delete(marca);
        using var lector = IniciarSonda(cadena, archivos.Raiz, "leer");
        await EsperarProcesoAsync(lector);
        Assert.Equal(0, lector.ExitCode);
        Assert.True(File.Exists(marca));
        using var resultado = JsonDocument.Parse(File.ReadAllText(marca));
        if (pendiente) Assert.True(resultado.RootElement.GetProperty("Pendientes").GetInt32() > 0);
        else { Assert.Equal(0, resultado.RootElement.GetProperty("Pendientes").GetInt32()); Assert.Equal(1, resultado.RootElement.GetProperty("Recuperadas").GetInt32()); }
    }

    private static Process IniciarSonda(string cadena, string raiz, string modo)
    {
        var inicio = new ProcessStartInfo("dotnet") { UseShellExecute = false, CreateNoWindow = true };
        inicio.ArgumentList.Add("vstest"); inicio.ArgumentList.Add(typeof(TipologiasDocumentalesActualizacionRecuperacionMySqlTests).Assembly.Location);
        inicio.ArgumentList.Add("/TestCaseFilter:FullyQualifiedName=TramiteDiasVencimiento.Tests.TipologiasDocumentalesActualizacionRecuperacionMySqlTests.Sonda_proceso_aislado_de_recuperacion");
        inicio.Environment[VariableCadena] = cadena; inicio.Environment[VariableRaiz] = raiz; inicio.Environment[VariableModo] = modo;
        return Process.Start(inicio)!;
    }

    private static async Task EsperarProcesoAsync(Process proceso)
    {
        using var limite = new CancellationTokenSource(TimeSpan.FromSeconds(90));
        try { await proceso.WaitForExitAsync(limite.Token); }
        catch { if (!proceso.HasExited) proceso.Kill(entireProcessTree: true); await proceso.WaitForExitAsync(); throw; }
    }

    private static async Task EsperarMarcaAsync(string ruta, Process proceso)
    {
        using var limite = new CancellationTokenSource(TimeSpan.FromSeconds(60));
        while (!File.Exists(ruta))
        {
            Assert.False(proceso.HasExited, "La sonda debe mantener SQL activo hasta crear su marca.");
            await Task.Delay(100, limite.Token);
        }
    }

    private static void TerminarEscritor(string raiz, bool esperar)
    {
        File.WriteAllText(Path.Combine(raiz, "escritor-preparado"), "OK");
        if (esperar) Thread.Sleep(Timeout.Infinite);
        Process.GetCurrentProcess().Kill();
        Thread.Sleep(Timeout.Infinite);
    }

    private sealed class UnidadConCaida(IUnidadSqlActualizacionTipologia real, string raiz, string modo) : IUnidadSqlActualizacionTipologia
    {
        public async Task<ITrabajoSqlActualizacionTipologia> AbrirTrabajoSqlAsync(ActualizarTipologiaWorkflowRadicacionRequestDto solicitud, long idDocumento, Guid idOperacion, CancellationToken cancelacion) =>
            new Trabajo(await real.AbrirTrabajoSqlAsync(solicitud, idDocumento, idOperacion, cancelacion), raiz, modo);
        public Task<IResultadoSqlActualizacionTipologia> AcreditarResultadoSqlAsync(PreparacionTransaccionalTipologia preparacion, ReferenciaAuditoriaTipologia? auditoria, CancellationToken cancelacion) => real.AcreditarResultadoSqlAsync(preparacion, auditoria, cancelacion);
        public Task<IReadOnlyList<ExpedienteActualizacionTipologia>> ResolverRecursosRecuperacionAsync(string alias, ManifiestoRecuperacionTipologia manifiesto, CancellationToken cancelacion) => real.ResolverRecursosRecuperacionAsync(alias, manifiesto, cancelacion);
        public Task<IResultadoSqlActualizacionTipologia> AcreditarRecuperacionSqlAsync(string alias, ManifiestoRecuperacionTipologia manifiesto, CancellationToken cancelacion) => real.AcreditarRecuperacionSqlAsync(alias, manifiesto, cancelacion);
        private sealed class Trabajo(ITrabajoSqlActualizacionTipologia trabajo, string raiz, string modo) : ITrabajoSqlActualizacionTipologia
        {
            public PreparacionTransaccionalTipologia Preparacion => trabajo.Preparacion;
            public Task<ResultadoEscrituraTipologia> AplicarCambiosSqlAsync(bool cambiaXml, CancellationToken cancelacion) => trabajo.AplicarCambiosSqlAsync(cambiaXml, cancelacion);
            public void ConfirmarCambiosSql() { if (modo == "confirmada") trabajo.ConfirmarCambiosSql(); TerminarEscritor(raiz, modo == "viva"); }
            public void RevertirCambiosSql() => trabajo.RevertirCambiosSql();
            public IReadOnlyList<Exception> CerrarConexionesSql() => trabajo.CerrarConexionesSql();
            public void Dispose() => trabajo.Dispose();
        }
    }

    private sealed class RegistroConCaida(IRegistroDurableXmlTipologia real, string raiz, string modo) : IRegistroDurableXmlTipologia
    {
        public async Task<ISesionRegistroDurableTipologia> AbrirRecursosXmlAsync(IReadOnlyList<ExpedienteActualizacionTipologia> expedientes, CancellationToken cancelacion) =>
            new Sesion(await real.AbrirRecursosXmlAsync(expedientes, cancelacion), expedientes.OrderBy(x => x.RutaXml, StringComparer.OrdinalIgnoreCase).Last().RutaXml!, raiz, modo);
        private sealed class Sesion(ISesionRegistroDurableTipologia real, string segundo, string raiz, string modo) : ISesionRegistroDurableTipologia
        {
            public IReadOnlyList<ManifiestoRecuperacionTipologia> ConsultarOperacionesPendientes() => real.ConsultarOperacionesPendientes();
            public ManifiestoRecuperacionTipologia PrepararMaterialOperacion(IdentidadRecuperacionTipologia identidad, string? descripcionTipologia, EstadoSqlRecuperacionTipologia? estadoSql = null)
            {
                var resultado = real.PrepararMaterialOperacion(identidad, descripcionTipologia, estadoSql);
                if (modo == "preparada") TerminarEscritor(raiz, false);
                return resultado;
            }
            public ManifiestoRecuperacionTipologia GuardarReferenciaAuditoria(Guid idOperacion, ReferenciaAuditoriaTipologia auditoria)
            {
                var resultado = real.GuardarReferenciaAuditoria(idOperacion, auditoria);
                if (modo == "sql_sin_xml") TerminarEscritor(raiz, false);
                return resultado;
            }
            public ManifiestoRecuperacionTipologia AcreditarPreparacionParaReemplazo(Guid idOperacion) => real.AcreditarPreparacionParaReemplazo(idOperacion);
            public void AplicarReemplazosPreparados(Guid idOperacion)
            {
                using var bloqueo = new FileStream(segundo, FileMode.Open, FileAccess.Read, FileShare.Read);
                try { real.AplicarReemplazosPreparados(idOperacion); }
                catch (FalloActualizacionTipologiaException) { TerminarEscritor(raiz, false); }
            }
            public void ReconciliarRepresentacionesXml(Guid idOperacion, EstadoConfirmacionSqlTipologia estadoSql) => real.ReconciliarRepresentacionesXml(idOperacion, estadoSql);
            public bool FinalizarOperacionXml(Guid idOperacion, EstadoConfirmacionSqlTipologia estadoSql) => real.FinalizarOperacionXml(idOperacion, estadoSql);
            public void Dispose() => real.Dispose();
        }
    }

    private sealed class Archivos : IDisposable
    {
        public string Raiz { get; } = Path.Combine(Path.GetTempPath(), "scrum500-reinicio-" + Guid.NewGuid().ToString("N"));
        public string[] Rutas { get; }
        public Archivos()
        {
            var disco = Path.Combine(Raiz, "000000001"); Directory.CreateDirectory(disco);
            Rutas = [Path.Combine(disco, "000000009.xml"), Path.Combine(disco, "000000010.xml")];
            foreach (var ruta in Rutas) File.WriteAllBytes(ruta, Encoding.UTF8.GetBytes(Original));
        }
        public void Dispose()
        {
            Assert.StartsWith(Path.GetFullPath(Path.GetTempPath()), Path.GetFullPath(Raiz), StringComparison.OrdinalIgnoreCase);
            Assert.StartsWith("scrum500-reinicio-", Path.GetFileName(Raiz));
            if (Directory.Exists(Raiz)) Directory.Delete(Raiz, true);
        }
    }
}
