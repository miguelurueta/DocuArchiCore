using System.Data;
using System.Security.Claims;
using System.Text;
using System.Xml.Linq;
using Dapper;
using MiApp.DTOs.DTOs.GestorDocumental.TipologiasDocumentales.Actualizacion;
using MiApp.Models.Models.GestorDocumental.TipologiasDocumentales.Actualizacion;
using MiApp.Repository.Repositorio.DataAccess;
using MiApp.Repository.Repositorio.GestorDocumental.TipologiasDocumentales.Actualizacion;
using MiApp.Services.Service.GestorDocumental.TipologiasDocumentales.Actualizacion;
using MiApp.Services.Service.Seguridad.Autorizacion.CurrentClaim;
using Microsoft.AspNetCore.Http;
using Moq;
using MySql.Data.MySqlClient;
using TramiteDiasVencimiento.Tests.Workflow.Terminar;
using Xunit;
using Fixture = TramiteDiasVencimiento.Tests.TipologiasDocumentalesActualizacionEscrituraMySqlTests.Fixture;

namespace TramiteDiasVencimiento.Tests;

public sealed class TipologiasDocumentalesActualizacionCoordinacionMySqlTests
{
    [DockerRequiredFact]
    public async Task Radicacion_retirada_sin_expediente_y_repeticion_no_op_con_motor_autorizacion_y_comprobacion_reales()
    {
        await using var fixture = await CrearFixtureAsync();
        var registro = new Mock<IRegistroDurableXmlTipologia>(MockBehavior.Strict);
        var coordinador = CrearCoordinador(fixture, "RADICACION", registro.Object);
        var solicitud = new ActualizarTipologiaWorkflowRadicacionRequestDto
        { Contexto = "RADICACION", NombreGabinete = "gab_sintetico", Radicado = "RAD-SINTETICO", IdTipologiaDocumental = null };
        Assert.True((await coordinador.CoordinarActualizacionTipologiaAsync(solicitud, 123, default)).CambioAplicado);
        Assert.False((await coordinador.CoordinarActualizacionTipologiaAsync(solicitud, 123, default)).CambioAplicado);
        using var observador = new MySqlConnection(fixture.Cadena);
        await observador.OpenAsync();
        Assert.Null(await observador.ExecuteScalarAsync<long?>("SELECT ID_TIPODOCUMENTO FROM gab_sintetico WHERE ID=123"));
        Assert.Null(await observador.ExecuteScalarAsync<long?>("SELECT ID_TIPO_DOCUMENTO FROM registro_producion_documental WHERE ID_REGISTRO_PRODUCION_DOCUMENTAL=456"));
        Assert.Equal(8, await observador.ExecuteScalarAsync<int>("SELECT ID_SERIE FROM gab_sintetico WHERE ID=123"));
        Assert.Equal(10, await observador.ExecuteScalarAsync<int>("SELECT ID_SUB_SERIE FROM gab_sintetico WHERE ID=123"));
        Assert.Equal(1, await observador.ExecuteScalarAsync<int>("SELECT COUNT(*) FROM ra_log_inventario"));
        Assert.Equal(1, await observador.ExecuteScalarAsync<int>("SELECT COUNT(*) FROM logdocuarchi"));
        Assert.Equal(0, await observador.ExecuteScalarAsync<int>("SELECT COUNT(*) FROM expediente_archivo"));
        registro.VerifyNoOtherCalls();
    }

