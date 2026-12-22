using System.Text.Json;
using MiApp.Models.Models.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud;
using MiApp.Models.Models.DocumentProcessing.Ocr;
using MiApp.Models.Models.DocumentProcessing.Office;
using MiApp.Repository.Repositorio.DocumentProcessing.Ocr.Configuration;
using MiApp.Repository.Repositorio.DocumentProcessing.Office.Configuration;
using MiApp.Services.Service.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud;
using Moq;
using Xunit;

namespace TramiteDiasVencimiento.Tests;

public sealed class PerfilesProcesamientoAlmacenamientoTests
{
    private readonly StorageProcessingScope ambito = new("da", "scope");
    private static StorageProcessingPolicy Politica(string clave) => new() { ScopeKey = "scope", Cabinet = "G", Mode = "enabled", ProfileKey = clave, Revision = 4, MaxBytes = 1000000 };
    private static OfficeProfileConfig PerfilOffice() => new() { Id = 6, ProfileKey = "office", EngineConfigId = 3, IsActive = true,
        EnableTextExtraction = true, EnableLegacyConversion = true, MaxChars = 120000, MaxConvertedFileBytes = 2000,
        FileExtensions = ".doc,.docx,.xlsx", OutputDocumentMode = "none", ArtifactPolicy = "default" };
    private static OfficeEngineConfig MotorOffice() => new() { Id = 3, IsActive = true, EngineKey = "office-engine", Provider = "LibreOfficeHeadless",
        MaxParallelJobs = 1, TimeoutSeconds = 120, SupportedExtensions = ".doc,.docx,.xlsx", ExecutableConfigJson = "{\"a\":1,\"b\":2}" };

    [Theory]
    [InlineData("doc")]
    [InlineData(".DOC")]
    [InlineData("docx")]
    [InlineData("xlsx")]
    public async Task Formato_Office_usa_su_catalogo_clave_y_huella_sin_consultar_OCR(string extension)
    {
        var ocr = new Mock<IOcrConfigurationRepository>(MockBehavior.Strict);
        var office = new Mock<IOfficeConfigurationRepository>(MockBehavior.Strict);
        var perfil = PerfilOffice(); var motor = MotorOffice();
        office.Setup(x => x.GetActiveProfileAsync("da", extension.TrimStart('.').ToLowerInvariant(), "office")).ReturnsAsync(perfil);
        office.Setup(x => x.GetActiveEngineAsync("da", 3)).ReturnsAsync(motor);
        var resultado = await SeleccionPerfilProcesamientoAlmacenamiento.ResolverPoliticaPorFormatoAsync(ambito, extension,
            null, Politica("office"), ocr.Object, office.Object, new StorageProcessingPolicyResolver());
        Assert.Equal("OFFICE", resultado.ProcessorType); Assert.Equal("office", resultado.ProfileKey);
        Assert.Equal(StorageProcessingCanonicalIdentity.CalcularVersionPerfilOffice(perfil, motor, 1000000, null), resultado.ProfileVersion);
        Assert.Equal((ulong)1000000, resultado.MaxBytes); // MaxConvertedFileBytes no es un límite de entrada.
        ocr.VerifyNoOtherCalls();
    }

    [Theory]
    [InlineData("pdf")]
    [InlineData("png")]
    public async Task OCR_conserva_huella_exacta_y_JSON_sin_discriminador_nuevo(string extension)
    {
        var ocr = new Mock<IOcrConfigurationRepository>(MockBehavior.Strict);
        var office = new Mock<IOfficeConfigurationRepository>(MockBehavior.Strict);
        var perfil = new OcrProfileConfig { Id = 1, EngineConfigId = 2, ProfileKey = "ocr", IsActive = true, MaxFileBytes = 500000, MaxPages = 20 };
        var motor = new OcrEngineConfig { Id = 2, IsActive = true, EngineKey = "ocr-engine", Provider = "TesseractLocal", Languages = "spa" };
        ocr.Setup(x => x.GetActiveProfileAsync("da", It.IsAny<string>(), extension, "ocr")).ReturnsAsync(perfil);
        ocr.Setup(x => x.GetActiveEngineAsync("da", 2)).ReturnsAsync(motor);
        var resultado = await SeleccionPerfilProcesamientoAlmacenamiento.ResolverPoliticaPorFormatoAsync(ambito, extension,
            null, Politica("ocr"), ocr.Object, office.Object, new StorageProcessingPolicyResolver());
        Assert.Null(resultado.ProcessorType);
        Assert.Equal(StorageProcessingCanonicalIdentity.ProfileVersion(perfil, motor, 500000, 20), resultado.ProfileVersion);
        Assert.DoesNotContain("ProcessorType", JsonSerializer.Serialize(resultado));
        Assert.Equal(new StorageProcessingPolicyResolver().Resolve(null, Politica("ocr"), perfil, motor), resultado);
        office.VerifyNoOtherCalls();
    }

