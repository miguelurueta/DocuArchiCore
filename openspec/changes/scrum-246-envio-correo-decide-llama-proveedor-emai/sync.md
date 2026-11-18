# SCRUM-246 coordination

Current delivery: Email backend, worker and optional attachments. Business document adapters and definitive retention policy are deferred. No frontend or cabinet changes.

Historical evidence remains in Git and Docs/Email/Despacho/Core/SCRUM-246-worker-procesamiento-asincrono. Original nine diagrams remain preserved in the primary working project.

## Impact Matrix

| Repo | Impact | Impact Type | Reason | opsx:new | PR | opsx:archive | Status |
|---|---|---|---|---|---|---|---|
| DocuArchi.Api | yes | implementation_required | Reviewed Email backend delivery; cabinet excluded | pending | https://github.com/miguelurueta/DocuArchi.Api/pull/263 | pending | merged |
| DocuArchiCore | yes | implementation_required | Reviewed Email backend delivery; cabinet excluded | pending | https://github.com/miguelurueta/DocuArchiCore/pull/756 | pending | ci_failed |
| DocuArchiCore.Abstractions | yes | traceability_only | Reviewed Email backend delivery; cabinet excluded | pending | n/a | pending | tracked |
| DocuArchiCore.Web | no | traceability_only | Reviewed Email backend delivery; cabinet excluded | pending | n/a | pending | not_required |
| MiApp.DTOs | yes | implementation_required | Reviewed Email backend delivery; cabinet excluded | pending | https://github.com/miguelurueta/MiApp.DTOs/pull/205 | pending | merged |
| MiApp.Services | yes | implementation_required | Reviewed Email backend delivery; cabinet excluded | pending | https://github.com/miguelurueta/MiApp.Services/pull/337 | pending | merged |
| MiApp.Repository | yes | implementation_required | Reviewed Email backend delivery; cabinet excluded | pending | https://github.com/miguelurueta/MiApp.Repository/pull/227 | pending | merged |
| MiApp.Models | yes | implementation_required | Reviewed Email backend delivery; cabinet excluded | pending | https://github.com/miguelurueta/MiApp.Models/pull/144 | pending | merged |

## Verified implementation

- Local disposable MySQL regression: 284 passed, 0 failed, 2 external skips.
- Release solution build: zero errors; isolated Swagger startup: PASS, consumer disabled.
- Remote documentation CI: 28 compiled contracts and 37 Node tests passed.
- Immutable remote attestation: run 44417578908, functional snapshot 771bf7884d629f8c3e40b4934857151e2cb4c603.
- Four legacy OTP requests remain cancelled, audit retained; no new emails sent during publication.
- RetainAllDuringTests remains active; no automatic attachment deletion.

## Completed merges

- MiApp.DTOs: 410c232fc4b94e7b28655554e220a6aa59cdd91d
- MiApp.Services: e6f77d4972b8c23120ca8988b0f555ae7adf505b
- MiApp.Repository: 2fddae54bc57599fb1bd140330d825df548f201f
- MiApp.Models: 67bd181880fcd6bb373d590d72907d28a9a38bac

## Remaining workflow

Pending implementation PRs require current successful CI and merged dependencies. Restore temporary public repositories to private. Archive and Jira Done require verified merges and final delivery.

## Dependency Resolution

Schema version: 1.0
Source: opsxj:orchestrate:new

| Repo | Purpose | Selection | Remote | SHA | PR | State | Reason |
| --- | --- | --- | --- | --- | --- | --- | --- |
| none | n/a | n/a | n/a | n/a | n/a | n/a | No declared dependencies |
