using MiApp.DTOs.DTOs.GestorDocumental.Editor;
using MiApp.DTOs.DTOs.Utilidades;
using MiApp.Models.Models.GestorDocumental.Editor;
using MiApp.Repository.Repositorio.GestorDocumental.Editor;
using MiApp.Services.Service.GestorDocumental.Editor;
using Moq;
using System.Text.Json;
using Xunit;

namespace TramiteDiasVencimiento.Tests;

public sealed class ServiceResolveEditorDocumentContractTests
{
    [Fact]
    public void ContratoJson_ConservaCamelCaseYVersionDePlantilla()
    {
        var dto = new EditorResolveDocumentResponseDto
        {
            Mode = "existing",
            ContextCode = "RAD",
            EntityId = 911,
            DocumentId = 10,
            TemplateDefinitionId = 45,
            TemplateVersion = 3,
            TemplateCode = "RAD",
            Html = "<p>x</p>"
        };

        var json = JsonSerializer.Serialize(dto, new JsonSerializerOptions { PropertyNamingPolicy = null });

        Assert.Contains("\"documentId\":10", json, StringComparison.Ordinal);
        Assert.Contains("\"templateDefinitionId\":45", json, StringComparison.Ordinal);
        Assert.Contains("\"templateVersion\":3", json, StringComparison.Ordinal);
        Assert.DoesNotContain("TemplateVersion", json, StringComparison.Ordinal);
    }

    [Fact]
    public void ContratoJson_FullSaveConservaCamelCaseConPoliticaApiReal()
    {
        var model = new RaEditorDocument
        {
            DocumentId = 10,
            TemplateId = 45,
            TemplateVersion = 3,
            DocumentTitle = "Documento",
            FormatCode = "html",
            DocumentHtml = "<p>x</p>",
            StatusCode = "saved",
            CreatedBy = "42",
            UpdatedBy = "42"
        };

        var json = JsonSerializer.Serialize(model, new JsonSerializerOptions { PropertyNamingPolicy = null });

        Assert.Contains("\"documentId\":10", json, StringComparison.Ordinal);
        Assert.Contains("\"templateId\":45", json, StringComparison.Ordinal);
        Assert.Contains("\"templateVersion\":3", json, StringComparison.Ordinal);
        Assert.Contains("\"createdBy\":\"42\"", json, StringComparison.Ordinal);
        Assert.DoesNotContain("DocumentId", json, StringComparison.Ordinal);
    }

    [Fact]
    public async Task Existing_DevuelvePlantillaVersionYDocumentoPersistidos()
    {
        var dependencies = ArrangeContextWithCount(1);
        dependencies.DocumentService.Setup(s => s.SolicitaEditorDocumentByContextAsync("RAD", 911, "db1"))
            .ReturnsAsync(new AppResponses<EditorDocumentDetailByContextResponseDto?>
            {
                success = true,
                data = new EditorDocumentDetailByContextResponseDto
                {
                    DocumentId = 10,
                    TemplateId = 45,
                    TemplateVersion = 3,
                    DocumentHtml = "<p>persisted</p>",
                    Images = []
                }
            });
        dependencies.Templates.Setup(r => r.GetDefinitionByIdAsync(45, "db1"))
            .ReturnsAsync(new AppResponses<TemplateDefinitionDto?>
            {
                success = true,
                data = new TemplateDefinitionDto { TemplateDefinitionId = 45, TemplateCode = "RAD" }
            });

        var result = await dependencies.CreateService().ResolveAsync(
            0, "rad", 911, null, null, "existing", "db1", "req-1");

        Assert.True(result.success);
        Assert.Equal("existing", result.data!.Mode);
        Assert.Equal(10, result.data.DocumentId);
        Assert.Equal(45, result.data.TemplateDefinitionId);
        Assert.Equal(3, result.data.TemplateVersion);
        Assert.Equal("RAD", result.data.TemplateCode);
    }

