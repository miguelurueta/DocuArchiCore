using System.Net;
using System.Text.Json;
using Dapper;
using MiApp.DTOs.DTOs.GestorDocumental.Documentos.ListaDocumentosRadicados;
using MiApp.DTOs.DTOs.Workflow.BandejaCorrespondencia;
using MiApp.Models.Models.GestorDocumental.ContextoDocumental;
using MiApp.Repository.DataAccess;
using MiApp.Services.Service.GestorDocumental.ContextoDocumental;
using Microsoft.Extensions.DependencyInjection;
using Moq;
using MySql.Data.MySqlClient;
using Testcontainers.MySql;
using Xunit;

namespace TramiteDiasVencimiento.Tests;

public sealed partial class Scrum503ListadoHttpProductionTests
{
    [Theory]
    [InlineData(Operacional, "PRODUCCION", true)]
    [InlineData(Operacional, "DOCUARCHI", true)]
    [InlineData(Operacional, "MIGRACION", true)]
    [InlineData(Consulta, "PRODUCCION", true)]
    [InlineData(Consulta, "DOCUARCHI", true)]
    [InlineData(Consulta, "MIGRACION", true)]
    [InlineData(Operacional, "PRODUCCION", false)]
    [InlineData(Operacional, "DOCUARCHI", false)]
    [InlineData(Operacional, "MIGRACION", false)]
    [InlineData(Consulta, "PRODUCCION", false)]
    [InlineData(Consulta, "DOCUARCHI", false)]
    [InlineData(Consulta, "MIGRACION", false)]
    public async Task Origenes_propios_usan_resolutores_reales_y_entregan_menu_sin_permisos(string ruta, string origen, bool configuracion)
    {
        await using var host = await Host.CrearAsync(origen: origen);
        var solicitud = CrearSolicitudOrigen(origen);
        solicitud.IncludeConfig = configuracion;
        using var respuesta = await host.EnviarAsync(ruta, solicitudOrigen: solicitud);
        Assert.Equal(HttpStatusCode.OK, respuesta.StatusCode);
        using var json = JsonDocument.Parse(await respuesta.Content.ReadAsStringAsync());
        var datos = json.RootElement.GetProperty("data");
        var fila = Assert.Single(datos.GetProperty("Rows").EnumerateArray());
        Assert.Equal(ruta == Consulta ? "CONSULTA" : origen, fila.GetProperty("Values").GetProperty("SOURCE_MODULE").GetString());
        var contexto = fila.GetProperty("Meta").GetProperty("DocumentContext");
        Assert.Equal(100, contexto.GetProperty("IdDocumento").GetInt64());
        Assert.False(contexto.TryGetProperty("Radicado", out _));
        Assert.False(fila.GetProperty("Meta").TryGetProperty("DocumentActions", out _));
        if (origen == "PRODUCCION")
        {
            Assert.Equal(575, contexto.GetProperty("IdExpediente").GetInt32());
            Assert.Equal(ulong.MaxValue.ToString(), contexto.GetProperty("IdRegistroProduccionDocumental").GetString());
        }
        if (origen == "MIGRACION") Assert.Equal(ulong.MaxValue.ToString(), contexto.GetProperty("IdRegistroMigracion").GetString());
        if (configuracion) Assert.Equal(ruta == Consulta ? 1 : 5, datos.GetProperty("MenuActions").GetArrayLength());
        else Assert.False(datos.TryGetProperty("MenuActions", out _));
        Assert.Equal(2, host.ConsultasListado.Count);
        Assert.All(host.ConsultasListado, consulta =>
        {
            Assert.Equal(100L, consulta.Filters["ID"]);
            Assert.DoesNotContain("ENLASE", consulta.Filters.Keys);
            Assert.DoesNotContain(consulta.RawConditions, condicion => condicion.Contains("ra_anexos_respuesta"));
        });
        Assert.NotEmpty(host.ConsultasReferencias);
        Assert.DoesNotContain("CamposGabinete", json.RootElement.GetRawText());
        Assert.DoesNotContain("IdDocumentoResuelto", json.RootElement.GetRawText());
    }

    [Theory]
    [InlineData("3")]
    [InlineData("5")]
    [InlineData("OTRO")]
    public async Task Origen_no_explicito_rechazado_sin_lecturas(string origen)
    {
        await using var host = await Host.CrearAsync(origen: "DOCUARCHI");
        var solicitud = CrearSolicitudOrigen("DOCUARCHI");
        solicitud.ResolutionSource = origen;
        using var respuesta = await host.EnviarAsync(Operacional, solicitudOrigen: solicitud);
        Assert.Equal(HttpStatusCode.BadRequest, respuesta.StatusCode);
        Assert.Empty(host.ConsultasListado);
        Assert.Empty(host.ConsultasReferencias);
    }

