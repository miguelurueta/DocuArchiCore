using MiApp.DTOs.DTOs.GestorDocumental.Editor;
using MiApp.DTOs.DTOs.Utilidades;
using MiApp.Models.Models.GestorDocumental.Editor;
using MiApp.Repository.Repositorio.DataAccess;
using MiApp.Repository.Repositorio.GestorDocumental.Editor;
using MiApp.Services.Service.GestorDocumental.Editor;
using Moq;
using System.Data;
using Xunit;

namespace TramiteDiasVencimiento.Tests;

public sealed class ServiceFullSaveEditorDocumentTests
{
    [Fact]
    public async Task AliasInvalido_NoAbreConexion()
    {
        var dependencies = Dependencies.Strict();
        var service = dependencies.CreateService();

        var result = await service.FullSaveAsync(ValidRequest(), " ", "1001");

        Assert.False(result.success);
        Assert.Equal(EditorDocumentErrorCatalog.AliasInvalid, ErrorCode(result));
        dependencies.Factory.VerifyNoOtherCalls();
    }

    [Theory]
    [InlineData(45, null)]
    [InlineData(null, 3)]
    [InlineData(0, 3)]
    [InlineData(45, 0)]
    [InlineData(-1, 3)]
    [InlineData(45, -1)]
    public async Task PlantillaInvalida_SeRechazaAntesDeAbrirConexion(int? templateId, int? templateVersion)
    {
        var dependencies = Dependencies.Strict();
        var request = ValidRequest();
        request.TemplateId = templateId;
        request.TemplateVersion = templateVersion;

        var result = await dependencies.CreateService().FullSaveAsync(request, "db1", "1001");

        Assert.False(result.success);
        Assert.Equal(EditorDocumentErrorCatalog.TemplatePairInvalid, ErrorCode(result));
        dependencies.Factory.VerifyNoOtherCalls();
    }

    [Fact]
    public async Task CatalogoInvalido_HaceRollbackYNoGuardaDocumento()
    {
        var dependencies = Dependencies.Strict();
        var connection = new FakeDbConnection();
        dependencies.Factory.Setup(f => f.GetOpenConnectionAsync("db1")).ReturnsAsync(connection);
        dependencies.Catalog.Setup(r => r.SolicitaPorContextCodeAsync("RAD", "db1", connection, It.IsAny<IDbTransaction>()))
            .ReturnsAsync(new AppResponses<RaEditorContextDefinition?> { success = false, data = null });

        var result = await dependencies.CreateService().FullSaveAsync(ValidRequest(), "db1", "1001");

        Assert.False(result.success);
        Assert.Equal(EditorDocumentErrorCatalog.ContextNotFound, ErrorCode(result));
        Assert.True(connection.LastTransaction?.RolledBack);
        dependencies.Save.VerifyNoOtherCalls();
    }

    [Fact]
    public async Task Crear_IgnoraAuditoriaDelBody_YUsaActorAutenticado()
    {
        var dependencies = Dependencies.Strict();
        var connection = new FakeDbConnection();
        GuardaEditorDocumentRequestDto? captured = null;
        ArrangeSuccessfulContext(dependencies, connection);
        dependencies.Save.Setup(r => r.GuardaEditorDocumentAsync(It.IsAny<GuardaEditorDocumentRequestDto>(), "db1", connection, It.IsAny<IDbTransaction>()))
            .Callback<GuardaEditorDocumentRequestDto, string, IDbConnection?, IDbTransaction?>((request, _, _, _) => captured = request)
            .ReturnsAsync(new AppResponses<RaEditorDocument?>
            {
                success = true,
                data = new RaEditorDocument { DocumentId = 10, TemplateId = 45, TemplateVersion = 3, CreatedBy = "1001", UpdatedBy = "1001" }
            });
        ArrangeSuccessfulWriteTail(dependencies, connection, 10);
        var request = ValidRequest();
#pragma warning disable CS0618
        request.CreatedBy = "attacker";
        request.UpdatedBy = "attacker";
#pragma warning restore CS0618

        var result = await dependencies.CreateService().FullSaveAsync(request, "db1", "1001", "req-1");

        Assert.True(result.success);
        Assert.Equal(10, result.data!.DocumentId);
        Assert.Equal("1001", captured!.CreatedBy);
        Assert.Equal("1001", captured.UpdatedBy);
        Assert.True(connection.LastTransaction?.Committed);
    }

