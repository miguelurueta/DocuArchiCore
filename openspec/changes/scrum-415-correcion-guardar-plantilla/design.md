## Context

SCRUM-415 es un FIX multi-repo sobre los endpoints existentes:

- `GET /api/gestor-documental/editor/document/resolve`
- `POST /api/gestor-documental/editor/document/full-save`

La inspección de `origin/main` confirmó que SCRUM-413 ya incorporó `TemplateDefinitionId` anulable y `TemplateVersion` al DTO público, conserva la pareja persistida en modo `existing`, produce 409 ante metadata persistida incoherente y rechaza en `full-save` parejas parciales/no positivas antes de abrir conexión. La brecha vigente está en modo `initial`: `EditorInitialContentResponseDto` devuelve `TemplateCode` y `TemplateVersion`, pero no el ID seleccionado; por ello `ServiceResolveEditorDocument.ResolveAsync` vuelve a consultar la definición por código.

Referencias: `openspec/context/multi-repo-context.md`, `openspec/context/OPSXJ_BACKEND_RULES.md` y `Docs/Architecture/Core/Skills/backend-architecture-review-skill-draft.md`.

## Decisions

### D-01 — Una selección es la única fuente de identidad de plantilla

`ServiceInitialContentEditor.GetInitialContentAsync` devolverá `TemplateDefinitionId` y `TemplateVersion` de la definición y versión que usó para hidratar `HtmlInicial`. `ServiceResolveEditorDocument.ResolveAsync` proyectará esos valores directamente y no volverá a resolver la definición por `TemplateCode`.

### D-02 — La invariante se valida en Services

Una respuesta exitosa sólo puede contener ambos valores nulos o ambos positivos. La capa HTTP conserva rutas, autorización y `AppResponses<T>`; no incorpora reglas de plantilla. `full-save` conserva su validación previa a conexión.

### D-03 — Cambio mínimo por repositorio

- `MiApp.DTOs`: modifica únicamente `EditorInitialContentResponseDto`.
- `MiApp.Services`: modifica únicamente los dos servicios del flujo inicial/resolve.
- `DocuArchiCore`: agrega/actualiza pruebas, documentación y evidencia.
- `DocuArchi.Api`, `MiApp.Repository` y `MiApp.Models`: sin cambio de producto porque sus responsabilidades ya satisfacen el contrato.

### D-04 — Compatibilidad aditiva

El nuevo campo del DTO interno es aditivo. No cambian nombres JSON públicos, rutas, claims, DI, tablas, consultas ni firmas HTTP. `templateId` continúa siendo el nombre del request de `full-save`.

### D-05 — Datos reales sólo se auditan

La consulta de anomalías sobre `ra_editor_documents` es de sólo lectura. Si no hay conexión autorizada, se documentará la consulta preparada y la auditoría quedará pendiente, sin afirmar resultados.

### D-06 — Publicación compatible y ordenada

Estrategia `multi_repo_compatible_sequence`, topología `dto-service-api-core`: primero DTO, luego Services dependiente del DTO y finalmente Core con pruebas/documentación. API, Repository y Models quedan como `traceability_only`.

## Confirmed Flow

1. `ServiceInitialContentEditor.GetInitialContentAsync(...)` selecciona una definición.
2. Consulta las versiones de esa definición y selecciona `chosen`.
3. Hidrata el HTML.
4. Devuelve `TemplateDefinitionId = defRes.data.TemplateDefinitionId` y `TemplateVersion = chosen.VersionNumber`.
5. `ServiceResolveEditorDocument.ResolveAsync(...)` valida la pareja y la copia al DTO público.
6. El frontend conserva la pareja y la envía como `templateId`/`templateVersion` a `full-save`.
7. `ServiceFullSaveEditorDocument.FullSaveAsync(...)` rechaza parejas inválidas antes de `GetOpenConnectionAsync`.

## Risks

- Consumidores .NET que construyen `EditorInitialContentResponseDto` deberán inicializar el nuevo campo en pruebas o dobles cuando esperen éxito.
- Datos históricos incoherentes seguirán retornando conflicto; este ticket no los repara.
- La E2E real depende de API, JWT, alias y datos autorizados.

## Out of Scope

Autenticación, auditoría, imágenes, permisos, cambio de plantilla durante actualización, nuevas rutas, nuevas tablas, migraciones y corrección masiva de datos.

## PR Composition Strategy

Strategy: multi_repo_compatible_sequence

Topology template: dto-service-api-core

Allowed topology templates:
- none
- dto-service-api-core

Allowed values:
- docs_only
- single_repo
- multi_repo_independent
- multi_repo_compatible_sequence
- multi_repo_breaking_sequence

Final integration PR: https://github.com/miguelurueta/DocuArchiCore/pull/673

Full reconstruct policy: final_pr_only

PR Plan:

| Order | Repo | PR Type | Validation Mode | Depends On | Merge Gate |
|---|---|---|---|---|---|
| 1 | MiApp.DTOs | implementation | repo_build | none | build + contrato interno |
| 2 | MiApp.Services | implementation | repo_build | MiApp.DTOs | build + pruebas de selección/resolución |
| 3 | DocuArchiCore | final_integration | full_reconstruct | MiApp.DTOs, MiApp.Services | OpenSpec strict + 41 pruebas focales + E2E real + docs-review |

`DocuArchi.Api`, `MiApp.Repository` y `MiApp.Models` son trazabilidad sin PR vacío.
