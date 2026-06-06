# Repo Impact Plan

Use this plan to decide exactly where implementation is required for `SCRUM-258`.

## Ticket

- Jira key: `SCRUM-258`
- Summary: `NORMALIZACION-ERRORES-ELIMINAR-DOCUMENTO`
- Coordinator change: `openspec/changes/scrum-258-normalizacion-errores-eliminar-documento/`

## Impact Matrix

| Repo | Impacta? | Tipo impacto | Motivo | `opsxj:new` | PR | `opsxj:archive` | Estado |
|---|---|---|---|---|---|---|---|
| DocuArchi.Api | yes | implementation_required | implementacion publicada desde diff real | done | https://github.com/miguelurueta/DocuArchi.Api/pull/134 | pending | in_review |
| DocuArchiCore | yes | coordination_required | OpenSpec coordinador, documentacion y trazabilidad | done | https://github.com/miguelurueta/DocuArchiCore/pull/328 | pending | implemented_local |
| MiApp.Services | yes | implementation_required | implementacion publicada desde diff real | done | https://github.com/miguelurueta/MiApp.Services/pull/172 | pending | in_review |
| MiApp.Repository | no | no_code_change | no se espera cambio de persistencia para normalizacion de errores | n/a | n/a | n/a | n_a |
| MiApp.DTOs | no | no_code_change | no se espera cambio de DTO si se preserva `AppResponses` | n/a | n/a | n/a | n_a |
| MiApp.Models | no | no_code_change | no se espera cambio de modelo de dominio/datos | n/a | n/a | n/a | n_a |
| DocuArchiCore.Abstractions | no | no_code_change | no se espera cambio de contratos compartidos | n/a | n/a | n/a | n_a |
| DocuArchiCore.Web | no | no_code_change | no hay cambio UI; se preserva compatibilidad frontend/E2E | n/a | n/a | n/a | n_a |

## Operating Rule

Only repos marked `implementation_required` should open implementation branches and PRs.

Repos marked `no_code_change` must stay unchanged unless discovery proves otherwise. If discovery changes the impact, update this file before implementation.

## Expected Implementation Order

1. `MiApp.Services`: corregir catalogo, descriptor, factory, sanitizacion y boundary.
2. `DocuArchi.Api`: agregar mapper HTTP/MVC y ajustar controller.
3. `DocuArchiCore`: mantener OpenSpec, documentacion y trazabilidad.

## Out of Scope

- Activar `DELETE_STORAGE_ENGINE_V2`.
- Cambiar permisos o reglas de negocio de borrado.
- Cambiar repos de persistencia, DTOs o modelos sin evidencia tecnica.
- Cambiar `DocuArchiCore.Web`.

## Local Implementation Notes

- `DocuArchi.Api`: agregado `DeleteHttpResultMapper` y ajustado `DeleteDocumentoController` para devolver `BadRequestObjectResult` en `400`, `NotFoundObjectResult` en `404` y `ObjectResult` con `StatusCode` explicito en `403/409/500`.
- `MiApp.Services`: `DeleteErrorCatalog` usa enteros HTTP locales en vez de `Microsoft.AspNetCore.Http.StatusCodes`; `DeleteErrorResponseFactory` preserva `sourceMessage` sanitizado en `AppError.Message` y mantiene `UserMessage` desde descriptor.
- `DocuArchiCore`: agregadas pruebas de contrato y documento tecnico `Docs/Architecture/MultiRepo/SCRUM-258-Normalizacion-Errores-Delete-Fix.md`.
- PRs satelite publicados por `opsxj:orchestrate:publish`:
  - `DocuArchi.Api`: `https://github.com/miguelurueta/DocuArchi.Api/pull/134`
  - `MiApp.Services`: `https://github.com/miguelurueta/MiApp.Services/pull/172`