    [Fact]
    public async Task Actualizar_SinPlantillaEnRequest_PreservaPlantillaYCreador()
    {
        var dependencies = Dependencies.Strict();
        var connection = new FakeDbConnection();
        GuardaEditorDocumentRequestDto? captured = null;
        ArrangeSuccessfulContext(dependencies, connection);
        dependencies.DocumentById.Setup(r => r.SolicitaByIdAsync(10, "db1", connection, It.IsAny<IDbTransaction>()))
            .ReturnsAsync(new AppResponses<EditorDocumentDetailResponseDto?>
            {
                success = true,
                data = new EditorDocumentDetailResponseDto
                {
                    DocumentId = 10,
                    TemplateId = 45,
                    TemplateVersion = 3,
                    CreatedBy = "creator",
                    DocumentHtml = "<p>old</p>",
                    FormatCode = "html",
                    StatusCode = "saved"
                }
            });
        dependencies.Context.Setup(r => r.TryGetActiveByEntityAsync(1, 911, "db1", connection, It.IsAny<IDbTransaction>()))
            .ReturnsAsync(new AppResponses<RaEditorDocumentContext?>
            {
                success = true,
                data = new RaEditorDocumentContext { ContextId = 2, DocumentId = 10, ContextDefinitionId = 1, EntityId = 911, IsActive = true }
            });
        dependencies.Save.Setup(r => r.GuardaEditorDocumentAsync(It.IsAny<GuardaEditorDocumentRequestDto>(), "db1", connection, It.IsAny<IDbTransaction>()))
            .Callback<GuardaEditorDocumentRequestDto, string, IDbConnection?, IDbTransaction?>((request, _, _, _) => captured = request)
            .ReturnsAsync(new AppResponses<RaEditorDocument?>
            {
                success = true,
                data = new RaEditorDocument { DocumentId = 10, TemplateId = 45, TemplateVersion = 3, CreatedBy = "creator", UpdatedBy = "2002" }
            });
        ArrangeSuccessfulWriteTail(dependencies, connection, 10);
        var request = ValidRequest();
        request.DocumentId = 10;
        request.TemplateId = null;
        request.TemplateVersion = null;

        var result = await dependencies.CreateService().FullSaveAsync(request, "db1", "2002");

        Assert.True(result.success);
        Assert.Equal(45, captured!.TemplateId);
        Assert.Equal(3, captured.TemplateVersion);
        Assert.Equal("creator", captured.CreatedBy);
        Assert.Equal("2002", captured.UpdatedBy);
    }

    private static void ArrangeSuccessfulContext(Dependencies dependencies, FakeDbConnection connection)
    {
        dependencies.Factory.Setup(f => f.GetOpenConnectionAsync("db1")).ReturnsAsync(connection);
        dependencies.Catalog.Setup(r => r.SolicitaPorContextCodeAsync("RAD", "db1", connection, It.IsAny<IDbTransaction>()))
            .ReturnsAsync(new AppResponses<RaEditorContextDefinition?>
            {
                success = true,
                data = new RaEditorContextDefinition
                {
                    ContextDefinitionId = 1,
                    ContextCode = "RAD",
                    EntityName = "radicado",
                    RelationType = "one",
                    IsActive = true,
                    AllowMultipleDocuments = true,
                    AllowMultipleContextsPerDocument = true
                }
            });
    }

    private static void ArrangeSuccessfulWriteTail(Dependencies dependencies, FakeDbConnection connection, long documentId)
    {
        dependencies.Context.Setup(r => r.GuardaEditorDocumentContextAsync(documentId, 1, 911, It.IsAny<string>(), "db1", connection, It.IsAny<IDbTransaction>()))
            .ReturnsAsync(new AppResponses<RaEditorDocumentContext?>
            {
                success = true,
                data = new RaEditorDocumentContext { ContextId = 2, DocumentId = documentId, ContextDefinitionId = 1, EntityId = 911 }
            });
        dependencies.Sync.Setup(r => r.SincronizaAsync(documentId, It.IsAny<IReadOnlyCollection<string>>(), "db1", connection, It.IsAny<IDbTransaction>()))
            .ReturnsAsync(new AppResponses<bool> { success = true, data = true });
    }

    private static FullSaveEditorDocumentRequestDto ValidRequest() => new()
    {
        ContextCode = "RAD",
        EntityId = 911,
        TemplateId = 45,
        TemplateVersion = 3,
        DocumentHtml = "<p>new</p>",
        ImageUids = []
    };

    private static string? ErrorCode<T>(AppResponses<T> response) =>
        response.errors?.OfType<MiApp.DTOs.DTOs.Errors.AppError>().FirstOrDefault()?.Code;

    private sealed class Dependencies
    {
        public Mock<IGuardaEditorDocumentRepository> Save { get; } = new(MockBehavior.Strict);
        public Mock<ISolicitaEditorContextDefinitionRepository> Catalog { get; } = new(MockBehavior.Strict);
        public Mock<IGuardaEditorDocumentContextRepository> Context { get; } = new(MockBehavior.Strict);
        public Mock<ISincronizaEditorDocumentImagesRepository> Sync { get; } = new(MockBehavior.Strict);
        public Mock<IDbConnectionFactory> Factory { get; } = new(MockBehavior.Strict);
        public Mock<ISolicitaEditorDocumentByIdRepository> DocumentById { get; } = new(MockBehavior.Strict);

        public static Dependencies Strict() => new();

        public ServiceFullSaveEditorDocument CreateService() => new(
            Save.Object,
            Catalog.Object,
            Context.Object,
            Sync.Object,
            Factory.Object,
            DocumentById.Object);
    }

    private sealed class FakeDbConnection : IDbConnection
    {
        public FakeDbTransaction? LastTransaction { get; private set; }
        public string ConnectionString { get; set; } = string.Empty;
        public int ConnectionTimeout => 0;
        public string Database => "db";
        public ConnectionState State => ConnectionState.Open;
        public IDbTransaction BeginTransaction() => LastTransaction = new FakeDbTransaction(this);
        public IDbTransaction BeginTransaction(IsolationLevel il) => BeginTransaction();
        public void ChangeDatabase(string databaseName) { }
        public void Close() { }
        public IDbCommand CreateCommand() => throw new NotSupportedException();
        public void Open() { }
        public void Dispose() { }
    }

    private sealed class FakeDbTransaction(IDbConnection connection) : IDbTransaction
    {
        public bool Committed { get; private set; }
        public bool RolledBack { get; private set; }
        public IDbConnection Connection => connection;
        public IsolationLevel IsolationLevel => IsolationLevel.ReadCommitted;
        public void Commit() => Committed = true;
        public void Rollback() => RolledBack = true;
        public void Dispose() { }
    }
}
