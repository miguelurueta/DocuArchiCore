# SCRUM-245 repository impact and publication plan

Coordinator: openspec/changes/scrum-245-mensaje-envio-a-cola-servicio-email-serv/
Branch: scrum-245-publicacion-validada, based on current origin/main; primary local trees remain untouched.

## Impact Matrix

| Repo | Impacta? | Tipo impacto | Motivo | `opsxj:new` | PR | `opsxj:archive` | Estado |
|---|---|---|---|---|---|---|---|
| MiApp.Models | yes | implementation_required | Spanish company sender column mapping | prepared isolated worktree | https://github.com/miguelurueta/MiApp.Models/pull/138 | pending | draft_review_blocked |
| MiApp.DTOs | yes | implementation_required | Recipient validation and V1 snapshot contract | prepared isolated worktree | https://github.com/miguelurueta/MiApp.DTOs/pull/203 | pending | draft_review_blocked |
| MiApp.Repository | yes | implementation_required | Company sender lookup and conditional Outbox recovery reservation | prepared isolated worktree | https://github.com/miguelurueta/MiApp.Repository/pull/217 | pending | draft_review_blocked |
| MiApp.Services | yes | implementation_required | Durable publication, production consumer, providers, recovery and fencing | prepared isolated worktree | https://github.com/miguelurueta/MiApp.Services/pull/328 | pending | draft_review_blocked |
| DocuArchi.Api | yes | implementation_required | Modular DI and compatible company/error contract | prepared isolated worktree | https://github.com/miguelurueta/DocuArchi.Api/pull/255 | pending | draft_review_blocked |
| DocuArchiCore | yes | implementation_required | Tests, documentation, evidence and final immutable integration | prepared isolated worktree | https://github.com/miguelurueta/DocuArchiCore/pull/752 | pending | draft_review_blocked |
| DocuArchiCore.Abstractions | no | no_code_change | unchanged dependency / out of scope | n/a | n/a | n/a | n_a |
| DocuArchiCore.Web | no | no_code_change | unchanged dependency / out of scope | n/a | n/a | n/a | n_a |

## Merge and closure gates

All PRs remain draft while remote CI and ERR-01..ERR-08 review are blocked. Shared SQL engine and unrelated main changes are preserved. Exact SHAs/PR URLs are recorded in publication-record.json. Do not mark Jira Done or run approved orchestrated publish/archive until the requirements pass. The second-company HTTP scenario remains explicitly excluded by the user. Historical EN_COLA disposition is a deployment gate, not permission to change records.

## Draft PRs verified

- MiApp.Models: https://github.com/miguelurueta/MiApp.Models/pull/138 â€” `0e9d597283226063b0a78cc607a953beaac04341`
- MiApp.DTOs: https://github.com/miguelurueta/MiApp.DTOs/pull/203 â€” `0812bc5c22c6f07643b09cdaf531062e46862cd8`
- MiApp.Repository: https://github.com/miguelurueta/MiApp.Repository/pull/217 â€” `fc6accf44d350b892ffd00cd7f3728ba3b6bc3a9`
- MiApp.Services: https://github.com/miguelurueta/MiApp.Services/pull/328 â€” `9c8dbc2dc007d7546fda92a4cde7e3aadcb9fe7a`
- DocuArchi.Api: https://github.com/miguelurueta/DocuArchi.Api/pull/255 â€” `fb817bed74e51fdb2d5ff2123fb177beb620e891`

## Coordinator draft verified

- DocuArchiCore: https://github.com/miguelurueta/DocuArchiCore/pull/752; source mergeable, checks failed before jobs start due billing.
- No merge, no final manifest approval and no Jira Done transition.


## Verified satellite merges

- MiApp.Models: https://github.com/miguelurueta/MiApp.Models/pull/138, MERGED `b357236513cc4d8e2553fc1ebd681681582e3572`; CI success https://github.com/miguelurueta/MiApp.Models/actions/runs/40758366977 (attempt 2).
- MiApp.DTOs: https://github.com/miguelurueta/MiApp.DTOs/pull/203, MERGED `6a38c2d28c5d7531db2b8e466b76e1e00ed5a08a`; CI success https://github.com/miguelurueta/MiApp.DTOs/actions/runs/40758380627 (attempt 2).
- MiApp.Repository: https://github.com/miguelurueta/MiApp.Repository/pull/217, MERGED `4601184852f87a909e9200c278bc9207d9c4577b`; CI success https://github.com/miguelurueta/MiApp.Repository/actions/runs/40778350468 (attempt 2).
- MiApp.Services: https://github.com/miguelurueta/MiApp.Services/pull/328, MERGED `b61d37717c16ec3c4e2d98b639de7f7e12183dbf`; CI success https://github.com/miguelurueta/MiApp.Services/actions/runs/40778355366 (attempt 3).
- DocuArchi.Api: https://github.com/miguelurueta/DocuArchi.Api/pull/255, MERGED `0286349a148ab8ea45d2e607e42311fdac18ccfc`; CI success https://github.com/miguelurueta/DocuArchi.Api/actions/runs/40778357963 (attempt 3).

Core #752 remains pending final immutable validation. build-manifest.json pins the coordinator functional snapshot and the five verified satellite merge commits; Abstractions remains unchanged. This supersedes the earlier draft dependency status.


## Final coordinator approval

Core CI passed on `8363b791cf253bfd491f1658f657ebbc282026af`: https://github.com/miguelurueta/DocuArchiCore/actions/runs/40782826483. The dependency lock correction was validated locally with nine SCRUM-472 documentation tests and locked restore. ERR-01..08 evidence integrity passed the canonical implementation validator. Core is approved for merge; its merge and Jira Done are not yet claimed. Five merged satellites have already been restored PRIVATE.


## Verified closure

All six primary PRs are MERGED, all six repositories are PRIVATE, and Jira SCRUM-245 is Finalizado (Done). See closure-evidence.json. Earlier draft/blocked rows are historical publication checkpoints.
