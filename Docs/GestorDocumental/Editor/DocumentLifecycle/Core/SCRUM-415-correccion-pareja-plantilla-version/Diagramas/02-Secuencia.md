# Secuencia resolve initial

Convención: `[CODE]` clase/interfaz y firma compilada; `[EXTERNAL]` actor o sistema fuera del código revisado; `[CONCEPT]` decisión.

```mermaid
sequenceDiagram
    actor FE as [EXTERNAL] FrontendEditor
    participant RC as [CODE] ResolveEditorDocumentController
    participant RS as [CODE] IServiceResolveEditorDocument
    participant IS as [CODE] IServiceInitialContentEditor
    participant TR as [CODE] ITemplateDefinitionsRepository
    participant DB as [EXTERNAL] BaseEmpresa

    %% CODE-REF: DocuArchi.Api.Controllers.GestorDocumental.Editor.ResolveEditorDocumentController.Resolve(System.String,System.Int64,System.Int64,System.Int64?,System.String?,System.String?,System.Threading.CancellationToken) : System.Threading.Tasks.Task<Microsoft.AspNetCore.Mvc.ActionResult<MiApp.DTOs.DTOs.Utilidades.AppResponses<MiApp.DTOs.DTOs.GestorDocumental.Editor.EditorResolveDocumentResponseDto?>>>
    FE->>RC: Resolve(contextCode, entityId, idTareaWf, templateDefinitionId, templateCode, prefer, cancellationToken)
    %% CODE-REF: MiApp.Services.Service.GestorDocumental.Editor.IServiceResolveEditorDocument.ResolveAsync(System.Int64,System.String,System.Int64,System.Int64?,System.String?,System.String?,System.String,System.String?,System.Threading.CancellationToken) : System.Threading.Tasks.Task<MiApp.DTOs.DTOs.Utilidades.AppResponses<MiApp.DTOs.DTOs.GestorDocumental.Editor.EditorResolveDocumentResponseDto?>>
    RC->>RS: ResolveAsync(idTareaWf, contextCode, entityId, templateDefinitionId, templateCode, prefer, alias, requestId, cancellationToken)
    alt request o claim inválido
        RS-->>RC: AppResponses error 400 o 401
    else documento inicial
        %% CODE-REF: MiApp.Services.Service.GestorDocumental.Editor.IServiceInitialContentEditor.GetInitialContentAsync(System.Int64,System.String,System.Int64,System.String,System.Int64?,System.String?) : System.Threading.Tasks.Task<MiApp.DTOs.DTOs.Utilidades.AppResponses<MiApp.DTOs.DTOs.GestorDocumental.Editor.EditorInitialContentResponseDto?>>
        RS->>IS: GetInitialContentAsync(idTareaWf, contextCode, entityId, alias, templateDefinitionId, templateCode)
        %% CODE-REF: MiApp.Repository.Repositorio.GestorDocumental.Editor.ITemplateDefinitionsRepository.GetDefinitionByIdAsync(System.Int64,System.String,System.Data.IDbConnection?,System.Data.IDbTransaction?) : System.Threading.Tasks.Task<MiApp.DTOs.DTOs.Utilidades.AppResponses<MiApp.DTOs.DTOs.GestorDocumental.Editor.TemplateDefinitionDto?>>
        IS->>TR: GetDefinitionByIdAsync(templateDefinitionId, alias, conn, trans)
        TR->>DB: consulta definición
        DB-->>TR: definición
        %% CODE-REF: MiApp.Repository.Repositorio.GestorDocumental.Editor.ITemplateDefinitionsRepository.GetVersionsByDefinitionIdAsync(System.Int64,System.String,System.Data.IDbConnection?,System.Data.IDbTransaction?) : System.Threading.Tasks.Task<MiApp.DTOs.DTOs.Utilidades.AppResponses<System.Collections.Generic.IReadOnlyCollection<MiApp.DTOs.DTOs.GestorDocumental.Editor.TemplateVersionDto>>>
        IS->>TR: GetVersionsByDefinitionIdAsync(templateDefinitionId, alias, conn, trans)
        TR-->>IS: versiones
        IS-->>RS: EditorInitialContentResponseDto con ID, versión y HTML de una selección
        alt pareja positiva y código presente
            RS-->>RC: AppResponses success mode initial
            RC-->>FE: HTTP 200
        else pareja inválida
            RS-->>RC: GD_EDITOR_TEMPLATE_RESOLUTION_INVALID
            RC-->>FE: HTTP 409
        end
    end
```

En la rama initial no existe una segunda llamada de RS a `GetDefinitionByCodeAsync`.