    [Theory]
    [InlineData("0")]
    [InlineData("-1")]
    [InlineData("18446744073709551616")]
    [InlineData("1 OR 1=1")]
    [InlineData("+1")]
    public async Task Registro_unsigned_invalido_no_consulta(string id)
    {
        await using var host = await Host.CrearAsync(origen: "MIGRACION");
        var solicitud = CrearSolicitudOrigen("MIGRACION");
        solicitud.IdRegistroMigracion = id;
        using var respuesta = await host.EnviarAsync(Operacional, solicitudOrigen: solicitud);
        Assert.Equal(HttpStatusCode.BadRequest, respuesta.StatusCode);
        Assert.Empty(host.ConsultasReferencias);
    }

    [Theory]
    [InlineData("PRODUCCION")]
    [InlineData("DOCUARCHI")]
    [InlineData("MIGRACION")]
    public async Task Referencias_de_otro_origen_no_se_aceptan(string origen)
    {
        await using var host = await Host.CrearAsync(origen: origen);
        var solicitud = CrearSolicitudOrigen(origen);
        solicitud.IdTareaWorkflow = 999;
        using var respuesta = await host.EnviarAsync(Operacional, solicitudOrigen: solicitud);
        Assert.Equal(HttpStatusCode.BadRequest, respuesta.StatusCode);
        Assert.Empty(host.ConsultasReferencias);
    }

    [Theory]
    [InlineData(Operacional, "context-ambiguous", HttpStatusCode.Conflict)]
    [InlineData(Operacional, "context-empty", HttpStatusCode.NotFound)]
    [InlineData(Consulta, "context-ambiguous", HttpStatusCode.BadRequest)]
    public async Task Registro_no_unico_o_inexistente_no_consulta_documentos(string ruta, string escenario, HttpStatusCode esperado)
    {
        await using var host = await Host.CrearAsync(escenario, "PRODUCCION");
        using var respuesta = await host.EnviarAsync(ruta, solicitudOrigen: CrearSolicitudOrigen("PRODUCCION"));
        Assert.Equal(esperado, respuesta.StatusCode);
        Assert.Empty(host.ConsultasListado);
    }

    [Theory]
    [InlineData(Operacional, HttpStatusCode.InternalServerError)]
    [InlineData(Consulta, HttpStatusCode.BadRequest)]
    public async Task Fallo_del_lector_de_referencias_conserva_codigo_causa_sanitizada_y_correlacion(string ruta, HttpStatusCode esperado)
    {
        await using var host = await Host.CrearAsync("context-result", "MIGRACION");
        using var respuesta = await host.EnviarAsync(ruta, solicitudOrigen: CrearSolicitudOrigen("MIGRACION"));
        using var json = await ComprobarFalloSeguro(respuesta, esperado);
        var diagnostico = json.RootElement.GetProperty("meta").GetProperty("Metadata");
        Assert.Equal("context", diagnostico.GetProperty("Stage").GetString());
        Assert.Equal("RESULTADO_1064", diagnostico.GetProperty("TechnicalCode").GetString());
        Assert.Equal(JsonValueKind.Null, diagnostico.GetProperty("TechnicalDetail").ValueKind);
        if (ruta == Consulta)
        {
            Assert.Equal("GD_LISTA_DOCUMENTOS_VALIDATION", json.RootElement.GetProperty("errors")[0].GetProperty("Code").GetString());
            Assert.Equal("No fue posible resolver un contexto documental valido", json.RootElement.GetProperty("message").GetString());
        }
        Assert.Empty(host.ConsultasListado);
        ComprobarCorrelacion(host, "context");
    }

    [Fact]
    public async Task Predicado_de_json_no_se_enlaza_y_filtro_ID_no_sustituye_documento_resuelto()
    {
        await using var host = await Host.CrearAsync(origen: "DOCUARCHI");
        var solicitud = CrearSolicitudOrigen("DOCUARCHI");
        solicitud.StructuredFilters = [new WorkflowStructuredFilterDto { Field = "id", Operator = "eq", Value = 201 }];
        var cuerpo = JsonSerializer.Serialize(solicitud).TrimEnd('}') + ",\"IdDocumentoResuelto\":201,\"CamposGabineteResueltos\":[\"ID\",\"ENLASE\"]}";
        using var respuesta = await host.EnviarAsync(Operacional, solicitudOrigen: solicitud, cuerpoOriginal: cuerpo);
        Assert.Equal(HttpStatusCode.OK, respuesta.StatusCode);
        Assert.All(host.ConsultasListado, consulta => Assert.Equal(100L, consulta.Filters["ID"]));
    }

