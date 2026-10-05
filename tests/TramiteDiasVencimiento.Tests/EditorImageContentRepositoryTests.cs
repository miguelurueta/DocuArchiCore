using MiApp.Models.Models.GestorDocumental.Editor;
using MiApp.Repository.DataAccess;
using MiApp.Repository.Repositorio.GestorDocumental.Editor;
using Moq;
using Xunit;

namespace TramiteDiasVencimiento.Tests;

public sealed class EditorImageContentRepositoryTests
{
    [Fact]
    public async Task GetActiveByUidAsync_UsesScopedProjectedQuery()
    {
        QueryOptions? captured = null;
        var engine = new Mock<IDapperCrudEngine>(MockBehavior.Strict);
        engine.Setup(x => x.GetAllAsync<RaEditorDocumentImage>(It.IsAny<QueryOptions>()))
            .Callback<QueryOptions>(options => captured = options)
            .ReturnsAsync(Result(new RaEditorDocumentImage
            {
                ImageUid = "a",
                ContentType = "image/png",
                FileName = "unused",
                FileSize = 1,
                StorageTypeCode = "db",
                ImageBytes = [1]
            }));

        var result = await new SolicitaEditorImageContentRepository(engine.Object)
            .GetActiveByUidAsync("a", "company-db");

        Assert.Equal(EditorImageContentRepositoryStatus.Success, result.Status);
        Assert.NotNull(captured);
        Assert.Equal("ra_editor_document_images", captured!.TableName);
        Assert.Equal("company-db", captured.DefaultAlias);
        Assert.Equal("a", captured.Filters["image_uid"]);
        var activeFilter = Assert.Single(captured.AdvancedFilters);
        Assert.Equal("deleted_at", activeFilter.Column);
        Assert.Equal("IS NULL", activeFilter.Operators);
        Assert.Equal(2, captured.Limit);
        Assert.False(captured.MapColumnAttributes);
        Assert.Empty(captured.Columns);
        Assert.Contains("image_uid AS ImageUid", captured.RawSelect);
        Assert.Contains("image_bytes AS ImageBytes", captured.RawSelect);
        Assert.DoesNotContain("file_name", captured.RawSelect);
    }

    [Fact]
    public async Task GetActiveByUidAsync_DistinguishesNotFoundDuplicateAndFailure()
    {
        var engine = new Mock<IDapperCrudEngine>();
        var repository = new SolicitaEditorImageContentRepository(engine.Object);

        engine.Setup(x => x.GetAllAsync<RaEditorDocumentImage>(It.IsAny<QueryOptions>()))
            .ReturnsAsync(Result());
        Assert.Equal(EditorImageContentRepositoryStatus.NotFound,
            (await repository.GetActiveByUidAsync("a", "db")).Status);

        engine.Setup(x => x.GetAllAsync<RaEditorDocumentImage>(It.IsAny<QueryOptions>()))
            .ReturnsAsync(Result(Image(), Image()));
        Assert.Equal(EditorImageContentRepositoryStatus.Duplicate,
            (await repository.GetActiveByUidAsync("a", "db")).Status);

        engine.Setup(x => x.GetAllAsync<RaEditorDocumentImage>(It.IsAny<QueryOptions>()))
            .ReturnsAsync(new QueryResult<RaEditorDocumentImage> { Success = false, ErrorMessage = "SELECT secret" });
        Assert.Equal(EditorImageContentRepositoryStatus.InfrastructureError,
            (await repository.GetActiveByUidAsync("a", "db")).Status);
    }

    [Fact]
    public async Task GetActiveByUidAsync_PropagatesCancellationBeforeDatabaseCall()
    {
        var engine = new Mock<IDapperCrudEngine>(MockBehavior.Strict);
        using var cancellation = new CancellationTokenSource();
        cancellation.Cancel();

        await Assert.ThrowsAsync<OperationCanceledException>(() =>
            new SolicitaEditorImageContentRepository(engine.Object)
                .GetActiveByUidAsync("a", "db", cancellation.Token));
    }

    private static QueryResult<RaEditorDocumentImage> Result(params RaEditorDocumentImage[] rows) =>
        new() { Success = true, Data = rows };

    private static RaEditorDocumentImage Image() => new()
    {
        ImageUid = "a",
        FileName = "unused",
        ContentType = "image/png",
        FileSize = 1,
        StorageTypeCode = "db",
        ImageBytes = [1]
    };
}
