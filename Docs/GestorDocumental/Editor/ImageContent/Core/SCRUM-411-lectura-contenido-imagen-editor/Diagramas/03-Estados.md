# Estados implementados

## Convención

- `[CODE]`: enums de resultado compilados y resolubles.
- `[EXTERNAL]`: respuesta observada por `FrontendAxios`.
- `[CONCEPT]`: `CacheCondicional`, decisión HTTP posterior al estado `Success`.

```mermaid
stateDiagram-v2
    [*] --> ValidationError: [CODE] UID o alias inválido
    [*] --> RepositoryQuery: [CODE] UID y alias válidos
    RepositoryQuery --> NotFound: [CODE] cero filas
    RepositoryQuery --> IntegrityError: [CODE] Duplicate
    RepositoryQuery --> InfrastructureError: [CODE] fallo engine o excepción
    RepositoryQuery --> RowValidation: [CODE] Success con una fila
    RowValidation --> NotFound: [CODE] DeletedAt no nulo
    RowValidation --> UnsupportedStorage: [CODE] StorageTypeCode distinto de db
    RowValidation --> IntegrityError: [CODE] bytes vacíos o MIME no permitido
    RowValidation --> Success: [CODE] db + bytes + MIME permitido
    Success --> CacheCondicional: [CONCEPT] CacheCondicional
    CacheCondicional --> Http304: [EXTERNAL] FrontendAxios / If-None-Match coincide
    CacheCondicional --> Http200: [EXTERNAL] FrontendAxios / ETag distinto
    ValidationError --> Http400: [EXTERNAL] FrontendAxios
    NotFound --> Http404: [EXTERNAL] FrontendAxios
    UnsupportedStorage --> Http409: [EXTERNAL] FrontendAxios
    IntegrityError --> Http500: [EXTERNAL] FrontendAxios
    InfrastructureError --> Http500: [EXTERNAL] FrontendAxios
```

%% CODE-TYPE: MiApp.Services.Service.GestorDocumental.Editor.EditorImageContentStatus
%% CODE-TYPE: MiApp.Repository.Repositorio.GestorDocumental.Editor.EditorImageContentRepositoryStatus

## Correspondencia

Los estados anteriores existen en `EditorImageContentStatus` y `EditorImageContentRepositoryStatus`. `Http200`, `Http304`, `Http400`, `Http404`, `Http409` y `Http500` representan resultados HTTP, no enums adicionales.
