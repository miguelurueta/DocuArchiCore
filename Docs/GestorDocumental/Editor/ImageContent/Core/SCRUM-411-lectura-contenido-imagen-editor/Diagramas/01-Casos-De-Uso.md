# Casos de uso implementados

## Convención

- `[CODE]`: símbolo compilado; debe resolverse mediante `diagram-contract.json`.
- `[EXTERNAL]`: actor o sistema fuera de los assemblies revisados; se declara explícitamente y no se resuelve contra código.
- `[CONCEPT]`: resultado o agrupación explicativa, no una clase.

```mermaid
flowchart LR
    UA["[EXTERNAL] UsuarioAutenticado"] -->|solicita imagen| FE["[EXTERNAL] FrontendAxios"]
    FE -->|GET imageUid/content + Bearer| JWT["[EXTERNAL] JwtBearerMiddleware"]
    JWT -->|request autenticado| C["[CODE] SolicitaEditorImageContentController"]
    C -->|ValidateClaim defaulalias| S["[CODE] ServiceSolicitaEditorImageContent"]
    S -->|GetActiveByUidAsync| R["[CODE] SolicitaEditorImageContentRepository"]
    R -->|GetAllAsync QueryOptions| DB[("[EXTERNAL] BaseEmpresa")]
    DB -->|0..2 filas o fallo| R
    R -->|resultado tipado| S
    S -->|Success| BIN["[CONCEPT] RespuestaBinaria"]
    S -->|Error tipado| ERR["[CONCEPT] RespuestaErrorSegura"]
    BIN -->|ETag distinto: 200 bytes| FE
    BIN -->|ETag igual: 304| CACHE["[CONCEPT] CacheCondicional"]
    ERR -->|400 404 409 500| FE
```

%% CODE-TYPE: DocuArchi.Api.Controllers.GestorDocumental.Editor.SolicitaEditorImageContentController
%% CODE-TYPE: MiApp.Services.Service.GestorDocumental.Editor.ServiceSolicitaEditorImageContent
%% CODE-TYPE: MiApp.Repository.Repositorio.GestorDocumental.Editor.SolicitaEditorImageContentRepository

## Trazabilidad

| Símbolo | Repositorio y archivo |
|---|---|
| Controller | `DocuArchi.Api/Controllers/GestorDocumental/Editor/SolicitaEditorImageContentController.cs` |
| Service | `MiApp.Services/Service/GestorDocumental/Editor/ServiceSolicitaEditorImageContent.cs` |
| Repository | `MiApp.Repository/Repositorio/GestorDocumental/Editor/SolicitaEditorImageContentRepository.cs` |
| Base empresarial | Acceso externo seleccionado por `QueryOptions.DefaultAlias`; no es una clase del cambio |
