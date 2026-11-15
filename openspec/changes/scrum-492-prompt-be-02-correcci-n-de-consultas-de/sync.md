# Repo Impact Plan Template

Use this template at the start of each Jira ticket (`SCRUM-492`) to decide exactly where to run `opsxj:new` and `opsxj:archive`.

## Ticket

- Jira key: `SCRUM-492`
- Summary: `Prompt BE-02 — Corrección de consultas de Consulta Previa`
- Coordinator change: `openspec/changes/scrum-492-prompt-be-02-correcci-n-de-consultas-de/`

## Impact Matrix

| Repo | Impacta? | Tipo impacto | Motivo | `opsxj:new` | PR | `opsxj:archive` | Estado |
|---|---|---|---|---|---|---|---|
| DocuArchi.Api | yes | implementation_required | frontera HTTP/composición de las lecturas afectadas | done | https://github.com/miguelurueta/DocuArchi.Api/pull/262 | pending | ci_pending |
| DocuArchiCore | yes | implementation_required | pruebas, E2E real, documentación y coordinación SCRUM-492 | pending | https://github.com/miguelurueta/DocuArchiCore/pull/776 | pending | waiting_dependencies |
| DocuArchiCore.Abstractions | no | no_code_change | solo consulta (sin cambios) | n/a | n/a | n/a | n_a |
| DocuArchiCore.Web | no | no_code_change | solo consulta (sin cambios) | n/a | n/a | n/a | n_a |
| MiApp.DTOs | yes | traceability_only | trazabilidad centralizada sin diff funcional | pending | n/a | pending | tracked |
| MiApp.Services | yes | implementation_required | adopción de resolución, dirección, proveedores y diagnóstico compatible | done | https://github.com/miguelurueta/MiApp.Services/pull/336 | pending | merged |
| MiApp.Repository | yes | implementation_required | query/COUNT, detalle, valores distintos y causa de lectura | done | https://github.com/miguelurueta/MiApp.Repository/pull/226 | pending | merged |
| MiApp.Models | yes | implementation_required | contexto documental interno aditivo en modelos ConsultaPrevia | done | https://github.com/miguelurueta/MiApp.Models/pull/143 | pending | merged |

## Operating Rule

Run `opsxj:new SCRUM-492` only in rows with `Impacta? = yes`.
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
