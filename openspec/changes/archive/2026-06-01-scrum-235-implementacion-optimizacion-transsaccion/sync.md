# Repo Impact Plan Template

Use this template at the start of each Jira ticket (`SCRUM-235`) to decide exactly where to run `opsxj:new` and `opsxj:archive`.

## Ticket

- Jira key: `SCRUM-235`
- Summary: `IMPLEMENTACION-OPTIMIZACION-TRANSSACCIONAL-ALMACENAMIENTO`
- Coordinator change: `openspec/changes/scrum-235-implementacion-optimizacion-transsaccion/`

## Impact Matrix

| Repo | Impacta? | Tipo impacto | Motivo | `opsxj:new` | PR | `opsxj:archive` | Estado |
|---|---|---|---|---|---|---|---|
| DocuArchi.Api | yes | implementation_required | registro DI de `IStorageIdentityReservationCoordinator` en `Program.cs` | done | https://github.com/miguelurueta/DocuArchi.Api/pull/130 | pending | merged `cb30d85cdf69d8f5ba413ba506d235524ebaf040` |
| DocuArchiCore | yes | implementation_required | OpenSpec, pruebas focalizadas y documentacion tecnica SCRUM-235 | done | https://github.com/miguelurueta/DocuArchiCore/pull/308 | pending | merged `b6bc6e127fe742cc5d975907d4fcb24fa34a2d76` |
| DocuArchiCore.Abstractions | no | no_code_change | solo consulta (sin cambios) | n/a | n/a | n/a | n_a |
| DocuArchiCore.Web | no | no_code_change | solo consulta (sin cambios) | n/a | n/a | n/a | n_a |
| MiApp.DTOs | no | no_code_change | no debe cambiar request/response publico | n/a | n/a | n/a | n_a |
| MiApp.Services | yes | implementation_required | reserva corta, adaptacion orchestrator/transaction/compensation/observabilidad, serializacion por expediente/XML y retry transitorio | done | https://github.com/miguelurueta/MiApp.Services/pull/165 | pending | merged `505cbe74a8d123c25549777c108c2eedfa1fcd81` |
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
| 2026-06-01 | `npm.cmd --prefix Tools/e2e-agent run flow:load -- --target almacenamiento --input-file Tools/e2e-agent/reports/api-e2e-auto-20260531T142222Z-almacenamiento/api-e2e-auto-20260531T142222Z.inputs.json --users 20 --iterations 3 --allow-mutations` | passed | 300/300 OK; `POST almacenamiento` 60/60 OK; 0 HTTP 500; 0 timeouts; p95 global 685 ms |
| 2026-06-01 | `npm.cmd --prefix Tools/e2e-agent run flow:load -- --target almacenamiento --input-file Tools/e2e-agent/reports/api-e2e-auto-20260531T142222Z-almacenamiento/api-e2e-auto-20260531T142222Z.inputs.json --users 50 --iterations 3 --allow-mutations --force` | passed | 750/750 OK; `POST almacenamiento` 150/150 OK; 0 HTTP 500; 0 timeouts; p95 global 1906 ms |
| 2026-06-01 | API `StoragePerf` logs | passed | `identityReservation.lockSystem1` p95 156 ms; `identityReservation.total` p95 191 ms; `orchestrator.transaction` p95 35 ms |
