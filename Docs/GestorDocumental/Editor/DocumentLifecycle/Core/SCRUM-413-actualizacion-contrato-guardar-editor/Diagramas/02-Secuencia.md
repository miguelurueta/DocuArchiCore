# Secuencia resolve y full-save

Convención: `[CODE]` identifica clases/interfaces reales; `[EXTERNAL]` actores o infraestructura; `[CONCEPT]` condiciones y límites transaccionales. Los nombres de mensajes corresponden a métodos implementados.

```mermaid
sequenceDiagram
    actor FE as [EXTERNAL] FrontendEditor
    participant RC as [CODE] ResolveController
    participant RS as [CODE] ResolveService
    participant IC as [CODE] InitialContentService
    participant FC as [CODE] FullSaveController
    participant FS as [CODE] FullSaveService
    participant RP as [CODE] Repositories
    participant DB as [EXTERNAL] BaseEmpresa

    FE->>RC: Resolve(contextCode:string, entityId:long, idTareaWf:long, templateDefinitionId:long?, templateCode:string?, prefer:string?, cancellationToken:CancellationToken)
    RC->>RS: ResolveAsync(idTareaWf:long, contextCode:string, entityId:long, templateDefinitionId:long?, templateCode:string?, prefer:string?, defaultDbAlias:string, requestId:string?, cancellationToken:CancellationToken)
    RS->>RP: CountActiveByContextAsync(contextDefinitionId:long, entityId:long, defaultDbAlias:string, conn:IDbConnection?, trans:IDbTransaction?)
    alt count mayor que uno
        RS-->>RC: GD_EDITOR_MULTIPLE_DOCUMENTS
    else documento existente
        RS->>RP: SolicitaEditorDocumentByContextAsync(contextCode:string, entityId:long, defaultDbAlias:string)
        RS-->>RC: mode existing con documentId plantilla version html imagenes
    else contenido inicial
        RS->>IC: GetInitialContentAsync(idTareaWf, contextCode, entityId, alias, templateDefinitionId, templateCode)
        IC->>RP: Selecciona definición y versión e hidrata HTML
        IC-->>RS: TemplateDefinitionId y TemplateVersion de la misma selección
        RS-->>RC: mode initial sin segunda resolución por código
    end
    RC-->>FE: AppResponses resolve

    FE->>FC: FullSave(request:FullSaveEditorDocumentRequestDto, cancellationToken:CancellationToken)
    FC->>FS: FullSaveAsync(request, defaultDbAlias:string, actor:string, requestId:string?, cancellationToken:CancellationToken)
    FS->>DB: BeginTransaction
    alt documentId positivo
        FS->>RP: SolicitaByIdAsync(documentId:long, defaultDbAlias:string, conn:IDbConnection?, trans:IDbTransaction?)
        FS->>RP: TryGetActiveByEntityAsync(contextDefinitionId:long, entityId:long, defaultDbAlias:string, conn:IDbConnection?, trans:IDbTransaction?)
        alt documento no pertenece al contexto
            FS->>DB: Rollback
            FS-->>FC: GD_EDITOR_DOCUMENT_CONTEXT_MISMATCH
        end
    end
    FS->>RP: GuardaEditorDocumentAsync(request:GuardaEditorDocumentRequestDto, defaultDbAlias:string, conn:IDbConnection?, trans:IDbTransaction?)
    FS->>RP: GuardaEditorDocumentContextAsync(documentId, contextDefinitionId, entityId, actor, alias, conn, trans)
    FS->>RP: SincronizaAsync(documentId, imageUids, alias, conn, trans)
    alt alguna operacion falla
        FS->>DB: Rollback
        FS-->>FC: AppResponses error seguro
    else todas tienen exito
        FS->>DB: Commit
        FS-->>FC: AppResponses con documentId positivo
    end
    FC-->>FE: Respuesta HTTP
```

<!-- CODE-REF: DocuArchi.Api.Controllers.GestorDocumental.Editor.ResolveEditorDocumentController.Resolve(System.String,System.Int64,System.Int64,System.Int64?,System.String?,System.String?,System.Threading.CancellationToken) : System.Threading.Tasks.Task<Microsoft.AspNetCore.Mvc.ActionResult<MiApp.DTOs.DTOs.Utilidades.AppResponses<MiApp.DTOs.DTOs.GestorDocumental.Editor.EditorResolveDocumentResponseDto?>>> -->
<!-- CODE-REF: MiApp.Services.Service.GestorDocumental.Editor.IServiceResolveEditorDocument.ResolveAsync(System.Int64,System.String,System.Int64,System.Int64?,System.String?,System.String?,System.String,System.String?,System.Threading.CancellationToken) : System.Threading.Tasks.Task<MiApp.DTOs.DTOs.Utilidades.AppResponses<MiApp.DTOs.DTOs.GestorDocumental.Editor.EditorResolveDocumentResponseDto?>> -->
<!-- CODE-REF: DocuArchi.Api.Controllers.GestorDocumental.Editor.FullSaveEditorDocumentController.FullSave(MiApp.DTOs.DTOs.GestorDocumental.Editor.FullSaveEditorDocumentRequestDto,System.Threading.CancellationToken) : System.Threading.Tasks.Task<Microsoft.AspNetCore.Mvc.ActionResult<MiApp.DTOs.DTOs.Utilidades.AppResponses<MiApp.Models.Models.GestorDocumental.Editor.RaEditorDocument?>>> -->
<!-- CODE-REF: MiApp.Services.Service.GestorDocumental.Editor.IServiceFullSaveEditorDocument.FullSaveAsync(MiApp.DTOs.DTOs.GestorDocumental.Editor.FullSaveEditorDocumentRequestDto,System.String,System.String,System.String?,System.Threading.CancellationToken) : System.Threading.Tasks.Task<MiApp.DTOs.DTOs.Utilidades.AppResponses<MiApp.Models.Models.GestorDocumental.Editor.RaEditorDocument?>> -->
