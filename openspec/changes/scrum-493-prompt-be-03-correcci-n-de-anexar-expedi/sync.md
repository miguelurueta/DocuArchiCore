# Repo Impact Plan Template

Use this template at the start of each Jira ticket (`SCRUM-493`) to decide exactly where to run `opsxj:new` and `opsxj:archive`.

## Ticket

- Jira key: `SCRUM-493`
- Summary: `Prompt BE-03 — Corrección de anexar expediente y relacionar radicados`
- Coordinator change: `openspec/changes/scrum-493-prompt-be-03-correcci-n-de-anexar-expedi/`

## Impact Matrix

| Repo | Impacta? | Tipo impacto | Motivo | `opsxj:new` | PR | `opsxj:archive` | Estado |
|---|---|---|---|---|---|---|---|
| DocuArchi.Api | yes | implementation_required | frontera HTTP de acciones y composición modular | done | https://github.com/miguelurueta/DocuArchi.Api/pull/264 | pending | ci_pending |
| DocuArchiCore | yes | implementation_required | pruebas, E2E real, documentación y coordinación | pending | https://github.com/miguelurueta/DocuArchiCore/pull/779 | pending | waiting_dependencies |
| DocuArchiCore.Abstractions | no | no_code_change | solo consulta (sin cambios) | n/a | n/a | n/a | n_a |
| DocuArchiCore.Web | no | no_code_change | solo consulta (sin cambios) | n/a | n/a | n/a | n_a |
| MiApp.DTOs | yes | traceability_only | contratos existentes inspeccionados sin cambios públicos | pending | n/a | pending | tracked |
| MiApp.Services | yes | implementation_required | orquestación y diagnóstico compatible de acciones | done | https://github.com/miguelurueta/MiApp.Services/pull/338 | pending | merged |
| MiApp.Repository | yes | implementation_required | resolución y persistencia transaccional de acciones | done | https://github.com/miguelurueta/MiApp.Repository/pull/228 | pending | merged |
| MiApp.Models | yes | implementation_required | contexto interno aditivo de identidades de acción | done | https://github.com/miguelurueta/MiApp.Models/pull/145 | pending | merged |

## Operating Rule

Run `opsxj:new SCRUM-493` only in rows with `Impacta? = yes`.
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
