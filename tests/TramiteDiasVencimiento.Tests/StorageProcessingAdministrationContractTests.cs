using System.ComponentModel.DataAnnotations;
using System.Text.Json;
using MiApp.DTOs.DTOs.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud;
using MiApp.Models.Models.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud;
using Xunit;

namespace TramiteDiasVencimiento.Tests;

public sealed class StorageProcessingAdministrationContractTests
{
    // Program.cs usa PropertyNamingPolicy=null; se prueba esa configuración,
    // sin confundir serialización de DTO con HTTP/ERR o E2E de la API pendiente.
    private static readonly JsonSerializerOptions JsonOptions = new(JsonSerializerDefaults.Web)
    {
        PropertyNamingPolicy = null
    };

    [Theory]
    [InlineData("enabled", null)]
    [InlineData("disabled", null)]
    [InlineData("inherit", "GABINETE_A")]
    public void Politica_valida_distingue_base_y_override(string mode, string? cabinet)
    {
        var request = new UpdateStorageProcessingPolicyRequestDto
        {
            Mode = mode, Gabinete = cabinet, ExpectedRevision = 0,
            MaxBytes = 4096, MaxPages = 5, ProfileKey = "perfil_ocr"
        };
        Assert.Empty(Validar(request));
    }

    [Theory]
    [InlineData("{}", "Mode")]
    [InlineData("{\"mode\":\"enabled\"}", "ExpectedRevision")]
    [InlineData("{\"mode\":\"inherit\",\"expectedRevision\":0}", "Mode")]
    [InlineData("{\"mode\":\"enabled\",\"expectedRevision\":-1}", "ExpectedRevision")]
    [InlineData("{\"mode\":\"enabled\",\"expectedRevision\":0,\"maxBytes\":0}", "MaxBytes")]
    [InlineData("{\"mode\":\"enabled\",\"expectedRevision\":0,\"maxPages\":0}", "MaxPages")]
    [InlineData("{\"mode\":\"enabled\",\"expectedRevision\":0,\"profileKey\":\"   \"}", "ProfileKey")]
    [InlineData("{\"mode\":\"enabled\",\"expectedRevision\":0,\"gabinete\":\"g;drop\"}", "Gabinete")]
    public void Politica_rechaza_revision_ausente_y_limites_invalidos(string json, string member)
    {
        var request = JsonSerializer.Deserialize<UpdateStorageProcessingPolicyRequestDto>(json, JsonOptions)!;
        Assert.Contains(Validar(request), error => error.MemberNames.Contains(member));
    }

    [Fact]
    public void Pausa_false_es_valor_explicito_y_no_equivale_a_campo_ausente()
    {
        var missing = JsonSerializer.Deserialize<UpdateStorageProcessingPauseRequestDto>("{\"expectedRevision\":0}", JsonOptions)!;
        Assert.Contains(Validar(missing), error => error.MemberNames.Contains("Paused"));
        Assert.Empty(Validar(new UpdateStorageProcessingPauseRequestDto { Paused = false, ExpectedRevision = 0 }));
    }

    [Theory]
    [InlineData("alias")]
    [InlineData("scopeKey")]
    [InlineData("actorId")]
    [InlineData("tableName")]
    [InlineData("filePath")]
    [InlineData("policySnapshot")]
    public void Requests_rechazan_identidad_y_campos_tecnicos_del_cliente(string field)
    {
        Type[] types =
        [
            typeof(StorageProcessingPolicyQueryDto), typeof(UpdateStorageProcessingPolicyRequestDto),
            typeof(UpdateStorageProcessingPauseRequestDto), typeof(StorageProcessingIntentQueryDto),
            typeof(RetryStorageProcessingIntentRequestDto), typeof(StartStorageProcessingBackfillRequestDto),
            typeof(ResumeStorageProcessingOperationRequestDto), typeof(StorageProcessingTextQueryDto),
            typeof(StorageProcessingSearchQueryDto)
        ];
        var json = "{\"" + field + "\":\"untrusted\"}";
        foreach (var type in types)
            Assert.Throws<JsonException>(() => JsonSerializer.Deserialize(json, type, JsonOptions));
    }

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    [InlineData("a")]
    [InlineData(" a ")]
    public void Consulta_exige_tres_caracteres_efectivos(string query)
    {
        Assert.Contains(Validar(new StorageProcessingSearchQueryDto { Gabinete = "GABINETE_A", Query = query }),
            error => error.MemberNames.Contains("Query"));
    }

    [Theory]
    [InlineData("100%_literal")]
    [InlineData("texto' OR 1=1")]
    public void Consulta_conserva_texto_literal_para_parametrizacion_posterior(string query)
    {
        var request = new StorageProcessingSearchQueryDto { Gabinete = "GABINETE_A", Query = query };
        Assert.Empty(Validar(request));
        Assert.Equal(query, request.Query);
        // La prueba SQL real posterior debe demostrar escape de comodines e inyección.
    }

    [Theory]
    [InlineData(0, 25)]
    [InlineData(1, 0)]
    [InlineData(1, 101)]
    public void Consulta_acota_paginacion(int page, int size)
    {
        Assert.NotEmpty(Validar(new StorageProcessingSearchQueryDto
        {
            Gabinete = "GABINETE_A", Query = "factura", Page = page, PageSize = size
        }));
        Assert.NotEmpty(Validar(new StorageProcessingIntentQueryDto { Gabinete = "GABINETE_A", Page = page, PageSize = size }));
        Assert.NotEmpty(Validar(new StorageProcessingTextQueryDto { Gabinete = "GABINETE_A", Page = page, PageSize = size }));
    }

