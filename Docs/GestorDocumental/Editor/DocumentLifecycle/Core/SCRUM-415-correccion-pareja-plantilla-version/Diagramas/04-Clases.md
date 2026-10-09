# Clases y relaciones

Convención: `[CODE]` tipo compilado; `[EXTERNAL]` dependencia externa; `[CONCEPT]` regla sin tipo propio.

```mermaid
classDiagram
    class EditorInitialContentResponseDto {
      <<CODE>>
      +Int64 TemplateDefinitionId
      +String TemplateCode
      +Int32 TemplateVersion
      +String HtmlInicial
    }
    class EditorResolveDocumentResponseDto {
      <<CODE>>
      +Nullable~Int64~ TemplateDefinitionId
      +Nullable~Int32~ TemplateVersion
      +String TemplateCode
    }
    class IServiceInitialContentEditor {
      <<CODE>>
      +GetInitialContentAsync()
    }
    class IServiceResolveEditorDocument {
      <<CODE>>
      +ResolveAsync()
    }
    class ITemplateDefinitionsRepository {
      <<CODE>>
      +GetDefinitionByIdAsync()
      +GetVersionsByDefinitionIdAsync()
    }
    IServiceResolveEditorDocument --> IServiceInitialContentEditor
    IServiceInitialContentEditor --> ITemplateDefinitionsRepository
    IServiceInitialContentEditor --> EditorInitialContentResponseDto
    IServiceResolveEditorDocument --> EditorResolveDocumentResponseDto
```

- [CODE] CODE-TYPE: MiApp.DTOs.DTOs.GestorDocumental.Editor.EditorInitialContentResponseDto
- [CODE] CODE-TYPE: MiApp.DTOs.DTOs.GestorDocumental.Editor.EditorResolveDocumentResponseDto
- [CODE] CODE-TYPE: MiApp.Services.Service.GestorDocumental.Editor.IServiceInitialContentEditor
- [CODE] CODE-TYPE: MiApp.Services.Service.GestorDocumental.Editor.IServiceResolveEditorDocument
- [CODE] CODE-TYPE: MiApp.Repository.Repositorio.GestorDocumental.Editor.ITemplateDefinitionsRepository
- [EXTERNAL] BaseEmpresa
- [CONCEPT] ParejaPlantillaValida
