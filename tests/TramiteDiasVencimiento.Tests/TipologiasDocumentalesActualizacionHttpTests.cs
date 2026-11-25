extern alias DocuArchiApi;

using System.IdentityModel.Tokens.Jwt;
using System.Net;
using System.Net.Http.Headers;
using System.Reflection;
using System.Security.Claims;
using System.Text;
using System.Text.Json;
using System.Data;
using System.Xml.Linq;
using AutoMapper;
using Dapper;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Hosting.Server;
using Microsoft.AspNetCore.Hosting.Server.Features;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ApplicationParts;
using Microsoft.AspNetCore.Mvc.Controllers;
using Microsoft.AspNetCore.TestHost;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Logging.Abstractions;
using Microsoft.IdentityModel.Tokens;
using MiApp.DTOs.DTOs.GestorDocumental.TipologiasDocumentales.Actualizacion;
using MiApp.Models.Models.GestorDocumental.TipologiasDocumentales.Actualizacion;
using MiApp.Repository.DataAccess;
using MiApp.Repository.Repositorio.DataAccess;
using MiApp.Repository.Repositorio.GestorDocumental.TipologiasDocumentales.Actualizacion;
using MiApp.Services.Service.GestorDocumental.TipologiasDocumentales.Actualizacion;
using MiApp.Services.Service.Mapping;
using MiApp.Services.Service.Seguridad.Autorizacion.CurrentClaim;
using Moq;
using MySql.Data.MySqlClient;
using TramiteDiasVencimiento.Tests.Workflow.Terminar;
using Xunit;
using Fixture = TramiteDiasVencimiento.Tests.TipologiasDocumentalesActualizacionEscrituraMySqlTests.Fixture;
using ApiRegistro = DocuArchiApi::DocuArchi.Api.Infrastructure.DependencyInjection.ActualizacionTipologiaServiceCollectionExtensions;
using ApiController = DocuArchiApi::DocuArchi.Api.Controllers.GestorDocumental.TipologiasDocumentales.Actualizacion.WorkflowRadicacion.ActualizarTipologiaWorkflowRadicacionController;

namespace TramiteDiasVencimiento.Tests;

public sealed class TipologiasDocumentalesActualizacionHttpTests
{
    private const string Ruta = "/api/gestor-documental/tipologias-documentales/actualizacion/workflow-radicacion/";
    private const string Wf = """{"Contexto":"WORKFLOW","NombreGabinete":"gab_sintetico","IdTareaWf":7,"IdTipologiaDocumental":55}""";
    private const string Ra = """{"Contexto":"RADICACION","NombreGabinete":"gab_sintetico","Radicado":"RAD-SINTETICO","IdTipologiaDocumental":null}""";
    private const string Clave = "scrum500-solo-fixture-jwt-clave-simetrica-de-prueba-2026";
    private const string Privado = "PRIVATE_SENTINEL password=secreto-ficticio SELECT dato FROM tabla_privada C:\\privado\\archivo.pdf";

    [Theory]
    [InlineData(Wf, "WORKFLOW", true)]
    [InlineData(Ra, "RADICACION", false)]
    public async Task PATCH_Production_usa_controller_servicio_mapping_y_claims_reales(string cuerpo, string contexto, bool cambio)
    {
        await using var host = await Host.CrearAsync(cambio: cambio);
        using var respuesta = await host.EnviarAsync(cuerpo);
        Assert.Equal(HttpStatusCode.OK, respuesta.StatusCode);
        using var json = JsonDocument.Parse(await respuesta.Content.ReadAsStringAsync());
        var raiz = json.RootElement;
        Assert.True(raiz.GetProperty("success").GetBoolean());
        Assert.Equal("OK", raiz.GetProperty("message").GetString());
        var datos = raiz.GetProperty("data");
        Assert.Equal(123, datos.GetProperty("IdDocumento").GetInt64());
        Assert.Equal(456, datos.GetProperty("IdRegistroProduccionDocumental").GetInt64());
        Assert.Equal(contexto, datos.GetProperty("Contexto").GetString());
        Assert.Equal(cambio, datos.GetProperty("CambioAplicado").GetBoolean());
        var clasificacion = datos.GetProperty("Clasificacion");
        Assert.Equal(18, clasificacion.GetProperty("IdSerie").GetInt64());
        if (contexto == "RADICACION")
        {
            Assert.Equal(JsonValueKind.Null, clasificacion.GetProperty("IdTipologiaDocumental").ValueKind);
            Assert.Equal(JsonValueKind.Null, clasificacion.GetProperty("DescripcionTipologia").ValueKind);
        }
        else Assert.Equal(55, clasificacion.GetProperty("IdTipologiaDocumental").GetInt64());
        Assert.Empty(raiz.GetProperty("errors").EnumerateArray());
        Assert.Equal("scrum500-http-fixture", raiz.GetProperty("meta").GetProperty("RequestId").GetString());
        Assert.Equal(1, host.Llamadas);
        Assert.Equal(Environments.Production, host.App.Environment.EnvironmentName);
        using var ambito = host.App.Services.CreateScope();
        Assert.IsType<ActualizacionTipologiaWorkflowRadicacionService>(ambito.ServiceProvider.GetRequiredService<IActualizacionTipologiaWorkflowRadicacionService>());
        Assert.IsType<RecuperadorActualizacionTipologia>(ambito.ServiceProvider.GetRequiredService<IRecuperadorActualizacionTipologia>());
        Assert.Contains(host.App.Services.GetServices<IHostedService>(), x => x is ServicioInicioRecuperacionTipologia);
    }

