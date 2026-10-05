# SCRUM-411 — Cambios técnicos enterprise

| Repo | Ubicacion | Pieza | Funcion/Responsabilidad | Entradas Principales | Salida | Alcance |
|---|---|---|---|---|---|---|
| MiApp.Repository | `Repositorio/GestorDocumental/Editor` | `SolicitaEditorImageContentRepository` | QueryOptions focal, activo y duplicados | UID + alias | resultado repository | nuevo |
| MiApp.Services | `Service/GestorDocumental/Editor` | `ServiceSolicitaEditorImageContent` | reglas, MIME y resultado tipado | UID + alias + cancelación | resultado service | nuevo |
| MiApp.Services | `Service/GestorDocumental/Editor` | `EditorImageContentErrors` | catálogo, factory y sanitización | code + requestId | AppResponses error | nuevo |
| DocuArchi.Api | `Controllers/GestorDocumental/Editor` | `SolicitaEditorImageContentController` | GET binario, headers y ETag/304 | route + JWT | HTTP | nuevo |
| DocuArchi.Api | `Infrastructure/DependencyInjection` | `GestorDocumentalServiceCollectionExtensions` | registros scoped únicos | IServiceCollection | IServiceCollection | ampliación focal |
| DocuArchiCore | `tests` y `Docs` | SCRUM-411 | contrato, regresión y evidencia | implementación | validación | nuevo |

## Controller

Sólo frontera HTTP: claim, delegación, headers, resultado y log. Sin SQL ni reglas de persistencia.

## Service

Normaliza GUID, valida storage/contenido/MIME/tamaño y traduce el resultado repository a estados de dominio.

## Repository

Usa `DapperCrudEngine + QueryOptions`, alias confiable, columnas explícitas, `NullFilters` y `Limit=2`.

## DTO

No se agrega DTO de éxito: el contrato es binario. Los errores reutilizan `AppResponses<object?>`; el modelo persistente existente ya contiene todos los campos.

## DI

Se registra una vez en la extensión modular existente. `Program.cs` conserva únicamente `AddGestorDocumental(builder.Configuration)` para este módulo.
