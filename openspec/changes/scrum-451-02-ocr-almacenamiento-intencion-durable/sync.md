# Repo Impact Plan Template

Use this template at the start of each Jira ticket (`SCRUM-451`) to decide exactly where to run `opsxj:new` and `opsxj:archive`.

## Ticket

- Jira key: `SCRUM-451`
- Summary: `02 - OCR almacenamiento: intencion durable y confirmacion fisica`
- Coordinator change: `openspec/changes/scrum-451-02-ocr-almacenamiento-intencion-durable/`

## Impact Matrix

| Repo | Impacta? | Tipo impacto | Motivo | `opsxj:new` | PR | `opsxj:archive` | Estado |
|---|---|---|---|---|---|---|---|
| DocuArchi.Api | yes | implementation_required | DI modular y reconciliacion en hosted existente; implementacion fijada en commit propio | branch_created | pending | pending | implementing |
| DocuArchiCore | yes | implementation_required | orquestacion, pruebas y documentacion SCRUM-451; 29 de 30 tareas verificadas | created | https://github.com/miguelurueta/DocuArchiCore/pull/748 | pending | implementing |
| DocuArchiCore.Abstractions | no | no_code_change | solo consulta (sin cambios) | n/a | n/a | n/a | n_a |
| DocuArchiCore.Web | no | no_code_change | solo consulta (sin cambios) | n/a | n/a | n/a | n_a |
| MiApp.DTOs | yes | traceability_only | trazabilidad centralizada sin diff funcional | pending | n/a | pending | tracked |
| MiApp.Services | yes | implementation_required | admision, confirmacion, reconciliacion y guardia OCR; hooks PDF/borrado y matriz de editor verificados | branch_created | pending | pending | implementing |
| MiApp.Repository | yes | implementation_required | transaccion externa, cursor, cancelacion atomica y vinculo de version; commit propio | branch_created | pending | pending | implementing |
| MiApp.Models | yes | implementation_required | implementacion publicada desde diff real | done | https://github.com/miguelurueta/MiApp.Models/pull/137 | pending | in_review |

## Operating Rule

Clasificacion refinada en design.md/refinement.md. Los cuatro satelites tienen commits funcionales propios, identificados en Evidencias/reviewed-satellite-commits.json de la documentacion SCRUM-451. La publicacion respeta el orden Models -> Repository -> Services -> Api -> Core y sus gates. MiApp.DTOs permanece solo trazabilidad al conservar contrato externo. La estrategia no constituye aprobacion arquitectonica ni autorizacion de activar OCR productivo. Evidencias y limitaciones en la carpeta independiente SCRUM-451; no reutilizar la cache de validacion vinculada a SCRUM-472.

Run `opsxj:new SCRUM-451` only in rows with `Impacta? = yes`.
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

## Dependency Resolution

Schema version: 1.0
Source: opsxj:orchestrate:new

| Repo | Purpose | Selection | Remote | SHA | PR | State | Reason |
| --- | --- | --- | --- | --- | --- | --- | --- |
| none | n/a | n/a | n/a | n/a | n/a | n/a | No declared dependencies |