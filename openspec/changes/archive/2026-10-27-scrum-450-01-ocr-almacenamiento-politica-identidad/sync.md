# Repo Impact Plan Template

Use this template at the start of each Jira ticket (`SCRUM-450`) to decide exactly where to run `opsxj:new` and `opsxj:archive`.

## Ticket

- Jira key: `SCRUM-450`
- Summary: `01 - OCR almacenamiento: politica, identidad y persistencia`
- Coordinator change: `openspec/changes/scrum-450-01-ocr-almacenamiento-politica-identidad/`

## Impact Matrix

| Repo | Impacta? | Tipo impacto | Motivo | `opsxj:new` | PR | `opsxj:archive` | Estado |
|---|---|---|---|---|---|---|---|
| DocuArchi.Api | yes | implementation_required | implementación verificada y CI remoto aprobado | done | https://github.com/miguelurueta/DocuArchi.Api/pull/252 | done | archived |
| DocuArchiCore | yes | implementation_required | integración verificada y CI remoto aprobado | done | https://github.com/miguelurueta/DocuArchiCore/pull/745 | done | archived |
| DocuArchiCore.Abstractions | no | no_code_change | solo consulta (sin cambios) | n/a | n/a | n/a | n_a |
| DocuArchiCore.Web | no | no_code_change | solo consulta (sin cambios) | n/a | n/a | n/a | n_a |
| MiApp.DTOs | no | no_code_change | Contrato público futuro documentado sin DTO ejecutable | n/a | n/a | n/a | n_a |
| MiApp.Services | yes | implementation_required | implementación verificada y CI remoto aprobado | done | https://github.com/miguelurueta/MiApp.Services/pull/325 | done | archived |
| MiApp.Repository | yes | implementation_required | implementación verificada y CI remoto aprobado | done | https://github.com/miguelurueta/MiApp.Repository/pull/214 | done | archived |
| MiApp.Models | yes | implementation_required | implementación verificada y CI remoto aprobado | done | https://github.com/miguelurueta/MiApp.Models/pull/135 | done | archived |

## Operating Rule

Run `opsxj:new SCRUM-450` only in rows with `Impacta? = yes`.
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

## Evidencia local

Commits/hashes: carpeta técnica SCRUM-450/Evidencias/implementation-validation.json. Norma y obligaciones ERR-01..08 en Traspaso-Repos.md. La matriz refleja las cinco PR de implementación fusionadas. La verificación remota del coordinador y la discrepancia de evidencia local se registran en Evidencias/closure-readiness.json de la carpeta técnica del SCRUM. Archivo preparado en la PR https://github.com/miguelurueta/DocuArchiCore/pull/744. Implementación original: PR 743; corrección SQL e integración vigente: PR 745.

## Dependency Resolution

Schema version: 1.0
Source: opsxj:orchestrate:new

| Repo | Purpose | Selection | Remote | SHA | PR | State | Reason |
| --- | --- | --- | --- | --- | --- | --- | --- |
| none | n/a | n/a | n/a | n/a | n/a | n/a | No declared dependencies |
