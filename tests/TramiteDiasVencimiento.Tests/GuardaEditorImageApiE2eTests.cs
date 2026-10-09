using System.Net.Http.Headers;
using System.Net.Http.Json;
using MiApp.DTOs.DTOs.GestorDocumental.Editor;
using MiApp.DTOs.DTOs.Utilidades;
using Xunit;
using Xunit.Abstractions;

namespace TramiteDiasVencimiento.Tests;

/// <summary>
/// Prueba HTTP opt-in contra una instancia real de DocuArchi.Api y su base de datos.
/// Reutiliza el patrón E2E existente: la infraestructura se suministra mediante variables de entorno.
/// </summary>
public sealed class GuardaEditorImageApiE2eTests(ITestOutputHelper output)
{
    private static readonly byte[] Png1X1 = Convert.FromBase64String(
        "iVBORw0KGgoAAAANSUhEUgAAAAEAAAABCAQAAAC1HAwCAAAAC0lEQVR42mNk+A8AAQUBAScY42YAAAAASUVORK5CYII=");

    [Fact]
    public async Task GuardarImagen_SinAutenticacion_RetornaUnauthorized()
    {
        if (!string.Equals(
                Environment.GetEnvironmentVariable("EDITOR_IMAGE_E2E_RUN"),
                "1",
                StringComparison.Ordinal))
        {
            return;
        }

        var baseUrl = Environment.GetEnvironmentVariable("EDITOR_IMAGE_E2E_BASE_URL");
        Assert.False(string.IsNullOrWhiteSpace(baseUrl), "Defina EDITOR_IMAGE_E2E_BASE_URL.");

        using var client = new HttpClient
        {
            BaseAddress = new Uri(baseUrl!.TrimEnd('/') + "/")
        };
        using var multipart = new MultipartFormDataContent();
        using var imageContent = new ByteArrayContent(Png1X1);
        imageContent.Headers.ContentType = new MediaTypeHeaderValue("image/png");
        multipart.Add(imageContent, "File", "e2e-editor-image-unauthorized.png");

        using var response = await client.PostAsync(
            "api/gestor-documental/editor/guardar-imagen",
            multipart);
        var body = await response.Content.ReadAsStringAsync();
        output.WriteLine("Unauthorized upload HTTP {0}: {1}", (int)response.StatusCode, body);

        Assert.Equal(System.Net.HttpStatusCode.Unauthorized, response.StatusCode);
    }

    [Fact]
    public async Task GuardarImagen_EndpointReal_PersisteYPermiteRecuperarContenido()
    {
        if (!string.Equals(
                Environment.GetEnvironmentVariable("EDITOR_IMAGE_E2E_RUN"),
                "1",
                StringComparison.Ordinal))
        {
            return;
        }

        var baseUrl = Environment.GetEnvironmentVariable("EDITOR_IMAGE_E2E_BASE_URL");
        var token = Environment.GetEnvironmentVariable("EDITOR_IMAGE_E2E_BEARER_TOKEN");
        Assert.False(string.IsNullOrWhiteSpace(baseUrl), "Defina EDITOR_IMAGE_E2E_BASE_URL.");
        Assert.False(string.IsNullOrWhiteSpace(token), "Defina EDITOR_IMAGE_E2E_BEARER_TOKEN.");

        using var client = new HttpClient
        {
            BaseAddress = new Uri(baseUrl!.TrimEnd('/') + "/")
        };
        client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);

        using var multipart = new MultipartFormDataContent();
        using var imageContent = new ByteArrayContent(Png1X1);
        imageContent.Headers.ContentType = new MediaTypeHeaderValue("image/png");
        multipart.Add(imageContent, "File", "e2e-editor-image.png");

        using var uploadResponse = await client.PostAsync(
            "api/gestor-documental/editor/guardar-imagen",
            multipart);
        var uploadBody = await uploadResponse.Content.ReadAsStringAsync();
        output.WriteLine("Upload HTTP {0}: {1}", (int)uploadResponse.StatusCode, uploadBody);

        Assert.True(
            uploadResponse.IsSuccessStatusCode,
            $"HTTP {(int)uploadResponse.StatusCode}: {uploadBody}");

        var result = await uploadResponse.Content
            .ReadFromJsonAsync<AppResponses<GuardaEditorImageResponseDto?>>();

        Assert.NotNull(result);
        Assert.True(result!.success, result.message);
        Assert.NotNull(result.data);
        Assert.True(result.data!.ImageId > 0);
        Assert.False(string.IsNullOrWhiteSpace(result.data.ImageUid));
        Assert.Equal("e2e-editor-image.png", result.data.FileName);
        Assert.Equal("image/png", result.data.ContentType);
        Assert.Equal(Png1X1.LongLength, result.data.FileSize);
        Assert.Equal("db", result.data.StorageTypeCode);
        Assert.Empty(result.errors ?? []);

        using var contentResponse = await client.GetAsync(
            $"api/gestor-documental/editor/images/{Uri.EscapeDataString(result.data.ImageUid)}/content");
        var persistedBytes = await contentResponse.Content.ReadAsByteArrayAsync();
        output.WriteLine(
            "Content HTTP {0}: imageId={1}, imageUid={2}, bytes={3}",
            (int)contentResponse.StatusCode,
            result.data.ImageId,
            result.data.ImageUid,
            persistedBytes.Length);

        Assert.True(
            contentResponse.IsSuccessStatusCode,
            $"HTTP {(int)contentResponse.StatusCode} al recuperar la imagen persistida.");
        Assert.Equal("image/png", contentResponse.Content.Headers.ContentType?.MediaType);
        Assert.Equal(Png1X1, persistedBytes);
    }
}