    [DockerRequiredFact]
    public async Task Workflow_rollback_tras_reemplazo_parcial_restauracion_bajo_bloqueos_y_actualizacion_de_otra_serie()
    {
        await using var fixture = await CrearFixtureAsync();
        using var xml = new Archivos();
        await fixture.Conexion.ExecuteAsync("INSERT INTO areas_depart_radicacion VALUES (4,'Area destino'); INSERT INTO series_documentales VALUES (9,4,'Serie destino'); INSERT INTO tipo_doc_series VALUES (46,9,'Destino autorizado',NULL); INSERT INTO ra_dig_tipos_docum_lista_chequeo VALUES (72,3,NULL,9,46,NULL,NULL,0,0); INSERT INTO expediente_archivo VALUES (9,1,2,1),(10,1,2,1); INSERT INTO ra_cert_indice_expediente VALUES (7,456,9,'Anterior'),(8,456,10,'Anterior'); INSERT INTO ra_ruta_expediente VALUES ('1',@raiz)", new { raiz = xml.Raiz });
        var solicitud = new ActualizarTipologiaWorkflowRadicacionRequestDto
        { Contexto = "WORKFLOW", NombreGabinete = "gab_sintetico", IdTareaWf = 177, IdRutaWf = 12, IdTipologiaDocumental = 46 };
        var interrupcion = new RegistroInterrumpido(xml.Rutas[1], fixture.Cadena);
        var fallo = await Assert.ThrowsAsync<FalloActualizacionTipologiaException>(() => CrearCoordinador(fixture, "WORKFLOW", interrupcion)
            .CoordinarActualizacionTipologiaAsync(solicitud, 123, default));
        Assert.Equal("TIPDOC-UPD-PERSISTENCE-FAILED", fallo.Codigo);
        Assert.True(interrupcion.PrimeroReemplazado);
        Assert.True(interrupcion.BloqueoSqlDuranteRestauracion);
        Assert.All(xml.Rutas, ruta => Assert.Equal(Archivos.Original, File.ReadAllText(ruta)));
        Assert.Equal(45, await fixture.Conexion.ExecuteScalarAsync<int>("SELECT ID_TIPODOCUMENTO FROM gab_sintetico WHERE ID=123"));
        Assert.Equal(0, await fixture.Conexion.ExecuteScalarAsync<int>("SELECT COUNT(*) FROM ra_log_inventario"));
        Assert.Equal(0, await fixture.Conexion.ExecuteScalarAsync<int>("SELECT COUNT(*) FROM logdocuarchi"));
        Assert.Equal(2, await fixture.Conexion.ExecuteScalarAsync<int>("SELECT COUNT(*) FROM ra_cert_indice_expediente WHERE Tipologia_documental='Anterior'"));

        var coordinador = CrearCoordinador(fixture, "WORKFLOW", new RegistroDurableXmlTipologia(new PreparadorXmlTipologiaDocumental()));
        var resultado = await coordinador.CoordinarActualizacionTipologiaAsync(solicitud, 123, default);
        Assert.True(resultado.CambioAplicado);
        Assert.Equal(4, resultado.Clasificacion.IdArea);
        Assert.Equal(9, resultado.Clasificacion.IdSerie);
        Assert.Null(resultado.Clasificacion.IdSubSerie);
        Assert.Equal(46, resultado.Clasificacion.IdTipologiaDocumental);
        Assert.All(xml.Rutas, ruta => Assert.True(XNode.DeepEquals(XDocument.Parse(Archivos.Original.Replace("Anterior", "Destino autorizado", StringComparison.Ordinal)), XDocument.Parse(File.ReadAllText(ruta)))));
        Assert.False((await coordinador.CoordinarActualizacionTipologiaAsync(solicitud, 123, default)).CambioAplicado);
        using var observador = new MySqlConnection(fixture.Cadena);
        await observador.OpenAsync();
        Assert.Equal(46, await observador.ExecuteScalarAsync<int>("SELECT ID_TIPODOCUMENTO FROM gab_sintetico WHERE ID=123"));
        Assert.Equal(46, await observador.ExecuteScalarAsync<int>("SELECT ID_TIPO_DOCUMENTO FROM registro_producion_documental WHERE ID_REGISTRO_PRODUCION_DOCUMENTAL=456"));
        Assert.Equal(2, await observador.ExecuteScalarAsync<int>("SELECT COUNT(*) FROM ra_cert_indice_expediente WHERE Tipologia_documental='Destino autorizado'"));
        Assert.Equal(1, await observador.ExecuteScalarAsync<int>("SELECT COUNT(*) FROM ra_log_inventario"));
        Assert.Equal(1, await observador.ExecuteScalarAsync<int>("SELECT COUNT(*) FROM logdocuarchi"));
        Assert.Empty(Directory.GetFiles(xml.Raiz, "*.json", SearchOption.AllDirectories));
    }

