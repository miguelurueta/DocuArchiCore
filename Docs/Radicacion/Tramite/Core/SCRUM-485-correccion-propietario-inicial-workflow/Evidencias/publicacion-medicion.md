# OPSXJ publish measurement

Issue: SCRUM-485; mode: publish; invocation: returned; elapsed: 29600 ms.
Workflow error code: 
Invocation returned does not mean merged or CI passed. No extra remote requests. Overlapping phases are not summed.

| Repository | Decision | Description |
|---|---|---|
| MiApp.Repository | pr_created | A functional pull request was created. |
| DocuArchi.Api | pr_created | A functional pull request was created. |
| MiApp.Models | pr_created | A functional pull request was created. |

## Native phases (may overlap; do not sum)

| Phase | Duration ms |
|---|---|
| impactDetectionMs | 112 |
| preflightMs | 14131 |
| publishMs | 15028 |
| totalMs | 29289 |

## Observed checks

| Repository | PR | Check | Status | Conclusion | Run | Job |
|---|---|---|---|---|---|---|

Coverage: 0 capture errors; 0 dropped events; 0 truncated checks. CI queue, human wait, billing, complete commit/retry counts and savings are unavailable.
