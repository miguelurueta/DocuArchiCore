using System.Diagnostics;
using System.Security.AccessControl;
using System.Security.Cryptography;
using System.Security.Principal;
using System.Runtime.Versioning;
using System.Text;
using System.Text.Json;
using System.Text.Json.Nodes;
using Microsoft.Extensions.Logging.Abstractions;
using MiApp.Models.Models.GestorDocumental.TipologiasDocumentales.Actualizacion;
using MiApp.Services.Service.GestorDocumental.TipologiasDocumentales.Actualizacion;
using Xunit;

namespace TramiteDiasVencimiento.Tests;

public sealed class TipologiasDocumentalesActualizacionDurableTests
{
    private const string Xml = "<indice><DocumentoIndizado><Id>456</Id><Tipologia_Documental>Anterior</Tipologia_Documental><Nombre>ACTA.PDF</Nombre><Folios>7</Folios></DocumentoIndizado><DocumentoIndizado><Id>999</Id><Tipologia_Documental>Ajena</Tipologia_Documental></DocumentoIndizado></indice>";

    [Fact]
    public async Task Prepara_dos_respaldos_exactos_y_auditoria_sin_reemplazar_xml_ni_exponer_contenido_en_manifiesto()
    {
        using var entorno = new Entorno();
        using var sesion = await entorno.AbrirAsync();
        var manifiesto = sesion.PrepararMaterialOperacion(entorno.Identidad, "Nueva");
        Assert.Equal(2, manifiesto.Archivos.Count);
        Assert.Null(manifiesto.Auditoria);
        Assert.Throws<FalloActualizacionTipologiaException>(() => sesion.AcreditarPreparacionParaReemplazo(entorno.Identidad.IdOperacion));
        var final = sesion.GuardarReferenciaAuditoria(entorno.Identidad.IdOperacion, entorno.Auditoria());
        Assert.Equal(801, final.Auditoria!.IdAuditoriaInventario);
        Assert.Equal(EstadoRegistroDurableTipologia.AuditoriaIdentificada, final.Estado);
        foreach (var ruta in entorno.Manifiestos())
        {
            var texto = File.ReadAllText(ruta);
            Assert.DoesNotContain("ACTA.PDF", texto);
            Assert.DoesNotContain("<DocumentoIndizado>", texto);
            Assert.DoesNotContain("password", texto, StringComparison.OrdinalIgnoreCase);
            foreach (var archivo in final.Archivos.Where(x => Path.GetDirectoryName(x.RutaXml) == entorno.Raiz))
                Assert.Equal(Xml, File.ReadAllText(archivo.RutaXml));
            var correspondiente = final.Archivos.Single(x => DirectorioRecurso(x.RutaXml) == Path.GetDirectoryName(ruta));
            var respaldo = Path.Combine(Path.GetDirectoryName(ruta)!, correspondiente.RespaldoRelativo);
            var temporal = Path.Combine(Path.GetDirectoryName(ruta)!, correspondiente.TemporalRelativo);
            Assert.Equal(Encoding.UTF8.GetBytes(Xml), File.ReadAllBytes(respaldo));
            Assert.Equal(correspondiente.HashOriginal, Convert.ToHexString(SHA256.HashData(File.ReadAllBytes(respaldo))));
            Assert.Equal(correspondiente.HashNuevo, Convert.ToHexString(SHA256.HashData(File.ReadAllBytes(temporal))));
            Assert.Contains("<Tipologia_Documental>Nueva</Tipologia_Documental>", File.ReadAllText(temporal));
            Assert.Contains("<Tipologia_Documental>Ajena</Tipologia_Documental>", File.ReadAllText(temporal));
            if (OperatingSystem.IsWindows())
            {
                var esperado = new FileInfo(correspondiente.RutaXml).GetAccessControl(AccessControlSections.Access);
                esperado.SetAccessRuleProtection(true, true);
                foreach (var operativo in new[] { ruta, respaldo, temporal })
                {
                    var actual = new FileInfo(operativo).GetAccessControl(AccessControlSections.Access);
                    Assert.True(actual.AreAccessRulesProtected);
                    Assert.Equal(PermisosEfectivos(esperado), PermisosEfectivos(actual));
                }
            }
        }
        Assert.Equal(2, entorno.Manifiestos().Length);
    }

