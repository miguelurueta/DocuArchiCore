# Repo Impact Plan Template

Use this template at the start of each Jira ticket (`SCRUM-496`) to decide exactly where to run `opsxj:new` and `opsxj:archive`.

## Ticket

- Jira key: `SCRUM-496`
- Summary: `Prompt BE-06 — Corrección de plantilla predeterminada por dirección`
- Coordinator change: `openspec/changes/scrum-496-prompt-be-06-correcci-n-de-plantilla-pre/`

## Impact Matrix

| Repo | Impacta? | Tipo impacto | Motivo | `opsxj:new` | PR | `opsxj:archive` | Estado |
|---|---|---|---|---|---|---|---|
| DocuArchi.Api | yes | implementation_required | implementacion publicada desde diff real | done | https://github.com/miguelurueta/DocuArchi.Api/pull/260 | pending | in_review |
| DocuArchiCore | yes | implementation_required | orquestador openspec central | pending | https://github.com/miguelurueta/DocuArchiCore/pull/771 | pending | implemented |
| DocuArchiCore.Abstractions | no | no_code_change | solo consulta (sin cambios) | n/a | n/a | n/a | n_a |
| DocuArchiCore.Web | no | no_code_change | solo consulta (sin cambios) | n/a | n/a | n/a | n_a |
| MiApp.DTOs | yes | traceability_only | trazabilidad centralizada sin diff funcional | pending | n/a | pending | tracked |
| MiApp.Services | yes | implementation_required | implementacion publicada desde diff real | done | https://github.com/miguelurueta/MiApp.Services/pull/334 | pending | merged |
| MiApp.Repository | yes | implementation_required | implementacion publicada desde diff real | done | https://github.com/miguelurueta/MiApp.Repository/pull/224 | pending | merged |
| MiApp.Models | yes | implementation_required | implementacion publicada desde diff real | done | https://github.com/miguelurueta/MiApp.Models/pull/141 | pending | merged |

## Operating Rule

Run `opsxj:new SCRUM-496` only in rows with `Impacta? = yes`.
Only repos marked `implementation_required` should open branch/commit/PR.
Repos marked `traceability_only` stay in `sync.md` without opening empty PRs.
Rows with `Impacta? = no` must stay as `n/a` to make scope explicit.

## Typical API Change Pattern

- `DocuArchi.Api`: usually yes
- `MiApp.Services`: usually yes
- `MiApp.Repository`: usually yes
- `MiApp.DTOs`: usually yes
- `MiApp.Models`: optional (only if model changes)
- `DocuArchiCore` / `DocuArchiCore.Web`: only if coordinator or UI is in scope


## Legibilidad en traspasos

- Incluir AGENTS.md y Docs/Architecture/Core/REGLA-LEGIBILIDAD-METODOS.md (LEG-01..08) en cada traspaso a repos hermanos; no se heredan automaticamente. Exigir nombres descriptivos en espanol, XML util, validacion del codigo y codeReadabilityReview vigente por miembro.

- Para documentacion aplicar Docs/Architecture/Core/REGLA-VALIDACION-DOCUMENTAL-LOCAL.md (DOC-01..08); el coordinador valida localmente las fuentes del alcance al cierre, sin tareas nuevas en CI.

## Dependency Resolution

Schema version: 1.0
Source: opsxj:orchestrate:new

| Repo | Purpose | Selection | Remote | SHA | PR | State | Reason |
| --- | --- | --- | --- | --- | --- | --- | --- |
| none | n/a | n/a | n/a | n/a | n/a | n/a | No declared dependencies |


## PR Composition Strategy

Strategy: multi_repo_compatible_sequence

Final integration PR: DocuArchiCore coordinator PR771

Full reconstruct policy: final_pr_only

PR Plan:

| Order | Repo | PR Type | Validation Mode | Depends On | Merge Gate |
|---|---|---|---|---|---|
| 1 | MiApp.Models | implementation | repo_build | none | Revision vigente y checks requeridos del PR |
| 2 | MiApp.Repository | implementation | repo_build | MiApp.Models | Models integrado; selector/transaccion y checks requeridos |
| 3 | MiApp.Services | consumer | repo_build | MiApp.Models, MiApp.Repository | Contratos internos integrados; consumidores y metadata validados |
| 4 | DocuArchi.Api | consumer | repo_build | MiApp.Services | Services integrado; contrato HTTP y errores Production compatibles |
| 5 | DocuArchiCore | final_integration | full_reconstruct | MiApp.Models, MiApp.Repository, MiApp.Services, DocuArchi.Api | Satelites integrados; reconstruccion final y revision vigente |

Los once pares HTTP mantienen transporte y rutas existentes; las dependencias son de compilacion/composicion entre proyectos. Se publica cada raiz habilitada por el flujo y se espera la integracion de sus dependencias antes de publicar sus consumidores. Esta declaracion no autoriza merge automatico ni acredita checks remotos aun no ejecutados. No se desactivan gates ni se usa ForceIncompleteTasks.

MiApp.DTOs conserva traceability_only y no abre PR vacio; Abstractions/Web sin cambio productivo. Evidencias de commits, pruebas reales y limites: architecture-review.json y Docs/Architecture/Radicacion/Core/SCRUM-496-correccion-plantilla-predeterminada/07-Cierre-Tecnico.md. Los videos no certifican despliegue ni todos los scripts y REAL-04 conserva la aceptacion expresa del calendario actual.