    [Fact]
    public async Task Clave_de_otra_familia_no_se_sustituye_por_un_perfil_Office_predeterminado()
    {
        var ocr = new Mock<IOcrConfigurationRepository>(MockBehavior.Strict);
        var office = new Mock<IOfficeConfigurationRepository>(MockBehavior.Strict);
        office.Setup(x => x.GetActiveProfileAsync("da", "doc", "pdf-explicit")).ReturnsAsync((OfficeProfileConfig?)null);
        var error = await Assert.ThrowsAsync<StorageProcessingException>(() => SeleccionPerfilProcesamientoAlmacenamiento.ResolverPoliticaPorFormatoAsync(
            ambito, "doc", null, Politica("pdf-explicit"), ocr.Object, office.Object, new StorageProcessingPolicyResolver()));
        Assert.Equal("STORAGE_PROCESSING_PROFILE_INVALID", error.Code);
        ocr.VerifyNoOtherCalls(); office.Verify(x => x.GetActiveEngineAsync(It.IsAny<string>(), It.IsAny<long>()), Times.Never);
    }

    [Theory]
    [InlineData("profile-disabled")]
    [InlineData("engine-disabled")]
    [InlineData("text-disabled")]
    [InlineData("engine-mismatch")]
    [InlineData("chars-zero")]
    [InlineData("capacity-zero")]
    public void Configuracion_Office_invalida_no_se_admite(string caso)
    {
        var perfil = PerfilOffice(); var motor = MotorOffice();
        switch (caso)
        {
            case "profile-disabled": perfil.IsActive = false; break;
            case "engine-disabled": motor.IsActive = false; break;
            case "text-disabled": perfil.EnableTextExtraction = false; break;
            case "engine-mismatch": motor.Id++; break;
            case "chars-zero": perfil.MaxChars = 0; break;
            case "capacity-zero": motor.MaxParallelJobs = 0; break;
        }
        var error = Assert.Throws<StorageProcessingException>(() => new StorageProcessingPolicyResolver().ResolverPoliticaOffice(null, Politica("office"), perfil, motor));
        Assert.Equal("STORAGE_PROCESSING_PROFILE_INVALID", error.Code);
    }

    [Fact]
    public async Task Conversion_legacy_deshabilitada_rechaza_DOC_sin_extraer()
    {
        var office = new Mock<IOfficeConfigurationRepository>(MockBehavior.Strict); var perfil = PerfilOffice(); perfil.EnableLegacyConversion = false;
        office.Setup(x => x.GetActiveProfileAsync("da", "doc", "office")).ReturnsAsync(perfil);
        office.Setup(x => x.GetActiveEngineAsync("da", 3)).ReturnsAsync(MotorOffice());
        var error = await Assert.ThrowsAsync<StorageProcessingException>(() => SeleccionPerfilProcesamientoAlmacenamiento.ResolverPoliticaPorFormatoAsync(
            ambito, "doc", null, Politica("office"), Mock.Of<IOcrConfigurationRepository>(MockBehavior.Strict), office.Object, new StorageProcessingPolicyResolver()));
        Assert.Equal("STORAGE_PROCESSING_PROFILE_INVALID", error.Code);
    }

