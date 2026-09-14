using System.Net.Http.Headers;
using System.Net.Http.Json;
using MiApp.DTOs.DTOs.Email.Core;
using MiApp.DTOs.DTOs.Utilidades;
using Xunit;

namespace EmailRepository.Tests;

/// <summary>Prueba HTTP opt-in contra una instancia real de DocuArchi.Api.</summary>
public sealed class Scrum244ApiE2eTests
{
    [Fact]
    public async Task EnviarCorreo_EndpointReal_PropagaTrazabilidad()
    {
        if (!string.Equals(Environment.GetEnvironmentVariable("SCRUM_244_E2E_RUN"), "1", StringComparison.Ordinal))
            return;

        var baseUrl = Environment.GetEnvironmentVariable("SCRUM_244_E2E_BASE_URL");
        var token = Environment.GetEnvironmentVariable("SCRUM_244_E2E_BEARER_TOKEN");
        Assert.False(string.IsNullOrWhiteSpace(baseUrl), "Defina SCRUM_244_E2E_BASE_URL.");
        Assert.False(string.IsNullOrWhiteSpace(token), "Defina SCRUM_244_E2E_BEARER_TOKEN.");

        using var client = new HttpClient { BaseAddress = new Uri(baseUrl!.TrimEnd('/') + "/") };
        client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);
        const string correlationId = "e2e-scrum-244-correlation";
        const string requestId = "e2e-scrum-244-request";
        client.DefaultRequestHeaders.Add("X-Request-Id", requestId);

        var request = new SolicitudEnvioCorreoDto
        {
            CodigoProceso = "E2E-SCRUM-244",
            EntidadNegocio = "Prueba",
            IdEntidadNegocio = "E2E-001",
            CorrelationId = correlationId,
            IdempotencyKey = "e2e-scrum-244-idempotency",
            FromEmail = "e2e@test.local",
            To = [new CorreoDestinatarioDto { Email = "e2e@test.local", Name = "E2E" }],
            Subject = "SCRUM-244 E2E",
            TextBody = "Prueba automatizada"
        };

        using var response = await client.PostAsJsonAsync("api/correo/enviar", request);
        var body = await response.Content.ReadAsStringAsync();
        Assert.True(response.IsSuccessStatusCode, $"HTTP {(int)response.StatusCode}: {body}");
        var result = await response.Content.ReadFromJsonAsync<AppResponses<RespuestaEnvioCorreoDto>>();
        Assert.NotNull(result?.data);
        Assert.Equal(correlationId, result!.data!.CorrelationId);
        Assert.False(string.IsNullOrWhiteSpace(result.data.MessageId));
    }
}
