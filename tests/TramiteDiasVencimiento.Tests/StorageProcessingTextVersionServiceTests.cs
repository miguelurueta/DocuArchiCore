using System.Security.Cryptography;
using System.Text.Json;
using MiApp.Models.Models.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud;
using MiApp.Models.Models.GestorDocumental.AlmacenamientoDocumental.Physical;
using MiApp.Repository.Repositorio.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud;
using MiApp.Repository.Repositorio.GestorDocumental.AlmacenamientoDocumental.StorageRoute;
using MiApp.Services.Service.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud;
using MiApp.Services.Service.GestorDocumental.AlmacenamientoDocumental.Physical;
using Moq;
using Xunit;

namespace TramiteDiasVencimiento.Tests;

public sealed class StorageProcessingTextVersionServiceTests
{
    [Theory]
    [InlineData("unchanged", true)]
    [InlineData("changed", false)]
    [InlineData("missing", false)]
    public async Task Vigencia_lee_archivos_reales_sin_depender_de_activacion_ocr_ni_escribir_intenciones(string scenario, bool expected)
    {
        var root = Path.Combine(Path.GetTempPath(), "scrum453-version-" + Guid.NewGuid().ToString("N"));
        Assert.StartsWith(Path.GetFullPath(Path.GetTempPath()).TrimEnd(Path.DirectorySeparatorChar) + Path.DirectorySeparatorChar,
            Path.GetFullPath(root), StringComparison.OrdinalIgnoreCase);
        var directory = Path.Combine(root, "G", "1"); Directory.CreateDirectory(directory);
        try
        {
            byte[] content = [1, 2, 3, 4];
            await File.WriteAllBytesAsync(Path.Combine(directory, "7.pdf"), content);
            await File.WriteAllTextAsync(Path.Combine(directory, "7.xml"), "<document />");
            var files = new[] { new StorageProcessingFile(0, "7.pdf", Convert.ToHexStringLower(SHA256.HashData(content)), (ulong)content.Length) };
            var policy = new StorageProcessingEffectivePolicy(false, true, "p", "profile-v1", null, null, 1, 1);
            var snapshot = new StorageProcessingAdmissionSnapshot(2, policy, "G/1", "7.xml", files);
            var identity = new StorageProcessingIdentity(new("da", "scope"), "G", 7);
            var row = new StorageProcessingIntent
            {
                Id = 1, ScopeKey = "scope", Cabinet = "G", DocumentId = 7, ManifestId = 1, Status = "completed", Revision = 3,
                ContentVersion = StorageProcessingManifestVersion.Compute(files).Content.Digest, PolicySnapshot = JsonSerializer.Serialize(snapshot)
            };
            var repository = new Mock<IStorageProcessingIntentRepository>(MockBehavior.Strict);
            repository.Setup(value => value.LatestAsync(identity, It.IsAny<CancellationToken>())).ReturnsAsync(row);
            repository.Setup(value => value.DocumentExistsAsync(identity, It.IsAny<CancellationToken>())).ReturnsAsync(true);
            var routes = new Mock<IStorageRouteRepository>(MockBehavior.Strict);
            routes.Setup(value => value.GetRouteAsync("G", "da")).ReturnsAsync(new StorageRouteModel { RutaAlmacenamiento = root });
            var source = new StorageProcessingFileSourceResolver(routes.Object, new StoragePathResolver());
            var service = new StorageProcessingTextVersionService(repository.Object, source);
            if (scenario == "changed") await File.WriteAllBytesAsync(Path.Combine(directory, "7.pdf"), [9, 9, 9, 9]);
            if (scenario == "missing") File.Delete(Path.Combine(directory, "7.pdf"));
            Assert.Equal(expected, await service.VerificarVersionAsync(identity, row));
            Assert.Equal("completed", row.Status);
            Assert.Equal(3, row.Revision);
            repository.Verify(value => value.TransitionAsync(It.IsAny<StorageProcessingIdentity>(), It.IsAny<long>(), It.IsAny<long>(),
                It.IsAny<string>(), It.IsAny<string>(), It.IsAny<StorageProcessingTransitionContext>(), It.IsAny<string?>(), It.IsAny<DateTime?>(), It.IsAny<DateTime?>(), It.IsAny<CancellationToken>()), Times.Never);
            Assert.False(Directory.Exists(Path.Combine(root, ".docproc-input")));
        }
        finally { Directory.Delete(root, true); }
    }

    [Fact]
    public async Task Intencion_sustituida_se_rechaza_antes_de_leer_archivos()
    {
        var identity = new StorageProcessingIdentity(new("da", "scope"), "G", 7);
        var row = new StorageProcessingIntent { Id = 1, ScopeKey = "scope", Cabinet = "G", DocumentId = 7, ManifestId = 1, ContentVersion = "old", Status = "completed" };
        var repository = new Mock<IStorageProcessingIntentRepository>(MockBehavior.Strict);
        repository.Setup(value => value.LatestAsync(identity, It.IsAny<CancellationToken>())).ReturnsAsync(new StorageProcessingIntent { Id = 2, ContentVersion = "new", Status = "waiting_physical_confirmation" });
        var source = new Mock<IStorageProcessingFileSourceResolver>(MockBehavior.Strict);
        Assert.False(await new StorageProcessingTextVersionService(repository.Object, source.Object).VerificarVersionAsync(identity, row));
        source.VerifyNoOtherCalls();
    }
}
