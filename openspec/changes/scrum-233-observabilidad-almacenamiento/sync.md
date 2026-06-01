# Repo Impact Plan Template

Use this template at the start of each Jira ticket (`SCRUM-233`) to decide exactly where to run `opsxj:new` and `opsxj:archive`.

## Ticket

- Jira key: `SCRUM-233`
- Summary: `OBSERVABILIDAD-ALMACENAMIENTO`
- Coordinator change: `openspec/changes/scrum-233-observabilidad-almacenamiento/`

## Impact Matrix

| Repo | Impacta? | Tipo impacto | Motivo | `opsxj:new` | PR | `opsxj:archive` | Estado |
|---|---|---|---|---|---|---|---|
| DocuArchi.Api | yes | implementation_required | instrumentacion del controller de almacenamiento, logger persistente StoragePerf y exclusion de logs generados | done | https://github.com/miguelurueta/DocuArchi.Api/pull/129 | pending | pr_open |
| DocuArchiCore | yes | implementation_required | orquestador OpenSpec, documentacion y evidencia SCRUM-233 | done | https://github.com/miguelurueta/DocuArchiCore/pull/306 | pending | pr_open |
| DocuArchiCore.Abstractions | no | no_code_change | solo consulta (sin cambios) | n/a | n/a | n/a | n_a |
| DocuArchiCore.Web | no | no_code_change | solo consulta (sin cambios) | n/a | n/a | n/a | n_a |
| MiApp.DTOs | no | no_code_change | no debe cambiar contrato API/DTO | n/a | n/a | n/a | n_a |
| MiApp.Services | yes | implementation_required | instrumentacion de use case, orchestrator, validation, metadata, transaction, physical, XML y helper StoragePerf | done | https://github.com/miguelurueta/MiApp.Services/pull/164 | pending | pr_open |
| MiApp.Repository | no | no_code_change | no se cambian repositorios, queries ni indices sin evidencia posterior | n/a | n/a | n/a | n_a |
| MiApp.Models | no | no_code_change | no se esperan modelos persistentes nuevos | n/a | n/a | n/a | n_a |

## Operating Rule

Run `opsxj:new SCRUM-233` only in rows with `Impacta? = yes`.
Only repos marked `implementation_required` should open branch/commit/PR.
Repos marked `traceability_only` stay in `sync.md` without opening empty PRs.
Rows with `Impacta? = no` must stay as `n/a` to make scope explicit.

## Typical API Change Pattern

- `DocuArchi.Api`: yes for controller instrumentation.
- `MiApp.Services`: yes for storage performance instrumentation.
- `MiApp.Repository`: no for SCRUM-233; any query/index tuning must be a later evidence-based ticket.
- `MiApp.DTOs`: no for SCRUM-233; response contract must remain unchanged.
- `MiApp.Models`: optional (only if model changes)
- `DocuArchiCore` / `DocuArchiCore.Web`: only if coordinator or UI is in scope

## Validation Final

OpenSpec:

```powershell
openspec.cmd validate scrum-233-observabilidad-almacenamiento
```

Resultado: valido. La telemetria PostHog fallo por red restringida, sin afectar la validacion del cambio.

Build:

```powershell
dotnet build D:\imagenesda\GestorDocumental\DocuArchiCore\DocuArchi.Api\DocuArchi.Api.csproj -nologo
```

Resultado: compilacion correcta, `0` advertencias, `0` errores.

Pruebas focalizadas:

```powershell
dotnet test D:\imagenesda\GestorDocumental\DocuArchiCore\DocuArchiCore\tests\TramiteDiasVencimiento.Tests\TramiteDiasVencimiento.Tests.csproj --filter "StorageStageTimerTests|ExpedienteIndiceXmlServiceTests" -nologo
```

Resultado: `4/4` pruebas correctas, `0` fallidas, `0` omitidas.

E2E real:

- `20` usuarios concurrentes, `3` iteraciones: `300/300` requests correctos, `0` timeouts.
- `50` usuarios concurrentes, `3` iteraciones: `750/750` requests correctos, `0` timeouts.

Hallazgo principal:

- La etapa dominante fue `transaction.identityReserve` / `transaction.lockSystem1`.
- La optimizacion queda fuera de alcance de SCRUM-233 y debe tratarse en un ticket posterior.