    [DockerRequiredFact]
    public async Task Dos_documentos_comparten_xml_y_la_segunda_operacion_conserva_la_primera_y_los_nodos_ajenos()
    {
        await using var fixture = await CrearFixtureAsync();
        using var xml = new Archivos();
        using var limite = new CancellationTokenSource(TimeSpan.FromSeconds(90));
        await fixture.Conexion.ExecuteAsync("""
            INSERT INTO areas_depart_radicacion VALUES (4,'Area primera'),(5,'Area segunda');
            INSERT INTO series_documentales VALUES (9,4,'Serie primera'),(10,5,'Serie segunda');
            INSERT INTO tipo_doc_series VALUES (46,9,'Primera seleccion',NULL),(47,10,'Segunda seleccion',NULL);
            INSERT INTO ra_dig_tipos_docum_lista_chequeo VALUES (72,3,NULL,9,46,NULL,NULL,0,0),(73,3,NULL,10,47,NULL,NULL,0,0);
            INSERT INTO gab_sintetico
                SELECT 124,ENLASE,ID_AREA,NOMBREAREA,ID_SERIE,NOMBRESERIE,ID_SUB_SERIE,NOMBRESUBSERIE,ID_TIPODOCUMENTO,TIPODOCUMENTO,ESTADO_FIRMA_DIGITAL
                FROM gab_sintetico WHERE ID=123;
            INSERT INTO registro_producion_documental
                SELECT 457,124,NOMBRE_GABINETE,ID_AREA_DEPARTAMENTO,NOMBRE_AREA_DEPARTAMENTO,ID_SERIE_DOCUMENTO,SERIE_DOCUMENTO,
                    ID_SUBSERIE_DOCUMENTO,SUBSERIE_DOCUMENTO,ID_TIPO_DOCUMENTO,DESCRIPCION_TIPO_DOCUMENTO,
                    EXPEDIENTE_ARCHIVO_ID_EXPEDIENTE,ESTADO_FIRMA_DIGITAL,ESTADO_ELIMINA_PRODUCION_DOCUMENTAL,ESTADO_ELIMINA_ERROR_ALMACENAMIENTO
                FROM registro_producion_documental WHERE ID_REGISTRO_PRODUCION_DOCUMENTAL=456;
            INSERT INTO expediente_archivo VALUES (9,1,2,1),(10,1,2,1);
            INSERT INTO ra_cert_indice_expediente VALUES (7,456,9,'Anterior'),(8,456,10,'Anterior'),(9,457,9,'Anterior'),(10,457,10,'Anterior');
            INSERT INTO ra_ruta_expediente VALUES ('1',@raiz);
            """, new { raiz = xml.Raiz });
        var original = XDocument.Parse(Archivos.Original);
        original.Root!.Add(new XElement("DocumentoIndizado", new XElement("Id", "457"),
            new XElement("Tipologia_Documental", "Anterior"), new XElement("Folios", "9")));
        foreach (var ruta in xml.Rutas) original.Save(ruta);
        var liberarPrimera = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
        var primero = new RegistroObservado { EsperaTrasAdquirir = liberarPrimera.Task };
        var segundo = new RegistroObservado();
        var solicitudPrimera = new ActualizarTipologiaWorkflowRadicacionRequestDto
            { Contexto = "RADICACION", NombreGabinete = "gab_sintetico", Radicado = "RAD-SINTETICO", IdTipologiaDocumental = 46 };
        var solicitudSegunda = new ActualizarTipologiaWorkflowRadicacionRequestDto
            { Contexto = "RADICACION", NombreGabinete = "gab_sintetico", Radicado = "RAD-SINTETICO", IdTipologiaDocumental = 47 };
        var operacionPrimera = CrearCoordinador(fixture, "RADICACION", primero)
            .CoordinarActualizacionTipologiaAsync(solicitudPrimera, 123, limite.Token);
        Task<ResultadoCoordinacionTipologia>? operacionSegunda = null;
        try
        {
            await primero.RecursosAdquiridos.Task.WaitAsync(limite.Token);
            operacionSegunda = CrearCoordinador(fixture, "RADICACION", segundo)
                .CoordinarActualizacionTipologiaAsync(solicitudSegunda, 124, limite.Token);
            await segundo.IntentoApertura.Task.WaitAsync(limite.Token);
            Assert.False(segundo.RecursosAdquiridos.Task.IsCompleted);
            liberarPrimera.TrySetResult();
            var resultados = await Task.WhenAll(operacionPrimera, operacionSegunda).WaitAsync(limite.Token);
            Assert.All(resultados, resultado => Assert.True(resultado.CambioAplicado));
        }
        finally
        {
            liberarPrimera.TrySetResult();
            try { await operacionPrimera.WaitAsync(TimeSpan.FromSeconds(20)); } catch { }
            if (operacionSegunda is not null) { try { await operacionSegunda.WaitAsync(TimeSpan.FromSeconds(20)); } catch { } }
        }
        using var observador = new MySqlConnection(fixture.Cadena);
        await observador.OpenAsync(limite.Token);
        Assert.Equal(new[] { 46, 47 }, (await observador.QueryAsync<int>("SELECT ID_TIPODOCUMENTO FROM gab_sintetico ORDER BY ID")).ToArray());
        Assert.Equal(new[] { 46, 47 }, (await observador.QueryAsync<int>("SELECT ID_TIPO_DOCUMENTO FROM registro_producion_documental ORDER BY ID_REGISTRO_PRODUCION_DOCUMENTAL")).ToArray());
        Assert.Equal(2, await observador.ExecuteScalarAsync<int>("SELECT COUNT(*) FROM ra_cert_indice_expediente WHERE Tipologia_documental='Primera seleccion'"));
        Assert.Equal(2, await observador.ExecuteScalarAsync<int>("SELECT COUNT(*) FROM ra_cert_indice_expediente WHERE Tipologia_documental='Segunda seleccion'"));
        Assert.Equal(2, await observador.ExecuteScalarAsync<int>("SELECT COUNT(*) FROM ra_log_inventario"));
        Assert.Equal(2, await observador.ExecuteScalarAsync<int>("SELECT COUNT(*) FROM logdocuarchi"));
        var esperado = new XDocument(original);
        esperado.Descendants("DocumentoIndizado").Single(nodo => nodo.Element("Id")!.Value == "456").SetElementValue("Tipologia_Documental", "Primera seleccion");
        esperado.Descendants("DocumentoIndizado").Single(nodo => nodo.Element("Id")!.Value == "457").SetElementValue("Tipologia_Documental", "Segunda seleccion");
        Assert.All(xml.Rutas, ruta => Assert.True(XNode.DeepEquals(esperado, XDocument.Load(ruta))));
        Assert.Empty(Directory.GetFiles(xml.Raiz, "*.json", SearchOption.AllDirectories));
    }