    public static IEnumerable<object[]> CuerposInvalidos()
    {
        yield return new object[] { Wf.Replace(",\"IdTipologiaDocumental\":55", "") };
        foreach (var seleccion in new[] { "0", "-1", "1.5", "\"55\"", "true", "{}", "[]" })
            yield return new object[] { Wf.Replace(":55", ":" + seleccion) };
        yield return new object[] { Wf.Replace("55}", "55,\"idtipologiadocumental\":56}") };
        yield return new object[] { Wf.Replace("55}", "55,\"RutaArchivo\":\"PRIVATE_SENTINEL\"}") };
        yield return new object[] { Wf.Replace("55}", "55,\"Tipo\":\"ENTRANTE\"}") };
        yield return new object[] { Ra.Replace("null}", "null,\"IdTareaWf\":7}") };
        foreach (var cuerpo in new[] { "null", "[]", "{}", "{", "", " ", "\"PRIVATE_SENTINEL\"" }) yield return new object[] { cuerpo };
    }

    [Theory]
    [MemberData(nameof(CuerposInvalidos))]
    public async Task Binding_invalido_devuelve_contrato_400_sin_invocar_coordinador(string cuerpo)
    {
        await using var host = await Host.CrearAsync();
        using var respuesta = await host.EnviarAsync(cuerpo);
        await ComprobarErrorAsync(host, respuesta, 400, "TIPDOC-UPD-REQUEST-INVALID");
        Assert.Equal(0, host.Llamadas);
    }

    [Theory]
    [InlineData("{", true)]
    [InlineData("{\"Contexto\":\"WORKFLOW\",\"NombreGabinete\":\"gab_sintetico\",\"IdTareaWf\":7,\"IdTipologiaDocumental\":\"55\"}", true)]
    [InlineData("", false)]
    public async Task Binding_JSON_conserva_codigo_tecnico_disponible_sin_inventarlo_para_body_ausente(string cuerpo, bool tieneCausaJson)
    {
        await using var host = await Host.CrearAsync();
        using var respuesta = await host.EnviarAsync(cuerpo);
        var raiz = await ComprobarErrorAsync(host, respuesta, 400, "TIPDOC-UPD-REQUEST-INVALID");
        var diagnostico = raiz.GetProperty("meta").GetProperty("Metadata");
        Assert.Equal("binding", diagnostico.GetProperty("Stage").GetString());
        Assert.Equal("LeerSolicitudActualizacionTipologia", diagnostico.GetProperty("Operation").GetString());
        if (tieneCausaJson) Assert.Equal("JSON_INVALID", diagnostico.GetProperty("TechnicalCode").GetString());
        else Assert.Equal(JsonValueKind.Null, diagnostico.GetProperty("TechnicalCode").ValueKind);
        Assert.Equal(0, host.Llamadas);
    }