    [Fact]
    public async Task Pendiente_impide_otra_preparacion_y_un_nuevo_objeto_lee_lo_persistido()
    {
        using var entorno = new Entorno();
        using (var anterior = await entorno.AbrirAsync()) anterior.PrepararMaterialOperacion(entorno.Identidad, null);
        using var siguiente = await entorno.AbrirAsync();
        var pendiente = Assert.Single(siguiente.ConsultarOperacionesPendientes());
        Assert.Equal(entorno.Identidad.IdOperacion, pendiente.Identidad.IdOperacion);
        Assert.Null(pendiente.Auditoria);
        Assert.Throws<FalloActualizacionTipologiaException>(() => siguiente.PrepararMaterialOperacion(entorno.Identidad with { IdOperacion = Guid.NewGuid() }, "Otra"));
        Assert.All(entorno.Recursos, x => Assert.Equal(Xml, File.ReadAllText(x.RutaXml!)));
    }

    [Fact]
    [SupportedOSPlatform("windows")]
    public async Task Material_operativo_conserva_denegacion_explicita_del_xml_original()
    {
        using var entorno = new Entorno();
        var anonimo = new SecurityIdentifier(WellKnownSidType.AnonymousSid, null);
        foreach (var recurso in entorno.Recursos)
        {
            var archivo = new FileInfo(recurso.RutaXml!);
            var seguridad = archivo.GetAccessControl(AccessControlSections.Access);
            seguridad.SetAccessRuleProtection(true, true);
            seguridad.AddAccessRule(new FileSystemAccessRule(anonimo, FileSystemRights.ReadData, AccessControlType.Deny));
            archivo.SetAccessControl(seguridad);
        }
        using var sesion = await entorno.AbrirAsync();
        sesion.PrepararMaterialOperacion(entorno.Identidad, "Nueva");
        sesion.GuardarReferenciaAuditoria(entorno.Identidad.IdOperacion, entorno.Auditoria());
        foreach (var ruta in Directory.EnumerateFiles(entorno.Raiz, "*", SearchOption.AllDirectories))
        {
            if (Path.GetDirectoryName(ruta) == entorno.Raiz) continue;
            var reglas = new FileInfo(ruta).GetAccessControl(AccessControlSections.Access)
                .GetAccessRules(true, true, typeof(SecurityIdentifier)).Cast<FileSystemAccessRule>();
            Assert.Contains(reglas, x => x.IdentityReference.Value == anonimo.Value && x.AccessControlType == AccessControlType.Deny &&
                (x.FileSystemRights & FileSystemRights.ReadData) != 0);
        }
        Assert.All(entorno.Recursos, x => Assert.Equal(Xml, File.ReadAllText(x.RutaXml!)));
    }

    [Fact]
    public async Task Exclusividad_real_libera_handles_y_respeta_cancelacion()
    {
        using var entorno = new Entorno();
        using (var bloqueada = await entorno.AbrirAsync())
        {
            var error = await Assert.ThrowsAsync<FalloActualizacionTipologiaException>(() => entorno.AbrirAsync());
            Assert.Equal("TIPDOC-UPD-RECOVERY-PENDING", error.Codigo);
            Assert.IsType<IOException>(error.InnerException);
            using var cancelacion = new CancellationTokenSource();
            cancelacion.Cancel();
            await Assert.ThrowsAnyAsync<OperationCanceledException>(() => entorno.AbrirAsync(cancelacion.Token));
        }
        using var liberada = await entorno.AbrirAsync();
        Assert.Empty(liberada.ConsultarOperacionesPendientes());
    }

    [Fact]
    public async Task Fallo_en_el_segundo_bloqueo_libera_el_primero_ya_adquirido()
    {
        using var entorno = new Entorno();
        var registro = new RegistroDurableXmlTipologia(new PreparadorXmlTipologiaDocumental(), TimeSpan.Zero);
        using var segundo = await registro.AbrirRecursosXmlAsync([entorno.Recursos[1]], default);
        await Assert.ThrowsAsync<FalloActualizacionTipologiaException>(() => entorno.AbrirAsync());
        using var primero = await registro.AbrirRecursosXmlAsync([entorno.Recursos[0]], default);
        Assert.Empty(primero.ConsultarOperacionesPendientes());
    }

