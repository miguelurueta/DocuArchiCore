# Repo Impact Plan

Use this plan to decide exactly where implementation is required for `SCRUM-239`.

## Ticket

- Jira key: `SCRUM-239`
- Summary: `IMPLEMENTACION-POLITICAS-DE-ELIMINACION`
- Coordinator change: `openspec/changes/scrum-239-implementacion-politicas-de-eliminacion/`

## Impact Matrix

| Repo | Impacta? | Tipo impacto | Motivo | `opsxj:new` | PR | `opsxj:archive` | Estado |
|---|---|---|---|---|---|---|---|
| DocuArchi.Api | yes | implementation_required | implementacion publicada desde diff real | done | https://github.com/miguelurueta/DocuArchi.Api/pull/135 | pending | in_review |
| DocuArchiCore | yes | coordination_required | OpenSpec coordinador, pruebas, fixtures E2E Agent y documentacion StorageEngine | done | https://github.com/miguelurueta/DocuArchiCore/pull/329 | pending | in_review |
| MiApp.Services | yes | implementation_required | implementacion publicada desde diff real | done | https://github.com/miguelurueta/MiApp.Services/pull/173 | pending | in_review |
| MiApp.Repository | no | no_code_change | no debe haber SQL manual nuevo ni cambios de persistencia salvo descubrimiento contrario | n/a | n/a | n/a | n_a |
| MiApp.DTOs | no | no_code_change | no se esperan DTOs nuevos; se preserva `AppResponses` | n/a | n/a | n/a | n_a |
| MiApp.Models | no | no_code_change | no se esperan modelos nuevos; se usan contratos existentes del restriction pipeline | n/a | n/a | n/a | n_a |
| DocuArchiCore.Abstractions | no | no_code_change | no se esperan contratos compartidos nuevos | n/a | n/a | n/a | n_a |
| DocuArchiCore.Web | no | no_code_change | no hay cambio UI; se preserva compatibilidad frontend | n/a | n/a | n/a | n_a |

## Operating Rule

Only repos marked `implementation_required` should open implementation branches and PRs.

Repos marked `no_code_change` must stay unchanged unless discovery proves otherwise. If discovery changes the impact, update this file before implementation.

## Expected Implementation Order

1. `MiApp.Services`: crear `Restriction/Policy/*` y adoptar policy en reglas anulables.
2. `DocuArchi.Api`: registrar DI en `Program.cs`.
3. `DocuArchiCore`: pruebas, fixtures E2E Agent, documentacion y trazabilidad OpenSpec.

## Out of Scope

- Cambiar endpoint HTTP.
- Cambiar `AppResponses`, `meta.status`, codigos de error o mensajes.
- Tocar `DeleteWorkflowStateRule` o logica workflow/logdocuarchi.
- Convertir ownership o permisos DocuArchi por gabinete en override.
- Agregar SQL manual nuevo.
- Cambiar `DocuArchiCore.Web`.

## Review Notes

- El prompt fuente usa nombre historico `SCRUM-215`, pero el flujo operativo actual es `SCRUM-239`.
- La implementacion debe usar nombres de documentos `SCRUM-215-*` solo cuando el documento tecnico fuente asi lo exige; la trazabilidad OpenSpec/Jira debe permanecer en `SCRUM-239`.