    [Fact]
    public async Task Existing_ConParejaParcial_RetornaConflictoControlado()
    {
        var dependencies = ArrangeContextWithCount(1);
        dependencies.DocumentService.Setup(s => s.SolicitaEditorDocumentByContextAsync("RAD", 911, "db1"))
            .ReturnsAsync(new AppResponses<EditorDocumentDetailByContextResponseDto?>
            {
                success = true,
                data = new EditorDocumentDetailByContextResponseDto
                {
                    DocumentId = 10,
                    TemplateId = 45,
                    TemplateVersion = null,
                    DocumentHtml = "<p>persisted</p>"
                }
            });

        var result = await dependencies.CreateService().ResolveAsync(
            0, "RAD", 911, null, null, "existing", "db1", "req-2");

        Assert.False(result.success);
        Assert.Equal(EditorDocumentErrorCatalog.TemplateResolutionInvalid, ErrorCode(result));
        dependencies.Templates.VerifyNoOtherCalls();
    }

    [Fact]
    public async Task Initial_DevuelveIdYVersionRealesSinDefaults()
    {
        var dependencies = ArrangeContextWithCount(0);
        dependencies.InitialService.Setup(s => s.GetInitialContentAsync(77, "RAD", 911, "db1", null, "RAD"))
            .ReturnsAsync(new AppResponses<EditorInitialContentResponseDto?>
            {
                success = true,
                data = new EditorInitialContentResponseDto
                {
                    IdTareaWf = 77,
                    EntityId = 911,
                    ContextCode = "RAD",
                    TemplateCode = "RAD",
                    TemplateVersion = 3,
                    HtmlInicial = "<p>initial</p>"
                }
            });
        dependencies.Templates.Setup(r => r.GetDefinitionByCodeAsync("RAD", "db1"))
            .ReturnsAsync(new AppResponses<TemplateDefinitionDto?>
            {
                success = true,
                data = new TemplateDefinitionDto { TemplateDefinitionId = 45, TemplateCode = "RAD" }
            });

        var result = await dependencies.CreateService().ResolveAsync(
            77, "RAD", 911, null, "RAD", "initial", "db1", "req-3");

        Assert.True(result.success);
        Assert.Null(result.data!.DocumentId);
        Assert.Equal(45, result.data.TemplateDefinitionId);
        Assert.Equal(3, result.data.TemplateVersion);
    }

    private static Dependencies ArrangeContextWithCount(long count)
    {
        var dependencies = new Dependencies();
        dependencies.ContextCatalog.Setup(r => r.SolicitaPorContextCodeAsync("RAD", "db1", null, null))
            .ReturnsAsync(new AppResponses<RaEditorContextDefinition?>
            {
                success = true,
                data = new RaEditorContextDefinition
                {
                    ContextDefinitionId = 1,
                    ContextCode = "RAD",
                    EntityName = "radicado",
                    RelationType = "one",
                    IsActive = true
                }
            });
        dependencies.DocumentRepository.Setup(r => r.CountActiveByContextAsync(1, 911, "db1", null, null))
            .ReturnsAsync(new AppResponses<long> { success = true, data = count });
        return dependencies;
    }

    private static string? ErrorCode<T>(AppResponses<T> response) =>
        response.errors?.OfType<MiApp.DTOs.DTOs.Errors.AppError>().FirstOrDefault()?.Code;

    private sealed class Dependencies
    {
        public Mock<ISolicitaEditorContextDefinitionRepository> ContextCatalog { get; } = new();
        public Mock<ISolicitaEditorDocumentByContextRepository> DocumentRepository { get; } = new();
        public Mock<ITemplateDefinitionsRepository> Templates { get; } = new();
        public Mock<IServiceSolicitaEditorDocumentByContext> DocumentService { get; } = new();
        public Mock<IServiceInitialContentEditor> InitialService { get; } = new();

        public ServiceResolveEditorDocument CreateService() => new(
            ContextCatalog.Object,
            DocumentRepository.Object,
            Templates.Object,
            DocumentService.Object,
            InitialService.Object);
    }
}