    [DockerRequiredFact]
    public async Task Escritor_externo_tras_preparacion_conserva_su_xml_y_rechaza_sin_commit_ni_restauracion_ciega()
    {
        await using var fixture = await CrearFixtureAsync();
        using var xml = new Archivos();
        await fixture.Conexion.ExecuteAsync("INSERT INTO areas_depart_radicacion VALUES (4,'Area destino'); INSERT INTO series_documentales VALUES (9,4,'Serie destino'); INSERT INTO tipo_doc_series VALUES (46,9,'Destino autorizado',NULL); INSERT INTO ra_dig_tipos_docum_lista_chequeo VALUES (72,3,NULL,9,46,NULL,NULL,0,0); INSERT INTO expediente_archivo VALUES (9,1,2,1),(10,1,2,1); INSERT INTO ra_cert_indice_expediente VALUES (7,456,9,'Anterior'),(8,456,10,'Anterior'); INSERT INTO ra_ruta_expediente VALUES ('1',@raiz)", new { raiz = xml.Raiz });
        var externo = XDocument.Parse(Archivos.Original);
        externo.Descendants("DocumentoIndizado").Single(nodo => nodo.Element("Id")!.Value == "999")
            .SetElementValue("Tipologia_Documental", "Cambio de escritor externo");
        byte[]? bytesExternos = null;
        var registro = new RegistroObservado { AntesDeReemplazar = () =>
        { externo.Save(xml.Rutas[0]); bytesExternos = File.ReadAllBytes(xml.Rutas[0]); } };
        var solicitud = new ActualizarTipologiaWorkflowRadicacionRequestDto
            { Contexto = "RADICACION", NombreGabinete = "gab_sintetico", Radicado = "RAD-SINTETICO", IdTipologiaDocumental = 46 };
        var error = await Assert.ThrowsAsync<FalloActualizacionTipologiaException>(() =>
            CrearCoordinador(fixture, "RADICACION", registro).CoordinarActualizacionTipologiaAsync(solicitud, 123, default));
        Assert.Equal("TIPDOC-UPD-RECOVERY-PENDING", error.Codigo);
        Assert.NotNull(bytesExternos);
        Assert.Equal(bytesExternos, File.ReadAllBytes(xml.Rutas[0]));
        Assert.True(XNode.DeepEquals(externo, XDocument.Load(xml.Rutas[0])));
        Assert.Equal(Encoding.UTF8.GetBytes(Archivos.Original), File.ReadAllBytes(xml.Rutas[1]));
        using var observador = new MySqlConnection(fixture.Cadena);
        await observador.OpenAsync();
        Assert.Equal(45, await observador.ExecuteScalarAsync<int>("SELECT ID_TIPODOCUMENTO FROM gab_sintetico WHERE ID=123"));
        Assert.Equal(45, await observador.ExecuteScalarAsync<int>("SELECT ID_TIPO_DOCUMENTO FROM registro_producion_documental WHERE ID_REGISTRO_PRODUCION_DOCUMENTAL=456"));
        Assert.Equal(2, await observador.ExecuteScalarAsync<int>("SELECT COUNT(*) FROM ra_cert_indice_expediente WHERE Tipologia_documental='Anterior'"));
        Assert.Equal(0, await observador.ExecuteScalarAsync<int>("SELECT COUNT(*) FROM ra_log_inventario"));
        Assert.Equal(0, await observador.ExecuteScalarAsync<int>("SELECT COUNT(*) FROM logdocuarchi"));
        Assert.NotEmpty(Directory.GetFiles(xml.Raiz, "*.json", SearchOption.AllDirectories));
        Assert.NotEmpty(Directory.GetFiles(xml.Raiz, "*.anterior.xml", SearchOption.AllDirectories));
    }

