## Context

SCRUM-371 hardens OPSXJ only. The pre-existing archive worktree is the source
of truth once the change has been moved; the caller checkout remains unchanged
until GitHub merges the archive PR.

## Design

`validation-evidence.json` is committed in the active change and copied by the
normal OpenSpec archive move. `Tools/jira-open/.opsxj/reports` is retained as a
cache but cannot override versioned evidence.

Archive state records `state`, a managed-local `worktreePath`, branch, PR URL
and number, archive SHA, preparation timestamp and remote-verification
timestamp. A resume first detects an archive directory in the checkout or the
persisted worktree metadata. It then reports exactly one of:
`archive_pr_pending`, `ci_pending`, `ready_to_merge`,
`remote_verification_pending`, or `completed`.

`-AutoMerge` is guarded by the GitHub check snapshot. Only a successful
snapshot can call merge. Jira is queried and transitioned only after remote
archive verification passes and confirms that the active remote path is absent.

`flow-metrics.json` is written into the archive commit. It has phase state,
timestamps and duration fields for planning, publication, dependency wait, CI,
merge, evidence, archive and Jira. Later remote state is exposed read-only in
the archive result and `orchestrate:status`, avoiding an extra archive PR just
to rewrite metrics.

## PR Composition Strategy

Strategy: single_repo

Allowed values:
- docs_only
- single_repo
- multi_repo_independent
- multi_repo_compatible_sequence
- multi_repo_breaking_sequence

Final integration PR: https://github.com/miguelurueta/DocuArchiCore/pull/501

Full reconstruct policy: final_pr_only

PR Plan:

| Order | Repo | PR Type | Validation Mode | Depends On | Merge Gate |
|---|---|---|---|---|---|
| 1 | DocuArchiCore | final_integration | full_reconstruct | none | Multi Repo Backend Build success |

## Safety and compatibility

- No direct push to `main`, force push, reset, clean, restore or stash.
- Managed worktrees are removed only after a completed result; unsafe paths are
  never persisted as archive worktree paths.
- Existing cache-only evidence remains readable when no versioned evidence is
  available.
- API, frontend, DI, database and satellite code changes are out of scope.
