# Repo Impact Plan

## Ticket

- Jira key: `SCRUM-318`
- Summary: `ACTUALIZA-API-PENDIENTES-RADICACION`
- Coordinator change: `openspec/changes/scrum-318-actualiza-api-pendientes-radicacion/`

## Impact Matrix

| Repo | Impacta? | Tipo impacto | Motivo | `opsxj:new` | PR | `opsxj:archive` | Estado |
|---|---|---|---|---|---|---|---|
| DocuArchi.Api | yes | implementation_required | implementacion publicada desde diff real | done | https://github.com/miguelurueta/DocuArchi.Api/pull/171 | pending | in_review |
| DocuArchiCore | yes | implementation_required | OpenSpec, tests, E2E, documentacion tecnica | done | https://github.com/miguelurueta/DocuArchiCore/pull/416 | pending | in_review |
| DocuArchiCore.Abstractions | no | no_code_change | sin cambios requeridos | n/a | n/a | n/a | n_a |
| DocuArchiCore.Web | no | no_code_change | frontend fuera de alcance | n/a | n/a | n/a | n_a |
| MiApp.DTOs | yes | implementation_required | implementacion publicada desde diff real | done | https://github.com/miguelurueta/MiApp.DTOs/pull/115 | pending | in_review |
| MiApp.Services | yes | implementation_required | implementacion publicada desde diff real | done | https://github.com/miguelurueta/MiApp.Services/pull/218 | pending | in_review |
| MiApp.Repository | yes | implementation_required | implementacion publicada desde diff real | done | https://github.com/miguelurueta/MiApp.Repository/pull/129 | pending | in_review |
| MiApp.Models | yes | implementation_required | implementacion publicada desde diff real | done | https://github.com/miguelurueta/MiApp.Models/pull/97 | pending | in_review |

## Operating Rule

All rows marked `implementation_required` contain local code or artifact changes and must be included in publish/merge sequencing.

## Validations

- Focal tests: `dotnet test tests\TramiteDiasVencimiento.Tests\TramiteDiasVencimiento.Tests.csproj --filter "FullyQualifiedName~ListaRadicadosPendientes|FullyQualifiedName~TramiteControllerContract"`
- Build: `dotnet build DocuArchiCore.sln --configuration Debug --no-restore`
- E2E live: `RUN_SCRUM318_PENDIENTES_LIVE_E2E=1 npm.cmd --prefix Tools/e2e-agent test -- test/scrum318PendientesRadicacion.live.e2e.test.js`

## Real E2E Evidence

- Evidence file: `Tools/e2e-agent/reports/scrum-318-pendientes-radicacion-live/summary.json`
- GET compatible: 58 rows, total 58.
- POST AppTable: 5 rows, total 58.
- POST search `2200466700018`: 0 rows, total 0, table contract valid.