    [Fact]
    public void Identificadores_y_estado_de_consulta_invalidos_se_rechazan()
    {
        Assert.NotEmpty(Validar(new StorageProcessingIntentQueryDto { Gabinete = "GABINETE_A", Status = "unknown" }));
        Assert.NotEmpty(Validar(new StorageProcessingTextQueryDto { Gabinete = "GABINETE_A", FileId = 0 }));
        Assert.NotEmpty(Validar(new StorageProcessingSearchQueryDto { Gabinete = "GABINETE_A", Query = "factura", DocumentId = 0 }));
        Assert.NotEmpty(Validar(new StorageProcessingIntentQueryDto { Status = "ready" }));
    }

    [Fact]
    public void Reintento_y_reanudacion_exigen_revision_y_clave_acotada()
    {
        Assert.NotEmpty(Validar(new RetryStorageProcessingIntentRequestDto { IdempotencyKey = "retry-1" }));
        Assert.NotEmpty(Validar(new ResumeStorageProcessingOperationRequestDto { ExpectedRevision = 1 }));
        Assert.NotEmpty(Validar(new RetryStorageProcessingIntentRequestDto { ExpectedRevision = 1, IdempotencyKey = new string('a', 121) }));
        Assert.Empty(Validar(new RetryStorageProcessingIntentRequestDto { ExpectedRevision = 1, IdempotencyKey = "retry-1" }));
        Assert.Empty(Validar(new ResumeStorageProcessingOperationRequestDto { ExpectedRevision = 2, IdempotencyKey = "resume-1" }));
    }

    [Theory]
    [InlineData(0)]
    [InlineData(101)]
    public void Backfill_rechaza_lote_fuera_de_presupuesto(int batchSize)
    {
        Assert.NotEmpty(Validar(new StartStorageProcessingBackfillRequestDto
        {
            Gabinete = "GABINETE_A", IdempotencyKey = "backfill-1", BatchSize = batchSize
        }));
    }

    [Fact]
    public void Operacion_aceptada_serializa_los_nombres_congelados_con_politica_global_nula()
    {
        var response = new StorageProcessingOperationAcceptedDto
        {
            OperationId = "operation-test", Status = "accepted", StatusUrl = "/api/document-processing/storage/operations/operation-test"
        };
        using var json = JsonDocument.Parse(JsonSerializer.Serialize(response, JsonOptions));
        Assert.Equal(new[] { "operationId", "status", "statusUrl" }, json.RootElement.EnumerateObject().Select(p => p.Name).ToArray());
        Assert.Equal(response.StatusUrl, json.RootElement.GetProperty("statusUrl").GetString());
    }

    [Fact]
    public void Texto_y_busqueda_serializan_pagina_version_y_disponibilidad_sin_modelos_internos()
    {
        var text = new StorageProcessingDocumentTextDto
        {
            Gabinete = "GABINETE_A", DocumentId = 7, Availability = "pending"
        };
        using var document = JsonDocument.Parse(JsonSerializer.Serialize(text, JsonOptions));
        Assert.Equal("pending", document.RootElement.GetProperty("availability").GetString());
        Assert.Equal(JsonValueKind.Null, document.RootElement.GetProperty("contentVersion").ValueKind);
        Assert.Empty(document.RootElement.GetProperty("fragments").EnumerateArray());
        var search = new StorageProcessingSearchPageDto();
        using var result = JsonDocument.Parse(JsonSerializer.Serialize(search, JsonOptions));
        Assert.Equal(0, result.RootElement.GetProperty("total").GetInt64());
        Assert.Equal(25, result.RootElement.GetProperty("pageSize").GetInt32());
        // El servicio distinguirá documento sin extracción de una búsqueda válida sin coincidencias.
    }

    [Fact]
    public void Contratos_publicos_no_exponen_scope_payload_canonico_o_ubicaciones()
    {
        Type[] types =
        [
            typeof(StorageProcessingPolicyDto), typeof(StorageProcessingIntentSummaryDto),
            typeof(StorageProcessingOperationAcceptedDto), typeof(StorageProcessingOperationStatusDto),
            typeof(StorageProcessingDocumentTextDto), typeof(StorageProcessingTextFragmentDto), typeof(StorageProcessingSearchItemDto)
        ];
        string[] privateNames = ["ScopeKey", "Alias", "ActorId", "CanonicalRequest", "PolicySnapshot", "LeaseOwner", "FilePath", "ArtifactPath", "RelativePath"];
        foreach (var type in types)
            Assert.DoesNotContain(type.GetProperties(), property => privateNames.Contains(property.Name));
        Assert.NotNull(typeof(StorageProcessingAdministrativeOperation).GetProperty("CanonicalRequest"));
        Assert.NotNull(typeof(StorageProcessingQueryCandidate).GetProperty("PolicySnapshot"));
    }

    private static IReadOnlyList<ValidationResult> Validar(object value)
    {
        var errors = new List<ValidationResult>();
        Validator.TryValidateObject(value, new ValidationContext(value), errors, true);
        return errors;
    }
}
