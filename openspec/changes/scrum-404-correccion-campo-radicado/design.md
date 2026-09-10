## Context

SCRUM-404 corrige exclusivamente el contrato y la implementación backend del contexto documental. La evidencia real mostró que `detalle_gabienete.CAMPO_RADICADO=1` describe un índice funcional (`NUMERORADICA` o `RECIBOCAJA`), pero no determina la relación entre documentos y radicados. Esa relación usa `ENLASE`.

El cambio aplica `openspec/context/OPSXJ_BACKEND_RULES.md` y `openspec/context/multi-repo-context.md`. No incluye aplicaciones de interfaz de usuario.

## Goals / Non-Goals

**Goals:**

- Mantener separados `resolutionSource`, `sourceModule` y `campoRadicado`.
- Establecer `ENLASE` como política canónica de relación documental.
- Validar metadata confiable antes de devolver un contexto listo.
- Revalidar en servidor el POST de listado y conservar CONSULTA en sólo lectura.
- Probar el flujo API GET→POST con datos reales.

**Non-Goals:**

- Cambios en aplicaciones de interfaz de usuario.
- Crear un provider CONSULTA.
- Migrar datos o alterar masivamente `CAMPO_RADICADO`.
- Introducir fallback entre columnas o ampliar allowlists.
- Reescribir el OpenSpec archivado de SCRUM-392.

## Decisions

### D-01 — Separación semántica

`resolutionSource=RADICACION|WORKFLOW` selecciona exactamente un resolver. `sourceModule=CONSULTA` identifica el consumidor y su política de sólo lectura. `campoRadicado=ENLASE` identifica la relación documental. Ninguno se infiere de otro.

### D-02 — ENLASE como política backend

`ENLASE` se define una sola vez en Models mediante un nombre semántico. `NUMERORADICA`, `RECIBOCAJA` y `RADICADO` pueden seguir siendo índices funcionales, pero no son campos alternativos para listar documentos relacionados.

### D-03 — Validación fail-closed

Repository verifica en metadata confiable que el gabinete resuelto contenga `ENLASE`, con comparación sin distinción de mayúsculas. Si falta o la metadata es ambigua, devuelve configuración inválida; no prueba otras columnas.

### D-04 — Responsabilidades por capa

- Models posee constantes y validadores puros de política.
- Repository resuelve Radicación/Workflow y consulta metadata mediante `DapperCrudEngine`/`QueryOptions`.
- Services orquesta resolvers, deduplica candidatos, aplica política y traduce estados conocidos.
- API conserva autenticación, claims, envelope y mapeo HTTP.
- Core contiene pruebas, E2E y documentación coordinadora.

### D-05 — El POST es otra frontera de seguridad

El listado requiere `Radicado`, `ResolutionSource=RADICACION|WORKFLOW`, `SourceModule=CONSULTA` y `DocumentRelationScope=documentsOnly`. Para Radicación acepta `Tipo`; para Workflow exige `IdRutaWorkflow` e `IdTareaWorkflow` y obtiene `defaulaliaswf` del claim autenticado. Reutiliza el servicio canónico de contexto sin fallback y resuelve internamente `NombreGabinete` y `CampoRadicado=ENLASE`; cualquier valor legacy recibido se ignora y sobrescribe.

### D-06 — Compatibilidad e historia

Se preservan rutas, envelope y DTOs. Los fallos esperados mantienen códigos catalogados y `requestId`. El histórico SCRUM-392 permanece inmutable; SCRUM-404 contiene la corrección vigente.

### D-07 — Integración multirrepositorio

Secuencia compatible: Models → DTOs → Repository → Services → API → Core. Antes de publicar se fijan SHAs compatibles y se ejecuta reconstrucción backend completa.

## PR Composition Strategy

Strategy: multi_repo_compatible_sequence

Allowed values:
- docs_only
- single_repo
- multi_repo_independent
- multi_repo_compatible_sequence
- multi_repo_breaking_sequence

Final integration PR: https://github.com/miguelurueta/DocuArchiCore/pull/584

DocuArchiCore se integra después de MiApp.Models, MiApp.DTOs, MiApp.Repository, MiApp.Services y DocuArchi.Api.

Full reconstruct policy: final_pr_only

PR Plan:

| Order | Repo | PR Type | Validation Mode | Depends On | Merge Gate |
|---|---|---|---|---|---|
| 1 | MiApp.Models | implementation | repo_build | none | build + policy tests |
| 2 | MiApp.DTOs | implementation | repo_build | none | build + contract compatibility |
| 3 | MiApp.Repository | implementation | repo_build | MiApp.Models, MiApp.DTOs | build + repository tests |
| 4 | MiApp.Services | implementation | repo_build | MiApp.Models, MiApp.DTOs, MiApp.Repository | build + service/security tests |
| 5 | DocuArchi.Api | implementation | repo_build | MiApp.DTOs, MiApp.Services | build + controller/contract tests |
| 6 | DocuArchiCore | final_integration | full_reconstruct | MiApp.Models, MiApp.DTOs, MiApp.Repository, MiApp.Services, DocuArchi.Api | OpenSpec strict + focal tests + live API E2E + full reconstruct |

## Risks / Trade-offs

- Un gabinete sin metadata `ENLASE` fallará cerrado con `GD_DOCUMENT_CONTEXT_CONFIGURATION_INVALID`; es intencional.
- El cambio de interfaz interna del repositorio requiere integrar Models, Repository y Services como conjunto compatible.
- Los campos legacy del DTO se mantienen opcionales durante compatibilidad, pero el servicio ignora y sobrescribe sus valores.
- Omitir `ResolutionSource` en el contrato público produce 400 para evitar resolver desde el subsistema equivocado.

## Verification

- OpenSpec strict.
- Pruebas focales de política, resolver, deduplicación, contrato, seguridad y DI.
- Build multirrepositorio backend.
- E2E live GET contexto → POST listado para `2500496700021`.
- Registro del resultado real para `2600496700085`.