    [Fact]
    public async Task Nodo_inexistente_en_el_segundo_xml_impide_publicar_o_reemplazar_el_primero()
    {
        using var entorno = new Entorno();
        File.WriteAllText(entorno.Recursos[1].RutaXml!, "<indice/>");
        using var sesion = await entorno.AbrirAsync();
        var error = Assert.Throws<FalloActualizacionTipologiaException>(() => sesion.PrepararMaterialOperacion(entorno.Identidad, "Nueva"));
        Assert.IsType<RepresentacionTipologiaInvalidaException>(error.InnerException);
        Assert.Empty(entorno.Manifiestos());
        Assert.Empty(Directory.EnumerateFiles(entorno.Raiz, "*.anterior.xml", SearchOption.AllDirectories));
        Assert.Equal(Xml, File.ReadAllText(entorno.Recursos[0].RutaXml!));
    }

    [Theory]
    [InlineData("original")]
    [InlineData("respaldo")]
    [InlineData("temporal")]
    public async Task Hash_ajeno_o_material_corrupto_conserva_pendiente_sin_sobrescribir(string recurso)
    {
        using var entorno = new Entorno();
        using var sesion = await entorno.AbrirAsync();
        var preparado = sesion.PrepararMaterialOperacion(entorno.Identidad, "Nueva");
        sesion.GuardarReferenciaAuditoria(entorno.Identidad.IdOperacion, entorno.Auditoria());
        var archivo = preparado.Archivos[0];
        var ruta = recurso == "original" ? archivo.RutaXml : Path.Combine(DirectorioRecurso(archivo.RutaXml),
            recurso == "respaldo" ? archivo.RespaldoRelativo : archivo.TemporalRelativo);
        File.WriteAllText(ruta, "<indice>tercer estado ajeno</indice>");
        var error = Assert.Throws<FalloActualizacionTipologiaException>(() => sesion.AcreditarPreparacionParaReemplazo(entorno.Identidad.IdOperacion));
        Assert.Equal("TIPDOC-UPD-RECOVERY-PENDING", error.Codigo);
        Assert.Equal("<indice>tercer estado ajeno</indice>", File.ReadAllText(ruta));
        Assert.Equal(2, entorno.Manifiestos().Length);
    }

    [Theory]
    [InlineData("ruta")]
    [InlineData("relativa")]
    [InlineData("version")]
    [InlineData("duplicado")]
    [InlineData("null")]
    public async Task Manifiesto_manipulado_no_se_interpreta_como_ausente_ni_abre_rutas_ajenas(string cambio)
    {
        using var entorno = new Entorno();
        using var sesion = await entorno.AbrirAsync();
        sesion.PrepararMaterialOperacion(entorno.Identidad, "Nueva");
        var ruta = entorno.Manifiestos()[0];
        var json = JsonNode.Parse(File.ReadAllText(ruta))!;
        switch (cambio)
        {
            case "ruta": json["Archivos"]![0]!["RutaXml"] = Path.Combine(Path.GetTempPath(), "fuera-no-leer.xml"); break;
            case "relativa": json["Archivos"]![0]!["RespaldoRelativo"] = "../fuera.xml"; break;
            case "version": json["Formato"] = "OTRO"; break;
            case "null": json["Archivos"] = null; break;
        }
        var contenido = cambio == "duplicado" ? "{\"Formato\":\"TIPDOC-XML-1\"," + json.ToJsonString()[1..] : json.ToJsonString();
        File.WriteAllText(ruta, contenido);
        Assert.Throws<FalloActualizacionTipologiaException>(() => sesion.ConsultarOperacionesPendientes());
        Assert.Throws<FalloActualizacionTipologiaException>(() => sesion.PrepararMaterialOperacion(entorno.Identidad with { IdOperacion = Guid.NewGuid() }, "Otra"));
        Assert.All(entorno.Recursos, x => Assert.Equal(Xml, File.ReadAllText(x.RutaXml!)));
    }

