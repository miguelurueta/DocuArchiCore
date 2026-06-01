# Repo Impact Plan Template

Use this template at the start of each Jira ticket (`SCRUM-235`) to decide exactly where to run `opsxj:new` and `opsxj:archive`.

## Ticket

- Jira key: `SCRUM-235`
- Summary: `IMPLEMENTACION-OPTIMIZACION-TRANSSACCIONAL-ALMACENAMIENTO`
- Coordinator change: `openspec/changes/scrum-235-implementacion-optimizacion-transsaccion/`

## Impact Matrix

| Repo | Impacta? | Tipo impacto | Motivo | `opsxj:new` | PR | `opsxj:archive` | Estado |
|---|---|---|---|---|---|---|---|
| DocuArchi.Api | yes | implementation_required | registro DI de `IStorageIdentityReservationCoordinator` en `Program.cs` | pending | pending | pending | implemented_local |
| DocuArchiCore | yes | implementation_required | OpenSpec, pruebas focalizadas y documentacion tecnica SCRUM-235 | done | https://github.com/miguelurueta/DocuArchiCore/pull/308 | pending | implemented_local |
| DocuArchiCore.Abstractions | no | no_code_change | solo consulta (sin cambios) | n/a | n/a | n/a | n_a |
| DocuArchiCore.Web | no | no_code_change | solo consulta (sin cambios) | n/a | n/a | n/a | n_a |
| MiApp.DTOs | no | no_code_change | no debe cambiar request/response publico | n/a | n/a | n/a | n_a |
| MiApp.Services | yes | implementation_required | reserva corta, adaptacion orchestrator/transaction/compensation/observabilidad | pending | pending | pending | implemented_local |
| MiApp.Repository | no | no_code_change | se reutilizan `SystemStorageRepository` y `StorageDiskQuotaRepository`; no se agregan queries nuevas | n/a | n/a | n/a | n_a |
| MiApp.Models | no | no_code_change | reutilizar modelos actuales salvo evidencia posterior | n/a | n/a | n/a | n_a |

## Operating Rule

Run `opsxj:new SCRUM-235` only in rows with `Impacta? = yes`.
Only repos marked `implementation_required` should open branch/commit/PR.
Repos marked `traceability_only` stay in `sync.md` without opening empty PRs.
Rows with `Impacta? = no` must stay as `n/a` to make scope explicit.

## Typical API Change Pattern

- `DocuArchi.Api`: DI/Program.cs para registrar el nuevo coordinador.
- `MiApp.Services`: implementacion principal.
- `MiApp.Repository`: sin cambios; se reutilizan los contratos existentes con DapperCrudEngine/QueryOptions.
- `MiApp.DTOs`: no expected public contract change.
- `MiApp.Models`: no expected persistent model change.
- `DocuArchiCore`: OpenSpec, docs, tests/evidence.

## Validation Evidence

| Fecha | Comando | Resultado | Observaciones |
|---|---|---|---|
| 2026-06-01 | `dotnet build DocuArchiCore.sln --no-restore` | passed | 164 warnings existentes; 0 errores |
| 2026-06-01 | `dotnet test tests\TramiteDiasVencimiento.Tests\TramiteDiasVencimiento.Tests.csproj --no-restore --filter "FullyQualifiedName~StorageIdentityReservationCoordinatorTests|FullyQualifiedName~StorageIdentityAllocatorTests|FullyQualifiedName~StorageTransactionCoordinatorTests|FullyQualifiedName~AlmacenarDocumentoUseCaseTests|FullyQualifiedName~StorageTransactionCoordinatorIntegrationTests"` | passed | 23/23 superadas; `NU1900` por NuGet sin red |
| 2026-06-01 | `dotnet test tests\TramiteDiasVencimiento.Tests\TramiteDiasVencimiento.Tests.csproj --no-restore --filter "FullyQualifiedName~StorageIdentityReservationCoordinatorTests"` | passed | 2/2 superadas; valida commit/rollback y log `identityReservation.total` |
| 2026-06-01 | `openspec.cmd validate scrum-235-implementacion-optimizacion-transsaccion` | passed | PostHog externo falla por red restringida, no afecta validacion |
