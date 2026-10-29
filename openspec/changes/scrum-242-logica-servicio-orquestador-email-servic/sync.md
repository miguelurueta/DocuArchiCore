# SCRUM-242 - current impact and publication plan

Coordinator branch: scrum-242-cierre-validado, based on main f7ff5055905981ec36dfd8f01cd7771378c73752. Satellite implementations are already merged through SCRUM-245; no empty functional PRs are created.

## Impact Matrix

| Repo | Impacta? | Tipo impacto | Motivo | `opsxj:new` | PR | `opsxj:archive` | Estado |
|---|---|---|---|---|---|---|---|
| DocuArchiCore | yes | implementation_required | documentation, tests and closure record | existing change reconciled | https://github.com/miguelurueta/DocuArchiCore/pull/755 | pending | planned |
| MiApp.Services | yes | traceability_only | implementation already merged via #328 | n/a | https://github.com/miguelurueta/MiApp.Services/pull/328 | n/a | reused_merged |
| MiApp.Repository | yes | traceability_only | atomic persistence already merged via #217 | n/a | https://github.com/miguelurueta/MiApp.Repository/pull/217 | n/a | reused_merged |
| DocuArchi.Api | yes | traceability_only | composed module already merged via #255 | n/a | https://github.com/miguelurueta/DocuArchi.Api/pull/255 | n/a | reused_merged |
| MiApp.Models | yes | traceability_only | company sender model already merged via #138 | n/a | https://github.com/miguelurueta/MiApp.Models/pull/138 | n/a | reused_merged |
| MiApp.DTOs | yes | traceability_only | shared DTOs already merged via #203 | n/a | https://github.com/miguelurueta/MiApp.DTOs/pull/203 | n/a | reused_merged |
| DocuArchiCore.Abstractions | no | no_code_change | unchanged pinned dependency | n/a | n/a | n/a | n_a |
| DocuArchiCore.Web | no | no_code_change | no UI change | n/a | n/a | n/a | n_a |

## Dependency Resolution

All six backend dependencies use verified merged_base SHAs from SCRUM-245. Exact values are recorded in orchestration-state.json and the final build-manifest.json. No declared open satellite PR remains. Source reports are reused with limitations in shared-evidence-review.json.

The historical planning PR #583 contains only seven OpenSpec files. Its branch/history are preserved and it will only be closed as superseded after this reviewed publication merges.


Current compile pins were refreshed to already-merged SCRUM-452 dependencies required by Core main; email source is unchanged. See dependency-refresh-evidence.json. No new satellite diff or PR was introduced.