    [Fact]
    public async Task Publicacion_parcial_de_auditoria_se_descubre_pero_no_autoriza_reemplazo()
    {
        using var entorno = new Entorno();
        using var sesion = await entorno.AbrirAsync();
        sesion.PrepararMaterialOperacion(entorno.Identidad, "Nueva");
        var ruta = entorno.Manifiestos()[0];
        var anterior = File.ReadAllBytes(ruta);
        sesion.GuardarReferenciaAuditoria(entorno.Identidad.IdOperacion, entorno.Auditoria());
        File.WriteAllBytes(ruta, anterior);
        var descubierto = Assert.Single(sesion.ConsultarOperacionesPendientes());
        Assert.Equal(801, descubierto.Auditoria!.IdAuditoriaInventario);
        Assert.Throws<FalloActualizacionTipologiaException>(() => sesion.AcreditarPreparacionParaReemplazo(entorno.Identidad.IdOperacion));
        sesion.GuardarReferenciaAuditoria(entorno.Identidad.IdOperacion, entorno.Auditoria());
        Assert.NotNull(sesion.AcreditarPreparacionParaReemplazo(entorno.Identidad.IdOperacion).Auditoria);
    }

    [Fact]
    public async Task Auditoria_de_otro_documento_o_pk_distinta_no_reescribe_la_referencia()
    {
        using var entorno = new Entorno();
        using var sesion = await entorno.AbrirAsync();
        sesion.PrepararMaterialOperacion(entorno.Identidad, "Nueva");
        Assert.Throws<FalloActualizacionTipologiaException>(() => sesion.GuardarReferenciaAuditoria(entorno.Identidad.IdOperacion, entorno.Auditoria(idDocumento: 777)));
        sesion.GuardarReferenciaAuditoria(entorno.Identidad.IdOperacion, entorno.Auditoria());
        Assert.Throws<FalloActualizacionTipologiaException>(() => sesion.GuardarReferenciaAuditoria(entorno.Identidad.IdOperacion, entorno.Auditoria(idAuditoria: 802)));
        Assert.Equal(801, Assert.Single(sesion.ConsultarOperacionesPendientes()).Auditoria!.IdAuditoriaInventario);
    }

    [Fact]
    public async Task Perder_una_copia_no_impide_descubrir_pendiente_y_si_impide_autorizar_reemplazo()
    {
        using var entorno = new Entorno();
        using var sesion = await entorno.AbrirAsync();
        sesion.PrepararMaterialOperacion(entorno.Identidad, "Nueva");
        sesion.GuardarReferenciaAuditoria(entorno.Identidad.IdOperacion, entorno.Auditoria());
        File.Delete(entorno.Manifiestos()[0]);
        Assert.Single(sesion.ConsultarOperacionesPendientes());
        Assert.Throws<FalloActualizacionTipologiaException>(() => sesion.AcreditarPreparacionParaReemplazo(entorno.Identidad.IdOperacion));
        Assert.All(entorno.Recursos, x => Assert.Equal(Xml, File.ReadAllText(x.RutaXml!)));
    }

    [Fact]
    public async Task Error_del_registro_conserva_causa_privada_y_operacion_controlada_en_el_diagnostico()
    {
        using var entorno = new Entorno();
        File.Delete(entorno.Recursos[0].RutaXml!);
        var causa = await Assert.ThrowsAsync<FalloActualizacionTipologiaException>(() => entorno.AbrirAsync());
        Assert.NotNull(causa.InnerException);
        var fabrica = new ErrorActualizacionTipologiaFactory(NullLogger<ErrorActualizacionTipologiaFactory>.Instance);
        var respuesta = fabrica.CrearRespuestaError(causa.Codigo, "prueba-durable", "endpoint", "ActualizarTipologiaWorkflowRadicacion", 1, 7, causa);
        Assert.Equal(500, respuesta.EstadoHttp);
        var texto = JsonSerializer.Serialize(respuesta.Respuesta);
        using var json = JsonDocument.Parse(texto);
        Assert.Equal("PrepararRecuperacionTipologia", json.RootElement.GetProperty("meta").GetProperty("Metadata").GetProperty("Operation").GetString());
        Assert.DoesNotContain(entorno.Raiz, texto);
        Assert.DoesNotContain("TIPDOC_XML_ABSENT", texto);
        Assert.False(File.Exists(entorno.Recursos[0].RutaXml!));
    }

