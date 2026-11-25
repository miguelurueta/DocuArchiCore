using System.Text.Json;
using System.Text.Json.Serialization;
using MiApp.DTOs.DTOs.GestorDocumental.TipologiasDocumentales.Actualizacion;
using MiApp.DTOs.DTOs.Utilidades;
using Xunit;

namespace TramiteDiasVencimiento.Tests;

public sealed class TipologiasDocumentalesActualizacionContratoTests
{
    private static readonly JsonSerializerOptions Opciones = new()
    {
        PropertyNamingPolicy = null,
        PropertyNameCaseInsensitive = true,
        NumberHandling = JsonNumberHandling.AllowReadingFromString
    };

    [Fact]
    public void Workflow_normaliza_hints_sin_convertirlos_en_identidad_autorizada()
    {
        var peticion = Leer("""
            {"contexto":" workflow ","nombregabinete":" gabinete_01 ",
             "idtipologiadocumental":9223372036854775807,"IdTareaWf":19,"IdRutaWf":2147483647,
             "Radicado":" RAD-001 "}
            """);

        Assert.Equal("WORKFLOW", peticion.Contexto);
        Assert.Equal("gabinete_01", peticion.NombreGabinete);
        Assert.Equal(long.MaxValue, peticion.IdTipologiaDocumental);
        Assert.Equal(19L, peticion.IdTareaWf);
        Assert.Equal(int.MaxValue, peticion.IdRutaWf);
        Assert.Equal("RAD-001", peticion.Radicado);
    }

    [Fact]
    public void Radicacion_admite_retirada_explicita_y_referencias_workflow_null()
    {
        var peticion = Leer("""
            {"Contexto":"radicacion","NombreGabinete":"gabinete_01","Radicado":"RAD-001",
             "IdTipologiaDocumental":null,"Tipo":" SALIENTE ","IdTareaWf":null,"IdRutaWf":null}
            """);

        Assert.Null(peticion.IdTipologiaDocumental);
        Assert.Equal("saliente", peticion.Tipo);
        Assert.Equal("RADICACION", peticion.Contexto);
        Assert.Null(peticion.IdTareaWf);
        Assert.Null(peticion.IdRutaWf);
        var releida = Leer(JsonSerializer.Serialize(peticion, Opciones));
        Assert.Equal(peticion.Radicado, releida.Radicado);
        Assert.Null(releida.IdTipologiaDocumental);
    }

    [Theory]
    [InlineData("{}")]
    [InlineData("null")]
    [InlineData("[]")]
    [InlineData("\"texto\"")]
    [InlineData("{\"Contexto\":")]
    [InlineData("{\"Contexto\":\"WORKFLOW\",\"NombreGabinete\":\"gab\",\"IdTareaWf\":1}")]
    public void Cuerpo_ausente_invalido_o_seleccion_omitida_no_son_retirada(string json)
        => Assert.Throws<JsonException>(() => Leer(json));

    [Theory]
    [InlineData("0")]
    [InlineData("-1")]
    [InlineData("1.5")]
    [InlineData("1e0")]
    [InlineData("9223372036854775808")]
    [InlineData("\"1\"")]
    [InlineData("true")]
    [InlineData("{}")]
    [InlineData("[]")]
    public void Seleccion_invalida_se_rechaza_incluso_con_opciones_globales_permisivas(string valor)
        => Assert.Throws<JsonException>(() => Leer(
            "{\"Contexto\":\"WORKFLOW\",\"NombreGabinete\":\"gab\",\"IdTareaWf\":1,\"IdTipologiaDocumental\":" + valor + "}"));

    [Theory]
    [InlineData("\"IdTipologiaDocumental\":2")]
    [InlineData("\"idtipologiadocumental\":null")]
    [InlineData("\"id\\u0054ipologiaDocumental\":null")]
    [InlineData("\"Contexto\":\"RADICACION\"")]
    [InlineData("\"UsuarioId\":1")]
    [InlineData("\"Alias\":\"otro\"")]
    [InlineData("\"Clasificacion\":{}")]
    [InlineData("\"VersionContrato\":1")]
    public void Duplicados_y_campos_ajenos_no_llegan_al_caso_de_uso(string campo)
        => Assert.Throws<JsonException>(() => Leer(
            "{\"Contexto\":\"WORKFLOW\",\"NombreGabinete\":\"gab\",\"IdTareaWf\":1,\"IdTipologiaDocumental\":null," + campo + "}"));

