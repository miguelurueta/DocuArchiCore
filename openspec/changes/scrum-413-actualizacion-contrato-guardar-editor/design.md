## Context

- Jira: `SCRUM-413 - ACTUALIZACION-CONTRATO-GUARDAR-EDITOR`.
- Endpoints existentes: `GET /api/gestor-documental/editor/document/resolve` y `POST /api/gestor-documental/editor/document/full-save`.
- Flujo vigente: Controller -> Service -> Repository -> MySQL mediante Dapper.
- Transacción vigente: documento, contexto e imágenes comparten conexión y transacción en full-save.
- Referencias normativas: `openspec/context/OPSXJ_BACKEND_RULES.md`, `openspec/context/multi-repo-context.md` y `Docs/Architecture/Core/Skills/backend-architecture-review-skill-draft.md`.

## Verified Findings

- `EditorResolveDocumentResponseDto.TemplateDefinitionId` era `long` y no incluía `TemplateVersion`.
- `ServiceResolveEditorDocument` convertía plantilla ausente a `0` y descartaba `TemplateVersion` tanto para contenido inicial como existente.
- `FullSaveEditorDocumentController` sólo validaba `defaulalias`; no obtenía `usuarioid`.
- `ServiceFullSaveEditorDocument` copiaba `CreatedBy` y `UpdatedBy` del body.
- `GuardaEditorDocumentRepository` actualiza siempre `TemplateId` y `TemplateVersion`; por ello el service debe hidratar los valores existentes antes de actualizar.
- El repositorio existente por ID permite cargar auditoría y plantilla dentro de la misma transacción. No se requiere un repositorio ni modelo nuevo.
- La E2E real encontró que el SQL de escritura heredado referenciaba `DocumentId`, `TemplateId` y otros nombres PascalCase, mientras MySQL usa `document_id`, `template_id` y demás columnas `snake_case`; el error quedaba encapsulado como `GD_EDITOR_SAVE_FAILED`.
- La API configura `PropertyNamingPolicy = null`; por tanto, los DTO/modelos del ciclo del editor requieren nombres JSON explícitos para mantener el contrato camelCase sin modificar `meta` ni `errors`.

## Decisions

### Resolve contract

`TemplateDefinitionId`, `TemplateVersion` y `TemplateCode` son nullable. La pareja ID/versión debe ser ambos `null` o ambos positivos. En modo `existing` se usa exactamente lo persistido; en modo `initial` el ID se resuelve por el código seleccionado y la versión proviene del contenido inicial. Una pareja parcial produce `GD_EDITOR_TEMPLATE_RESOLUTION_INVALID`.

### Trusted identity

El controller valida por separado `defaulalias` y `usuarioid`. El primero se pasa como alias de base; el segundo, normalizado, es el actor. Los campos `CreatedBy`/`UpdatedBy` permanecen temporalmente en el DTO por compatibilidad JSON, están marcados obsoletos y no participan en la escritura.

### Update policy

Antes de actualizar, el service carga el documento y valida que el contexto activo de `contextCode + entityId` apunte al mismo `documentId`. Conserva el creador. Si el request omite la pareja de plantilla, conserva la persistida; si envía una pareja diferente, rechaza la operación porque SCRUM-413 no autoriza cambio de plantilla.

### Errors and observability

`EditorDocumentErrorCatalog` y `EditorDocumentErrorResponseFactory` generan respuestas sanitizadas con código funcional, mensaje seguro, `meta.Status`, `meta.RequestId` y versión de respuesta. El full-save registra únicamente requestId, actor, fase, IDs y código; nunca HTML, imágenes, JWT, SQL ni conexión.

## Real Flow

1. Controller valida claims y parámetros públicos.
2. Service abre conexión/transacción y resuelve el catálogo del contexto.
3. En update, carga documento y contexto activo; preserva creador/plantilla o rechaza incoherencias.
4. Guarda documento y exige `DocumentId > 0`.
5. Guarda contexto y sincroniza imágenes en la misma transacción.
6. Confirma y devuelve el documento releído por el repositorio.
7. `resolve` posterior consulta por `contextCode + entityId` y devuelve el mismo ID, plantilla, versión, HTML e imágenes.

## Rejected Alternatives

- Usar `defaulalias` como usuario: mezcla aislamiento con identidad.
- Asumir plantilla o versión `1`: fabrica metadatos.
- Agregar endpoints o repositorios paralelos: duplica la fuente de verdad.
- Usar `COALESCE` en SQL: ocultaría solicitudes contradictorias y no valida propiedad del contexto.

## Live E2E Result

El 2026-10-08 se ejecutó el ciclo completo contra la API local compilada y MySQL real: resolve inicial, creación, resolve existente, actualización sin reenviar plantilla y recarga final. Se verificaron commit, persistencia física, rollback ante imagen inexistente, auditoría desde claims, rechazo de cambios inválidos, autenticación y limpieza de la fixture. Resultado: 1 E2E aprobada y 7/7 casos QA aprobados.

## Risks

- La repetición de la integración real contra MySQL depende de secretos locales y de una respuesta de radicado libre; si no están disponibles, la prueba debe quedar explícitamente bloqueada, no simulada como exitosa.
- `CreatedBy`/`UpdatedBy` siguen visibles en el request durante la transición, pero son ignorados.

## PR Composition Strategy

Strategy: `multi_repo_compatible_sequence`

Topology template: `dto-service-api-core`

Final integration PR: `https://github.com/miguelurueta/DocuArchiCore/pull/663`

Full reconstruct policy: `final_pr_only`

PR Plan:

| Order | Repo | PR Type | Validation Mode | Depends On | Merge Gate |
|---|---|---|---|---|---|
| 1 | MiApp.DTOs | implementation | repo_build | none | DTO build and serialization contract pass |
| 2 | MiApp.Models | implementation | repo_build | none | Physical mappings build and live contract pass |
| 3 | MiApp.Repository | implementation | repo_build | MiApp.Models | Real create/update/rollback pass |
| 4 | MiApp.Services | implementation | repo_build | MiApp.DTOs | Service build and focal lifecycle tests pass |
| 5 | DocuArchi.Api | implementation | repo_build | MiApp.DTOs, MiApp.Services | Controller build and trusted-claim tests pass |
| 6 | DocuArchiCore | final_integration | full_reconstruct | all implementation repositories | Reconstructed solution, 26 focal tests, documentation contract, E2E evidence and OpenSpec validation pass |

`DocuArchiCore.Abstractions` and `DocuArchiCore.Web` have no functional diff in this change and must not receive empty PRs. Models and Repository became functional after the live E2E exposed physical-column incompatibilities.