    private sealed class RegistroObservado : IRegistroDurableXmlTipologia
    {
        private readonly RegistroDurableXmlTipologia _real = new(new PreparadorXmlTipologiaDocumental());
        public TaskCompletionSource IntentoApertura { get; } = new(TaskCreationOptions.RunContinuationsAsynchronously);
        public TaskCompletionSource RecursosAdquiridos { get; } = new(TaskCreationOptions.RunContinuationsAsynchronously);
        public Task? EsperaTrasAdquirir { get; init; }
        public Action? AntesDeReemplazar { get; init; }
        public async Task<ISesionRegistroDurableTipologia> AbrirRecursosXmlAsync(IReadOnlyList<ExpedienteActualizacionTipologia> expedientes, CancellationToken cancelacion)
        {
            IntentoApertura.TrySetResult();
            var sesion = await _real.AbrirRecursosXmlAsync(expedientes, cancelacion);
            try
            {
                RecursosAdquiridos.TrySetResult();
                if (EsperaTrasAdquirir is not null) await EsperaTrasAdquirir.WaitAsync(cancelacion);
                return new Sesion(sesion, AntesDeReemplazar);
            }
            catch { sesion.Dispose(); throw; }
        }
        private sealed class Sesion(ISesionRegistroDurableTipologia real, Action? antesDeReemplazar) : ISesionRegistroDurableTipologia
        {
            public IReadOnlyList<ManifiestoRecuperacionTipologia> ConsultarOperacionesPendientes() => real.ConsultarOperacionesPendientes();
            public ManifiestoRecuperacionTipologia PrepararMaterialOperacion(IdentidadRecuperacionTipologia identidad, string? descripcionTipologia, EstadoSqlRecuperacionTipologia? estadoSql = null) => real.PrepararMaterialOperacion(identidad, descripcionTipologia, estadoSql);
            public ManifiestoRecuperacionTipologia GuardarReferenciaAuditoria(Guid idOperacion, ReferenciaAuditoriaTipologia auditoria) => real.GuardarReferenciaAuditoria(idOperacion, auditoria);
            public ManifiestoRecuperacionTipologia AcreditarPreparacionParaReemplazo(Guid idOperacion) => real.AcreditarPreparacionParaReemplazo(idOperacion);
            public void AplicarReemplazosPreparados(Guid idOperacion) { antesDeReemplazar?.Invoke(); real.AplicarReemplazosPreparados(idOperacion); }
            public void ReconciliarRepresentacionesXml(Guid idOperacion, EstadoConfirmacionSqlTipologia estadoSql) => real.ReconciliarRepresentacionesXml(idOperacion, estadoSql);
            public bool FinalizarOperacionXml(Guid idOperacion, EstadoConfirmacionSqlTipologia estadoSql) => real.FinalizarOperacionXml(idOperacion, estadoSql);
            public void Dispose() => real.Dispose();
        }
    }