    [Fact]
    public async Task Binding_JSON_invalido_UTF16_conserva_causa_sin_cambiar_HTTP_400()
    {
        await using var host = await Host.CrearAsync();
        using var respuesta = await host.EnviarAsync("{", codificacion: Encoding.Unicode);
        var raiz = await ComprobarErrorAsync(host, respuesta, 400, "TIPDOC-UPD-REQUEST-INVALID");
        Assert.Equal("JSON_INVALID", raiz.GetProperty("meta").GetProperty("Metadata").GetProperty("TechnicalCode").GetString());
        Assert.Equal(0, host.Llamadas);
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public async Task Binding_JSON_valido_conserva_UTF8_y_UTF16(bool utf16)
    {
        await using var host = await Host.CrearAsync();
        using var respuesta = await host.EnviarAsync(Wf, codificacion: utf16 ? Encoding.Unicode : Encoding.UTF8);
        Assert.Equal(HttpStatusCode.OK, respuesta.StatusCode);
        using var json = JsonDocument.Parse(await respuesta.Content.ReadAsStringAsync());
        Assert.True(json.RootElement.GetProperty("success").GetBoolean());
        Assert.Equal(1, host.Llamadas);
    }


    [Theory]
    [InlineData("cero")]
    [InlineData("0")]
    [InlineData("-1")]
    [InlineData("9223372036854775808")]
    public async Task Ruta_invalida_devuelve_400_propio(string documento)
    {
        await using var host = await Host.CrearAsync();
        using var respuesta = await host.EnviarAsync(Wf, documento: documento);
        await ComprobarErrorAsync(host, respuesta, 400, "TIPDOC-UPD-REQUEST-INVALID");
        Assert.Equal(0, host.Llamadas);
    }

    [Theory]
    [InlineData("text/plain", null, 415, "TIPDOC-UPD-CONTENT-TYPE-NOT-SUPPORTED")]
    [InlineData("application/merge-patch+json", null, 415, "TIPDOC-UPD-CONTENT-TYPE-NOT-SUPPORTED")]
    [InlineData("application/json", "text/plain", 406, "TIPDOC-UPD-RESPONSE-TYPE-NOT-ACCEPTABLE")]
    [InlineData("application/json", "application/json;q=0,*/*;q=1", 406, "TIPDOC-UPD-RESPONSE-TYPE-NOT-ACCEPTABLE")]
    public async Task Negociacion_incompatible_conserva_envoltorio_y_codigo(string contenido, string? acepta, int estado, string codigo)
    {
        await using var host = await Host.CrearAsync();
        using var respuesta = await host.EnviarAsync(Wf, contenido: contenido, acepta: acepta);
        await ComprobarErrorAsync(host, respuesta, estado, codigo);
        Assert.Equal(0, host.Llamadas);
    }

    [Theory]
    [InlineData("*/*")]
    [InlineData("application/*")]
    [InlineData("text/plain,application/json;q=0.1")]
    public async Task Aceptacion_JSON_valida_permite_el_PATCH(string acepta)
    {
        await using var host = await Host.CrearAsync();
        using var respuesta = await host.EnviarAsync(Wf, acepta: acepta);
        Assert.Equal(HttpStatusCode.OK, respuesta.StatusCode);
    }

    [Theory]
    [InlineData("ausente")]
    [InlineData("expirado")]
    [InlineData("firma-invalida")]
    public async Task JWT_no_autenticado_devuelve_401_propio_sin_cambiar_otras_rutas(string token)
    {
        await using var host = await Host.CrearAsync();
        using var respuesta = await host.EnviarAsync(Wf, token: token);
        await ComprobarErrorAsync(host, respuesta, 401, "TIPDOC-UPD-AUTH-REQUIRED");
        Assert.Equal("Bearer", Assert.Single(respuesta.Headers.WwwAuthenticate).Scheme);
        Assert.Equal(0, host.Llamadas);
        using var legado = await host.Cliente.GetAsync("/fixture/legado-autorizado");
        Assert.Equal(HttpStatusCode.Unauthorized, legado.StatusCode);
        Assert.Equal("", await legado.Content.ReadAsStringAsync());
    }

    [Theory]
    [InlineData("ra.documentos.cambiar-tipologia", false)]
    [InlineData("wf.documentos.cambiar-tipologia", true)]
    public async Task Capacidad_de_otro_modulo_o_claim_incompleto_devuelve_403(string permiso, bool omitirIdentidad)
    {
        await using var host = await Host.CrearAsync();
        using var respuesta = await host.EnviarAsync(Wf, permiso: permiso, omitirIdentidad: omitirIdentidad);
        await ComprobarErrorAsync(host, respuesta, 403, "TIPDOC-UPD-ACCESS-DENIED");
    }

    [Theory]
    [InlineData("TIPDOC-UPD-DOCUMENT-NOT-FOUND", 404)]
    [InlineData("TIPDOC-UPD-CONTEXT-MISMATCH", 409)]
    public async Task Fallo_funcional_conserva_codigo_y_HTTP(string codigo, int estado)
    {
        await using var host = await Host.CrearAsync(new FalloActualizacionTipologiaException(codigo, "context", "AutorizarActualizacionTipologia"));
        using var respuesta = await host.EnviarAsync(Wf);
        await ComprobarErrorAsync(host, respuesta, estado, codigo);
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public async Task Causa_primaria_y_secundaria_privadas_no_se_serializan_en_Production(bool codigoTecnico)
    {
        var causa = new InvalidOperationException(Privado + new string('x', 5000));
        var fallo = new FalloActualizacionTipologiaException("TIPDOC-UPD-RESTRICTION-CHECK-FAILED", "restrictions", "ConsultarExigenciaTipologia",
            causa, Privado, codigoTecnico ? "1064" : null, [new IOException(Privado)]);
        await using var host = await Host.CrearAsync(fallo);
        using var respuesta = await host.EnviarAsync(Wf);
        var raiz = await ComprobarErrorAsync(host, respuesta, 500, fallo.Codigo);
        var diagnostico = raiz.GetProperty("meta").GetProperty("Metadata");
        Assert.Equal("restrictions", diagnostico.GetProperty("Stage").GetString());
        Assert.Equal("ConsultarExigenciaTipologia", diagnostico.GetProperty("Operation").GetString());
        Assert.Equal(1, diagnostico.GetProperty("SecondaryFailureCount").GetInt32());
        if (codigoTecnico) Assert.Equal("1064", diagnostico.GetProperty("TechnicalCode").GetString());
        else Assert.Equal(JsonValueKind.Null, diagnostico.GetProperty("TechnicalCode").ValueKind);
        Assert.Same(causa, fallo.InnerException);
        Assert.InRange(diagnostico.GetProperty("TechnicalDetail").GetString()!.Length, 1, 300);
    }

    [Fact]
    public async Task Excepcion_inesperada_se_proyecta_sin_texto_crudo()
    {
        await using var host = await Host.CrearAsync(new InvalidOperationException(Privado));
        using var respuesta = await host.EnviarAsync(Wf);
        await ComprobarErrorAsync(host, respuesta, 500, "TIPDOC-UPD-UNEXPECTED");
    }

    [DockerRequiredFact]
    [Trait("SCRUM500", "E2E-RADICACION")]
    public async Task E2E_Radicacion_HTTP_real_DI_SQL_retirada_sin_expediente_y_repeticion()
    {
        await using var fixture = await Fixture.CrearAsync();
        await PrepararAutorizacionAsync(fixture);
        await using var host = await Host.CrearAsync(coordinadorReal: true, redReal: true, configurar: servicios => ConfigurarSqlReal(servicios, fixture));
        // Provoca un resultado fallido del motor real: la causa 1054 debe atravesar Repository/Service/HTTP.
        await fixture.Conexion.ExecuteAsync("ALTER TABLE ra_dig_config_digitalizacion CHANGE OBLIGA_LISTA_CHEQUEO OBLIGA_LISTA_CHEQUEO_PRIVADA INT");
        using (var errorProveedor = await host.EnviarAsync(Ra))
        {
            Assert.Equal(HttpStatusCode.InternalServerError, errorProveedor.StatusCode);
            var texto = await errorProveedor.Content.ReadAsStringAsync();
            using var json = JsonDocument.Parse(texto);
            Assert.Equal("TIPDOC-UPD-RESTRICTION-CHECK-FAILED", json.RootElement.GetProperty("message").GetString());
            var meta = json.RootElement.GetProperty("meta");
            Assert.Equal("1054", meta.GetProperty("Metadata").GetProperty("TechnicalCode").GetString());
            Assert.Equal("restrictions", meta.GetProperty("Metadata").GetProperty("Stage").GetString());
            Assert.Equal("ConsultarExigenciaTipologia", meta.GetProperty("Metadata").GetProperty("Operation").GetString());
            Assert.Equal("scrum500-http-fixture", meta.GetProperty("RequestId").GetString());
            Assert.DoesNotContain("OBLIGA_LISTA_CHEQUEO", texto);
            Assert.DoesNotContain("SELECT", texto);
            var evento = Assert.Single(host.Log.Eventos);
            Assert.Equal("1054", evento["TechnicalCode"]);
            Assert.Equal("scrum500-http-fixture", evento["RequestId"]);
        }
        await fixture.Conexion.ExecuteAsync("ALTER TABLE ra_dig_config_digitalizacion CHANGE OBLIGA_LISTA_CHEQUEO_PRIVADA OBLIGA_LISTA_CHEQUEO INT");
        using (var rechazada = await host.EnviarAsync(Ra, documento: "999"))
            Assert.Equal(HttpStatusCode.NotFound, rechazada.StatusCode);
        using (var rechazada = await host.EnviarAsync(Ra, permiso: "wf.documentos.cambiar-tipologia", permisoRa: false))
            Assert.Equal(HttpStatusCode.Forbidden, rechazada.StatusCode);
        Assert.Equal(0, await fixture.Conexion.ExecuteScalarAsync<int>("SELECT COUNT(*) FROM ra_log_inventario"));
        using (var aplicada = await host.EnviarAsync(Ra))
        {
            Assert.Equal(HttpStatusCode.OK, aplicada.StatusCode);
            using var json = JsonDocument.Parse(await aplicada.Content.ReadAsStringAsync());
            Assert.True(json.RootElement.GetProperty("data").GetProperty("CambioAplicado").GetBoolean());
            Assert.Equal(JsonValueKind.Null, json.RootElement.GetProperty("data").GetProperty("Clasificacion").GetProperty("IdTipologiaDocumental").ValueKind);
        }
        using (var repetida = await host.EnviarAsync(Ra))
        {
            Assert.Equal(HttpStatusCode.OK, repetida.StatusCode);
            using var json = JsonDocument.Parse(await repetida.Content.ReadAsStringAsync());
            Assert.False(json.RootElement.GetProperty("data").GetProperty("CambioAplicado").GetBoolean());
        }
        using var observador = new MySqlConnection(fixture.Cadena);
        await observador.OpenAsync();
        Assert.Null(await observador.ExecuteScalarAsync<long?>("SELECT ID_TIPODOCUMENTO FROM gab_sintetico WHERE ID=123"));
        Assert.Null(await observador.ExecuteScalarAsync<long?>("SELECT ID_TIPO_DOCUMENTO FROM registro_producion_documental WHERE ID_REGISTRO_PRODUCION_DOCUMENTAL=456"));
        Assert.Equal(8, await observador.ExecuteScalarAsync<int>("SELECT ID_SERIE FROM gab_sintetico WHERE ID=123"));
        Assert.Equal(10, await observador.ExecuteScalarAsync<int>("SELECT ID_SUB_SERIE FROM gab_sintetico WHERE ID=123"));
        Assert.Equal(1, await observador.ExecuteScalarAsync<int>("SELECT COUNT(*) FROM ra_log_inventario"));
        Assert.Equal(1, await observador.ExecuteScalarAsync<int>("SELECT COUNT(*) FROM logdocuarchi"));
        Assert.Equal(0, await observador.ExecuteScalarAsync<int>("SELECT COUNT(*) FROM expediente_archivo"));
    }

    [DockerRequiredFact]
    [Trait("SCRUM500", "E2E-WORKFLOW")]
    public async Task E2E_Workflow_HTTP_real_DI_SQL_XML_otra_serie_rechazos_y_restauracion()
    {
        await using var fixture = await Fixture.CrearAsync();
        await PrepararAutorizacionAsync(fixture);
        var raiz = Path.Combine(Path.GetTempPath(), "scrum500-http-" + Guid.NewGuid().ToString("N"));
        var disco = Path.Combine(raiz, "000000001");
        Directory.CreateDirectory(disco);
        var rutas = new[] { Path.Combine(disco, "000000009.xml"), Path.Combine(disco, "000000010.xml") };
        const string original = "<indice><DocumentoIndizado><Id>456</Id><Tipologia_Documental>Anterior</Tipologia_Documental><Folios>7</Folios></DocumentoIndizado><DocumentoIndizado><Id>999</Id><Tipologia_Documental>Ajena</Tipologia_Documental></DocumentoIndizado></indice>";
        try
        {
            foreach (var ruta in rutas) await File.WriteAllTextAsync(ruta, original, new UTF8Encoding(false));
            await fixture.Conexion.ExecuteAsync("INSERT INTO areas_depart_radicacion VALUES (4,'Area destino'); INSERT INTO series_documentales VALUES (9,4,'Serie destino'); INSERT INTO tipo_doc_series VALUES (46,9,'Destino autorizado',NULL); INSERT INTO ra_dig_tipos_docum_lista_chequeo VALUES (72,3,NULL,9,46,NULL,NULL,0,0); INSERT INTO expediente_archivo VALUES (9,1,2,1),(10,1,2,1); INSERT INTO ra_cert_indice_expediente VALUES (7,456,9,'Anterior'),(8,456,10,'Anterior'); INSERT INTO ra_ruta_expediente VALUES ('1',@raiz)", new { raiz });
            await using var host = await Host.CrearAsync(coordinadorReal: true, redReal: true, configurar: servicios => ConfigurarSqlReal(servicios, fixture));
            var solicitud = Wf.Replace("\"IdTareaWf\":7", "\"IdTareaWf\":177").Replace(":55", ":46");
            using (var rechazada = await host.EnviarAsync(solicitud, permiso: "ra.documentos.cambiar-tipologia"))
                Assert.Equal(HttpStatusCode.Forbidden, rechazada.StatusCode);
            using (var rechazada = await host.EnviarAsync(solicitud.Replace("177", "999")))
                Assert.False(rechazada.IsSuccessStatusCode);
            Assert.All(rutas, ruta => Assert.Equal(original, File.ReadAllText(ruta)));
            // Un lector existente impide reemplazar el segundo XML; el primero y SQL deben restaurarse.
            using (var bloqueo = new FileStream(rutas[1], FileMode.Open, FileAccess.Read, FileShare.Read))
            using (var fallida = await host.EnviarAsync(solicitud))
            {
                Assert.Equal(HttpStatusCode.InternalServerError, fallida.StatusCode);
                using var json = JsonDocument.Parse(await fallida.Content.ReadAsStringAsync());
                Assert.Equal("TIPDOC-UPD-PERSISTENCE-FAILED", json.RootElement.GetProperty("message").GetString());
            }
            Assert.All(rutas, ruta => Assert.Equal(original, File.ReadAllText(ruta)));
            Assert.Equal(45, await fixture.Conexion.ExecuteScalarAsync<int>("SELECT ID_TIPODOCUMENTO FROM gab_sintetico WHERE ID=123"));
            Assert.Equal(0, await fixture.Conexion.ExecuteScalarAsync<int>("SELECT COUNT(*) FROM ra_log_inventario"));
            using (var aplicada = await host.EnviarAsync(solicitud))
            {
                Assert.Equal(HttpStatusCode.OK, aplicada.StatusCode);
                using var json = JsonDocument.Parse(await aplicada.Content.ReadAsStringAsync());
                var datos = json.RootElement.GetProperty("data");
                Assert.True(datos.GetProperty("CambioAplicado").GetBoolean());
                Assert.Equal(9, datos.GetProperty("Clasificacion").GetProperty("IdSerie").GetInt64());
                Assert.Equal(JsonValueKind.Null, datos.GetProperty("Clasificacion").GetProperty("IdSubSerie").ValueKind);
            }
            using (var repetida = await host.EnviarAsync(solicitud))
            {
                Assert.Equal(HttpStatusCode.OK, repetida.StatusCode);
                using var json = JsonDocument.Parse(await repetida.Content.ReadAsStringAsync());
                Assert.False(json.RootElement.GetProperty("data").GetProperty("CambioAplicado").GetBoolean());
            }
            using var observador = new MySqlConnection(fixture.Cadena);
            await observador.OpenAsync();
            Assert.Equal(46, await observador.ExecuteScalarAsync<int>("SELECT ID_TIPODOCUMENTO FROM gab_sintetico WHERE ID=123"));
            Assert.Equal(46, await observador.ExecuteScalarAsync<int>("SELECT ID_TIPO_DOCUMENTO FROM registro_producion_documental WHERE ID_REGISTRO_PRODUCION_DOCUMENTAL=456"));
            Assert.Equal(2, await observador.ExecuteScalarAsync<int>("SELECT COUNT(*) FROM ra_cert_indice_expediente WHERE Tipologia_documental='Destino autorizado'"));
            Assert.Equal(1, await observador.ExecuteScalarAsync<int>("SELECT COUNT(*) FROM ra_log_inventario"));
            Assert.Equal(1, await observador.ExecuteScalarAsync<int>("SELECT COUNT(*) FROM logdocuarchi"));
            foreach (var ruta in rutas)
                Assert.True(XNode.DeepEquals(XDocument.Parse(original.Replace("Anterior", "Destino autorizado")), XDocument.Parse(File.ReadAllText(ruta))));
            Assert.Empty(Directory.GetFiles(raiz, "*.json", SearchOption.AllDirectories));
        }
        finally
        {
            var absoluta = Path.GetFullPath(raiz);
            if (!absoluta.StartsWith(Path.GetFullPath(Path.GetTempPath()), StringComparison.OrdinalIgnoreCase) || !Path.GetFileName(absoluta).StartsWith("scrum500-http-"))
                throw new InvalidOperationException("FIXTURE_CLEANUP_OUT_OF_SCOPE");
            if (Directory.Exists(absoluta)) Directory.Delete(absoluta, true);
        }
    }

    [DockerRequiredFact]
    public async Task Integracion_RA_gabinete_sin_nombre_area_aplica_regla_repite_y_retira_sin_agregar_columna()
    {
        await using var fixture = await Fixture.CrearAsync();
        await PrepararAutorizacionAsync(fixture);
        // Reproduce exclusivamente en el contenedor la ausencia física acreditada en Contabil real.
        await fixture.Conexion.ExecuteAsync("ALTER TABLE gab_sintetico DROP COLUMN NOMBREAREA; DELETE FROM tipos_doc_subseries; INSERT INTO areas_depart_radicacion VALUES (4,'Area destino'); INSERT INTO series_documentales VALUES (9,4,'Serie destino'); INSERT INTO tipo_doc_series VALUES (46,9,'Destino autorizado',NULL); INSERT INTO ra_dig_tipos_docum_lista_chequeo VALUES (72,3,NULL,9,46,NULL,NULL,0,0)");
        await using var host = await Host.CrearAsync(coordinadorReal: true, configurar: servicios => ConfigurarSqlReal(servicios, fixture));
        using (var mismaSubserie = await host.EnviarAsync(Ra.Replace("null", "45")))
        {
            Assert.Equal(HttpStatusCode.OK, mismaSubserie.StatusCode);
            using var json = JsonDocument.Parse(await mismaSubserie.Content.ReadAsStringAsync());
            Assert.False(json.RootElement.GetProperty("data").GetProperty("CambioAplicado").GetBoolean());
        }
        using (var aplicada = await host.EnviarAsync(Ra.Replace("null", "46")))
        {
            Assert.Equal(HttpStatusCode.OK, aplicada.StatusCode);
            using var json = JsonDocument.Parse(await aplicada.Content.ReadAsStringAsync());
            var datos = json.RootElement.GetProperty("data");
            Assert.True(datos.GetProperty("CambioAplicado").GetBoolean());
            Assert.Equal("Area destino", datos.GetProperty("Clasificacion").GetProperty("NombreArea").GetString());
            Assert.Equal(9, datos.GetProperty("Clasificacion").GetProperty("IdSerie").GetInt64());
        }
        using (var repetida = await host.EnviarAsync(Ra.Replace("null", "46")))
        {
            Assert.Equal(HttpStatusCode.OK, repetida.StatusCode);
            using var json = JsonDocument.Parse(await repetida.Content.ReadAsStringAsync());
            Assert.False(json.RootElement.GetProperty("data").GetProperty("CambioAplicado").GetBoolean());
        }
        using var observador = new MySqlConnection(fixture.Cadena);
        await observador.OpenAsync();
        Assert.Equal(4, await observador.ExecuteScalarAsync<int>("SELECT ID_AREA FROM gab_sintetico WHERE ID=123"));
        Assert.Equal(46, await observador.ExecuteScalarAsync<int>("SELECT ID_TIPODOCUMENTO FROM gab_sintetico WHERE ID=123"));
        Assert.Equal("Area destino", await observador.ExecuteScalarAsync<string>("SELECT NOMBRE_AREA_DEPARTAMENTO FROM registro_producion_documental WHERE ID_REGISTRO_PRODUCION_DOCUMENTAL=456"));
        Assert.Equal(1, await observador.ExecuteScalarAsync<int>("SELECT COUNT(*) FROM ra_log_inventario"));
        Assert.Equal(1, await observador.ExecuteScalarAsync<int>("SELECT COUNT(*) FROM logdocuarchi"));
        using (var retirada = await host.EnviarAsync(Ra)) Assert.Equal(HttpStatusCode.OK, retirada.StatusCode);
        Assert.Null(await observador.ExecuteScalarAsync<long?>("SELECT ID_TIPODOCUMENTO FROM gab_sintetico WHERE ID=123"));
        Assert.Equal(9, await observador.ExecuteScalarAsync<int>("SELECT ID_SERIE FROM gab_sintetico WHERE ID=123"));
        Assert.Equal("Area destino", await observador.ExecuteScalarAsync<string>("SELECT NOMBRE_AREA_DEPARTAMENTO FROM registro_producion_documental WHERE ID_REGISTRO_PRODUCION_DOCUMENTAL=456"));
        Assert.Equal(0, await observador.ExecuteScalarAsync<int>("SELECT COUNT(*) FROM information_schema.COLUMNS WHERE TABLE_SCHEMA=DATABASE() AND TABLE_NAME='gab_sintetico' AND COLUMN_NAME='NOMBREAREA'"));
        Assert.Equal(2, await observador.ExecuteScalarAsync<int>("SELECT COUNT(*) FROM ra_log_inventario"));
    }

    private static async Task PrepararAutorizacionAsync(Fixture fixture) => await fixture.Conexion.ExecuteAsync(
        await File.ReadAllTextAsync(Path.Combine(AppContext.BaseDirectory, "Database", "ActualizacionTipologia500", "autorizacion-schema.sql")));

    private static void ConfigurarSqlReal(IServiceCollection servicios, Fixture fixture)
    {
        var conexiones = new Mock<IDbConnectionFactory>(MockBehavior.Strict);
        conexiones.Setup(x => x.ProviderBsd()).Returns("mysql");
        conexiones.Setup(x => x.GetAvailableAliases()).Returns(["DOC-FIXTURE", "WF-FIXTURE"]);
        conexiones.Setup(x => x.GetOpenConnectionAsync(It.IsAny<string?>())).Returns(async (string? alias) =>
        { Assert.Contains(alias, new[] { "DOC-FIXTURE", "WF-FIXTURE" }); var conexion = new MySqlConnection(fixture.Cadena); await conexion.OpenAsync(); return (IDbConnection)conexion; });
        servicios.Replace(ServiceDescriptor.Singleton(conexiones.Object));
        servicios.Replace(ServiceDescriptor.Scoped<IUbicacionesRecuperacionTipologiaRepository, UbicacionesRecuperacionTipologiaRepository>());
    }

    private static async Task<JsonElement> ComprobarErrorAsync(Host host, HttpResponseMessage respuesta, int estado, string codigo)
    {
        Assert.Equal(estado, (int)respuesta.StatusCode);
        Assert.Equal("application/json", respuesta.Content.Headers.ContentType!.MediaType);
        var texto = await respuesta.Content.ReadAsStringAsync();
        Assert.DoesNotContain("PRIVATE_SENTINEL", texto);
        Assert.DoesNotContain("secreto-ficticio", texto);
        Assert.DoesNotContain("tabla_privada", texto);
        Assert.DoesNotContain("archivo.pdf", texto);
        using var json = JsonDocument.Parse(texto);
        var raiz = json.RootElement;
        Assert.False(raiz.GetProperty("success").GetBoolean());
        Assert.Equal(codigo, raiz.GetProperty("message").GetString());
        Assert.Equal(JsonValueKind.Null, raiz.GetProperty("data").ValueKind);
        Assert.Equal(codigo, Assert.Single(raiz.GetProperty("errors").EnumerateArray()).GetProperty("Code").GetString());
        Assert.Equal("scrum500-http-fixture", raiz.GetProperty("meta").GetProperty("RequestId").GetString());
        var log = Assert.Single(host.Log.Eventos);
        Assert.Equal("scrum500-http-fixture", log["RequestId"]);
        Assert.Equal(codigo, log["ErrorCode"]);
        return raiz.Clone();
    }

    private sealed class Host : IAsyncDisposable
    {
        public required WebApplication App { get; init; }
        public required HttpClient Cliente { get; init; }
        public required LoggerCaptura Log { get; init; }
        public int Llamadas;

        public static async Task<Host> CrearAsync(Exception? fallo = null, bool cambio = true, bool coordinadorReal = false, bool redReal = false, Action<IServiceCollection>? configurar = null)
        {
            var builder = WebApplication.CreateBuilder(new WebApplicationOptions { EnvironmentName = Environments.Production, ContentRootPath = Path.GetTempPath() });
            if (redReal) builder.WebHost.UseKestrel().UseUrls("http://127.0.0.1:0");
            else builder.WebHost.UseTestServer();
            builder.Logging.ClearProviders();
            builder.Services.AddControllers().AddApplicationPart(typeof(ApiController).Assembly).AddApplicationPart(typeof(PruebaLegadoTipologiaController).Assembly)
                .ConfigureApplicationPartManager(x => x.FeatureProviders.Add(new SoloControladoresPrueba()));
            builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme).AddJwtBearer(x =>
            {
                x.MapInboundClaims = false;
                x.TokenValidationParameters = new() { ValidateIssuer = true, ValidIssuer = "scrum500-fixture", ValidateAudience = true,
                    ValidAudience = "scrum500-fixture", ValidateLifetime = true, ClockSkew = TimeSpan.Zero,
                    ValidateIssuerSigningKey = true, IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(Clave)) };
            });
            builder.Services.AddAuthorization();
            builder.Services.AddHttpContextAccessor();
            builder.Services.AddScoped<ICurrentUserService, CurrentUserService>();
            builder.Services.AddSingleton(Mock.Of<IDbConnectionFactory>());
            builder.Services.AddScoped<DapperCrudEngine>();
            builder.Services.AddScoped<IDapperCrudEngine>(x => x.GetRequiredService<DapperCrudEngine>());
            builder.Services.AddScoped<IDapperCrudTransactionalEngine>(x => x.GetRequiredService<DapperCrudEngine>());
            var mapper = new MapperConfiguration(x => x.AddProfile<AutoMapperProfile>(), NullLoggerFactory.Instance).CreateMapper();
            builder.Services.AddSingleton(mapper);
            ApiRegistro.AgregarActualizacionTipologiaDocumental(builder.Services);
            var ubicaciones = new Mock<IUbicacionesRecuperacionTipologiaRepository>(MockBehavior.Strict);
            ubicaciones.Setup(x => x.ConsultarAliasesConfigurados()).Returns(Array.Empty<string>());
            builder.Services.Replace(ServiceDescriptor.Scoped<IUbicacionesRecuperacionTipologiaRepository>(_ => ubicaciones.Object));
            var log = new LoggerCaptura();
            builder.Services.AddSingleton<ILogger<ErrorActualizacionTipologiaFactory>>(log);
            Host host = null!;
            if (!coordinadorReal) builder.Services.Replace(ServiceDescriptor.Scoped<ICoordinadorActualizacionTipologia>(sp =>
            {
                var coordinador = new Mock<ICoordinadorActualizacionTipologia>(MockBehavior.Strict);
                coordinador.Setup(x => x.CoordinarActualizacionTipologiaAsync(It.IsAny<ActualizarTipologiaWorkflowRadicacionRequestDto>(), It.IsAny<long>(), It.IsAny<CancellationToken>()))
                    .Returns<ActualizarTipologiaWorkflowRadicacionRequestDto, long, CancellationToken>((solicitud, id, ct) =>
                    {
                        Interlocked.Increment(ref host.Llamadas);
                        sp.GetRequiredService<IAutorizacionActualizacionTipologiaService>().ResolverActorAutorizado(solicitud.Contexto);
                        if (fallo is not null) return Task.FromException<ResultadoCoordinacionTipologia>(fallo);
                        return Task.FromResult(new ResultadoCoordinacionTipologia { Contexto = solicitud.Contexto, IdDocumento = id,
                            IdRegistroProduccionDocumental = 456, NombreGabinete = solicitud.NombreGabinete, CambioAplicado = cambio,
                            Clasificacion = new() { IdArea = 12, IdSerie = 18, NombreSerie = "Otra serie", IdTipologiaDocumental = solicitud.IdTipologiaDocumental,
                                DescripcionTipologia = solicitud.IdTipologiaDocumental.HasValue ? "Tipología destino" : null } });
                    });
                return coordinador.Object;
            }));
            configurar?.Invoke(builder.Services);
            var app = builder.Build();
            app.Use((contexto, next) => { contexto.TraceIdentifier = "scrum500-http-fixture"; return next(contexto); });
            app.UseAuthentication();
            app.UseAuthorization();
            app.MapControllers();
            await app.StartAsync();
            var cliente = redReal ? new HttpClient { BaseAddress = new Uri(app.Services.GetRequiredService<IServer>().Features.Get<IServerAddressesFeature>()!.Addresses.Single()) } : app.GetTestClient();
            cliente.Timeout = TimeSpan.FromSeconds(45);
            host = new Host { App = app, Cliente = cliente, Log = log };
            return host;
        }

        public async Task<HttpResponseMessage> EnviarAsync(string cuerpo, string documento = "123", string contenido = "application/json", string? acepta = null,
            string token = "valido", string permiso = "wf.documentos.cambiar-tipologia", bool omitirIdentidad = false, bool permisoRa = true, Encoding? codificacion = null)
        {
            using var peticion = new HttpRequestMessage(HttpMethod.Patch, Ruta + documento);
            peticion.Content = new StringContent(cuerpo, codificacion ?? Encoding.UTF8, contenido);
            if (acepta is not null) peticion.Headers.TryAddWithoutValidation("Accept", acepta);
            peticion.Headers.Add("X-Request-ID", "PRIVATE_SENTINEL-no-confiable");
            if (token != "ausente")
            {
                var claims = new List<Claim> { new("usuarioid", "93"), new("login", "actor-ficticio"), new("defaulalias", "DOC-FIXTURE"),
                    new("defaulaliaswf", "WF-FIXTURE"), new("IdUsuarioRadicador", "81"), new("perm", permiso) };
                if (permisoRa) claims.Add(new("perm", "ra.documentos.cambiar-tipologia"));
                if (!omitirIdentidad) claims.Add(new("IdUsuarioWorkflow", "71"));
                var jwt = new JwtSecurityToken("scrum500-fixture", "scrum500-fixture", claims, DateTime.UtcNow.AddMinutes(-10),
                    token == "expirado" ? DateTime.UtcNow.AddMinutes(-5) : DateTime.UtcNow.AddMinutes(5),
                    new SigningCredentials(new SymmetricSecurityKey(Encoding.UTF8.GetBytes(token == "firma-invalida" ? Clave + "otra" : Clave)), SecurityAlgorithms.HmacSha256));
                peticion.Headers.Authorization = new AuthenticationHeaderValue("Bearer", new JwtSecurityTokenHandler().WriteToken(jwt));
            }
            return await Cliente.SendAsync(peticion);
        }

        public async ValueTask DisposeAsync() { Cliente.Dispose(); await App.DisposeAsync(); }
    }