    [Fact]
    public async Task Contenedor_modular_registra_cinco_resolutores_unicos_en_scopes_reales()
    {
        await using var host = await Host.CrearAsync(origen: "DOCUARCHI");
        using var primerScope = host.App.Services.CreateScope();
        using var segundoScope = host.App.Services.CreateScope();
        var resolutores = primerScope.ServiceProvider.GetServices<IContextoDocumentalResolver>().ToArray();
        Assert.Equal(5, resolutores.Length);
        Assert.Equal(5, resolutores.Select(x => x.Source).Distinct().Count());
        Assert.Equal(Enum.GetValues<ContextoDocumentalResolutionSource>().Order(), resolutores.Select(x => x.Source).Order());
        var servicio = primerScope.ServiceProvider.GetRequiredService<IContextoDocumentalRadicadoService>();
        Assert.Same(servicio, primerScope.ServiceProvider.GetRequiredService<IContextoDocumentalRadicadoService>());
        Assert.NotSame(servicio, segundoScope.ServiceProvider.GetRequiredService<IContextoDocumentalRadicadoService>());
    }

    [Fact]
    public async Task Consulta_conserva_el_modo_de_resolucion_Workflow_previo()
    {
        await using var host = await Host.CrearAsync();
        using var respuesta = await host.EnviarAsync(Consulta);
        Assert.Equal(HttpStatusCode.OK, respuesta.StatusCode);
        host.ContextoDoble.Verify(x => x.ResolveAsync(It.Is<ContextoDocumentalRequest>(solicitud => solicitud.WorkflowAccessMode == null),
            It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public void Causa_del_resultado_de_contexto_permanece_excluida_de_JSON()
    {
        var causa = new InvalidOperationException(Privado, new TimeoutException(Privado));
        var resultado = new ContextoDocumentalServiceResult(false, 500, ContextoDocumentalErrorCatalog.Unexpected, null, causa);
        Assert.Same(causa.InnerException, resultado.Causa!.InnerException);
        var json = JsonSerializer.Serialize(resultado);
        Assert.DoesNotContain("Causa", json);
        Assert.DoesNotContain("PRIVATE_SENTINEL", json);
    }

    [Fact]
    public async Task Origenes_propios_HTTP_y_MySql_reales_aislan_documento_sin_ENLASE_y_detectan_clave_compuesta_PR()
    {
        await using var contenedor = new MySqlBuilder().WithImage("mysql:8.0.36")
            .WithDatabase("scrum503_referencias").WithUsername("root").WithPassword("isolated-test-only").Build();
        await contenedor.StartAsync();
        await using var conexion = new MySqlConnection(contenedor.GetConnectionString());
        await conexion.OpenAsync();
        await conexion.ExecuteAsync("""
            CREATE TABLE system1 (id_gabinete INT PRIMARY KEY, NOMBRE VARCHAR(60) UNIQUE) ENGINE=InnoDB;
            INSERT INTO system1 VALUES (1, 'GAB_FIXTURE'), (2, 'OTRO_GAB');
            CREATE TABLE GAB_FIXTURE (ID BIGINT PRIMARY KEY, TIPODOCUMENTO VARCHAR(60)) ENGINE=InnoDB;
            INSERT INTO GAB_FIXTURE VALUES (100, 'Factura'), (201, 'Otro');
            CREATE TABLE OTRO_GAB (ID BIGINT PRIMARY KEY, TIPODOCUMENTO VARCHAR(60)) ENGINE=InnoDB;
            INSERT INTO OTRO_GAB VALUES (100, 'Gabinete diferente');
            CREATE TABLE registro_producion_documental (
                ID_REGISTRO_PRODUCION_DOCUMENTAL BIGINT UNSIGNED,
                remit_dest_interno_idremit_dest_interno INT,
                NOMBRE_GABINETE VARCHAR(60), ID_DOCUMENTO_DOCUARCHI_ALMACEN BIGINT,
                EXPEDIENTE_ARCHIVO_ID_EXPEDIENTE INT,
                PRIMARY KEY (ID_REGISTRO_PRODUCION_DOCUMENTAL, remit_dest_interno_idremit_dest_interno)
            ) ENGINE=InnoDB;
            INSERT INTO registro_producion_documental VALUES
                (18446744073709551615, 7, 'GAB_FIXTURE', 100, 575),
                (18446744073709551615, 8, 'GAB_FIXTURE', 201, 576);
            CREATE TABLE ra_mig_registro_migracion (
                id_registro_migracion BIGINT UNSIGNED PRIMARY KEY, system1_id_gabinete INT,
                nombre_gabinete VARCHAR(60), id_imagen BIGINT
            ) ENGINE=InnoDB;
            INSERT INTO ra_mig_registro_migracion VALUES
                (18446744073709551615, 1, 'GAB_FIXTURE', 100), (42, 2, 'OTRO_GAB', 100);
            """);
        var motor = new DapperCrudEngine(new ExpedienteSubserieLookupMySqlTests.TestConnectionFactory(contenedor.GetConnectionString()));
        foreach (var origen in new[] { "PRODUCCION", "DOCUARCHI", "MIGRACION" })
        {
            await using var host = await Host.CrearAsync(origen: origen, motorReal: motor);
            foreach (var ruta in new[] { Operacional, Consulta })
            {
                var solicitud = CrearSolicitudOrigen(origen);
                solicitud.NombreGabinete = "GAB_FIXTURE";
                solicitud.IdDocumento = 100;
                solicitud.StructuredFilters = [new WorkflowStructuredFilterDto { Field = "ID", Operator = "eq", Value = 201 }];
                using var respuesta = await host.EnviarAsync(ruta, solicitudOrigen: solicitud);
                var texto = await respuesta.Content.ReadAsStringAsync();
                Assert.True(respuesta.StatusCode == HttpStatusCode.OK, texto);
                GuardarContratoObservado($"025-{(ruta == Operacional ? "operacional" : "consulta")}-{origen.ToLowerInvariant()}.json", texto);
                using var json = JsonDocument.Parse(texto);
                Assert.Equal(1, json.RootElement.GetProperty("meta").GetProperty("Total").GetInt32());
                var fila = Assert.Single(json.RootElement.GetProperty("data").GetProperty("Rows").EnumerateArray());
                Assert.Equal(100, fila.GetProperty("Values").GetProperty("ID").GetInt64());
                Assert.Equal("Factura", fila.GetProperty("Values").GetProperty("TIPODOCUMENTO").GetString());
            }
            if (origen == "PRODUCCION")
            {
                var ambiguo = CrearSolicitudOrigen(origen);
                using var respuesta = await host.EnviarAsync(Operacional, solicitudOrigen: ambiguo);
                Assert.Equal(HttpStatusCode.Conflict, respuesta.StatusCode);
            }
            if (origen == "MIGRACION")
            {
                var contradictorio = CrearSolicitudOrigen(origen);
                contradictorio.NombreGabinete = "OTRO_GAB";
                using var respuesta = await host.EnviarAsync(Operacional, solicitudOrigen: contradictorio);
                Assert.Equal(HttpStatusCode.Conflict, respuesta.StatusCode);
            }
        }
        Assert.Equal(2, await conexion.ExecuteScalarAsync<int>("SELECT COUNT(*) FROM GAB_FIXTURE"));
        Assert.Equal(2, await conexion.ExecuteScalarAsync<int>("SELECT COUNT(*) FROM registro_producion_documental"));

        // Fallo real controlado exclusivamente dentro del contenedor desechable.
        await conexion.ExecuteAsync("DROP TABLE ra_mig_registro_migracion");
        await using var hostFallido = await Host.CrearAsync(origen: "MIGRACION", motorReal: motor);
        foreach (var (ruta, estado) in new[] { (Operacional, HttpStatusCode.InternalServerError), (Consulta, HttpStatusCode.BadRequest) })
        {
            using var respuesta = await hostFallido.EnviarAsync(ruta, solicitudOrigen: CrearSolicitudOrigen("MIGRACION"));
            using var json = await ComprobarFalloSeguro(respuesta, estado);
            var diagnostico = json.RootElement.GetProperty("meta").GetProperty("Metadata");
            Assert.Equal("context", diagnostico.GetProperty("Stage").GetString());
            Assert.Equal("MYSQL_1146", diagnostico.GetProperty("TechnicalCode").GetString());
            Assert.DoesNotContain("ra_mig_registro_migracion", json.RootElement.GetRawText());
            GuardarContratoObservado($"025-{(ruta == Operacional ? "operacional" : "consulta")}-mysql1146.json", json.RootElement.GetRawText());
            ComprobarCorrelacion(hostFallido, "context");
        }
    }

    private static ListaDocumentosRadicadosTreeQueryRequestDto CrearSolicitudOrigen(string origen) => new()
    {
        SourceModule = origen, ResolutionSource = origen, DocumentActionsVersion = 2,
        NombreGabinete = origen == "DOCUARCHI" ? "GAB_FIXTURE" : null,
        IdDocumento = origen == "DOCUARCHI" ? 100 : null,
        IdRegistroProduccionDocumental = origen == "PRODUCCION" ? ulong.MaxValue.ToString() : null,
        IdRegistroMigracion = origen == "MIGRACION" ? ulong.MaxValue.ToString() : null
    };

    private static void GuardarContratoObservado(string nombre, string cuerpo)
    {
        var directorio = Environment.GetEnvironmentVariable("SCRUM503_CONTRACT_OUTPUT");
        if (string.IsNullOrWhiteSpace(directorio)) return;
        Directory.CreateDirectory(directorio);
        File.WriteAllText(Path.Combine(directorio, nombre), cuerpo);
    }
}