    private static async Task<Fixture> CrearFixtureAsync()
    {
        var fixture = await Fixture.CrearAsync();
        try
        {
            await fixture.Conexion.ExecuteAsync(await File.ReadAllTextAsync(Path.Combine(AppContext.BaseDirectory, "Database", "ActualizacionTipologia500", "autorizacion-schema.sql")));
            return fixture;
        }
        catch { await fixture.DisposeAsync(); throw; }
    }

    private static CoordinadorActualizacionTipologia CrearCoordinador(Fixture fixture, string contexto, IRegistroDurableXmlTipologia registro)
    {
        // Cada operación representa una petición distinta; HttpContextAccessor ambient comparte
        // su holder AsyncLocal y crear la segunda petición invalidaría el contexto de la primera.
        var principal = new ClaimsPrincipal(new ClaimsIdentity(new[]
        {
            new Claim("usuarioid", "93"), new Claim("IdUsuarioWorkflow", "71"), new Claim("IdUsuarioRadicador", "81"),
            new Claim("defaulalias", "DOC-FIXTURE"), new Claim("defaulaliaswf", "WF-FIXTURE"),
            new Claim("login", "actor-sintetico"),
            new Claim("perm", contexto == "WORKFLOW" ? "wf.documentos.cambiar-tipologia" : "ra.documentos.cambiar-tipologia")
        }, "fixture"));
        var contextoHttp = new DefaultHttpContext { User = principal };
        var accesoHttp = new Mock<IHttpContextAccessor>(MockBehavior.Strict);
        accesoHttp.SetupGet(x => x.HttpContext).Returns(contextoHttp);
        var usuario = new CurrentUserService(accesoHttp.Object);
        var conexiones = new Mock<IDbConnectionFactory>(MockBehavior.Strict);
        conexiones.Setup(x => x.GetAvailableAliases()).Returns(["DOC-FIXTURE", "WF-FIXTURE"]);
        conexiones.Setup(x => x.GetOpenConnectionAsync(It.IsAny<string?>())).Returns(async (string? _) =>
        { var conexion = new MySqlConnection(fixture.Cadena); await conexion.OpenAsync(); return (IDbConnection)conexion; });
        var documentos = new DocumentoInventarioTipologiaRepository(fixture.Motor);
        var expedientes = new ExpedienteActualizacionTipologiaRepository(fixture.Motor);
        var autorizacion = new AutorizacionActualizacionTipologiaService(usuario, new ContextoActualizacionTipologiaRepository(fixture.Motor), documentos);
        var preparador = new PreparadorTransaccionalTipologia(autorizacion, new RestriccionesFirmaTipologiaRepository(fixture.Motor), expedientes,
            new ReglaActualizacionTipologiaRepository(fixture.Motor), new PoliticaRetiradaTipologiaRepository(fixture.Motor),
            new UnicidadActualizacionTipologiaRepository(fixture.Motor), new PlanificadorMutacionTipologiaDocumental(), usuario);
        return new(new UnidadSqlActualizacionTipologia(conexiones.Object, autorizacion, preparador, fixture.Escritor,
            documentos, expedientes, new EvidenciaAuditoriaTipologiaRepository(fixture.Motor)), registro);
    }