    [Theory]
    [InlineData("chars")]
    [InlineData("conversion")]
    [InlineData("converted-bytes")]
    [InlineData("output")]
    [InlineData("retry")]
    [InlineData("timeout")]
    [InlineData("executable")]
    public void Cambio_de_configuracion_Office_cambia_extraccion_sin_cambiar_identidad_fisica(string campo)
    {
        var perfil = PerfilOffice(); var motor = MotorOffice();
        var antes = StorageProcessingCanonicalIdentity.CalcularVersionPerfilOffice(perfil, motor, 1000000, null);
        switch (campo)
        {
            case "chars": perfil.MaxChars++; break;
            case "conversion": perfil.EnableLegacyConversion = false; break;
            case "converted-bytes": perfil.MaxConvertedFileBytes++; break;
            case "output": perfil.OutputDocumentMode = "pdfa"; break;
            case "retry": perfil.RetryPolicyJson = "{\"attempts\":2}"; break;
            case "timeout": motor.TimeoutSeconds++; break;
            case "executable": motor.ExecutableConfigJson = "{\"a\":2,\"b\":2}"; break;
        }
        var despues = StorageProcessingCanonicalIdentity.CalcularVersionPerfilOffice(perfil, motor, 1000000, null);
        Assert.NotEqual(antes, despues);
        var identity = new StorageProcessingIdentity(ambito, "G", 8019);
        var stable = StorageProcessingCanonicalIdentity.Document(identity);
        Assert.NotEqual(StorageProcessingCanonicalIdentity.Intent(identity, new string('a', 64), "extract", "office", antes, "storage-files-v2-pages"),
            StorageProcessingCanonicalIdentity.Intent(identity, new string('a', 64), "extract", "office", despues, "storage-files-v2-pages"));
        Assert.Equal(stable, StorageProcessingCanonicalIdentity.Document(identity));
    }

    [Fact]
    public void JSON_equivalente_del_motor_conserva_version_y_snapshot_Office_se_recupera()
    {
        var perfil = PerfilOffice(); var motor = MotorOffice();
        var antes = StorageProcessingCanonicalIdentity.CalcularVersionPerfilOffice(perfil, motor, null, null);
        motor.ExecutableConfigJson = "{\"b\":2,\"a\":1}";
        Assert.Equal(antes, StorageProcessingCanonicalIdentity.CalcularVersionPerfilOffice(perfil, motor, null, null));
        var politica = new StorageProcessingPolicyResolver().ResolverPoliticaOffice(null, Politica("office"), perfil, motor);
        var snapshot = new StorageProcessingAdmissionSnapshot(2, politica, "G1/00001", "one.xml", [new(0, "one.doc", new string('a', 64), 20)]);
        var recovered = JsonSerializer.Deserialize<StorageProcessingAdmissionSnapshot>(JsonSerializer.Serialize(snapshot));
        Assert.Equal("OFFICE", recovered!.Policy.ProcessorType); Assert.Equal(politica.ProfileVersion, recovered.Policy.ProfileVersion);
    }

    [Fact]
    public async Task Cancelacion_impide_consultar_catalogos_y_deshabilitado_no_exige_perfiles()
    {
        var ocr = new Mock<IOcrConfigurationRepository>(MockBehavior.Strict); var office = new Mock<IOfficeConfigurationRepository>(MockBehavior.Strict);
        using var cts = new CancellationTokenSource(); cts.Cancel();
        await Assert.ThrowsAnyAsync<OperationCanceledException>(() => SeleccionPerfilProcesamientoAlmacenamiento.ResolverPoliticaPorFormatoAsync(
            ambito, "doc", null, Politica("office"), ocr.Object, office.Object, new StorageProcessingPolicyResolver(), cts.Token));
        var deshabilitada = Politica("missing"); deshabilitada.Mode = "disabled";
        var result = await SeleccionPerfilProcesamientoAlmacenamiento.ResolverPoliticaPorFormatoAsync(ambito, "doc", null,
            deshabilitada, ocr.Object, office.Object, new StorageProcessingPolicyResolver());
        Assert.False(result.Enabled); Assert.Null(result.ProfileVersion); ocr.VerifyNoOtherCalls(); office.VerifyNoOtherCalls();
    }
}
