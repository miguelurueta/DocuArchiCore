# Repo Impact Plan Template

Use this template at the start of each Jira ticket (`SCRUM-500`) to decide exactly where to run `opsxj:new` and `opsxj:archive`.

## Ticket

- Jira key: `SCRUM-500`
- Summary: `Prompt 04 — API Workflow/Radicación y componentes comunes`
- Coordinator change: `openspec/changes/scrum-500-prompt-04-api-workflow-radicaci-n-y-comp/`

## Impact Matrix

| Repo | Impacta? | Tipo impacto | Motivo | `opsxj:new` | PR | `opsxj:archive` | Estado |
|---|---|---|---|---|---|---|---|
| DocuArchi.Api | yes | implementation_required | endpoint PATCH WF/RA y composicion modular propia | done | https://github.com/miguelurueta/DocuArchi.Api/pull/268 | pending | ci_pending |
| DocuArchiCore | yes | implementation_required | orquestador openspec central | pending | https://github.com/miguelurueta/DocuArchiCore/pull/792 | pending | waiting_dependencies |
| DocuArchiCore.Abstractions | no | no_code_change | solo consulta (sin cambios) | n/a | n/a | n/a | n_a |
| DocuArchiCore.Web | no | no_code_change | solo consulta (sin cambios) | n/a | n/a | n/a | n_a |
| MiApp.DTOs | yes | implementation_required | contrato nuevo de actualizacion de tipologia WF/RA | done | https://github.com/miguelurueta/MiApp.DTOs/pull/207 | pending | merged |
| MiApp.Services | yes | implementation_required | permisos, autorizacion y caso de uso de actualizacion | done | https://github.com/miguelurueta/MiApp.Services/pull/342 | pending | merged |
| MiApp.Repository | yes | implementation_required | lecturas y persistencia propias de actualizacion | done | https://github.com/miguelurueta/MiApp.Repository/pull/232 | pending | merged |
| MiApp.Models | yes | implementation_required | campos de perfiles y modelos propios de actualizacion | done | https://github.com/miguelurueta/MiApp.Models/pull/148 | pending | merged |

## Operating Rule

Run `opsxj:new SCRUM-500` only in rows with `Impacta? = yes`.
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
| DocuArchi.Api | development_dependency | merged_base | https://github.com/miguelurueta/DocuArchi.Api.git | c51c35f1150f73f97d57d55f43302f8b52701392 | n/a | merged | MERGED_BASELINE |
| MiApp.DTOs | development_dependency | merged_base | https://github.com/miguelurueta/MiApp.DTOs.git | 7db250c3b093b08c340d863a7a2db25ac60ec5f1 | n/a | merged | MERGED_BASELINE |
| MiApp.Models | development_dependency | merged_base | https://github.com/miguelurueta/MiApp.Models.git | ede0679275325b07ac94b05639323bfd1fb7166f | n/a | merged | MERGED_BASELINE |
| MiApp.Repository | development_dependency | merged_base | https://github.com/miguelurueta/MiApp.Repository.git | c67b7f15dbaaea4d948a38465c511a97ad83aa4f | n/a | merged | MERGED_BASELINE |
| MiApp.Services | development_dependency | merged_base | https://github.com/miguelurueta/MiApp.Services.git | a34517ad3b5513878ddd06713b5a597e8de62465 | n/a | merged | MERGED_BASELINE |