    private sealed class RegistroInterrumpido(string rutaSegundo, string cadena) : IRegistroDurableXmlTipologia
    {
        private string RutaSegundo => rutaSegundo;
        private string Cadena => cadena;
        public bool PrimeroReemplazado { get; private set; }
        public bool BloqueoSqlDuranteRestauracion { get; private set; }
        public async Task<ISesionRegistroDurableTipologia> AbrirRecursosXmlAsync(IReadOnlyList<ExpedienteActualizacionTipologia> expedientes, CancellationToken cancelacion)
        {
            var real = await new RegistroDurableXmlTipologia(new PreparadorXmlTipologiaDocumental()).AbrirRecursosXmlAsync(expedientes, cancelacion);
            return new Sesion(real, this, expedientes.First(x => x.RutaXml != rutaSegundo).RutaXml!);
        }
        private sealed class Sesion(ISesionRegistroDurableTipologia real, RegistroInterrumpido propietario, string primero) : ISesionRegistroDurableTipologia
        {
            public IReadOnlyList<ManifiestoRecuperacionTipologia> ConsultarOperacionesPendientes() => real.ConsultarOperacionesPendientes();
            public ManifiestoRecuperacionTipologia PrepararMaterialOperacion(IdentidadRecuperacionTipologia identidad, string? descripcionTipologia, EstadoSqlRecuperacionTipologia? estadoSql = null) => real.PrepararMaterialOperacion(identidad, descripcionTipologia, estadoSql);
            public ManifiestoRecuperacionTipologia GuardarReferenciaAuditoria(Guid idOperacion, ReferenciaAuditoriaTipologia auditoria) => real.GuardarReferenciaAuditoria(idOperacion, auditoria);
            public ManifiestoRecuperacionTipologia AcreditarPreparacionParaReemplazo(Guid idOperacion) => real.AcreditarPreparacionParaReemplazo(idOperacion);
            public void AplicarReemplazosPreparados(Guid idOperacion)
            {
                using var bloqueo = new FileStream(propietario.RutaSegundo, FileMode.Open, FileAccess.Read, FileShare.Read);
                try { real.AplicarReemplazosPreparados(idOperacion); }
                finally { propietario.PrimeroReemplazado = File.ReadAllText(primero).Contains("Destino autorizado", StringComparison.Ordinal); }
            }
            public void ReconciliarRepresentacionesXml(Guid idOperacion, EstadoConfirmacionSqlTipologia estadoSql)
            {
                using var tercero = new MySqlConnection(propietario.Cadena);
                tercero.Open(); tercero.Execute("SET SESSION innodb_lock_wait_timeout=1");
                var error = Assert.Throws<MySqlException>(() => tercero.Execute("UPDATE gab_sintetico SET TIPODOCUMENTO='No debe escribir' WHERE ID=123"));
                propietario.BloqueoSqlDuranteRestauracion = error.Number == 1205;
                real.ReconciliarRepresentacionesXml(idOperacion, estadoSql);
            }
            public bool FinalizarOperacionXml(Guid idOperacion, EstadoConfirmacionSqlTipologia estadoSql) => real.FinalizarOperacionXml(idOperacion, estadoSql);
            public void Dispose() => real.Dispose();
        }
    }

    private sealed class Archivos : IDisposable
    {
        public const string Original = "<indice><DocumentoIndizado><Id>456</Id><Tipologia_Documental>Anterior</Tipologia_Documental><Folios>7</Folios></DocumentoIndizado><DocumentoIndizado><Id>999</Id><Tipologia_Documental>Ajena</Tipologia_Documental></DocumentoIndizado></indice>";
        public string Raiz { get; } = Path.Combine(Path.GetTempPath(), "scrum500-sql-xml-" + Guid.NewGuid().ToString("N"));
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
            Assert.StartsWith("scrum500-sql-xml-", Path.GetFileName(Raiz));
            if (Directory.Exists(Raiz)) Directory.Delete(Raiz, true);
        }
    }
}
