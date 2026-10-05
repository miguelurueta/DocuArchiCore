using MiApp.Models.Models.GestorDocumental.Editor;
using MiApp.Repository.Repositorio.GestorDocumental.Editor;
using MiApp.Services.Service.GestorDocumental.Editor;
using Microsoft.Extensions.Logging.Abstractions;
using Moq;
using Xunit;

namespace TramiteDiasVencimiento.Tests;

public sealed class EditorImageContentServiceTests
{
    private const string Uid = "B0C1F720-B7AF-4C7C-9C4F-73F9B4F1B0AA";
    private const string NormalizedUid = "b0c1f720b7af4c7c9c4f73f9b4f1b0aa";

    [Fact]
    public async Task GetAsync_InvalidUid_DoesNotCallRepository()
    {
        var repository = new Mock<ISolicitaEditorImageContentRepository>(MockBehavior.Strict);
        var result = await Service(repository).GetAsync("not-a-guid", "db");

        Assert.Equal(EditorImageContentStatus.ValidationError, result.Status);
        Assert.Equal(EditorImageContentErrorCatalog.UidInvalid, result.ErrorCode);
    }

    [Theory]
    [InlineData("image/png", "image/png")]
    [InlineData("image/jpeg", "image/jpeg")]
    [InlineData("image/jpg", "image/jpeg")]
    [InlineData("image/webp", "image/webp")]
    public async Task GetAsync_ValidImage_ReturnsOriginalBytesAndSafeMime(string persistedMime, string expectedMime)
    {
        var bytes = new byte[] { 1, 2, 3 };
        var repository = Repository(new(EditorImageContentRepositoryStatus.Success, Image(persistedMime, bytes)));

        var result = await Service(repository).GetAsync($" {Uid} ", " company-db ");

        Assert.Equal(EditorImageContentStatus.Success, result.Status);
        Assert.Equal(NormalizedUid, result.ImageUid);
        Assert.Equal(expectedMime, result.ContentType);
        Assert.Same(bytes, result.Bytes);
        Assert.Equal(3, result.ContentLength);
        repository.Verify(x => x.GetActiveByUidAsync(NormalizedUid, "company-db", It.IsAny<CancellationToken>()));
    }

    [Theory]
    [InlineData(EditorImageContentRepositoryStatus.NotFound, EditorImageContentStatus.NotFound, EditorImageContentErrorCatalog.NotFound)]
    [InlineData(EditorImageContentRepositoryStatus.Duplicate, EditorImageContentStatus.IntegrityError, EditorImageContentErrorCatalog.ContentInvalid)]
    [InlineData(EditorImageContentRepositoryStatus.InfrastructureError, EditorImageContentStatus.InfrastructureError, EditorImageContentErrorCatalog.ReadFailed)]
    public async Task GetAsync_MapsRepositoryStatus(
        EditorImageContentRepositoryStatus repositoryStatus,
        EditorImageContentStatus expectedStatus,
        string expectedCode)
    {
        var result = await Service(Repository(new(repositoryStatus, TechnicalDetail: "SELECT * FROM secret")))
            .GetAsync(Uid, "db");

        Assert.Equal(expectedStatus, result.Status);
        Assert.Equal(expectedCode, result.ErrorCode);
    }

    [Fact]
    public async Task GetAsync_RejectsDeletedUnsupportedStorageEmptyBytesAndUnsafeMime()
    {
        var deleted = Image("image/png", [1]);
        deleted.DeletedAt = DateTime.UtcNow;
        var unsupported = Image("image/png", [1]);
        unsupported.StorageTypeCode = "filesystem";
        var cases = new[]
        {
            (deleted, EditorImageContentStatus.NotFound),
            (unsupported, EditorImageContentStatus.UnsupportedStorage),
            (Image("image/png", []), EditorImageContentStatus.IntegrityError),
            (Image("application/octet-stream", [1]), EditorImageContentStatus.IntegrityError)
        };

        foreach (var (image, expected) in cases)
        {
            var result = await Service(Repository(new(EditorImageContentRepositoryStatus.Success, image)))
                .GetAsync(Uid, "db");
            Assert.Equal(expected, result.Status);
        }
    }

    [Fact]
    public async Task GetAsync_UsesActualLengthWhenPersistedSizeDiffers()
    {
        var image = Image("image/png", [1, 2, 3]);
        image.FileSize = 999;
        var result = await Service(Repository(new(EditorImageContentRepositoryStatus.Success, image)))
            .GetAsync(Uid, "db");

        Assert.Equal(3, result.ContentLength);
        Assert.Equal(999, result.PersistedFileSize);
    }

    private static ServiceSolicitaEditorImageContent Service(Mock<ISolicitaEditorImageContentRepository> repository) =>
        new(repository.Object, NullLogger<ServiceSolicitaEditorImageContent>.Instance);

    private static Mock<ISolicitaEditorImageContentRepository> Repository(EditorImageContentRepositoryResult result)
    {
        var repository = new Mock<ISolicitaEditorImageContentRepository>();
        repository.Setup(x => x.GetActiveByUidAsync(It.IsAny<string>(), It.IsAny<string>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(result);
        return repository;
    }

    private static RaEditorDocumentImage Image(string mime, byte[] bytes) => new()
    {
        ImageUid = NormalizedUid,
        FileName = "ignored.bin",
        ContentType = mime,
        FileSize = bytes.LongLength,
        StorageTypeCode = "db",
        ImageBytes = bytes
    };
}
