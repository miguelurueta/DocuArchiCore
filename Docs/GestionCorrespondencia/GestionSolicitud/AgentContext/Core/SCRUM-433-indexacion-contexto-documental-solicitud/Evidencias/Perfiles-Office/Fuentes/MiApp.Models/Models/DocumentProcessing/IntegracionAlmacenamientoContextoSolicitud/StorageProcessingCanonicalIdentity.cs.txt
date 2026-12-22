using System.Buffers.Binary;
using System.Globalization;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using MiApp.Models.Models.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud;
using MiApp.Models.Models.DocumentProcessing.Ocr;

namespace MiApp.Models.Models.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud;

public static class StorageProcessingCanonicalIdentity
{
    private static readonly UTF8Encoding Utf8 = new(false, true);
    public static string Required(string value, int max)
    {
        if (string.IsNullOrWhiteSpace(value) || value.Length > max || value.Any(char.IsSurrogate))
            throw new StorageProcessingException("STORAGE_PROCESSING_VALUE_INVALID");
        var result = value.Normalize(NormalizationForm.FormC);
        if (result.Length > max) throw new StorageProcessingException("STORAGE_PROCESSING_VALUE_INVALID");
        return result;
    }
    public static string Hash(string value)
    {
        if (value is null || value.Length != 64 || value.Any(c => !char.IsAsciiHexDigit(c)))
            throw new StorageProcessingException("STORAGE_PROCESSING_HASH_INVALID");
        return value.ToLowerInvariant();
    }
    public static StorageProcessingCanonicalKey Encode(string domain, params string?[] fields)
    {
        using var stream = new MemoryStream();
        Span<byte> size = stackalloc byte[4];
        foreach (var field in new[] { domain }.Concat(fields))
        {
            var bytes = field is null ? null : Utf8.GetBytes(field.Normalize(NormalizationForm.FormC));
            BinaryPrimitives.WriteUInt32BigEndian(size, bytes is null ? uint.MaxValue : checked((uint)bytes.Length));
            stream.Write(size);
            if (bytes is not null) stream.Write(bytes);
        }
        var canonical = stream.ToArray();
        return new(Convert.ToHexString(SHA256.HashData(canonical)).ToLowerInvariant(), Convert.ToBase64String(canonical));
    }
    public static string Number<T>(T value) where T : IFormattable => value.ToString(null, CultureInfo.InvariantCulture);
    private static string[] IdentityFields(StorageProcessingIdentity identity)
    {
        if (identity.DocumentId <= 0) throw new StorageProcessingException("STORAGE_PROCESSING_IDENTITY_INVALID");
        return [Required(identity.Scope.ScopeKey, 120), Required(identity.Cabinet, 80), Number(identity.DocumentId)];
    }
    public static StorageProcessingCanonicalKey Document(StorageProcessingIdentity identity) => Encode("storage-identity-v1", IdentityFields(identity));
    public static StorageProcessingCanonicalKey Admission(StorageProcessingIdentity identity, string storageOperationId, string operation, string profileKey, string profileVersion, string extractorVersion) =>
        Encode("storage-admission-v1", [..IdentityFields(identity), Required(storageOperationId, 120), Required(operation, 80), Required(profileKey, 80), Hash(profileVersion), Required(extractorVersion, 120)]);
    public static StorageProcessingCanonicalKey Intent(StorageProcessingIdentity identity, string contentVersion, string operation, string profileKey, string profileVersion, string extractorVersion) =>
        Encode("storage-intent-v1", [..IdentityFields(identity), Hash(contentVersion), Required(operation, 80), Required(profileKey, 80), Hash(profileVersion), Required(extractorVersion, 120)]);
    public static StorageProcessingCanonicalKey Manifest(StorageProcessingIdentity identity, string contentVersion) =>
        Encode("storage-manifest-identity-v1", [..IdentityFields(identity), Hash(contentVersion)]);
    public static StorageProcessingCanonicalKey Policy(StorageProcessingScope scope, string cabinet) =>
        Encode("storage-policy-v1", Required(scope.ScopeKey, 120), cabinet.Length == 0 ? "" : Required(cabinet, 80));
    public static void RequireEquivalent(StorageProcessingCanonicalKey expected, StorageProcessingCanonicalKey actual)
    {
        if (!string.Equals(expected.Digest, actual.Digest, StringComparison.Ordinal)
            || !string.Equals(expected.CanonicalBase64, actual.CanonicalBase64, StringComparison.Ordinal))
            throw new StorageProcessingException("STORAGE_PROCESSING_IDENTITY_CONFLICT");
    }
    public static string ProfileVersion(OcrProfileConfig p, OcrEngineConfig e, ulong? maxBytes, int? maxPages)
    {
        string Bool(bool b) => b ? "1" : "0";
        return Encode("storage-profile-v1", Required(p.ProfileKey, 80), p.SourceKind, p.FileExtensions,
            Bool(p.ForceOcr), Bool(p.RedoOcr), Bool(p.SkipText), Bool(p.Deskew), Number(p.OptimizeLevel),
            Number(p.MinTextLength), p.MinMeanConfidence.ToString("G29", CultureInfo.InvariantCulture),
            maxBytes.HasValue ? Number(maxBytes.Value) : null, maxPages.HasValue ? Number(maxPages.Value) : null,
            p.OutputPdfMode, p.PdfaVersion, Bool(p.ValidatePdfa), p.PdfaFailureAction, CanonicalJson(p.RetryPolicyJson),
            e.EngineKey, e.Provider, e.Languages, Number(e.TimeoutSeconds), Number(e.MaxParallelJobs)).Digest;
    }
    /// <summary>Calcula una huella Office separada de la huella OCR histórica, incluyendo opciones que afectan extracción y conversión.</summary>
    /// <param name="perfil">Perfil Office explícito con límites, modos y política de artefactos.</param>
    /// <param name="motor">Motor Office y configuración ejecutable acreditada.</param>
    /// <param name="maximoBytes">Límite efectivo de entrada del ámbito.</param>
    /// <param name="maximoPaginas">Límite efectivo de páginas del ámbito, si está configurado.</param>
    /// <returns>SHA256 opaco de la configuración canónica; no publica rutas ni modifica la identidad física.</returns>
    public static string CalcularVersionPerfilOffice(MiApp.Models.Models.DocumentProcessing.Office.OfficeProfileConfig perfil,
        MiApp.Models.Models.DocumentProcessing.Office.OfficeEngineConfig motor, ulong? maximoBytes, int? maximoPaginas)
    {
        return Encode("storage-office-profile-v1", Required(perfil.ProfileKey, 80), perfil.FileExtensions,
            perfil.EnableTextExtraction ? "1" : "0", perfil.EnableLegacyConversion ? "1" : "0", Number(perfil.MaxChars),
            perfil.MaxConvertedFileBytes.HasValue ? Number(perfil.MaxConvertedFileBytes.Value) : null,
            perfil.OutputDocumentMode, perfil.ConversionFailureAction, CanonicalJson(perfil.RetryPolicyJson), perfil.ArtifactPolicy,
            motor.EngineKey, motor.Provider, motor.SupportedExtensions, Number(motor.TimeoutSeconds), Number(motor.MaxParallelJobs),
            CanonicalJson(motor.ExecutableConfigJson), maximoBytes.HasValue ? Number(maximoBytes.Value) : null,
            maximoPaginas.HasValue ? Number(maximoPaginas.Value) : null).Digest;
    }

