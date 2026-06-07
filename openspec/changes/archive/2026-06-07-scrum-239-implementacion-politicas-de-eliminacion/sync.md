# Repo Impact Plan

Use this plan to decide exactly where implementation is required for `SCRUM-239` and what remains pending against the source document.

## Ticket

- Jira key: `SCRUM-239`
- Summary: `IMPLEMENTACION-POLITICAS-DE-ELIMINACION`
- Coordinator change: `openspec/changes/scrum-239-implementacion-politicas-de-eliminacion/`
- Source document: `Docs/GestorDocumental/EliminarDocumento/StorageEngine/Arquitectura-Final/TIKET/SCRUM-215-Prompt-Implementacion-DeleteOverridePolicy.md`

## Impact Matrix

| Repo | Impacta? | Tipo impacto | Motivo | PR | Merge status | Estado actual |
|---|---|---|---|---|---|---|
| `MiApp.Services` | yes | `implementation_required` | `IDeleteOverridePolicy`, policy concreta y adopcion en reglas anulables | https://github.com/miguelurueta/MiApp.Services/pull/173 | merged | codigo core integrado |
| `DocuArchi.Api` | yes | `implementation_required` | Registro DI `IDeleteOverridePolicy -> DeleteOverridePolicy` | https://github.com/miguelurueta/DocuArchi.Api/pull/135 | merged | composicion API integrada |
| `DocuArchiCore` | yes | `coordination_required` | OpenSpec, pruebas, fixtures E2E Agent y documentacion StorageEngine | https://github.com/miguelurueta/DocuArchiCore/pull/329 | merged | refinamiento documental, matriz E2E versionada, `DELETE_NOT_FOUND`, `DELETE_ALREADY_REMOVED` y concurrencia multi-id ejecutados |
| `MiApp.Repository` | no | `no_code_change` | No SQL manual nuevo; no se modifican repositorios | n/a | n/a | sin cambios |
| `MiApp.DTOs` | no | `no_code_change` | Se preserva `AppResponses`; no hay DTOs nuevos | n/a | n/a | sin cambios |
| `MiApp.Models` | no | `no_code_change` | Se usan contratos existentes del restriction pipeline | n/a | n/a | sin cambios |
| `DocuArchiCore.Abstractions` | no | `no_code_change` | No hay contratos compartidos nuevos | n/a | n/a | sin cambios |
| `DocuArchiCore.Web` | no | `no_code_change` | No hay cambio UI; se preserva compatibilidad frontend | n/a | n/a | sin cambios |

## Published / Merged Evidence

| Repo | PR | Merge SHA conocido |
|---|---|---|
| `MiApp.Services` | `173` | `f36a5d70fb5b1a172d0f81b1822d57163e4bb280` |
| `DocuArchi.Api` | `135` | `532e883c82b1fa3795b43e4321a63bcd469a1c9a` |
| `DocuArchiCore` | `329` | `8f0192dddb15b90052cbddaffb19a003f0728f9a` |

## Operating Rule

Only repos marked `implementation_required` may contain backend code changes. Repos marked `no_code_change` must stay unchanged unless discovery proves otherwise and this file is updated before implementation.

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

## Validation Status

| Validacion | Resultado |
|---|---|
| `dotnet build ..\MiApp.Services\MiApp.Services.csproj --no-restore` | Passed, 157 warnings historicos, 0 errores |
| `dotnet build ..\DocuArchi.Api\DocuArchi.Api.csproj --no-restore` | Passed, 172 warnings historicos, 0 errores |
| `dotnet build DocuArchiCore.sln --no-restore` | Passed, 8 warnings historicos, 0 errores |
| Tests focalizados override/rules/delete | Passed, 38/38 |
| `npm.cmd --prefix Tools/e2e-agent test` | Passed, 79/79 |
| E2E Agent dry-run matriz completa | Passed, 31/31 fixtures con API local `https://localhost:7101` y login OK |
| E2E real seguro `DELETE_NOT_FOUND` | Passed, HTTP 404, `DELETE_NOT_FOUND`, `meta.Status=not_found` |
| E2E real concurrente `DELETE_ALREADY_REMOVED` | Passed, 5 DELETE concurrentes sobre `idAlmacen=16138`, HTTP 200/409/404, log API confirma `DELETE_ALREADY_REMOVED` |
| E2E real concurrente multi-id `DELETE_OK` | Passed, 8 DELETE concurrentes sobre `idAlmacen=16130..16137`, gabinete `CONTABIL`, `sourceModule=WORKFLOW`, HTTP 200 x8, 0 fallos |
| E2E real destructivo / semillas restantes | Parcial; faltan semillas disposable para causales especificas de override y deny restantes |

## Remaining Synchronization Gaps

| Gap | Motivo | Accion requerida antes de archive |
|---|---|---|
| Matriz completa de fixtures E2E | Cerrado en refinamiento documental | Fixtures `Tools/e2e-agent/fixtures/scrum-215-delete-*.inputs.json` creados con `expectedResponse` y `preconditions` |
| Dry-run por fixture | Cerrado | 31/31 fixtures planifican endpoint sin inputs faltantes |
| E2E real destructivo | Parcialmente cubierto con concurrencia multi-id `DELETE_OK`; faltan datos desechables para causales especificas | Proveer semilla disposable por fixture de override/firma/radicado o documentar skip por fixture |
| Documentacion audit-ready | Cerrado en refinamiento documental | Documentos StorageEngine actualizados con trazabilidad, matriz E2E, artefactos, riesgos y criterios |
| Archive | Se intento iniciar pero fue interrumpido | No ejecutar hasta cerrar o aceptar formalmente gaps |

## Review Notes

- El prompt fuente usa nombre historico `SCRUM-215`; el flujo operativo actual es `SCRUM-239`.
- Los documentos `SCRUM-215-*` son correctos por trazabilidad al prompt fuente.
- La trazabilidad Jira/OpenSpec debe permanecer en `SCRUM-239`.
- `DELETE_WORKFLOW_BLOCKED` debe permanecer `NeverOverride`.
- `IDeleteOverridePolicy` no reemplaza ownership ni permisos DocuArchi por gabinete.