    [Theory]
    [InlineData("WORKFLOW", "\"Tipo\":\"entrante\"")]
    [InlineData("WORKFLOW", "\"IdRutaWf\":2147483648")]
    [InlineData("WORKFLOW", "\"IdRutaWf\":\"1\"")]
    [InlineData("RADICACION", "\"IdRutaWf\":1")]
    [InlineData("RADICACION", "\"IdTareaWf\":1")]
    [InlineData("RADICACION", "\"Tipo\":\"interno\"")]
    [InlineData("PRODUCCION", "\"Tipo\":null")]
    public void Referencias_de_contexto_incompatibles_se_rechazan(string contexto, string campo)
    {
        var tarea = contexto == "WORKFLOW" ? ",\"IdTareaWf\":1" : "";
        Assert.Throws<JsonException>(() => Leer("{\"Contexto\":\"" + contexto
            + "\",\"NombreGabinete\":\"gab\",\"Radicado\":\"RAD-001\",\"IdTipologiaDocumental\":null"
            + tarea + "," + campo + "}"));
    }

    [Theory]
    [InlineData("1gab")]
    [InlineData("gab;DROP")]
    [InlineData("base.gab")]
    [InlineData("../gab")]
    [InlineData("gab-name")]
    [InlineData("")]
    public void Gabinete_no_es_una_expresion_SQL_ni_una_ruta(string gabinete)
        => Assert.Throws<JsonException>(() => Leer("{\"Contexto\":\"WORKFLOW\",\"NombreGabinete\":"
            + JsonSerializer.Serialize(gabinete) + ",\"IdTareaWf\":1,\"IdTipologiaDocumental\":null}"));

    [Theory]
    [InlineData("{\"Contexto\":\"WORKFLOW\",\"NombreGabinete\":\"gab\",\"IdTipologiaDocumental\":null}")]
    [InlineData("{\"Contexto\":\"RADICACION\",\"NombreGabinete\":\"gab\",\"IdTipologiaDocumental\":null}")]
    [InlineData("{\"Contexto\":\"RADICACION\",\"NombreGabinete\":\"gab\",\"Radicado\":\" \",\"IdTipologiaDocumental\":1}")]
    public void Referencias_obligatorias_no_pueden_omitirse(string json)
        => Assert.Throws<JsonException>(() => Leer(json));

    [Fact]
    public void Respuesta_conserva_envoltorio_y_retirada_explicita()
    {
        var respuesta = new AppResponses<ActualizarTipologiaDocumentalResponseDto>
        {
            success = true, message = "OK", errors = [],
            meta = new AppMeta { RequestId = "contrato-500", ResponseVersion = "1.0", Status = "ok", Total = 1 },
            data = new()
            {
                IdDocumento = 123, NombreGabinete = "gab", IdRegistroProduccionDocumental = 456,
                Contexto = "RADICACION", CambioAplicado = false,
                Clasificacion = new() { IdArea = 2, NombreArea = "Área", IdSerie = 3, IdSubSerie = 4 }
            }
        };
        using var documento = JsonDocument.Parse(JsonSerializer.Serialize(respuesta, Opciones));
        var raiz = documento.RootElement;
        Assert.True(raiz.GetProperty("success").GetBoolean());
        Assert.Equal("OK", raiz.GetProperty("message").GetString());
        Assert.Equal(0, raiz.GetProperty("errors").GetArrayLength());
        Assert.Equal("contrato-500", raiz.GetProperty("meta").GetProperty("RequestId").GetString());
        var datos = raiz.GetProperty("data");
        Assert.False(datos.GetProperty("CambioAplicado").GetBoolean());
        Assert.Equal(456, datos.GetProperty("IdRegistroProduccionDocumental").GetInt64());
        var clasificacion = datos.GetProperty("Clasificacion");
        Assert.Equal(3, clasificacion.GetProperty("IdSerie").GetInt64());
        Assert.Equal(JsonValueKind.Null, clasificacion.GetProperty("IdTipologiaDocumental").ValueKind);
        Assert.Equal(JsonValueKind.Null, clasificacion.GetProperty("DescripcionTipologia").ValueKind);

        var opcionesOmitirNull = new JsonSerializerOptions(Opciones) { DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull };
        using var retirada = JsonDocument.Parse(JsonSerializer.Serialize(respuesta.data.Clasificacion, opcionesOmitirNull));
        Assert.Equal(JsonValueKind.Null, retirada.RootElement.GetProperty("IdTipologiaDocumental").ValueKind);
        Assert.Equal(JsonValueKind.Null, retirada.RootElement.GetProperty("DescripcionTipologia").ValueKind);
    }

    private static ActualizarTipologiaWorkflowRadicacionRequestDto Leer(string json)
        => JsonSerializer.Deserialize<ActualizarTipologiaWorkflowRadicacionRequestDto>(json, Opciones)!;
}