    private sealed class SoloControladoresPrueba : IApplicationFeatureProvider<ControllerFeature>
    {
        public void PopulateFeature(IEnumerable<ApplicationPart> parts, ControllerFeature feature)
        {
            foreach (var tipo in feature.Controllers.Where(x => x.AsType() != typeof(ApiController) && x.AsType() != typeof(PruebaLegadoTipologiaController)).ToArray())
                feature.Controllers.Remove(tipo);
        }
    }

    private sealed class LoggerCaptura : ILogger<ErrorActualizacionTipologiaFactory>
    {
        public List<Dictionary<string, object?>> Eventos { get; } = [];
        public IDisposable? BeginScope<TState>(TState state) where TState : notnull => null;
        public bool IsEnabled(LogLevel logLevel) => true;
        public void Log<TState>(LogLevel logLevel, EventId eventId, TState state, Exception? exception, Func<TState, Exception?, string> formatter)
        {
            Assert.Null(exception);
            Assert.DoesNotContain("PRIVATE_SENTINEL", formatter(state, exception));
            Eventos.Add(((IEnumerable<KeyValuePair<string, object?>>)(object)state!).ToDictionary(x => x.Key, x => x.Value));
        }
    }
}

[ApiController]
[Authorize]
public sealed class PruebaLegadoTipologiaController : ControllerBase
{
    [HttpGet("/fixture/legado-autorizado")]
    public IActionResult Obtener() => Ok();
}
