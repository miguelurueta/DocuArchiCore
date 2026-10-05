# Secuencia real del endpoint

## Convención

- `[CODE]`: clase/interfaz y firma verificadas contra assemblies compilados.
- `[EXTERNAL]`: actor, middleware o base fuera del código focal.
- `[CONCEPT]`: no se usa como participante ejecutable en esta secuencia.

```mermaid
sequenceDiagram
    actor UA as [EXTERNAL] UsuarioAutenticado
    participant FE as [EXTERNAL] FrontendAxios
    participant JWT as [EXTERNAL] JwtBearerMiddleware
    participant C as [CODE] SolicitaEditorImageContentController
    participant CV as [CODE] IClaimValidationService
    participant S as [CODE] IServiceSolicitaEditorImageContent
    participant R as [CODE] ISolicitaEditorImageContentRepository
    participant E as [CODE] IDapperCrudEngine
    participant DB as [EXTERNAL] BaseEmpresa

    UA->>FE: solicita imageUid
    FE->>JWT: GET /api/gestor-documental/editor/images/{imageUid}/content
    alt JWT ausente, inválido o expirado
        JWT-->>FE: 401 sin ejecutar GetContent
    else JWT válido
        JWT->>C: GetContent(string imageUid, CancellationToken cancellationToken)
        C->>CV: ValidateClaim<string>(string claimName = "defaulalias")
        alt claim ausente o vacío
            C-->>FE: 400 AppResponses<object?> / GD_EDITOR_IMAGE_CLAIM_INVALID
        else claim válido
            C->>S: GetAsync(string? imageUid, string? defaultDbAlias, CancellationToken cancellationToken)
            alt UID inválido
                S-->>C: EditorImageContentResult / ValidationError
            else UID válido
                S->>R: GetActiveByUidAsync(string imageUid, string defaultDbAlias, CancellationToken cancellationToken)
                R->>E: GetAllAsync<RaEditorDocumentImage>(QueryOptions options)
                E->>DB: SELECT snake_case AS propiedades, image_uid parametrizado y deleted_at IS NULL, LIMIT 2
                DB-->>E: QueryResult<RaEditorDocumentImage>
                E-->>R: QueryResult<RaEditorDocumentImage>
                alt cero filas
                    R-->>S: EditorImageContentRepositoryResult / NotFound
                else dos filas
                    R-->>S: EditorImageContentRepositoryResult / Duplicate
                else fallo engine o excepción
                    R-->>S: EditorImageContentRepositoryResult / InfrastructureError
                else una fila
                    R-->>S: EditorImageContentRepositoryResult / Success
                end
                S-->>C: EditorImageContentResult / Success, NotFound, UnsupportedStorage, IntegrityError o InfrastructureError
            end
            alt resultado Success e If-None-Match coincide
                C-->>FE: 304 sin cuerpo
            else resultado Success y ETag distinto
                C-->>FE: 200 FileContentResult bytes + MIME + longitud real
            else resultado de error
                C-->>FE: 400, 404, 409 o 500 con AppResponses<object?>
            end
        end
    end
```

%% CODE-REF: DocuArchi.Api.Controllers.GestorDocumental.Editor.SolicitaEditorImageContentController.GetContent(System.String,System.Threading.CancellationToken) : System.Threading.Tasks.Task<Microsoft.AspNetCore.Mvc.IActionResult>
%% CODE-REF: MiApp.Services.Service.Seguridad.Autorizacion.CurrentClaim.IClaimValidationService.ValidateClaim(System.String) : MiApp.Services.Service.Seguridad.Autorizacion.CurrentClaim.ClaimValidationResult<T>
%% CODE-REF: MiApp.Services.Service.GestorDocumental.Editor.IServiceSolicitaEditorImageContent.GetAsync(System.String?,System.String?,System.Threading.CancellationToken) : System.Threading.Tasks.Task<MiApp.Services.Service.GestorDocumental.Editor.EditorImageContentResult>
%% CODE-REF: MiApp.Repository.Repositorio.GestorDocumental.Editor.ISolicitaEditorImageContentRepository.GetActiveByUidAsync(System.String,System.String,System.Threading.CancellationToken) : System.Threading.Tasks.Task<MiApp.Repository.Repositorio.GestorDocumental.Editor.EditorImageContentRepositoryResult>
%% CODE-REF: MiApp.Repository.DataAccess.IDapperCrudEngine.GetAllAsync(MiApp.Repository.DataAccess.QueryOptions) : System.Threading.Tasks.Task<MiApp.Repository.DataAccess.QueryResult<T>>

## Flujos alternativos implementados

La autenticación `401` pertenece al middleware. El controller produce `400` por claim; el service produce estados para UID, ausencia, storage, integridad e infraestructura; el `304` sólo se evalúa después de un `Success` completamente validado.