    [Fact]
    public async Task Proceso_nuevo_lee_preparacion_tras_caida_y_adquiere_bloqueos_liberados_por_el_sistema()
    {
        using var entorno = new Entorno();
        using var proceso = IniciarProcesoSonda(entorno, "caida");
        await EsperarSondaAsync(proceso);
        Assert.NotEqual(0, proceso.ExitCode);
        Assert.True(File.Exists(Path.Combine(entorno.Raiz, "sonda-preparada")), "El hijo debe haber persistido la preparación antes de morir.");
        using var lectorNuevo = IniciarProcesoSonda(entorno, "leer");
        await EsperarSondaAsync(lectorNuevo);
        Assert.Equal(0, lectorNuevo.ExitCode);
        Assert.True(File.Exists(Path.Combine(entorno.Raiz, "sonda-releida")), "El lector debe iniciarse después de terminar el escritor y comprobar material/auditoría sin memoria del escritor.");
        using var sesion = await entorno.AbrirAsync();
        var pendiente = Assert.Single(sesion.ConsultarOperacionesPendientes());
        Assert.NotNull(pendiente.Auditoria);
        Assert.Equal(801, pendiente.Auditoria.IdAuditoriaInventario);
        Assert.Equal(2, pendiente.Archivos.Count);
        sesion.AcreditarPreparacionParaReemplazo(pendiente.Identidad.IdOperacion);
        Assert.All(entorno.Recursos, x => Assert.Equal(Xml, File.ReadAllText(x.RutaXml!)));
    }

    [Fact]
    public async Task Otro_proceso_no_adquiere_exclusion_mientras_el_padre_la_conserva()
    {
        using var entorno = new Entorno();
        using var sesion = await entorno.AbrirAsync();
        using var proceso = IniciarProcesoSonda(entorno, "competir");
        await EsperarSondaAsync(proceso);
        Assert.Equal(0, proceso.ExitCode);
        Assert.True(File.Exists(Path.Combine(entorno.Raiz, "sonda-excluida")));
        Assert.Empty(sesion.ConsultarOperacionesPendientes());
    }

    [Fact]
    public async Task Sonda_aislada_de_persistencia()
    {
        var raiz = Environment.GetEnvironmentVariable("TIPDOC_TEST_DURABLE_ROOT");
        var modo = Environment.GetEnvironmentVariable("TIPDOC_TEST_DURABLE_MODE");
        using var entorno = new Entorno(raiz);
        if (modo == "competir")
        {
            await Assert.ThrowsAsync<FalloActualizacionTipologiaException>(() => entorno.AbrirAsync());
            File.WriteAllText(Path.Combine(entorno.Raiz, "sonda-excluida"), "OK");
            return;
        }
        using var sesion = await entorno.AbrirAsync();
        if (modo == "leer")
        {
            var pendiente = Assert.Single(sesion.ConsultarOperacionesPendientes());
            Assert.Equal(801, pendiente.Auditoria!.IdAuditoriaInventario);
            sesion.AcreditarPreparacionParaReemplazo(pendiente.Identidad.IdOperacion);
            Assert.All(entorno.Recursos, x => Assert.Equal(Xml, File.ReadAllText(x.RutaXml!)));
            File.WriteAllText(Path.Combine(entorno.Raiz, "sonda-releida"), "OK");
            return;
        }
        sesion.PrepararMaterialOperacion(entorno.Identidad, "Nueva");
        sesion.GuardarReferenciaAuditoria(entorno.Identidad.IdOperacion, entorno.Auditoria());
        if (modo == "caida")
        {
            File.WriteAllText(Path.Combine(entorno.Raiz, "sonda-preparada"), "OK");
            Process.GetCurrentProcess().Kill();
            await Task.Delay(Timeout.InfiniteTimeSpan);
        }
        Assert.Equal(801, sesion.AcreditarPreparacionParaReemplazo(entorno.Identidad.IdOperacion).Auditoria!.IdAuditoriaInventario);
    }

    private static Process IniciarProcesoSonda(Entorno entorno, string modo)
    {
        var inicio = new ProcessStartInfo("dotnet") { UseShellExecute = false, CreateNoWindow = true };
        inicio.ArgumentList.Add("vstest");
        inicio.ArgumentList.Add(typeof(TipologiasDocumentalesActualizacionDurableTests).Assembly.Location);
        inicio.ArgumentList.Add("/TestCaseFilter:FullyQualifiedName=TramiteDiasVencimiento.Tests.TipologiasDocumentalesActualizacionDurableTests.Sonda_aislada_de_persistencia");
        inicio.Environment["TIPDOC_TEST_DURABLE_ROOT"] = entorno.Raiz;
        inicio.Environment["TIPDOC_TEST_DURABLE_MODE"] = modo;
        return Process.Start(inicio)!;
    }

