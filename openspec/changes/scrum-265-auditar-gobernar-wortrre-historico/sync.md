# Repo Impact Plan

Use this plan for Jira ticket `SCRUM-265` to decide exactly where implementation, validation and archive happen.

## Ticket

- Jira key: `SCRUM-265`
- Summary: `AUDITAR-GOBERNAR-WORTRRE-HISTORICO`
- Coordinator change: `openspec/changes/scrum-265-auditar-gobernar-wortrre-historico/`
- Prompt base: `Docs/Architecture/MultiRepo/Prompts/PROMPT-08-limpiar-clones-worktrees-historicos-y-gobernar-workspaces.md`

## Impact Matrix

| Repo | Impacta? | Tipo impacto | Motivo | `opsxj:new` | PR | `opsxj:archive` | Estado |
|---|---|---|---|---|---|---|---|
| DocuArchiCore | yes | implementation_required | Contiene OpenSpec, `openspec/context`, `Tools/jira-open`, docs multi-repo, workspace doctor/bootstrap integration. | done | https://github.com/miguelurueta/DocuArchiCore/pull/340 | pending | in_review |
| DocuArchi.Api | no | traceability_only | Puede ser detectado por hygiene como repo oficial o clon ambiguo, pero no requiere diff funcional. | n/a | n/a | n/a | validation_only |
| DocuArchiCore.Abstractions | no | traceability_only | Puede ser detectado por hygiene como repo oficial; sin cambios de codigo. | n/a | n/a | n/a | validation_only |
| DocuArchiCore.Web | no | optional_validation_only | Repo opcional fuera del build backend principal; hygiene puede reportar si esta presente/fuera de policy. | n/a | n/a | n/a | validation_only |
| MiApp.DTOs | no | traceability_only | Puede ser detectado por hygiene como repo oficial o clon ambiguo, pero no requiere diff funcional. | n/a | n/a | n/a | validation_only |
| MiApp.Models | no | traceability_only | Puede ser detectado por hygiene como repo oficial o clon ambiguo, pero no requiere diff funcional. | n/a | n/a | n/a | validation_only |
| MiApp.Repository | no | traceability_only | Puede ser detectado por hygiene como repo oficial o clon ambiguo, pero no requiere diff funcional. | n/a | n/a | n/a | validation_only |
| MiApp.Services | no | traceability_only | Puede ser detectado por hygiene como repo oficial o clon ambiguo, pero no requiere diff funcional. | n/a | n/a | n/a | validation_only |

## Operating Rule

- Only `DocuArchiCore` opens implementation PR.
- Satellite repos are inspected by local tooling and documented in reports only.
- No empty satellite PRs.
- No product API/controller/service/repository/model changes.
- No cleanup of historical folders.
- No destructive commands.

## Expected Files

- `openspec/context/workspace-layout-policy.json`
- `Tools/jira-open/workspace-hygiene.ps1`
- `Tools/jira-open/test-workspace-hygiene.ps1`
- `Tools/jira-open/package.json`
- `Tools/jira-open/workspace-doctor.ps1` if conditional integration is small and safe
- `Tools/jira-open/workspace-bootstrap.ps1` only if lightweight warning integration is safe
- `Tools/jira-open/README.md`
- `Docs/Architecture/MultiRepo/SCRUM-265-Workspace-Hygiene.md`
- `Docs/Architecture/DevWorkflow/MultiRepo-Architecture-Audit.md`

## Validation Plan

Run:

```powershell
npm.cmd --prefix Tools/jira-open run opsxj:workspace:hygiene
npm.cmd --prefix Tools/jira-open run opsxj:workspace:hygiene -- -Output json
npm.cmd --prefix Tools/jira-open run opsxj:test-workspace-hygiene
npm.cmd --prefix Tools/jira-open run opsxj:workspace:guard -- -Mode strict -ChangedOnly
openspec.cmd validate scrum-265-auditar-gobernar-wortrre-historico --strict
```

Build .NET completo no aplica si el diff queda limitado a tooling PowerShell, OpenSpec, docs y context JSON.