    public static string? CanonicalJson(string? json)
    {
        if (json is null) return null;
        if (json.Length == 0) return "";
        try
        {
            using var document = JsonDocument.Parse(json);
            using var stream = new MemoryStream();
            using (var writer = new Utf8JsonWriter(stream)) WriteCanonical(writer, document.RootElement);
            return Utf8.GetString(stream.ToArray());
        }
        catch (JsonException ex) { throw new StorageProcessingException("STORAGE_PROCESSING_JSON_INVALID", ex); }
    }
    private static void WriteCanonical(Utf8JsonWriter writer, JsonElement value)
    {
        switch (value.ValueKind)
        {
            case JsonValueKind.Object:
                writer.WriteStartObject();
                var properties = value.EnumerateObject().Select(x => (Name: x.Name.Normalize(NormalizationForm.FormC), Value: x.Value)).ToArray();
                if (properties.Select(x => x.Name).Distinct(StringComparer.Ordinal).Count() != properties.Length)
                    throw new StorageProcessingException("STORAGE_PROCESSING_JSON_DUPLICATE_KEY");
                foreach (var property in properties.OrderBy(x => x.Name, StringComparer.Ordinal))
                { writer.WritePropertyName(property.Name); WriteCanonical(writer, property.Value); }
                writer.WriteEndObject(); break;
            case JsonValueKind.Array:
                writer.WriteStartArray(); foreach (var item in value.EnumerateArray()) WriteCanonical(writer, item); writer.WriteEndArray(); break;
            case JsonValueKind.String: writer.WriteStringValue(value.GetString()!.Normalize(NormalizationForm.FormC)); break;
            case JsonValueKind.Number:
                if (!value.TryGetDecimal(out var number)) throw new StorageProcessingException("STORAGE_PROCESSING_JSON_NUMBER_INVALID");
                writer.WriteRawValue(number.ToString("G29", CultureInfo.InvariantCulture)); break;
            default: value.WriteTo(writer); break;
        }
    }
}