    private static async Task EsperarSondaAsync(Process proceso)
    {
        using var limite = new CancellationTokenSource(TimeSpan.FromSeconds(60));
        try { await proceso.WaitForExitAsync(limite.Token); }
        catch (OperationCanceledException)
        {
            if (!proceso.HasExited) proceso.Kill(entireProcessTree: true);
            await proceso.WaitForExitAsync();
            throw;
        }
    }

    private static string DirectorioRecurso(string xml)
    {
        var clave = OperatingSystem.IsWindows() ? xml.ToUpperInvariant() : xml;
        return Path.Combine(Path.GetDirectoryName(xml)!, ".tipdoc-actualizacion-" + Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(clave))));
    }

    [SupportedOSPlatform("windows")]
    private static string[] PermisosEfectivos(FileSystemSecurity seguridad)
    {
        return seguridad.GetAccessRules(true, true, typeof(SecurityIdentifier)).Cast<FileSystemAccessRule>()
            .GroupBy(x => (x.IdentityReference.Value, x.AccessControlType, x.InheritanceFlags, x.PropagationFlags))
            .Select(grupo => Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(grupo.Key.ToString()))) + ":" +
                grupo.Aggregate(0, (mascara, regla) => mascara | (int)regla.FileSystemRights).ToString("X8"))
            .OrderBy(x => x, StringComparer.Ordinal).ToArray();
    }

    internal sealed class Entorno : IDisposable
    {
        private readonly bool _propietario;
        public string Raiz { get; }
        public IReadOnlyList<ExpedienteActualizacionTipologia> Recursos { get; }
        public IdentidadRecuperacionTipologia Identidad { get; } = new()
        {
            IdOperacion = Guid.NewGuid(), AliasDocumental = "DA_PRUEBA", NombreGabinete = "gab_prueba", IdDocumento = 123,
            IdRegistroProduccionDocumental = 456, UsuarioId = 7, Contexto = "WORKFLOW"
        };

        public Entorno(string? raiz = null)
        {
            _propietario = raiz is null;
            Raiz = raiz ?? Path.Combine(Path.GetTempPath(), "scrum500-durable-" + Guid.NewGuid().ToString("N"));
            Assert.StartsWith(Path.GetFullPath(Path.GetTempPath()), Path.GetFullPath(Raiz), StringComparison.OrdinalIgnoreCase);
            Assert.StartsWith("scrum500-durable-", Path.GetFileName(Raiz));
            if (_propietario) Directory.CreateDirectory(Raiz);
            Recursos = Enumerable.Range(1, 2).Select(i => new ExpedienteActualizacionTipologia
            {
                IdExpediente = i, AplicaXml = true, RutaXml = Path.Combine(Raiz, i.ToString("D9") + ".xml"),
                Indice = new IndiceExpedienteTipologiaRow { IdIndice = i + 10, IdInventario = 456, IdExpediente = i }
            }).ToArray();
            if (_propietario) foreach (var recurso in Recursos) File.WriteAllBytes(recurso.RutaXml!, Encoding.UTF8.GetBytes(Xml));
        }

        public Task<ISesionRegistroDurableTipologia> AbrirAsync(CancellationToken cancelacion = default) =>
            new RegistroDurableXmlTipologia(new PreparadorXmlTipologiaDocumental(), TimeSpan.Zero).AbrirRecursosXmlAsync(Recursos, cancelacion);

        public string[] Manifiestos() => Directory.GetFiles(Raiz, "*.json", SearchOption.AllDirectories);

        public ReferenciaAuditoriaTipologia Auditoria(long idDocumento = 123, long idAuditoria = 801) => new()
        {
            IdOperacion = Identidad.IdOperacion, IdAuditoriaInventario = idAuditoria, IdDocumento = idDocumento,
            IdRegistroProduccionDocumental = 456, NombreGabinete = "gab_prueba", UsuarioId = 7, Contexto = "WORKFLOW"
        };

        public void Dispose()
        {
            if (_propietario && Directory.Exists(Raiz)) Directory.Delete(Raiz, recursive: true);
        }
    }
}
