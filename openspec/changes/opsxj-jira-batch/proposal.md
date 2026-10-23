## Why

Publishing prompt folders currently requires temporary agent-written scripts. Durable planning, deduplication, updates and reconciliation must be executable by an operator without an agent and without coupling Jira publication to Git/OpenSpec implementation workflows.

## What Changes

- Add `opsxj:jira-batch` for file/folder plan, apply, update, resume and verify.
- Generate immutable local plans, source hashes, identity mappings and atomic journals automatically.
- Support explicitly configured groups, sprints, assignees, annexes and dependencies; never infer blocking order from filenames.
- Validate remote metadata, payload size and collisions before writes; handle ambiguous writes without blind retries.
- Preserve manual description content and detect conflicts in managed content; verify publication by readback.

## Capabilities

### New Capabilities
- `jira-prompt-batch`: Safe, resumable publication and update of prompt files/folders to Jira.

### Modified Capabilities
None. Existing opsxj commands retain their contracts.

## Impact
- Repository: DocuArchiCore only (`Tools/jira-open`, OpenSpec and tooling documentation).
- Existing Jira credentials/configuration reused; Jira REST is consumed, no ASP.NET API changes.
- Node built-ins and Windows PowerShell wrapper; no additional package dependency.
- No live Jira mutations, Git pushes, CI/workflow dispatch or merge as part of implementation verification.
