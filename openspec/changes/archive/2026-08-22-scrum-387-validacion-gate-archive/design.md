## Context

SCRUM-386 created immutable plans and remote-attestation artifacts, but the
existing `validation-gate` only checked that the detector returned `ready`.
SCRUM-387 turns the gate into the final, lightweight authority: it never builds,
publishes an attestation or merges a PR.

## Design

1. `detect-plan` resolves the immutable plan and, only for a reuse candidate,
   locates the remote attestation and its workflow-run state.
2. `multirepo-build` runs only when the detector requires a new heavy unit.
3. `validation-gate` runs after the optional reusable workflow. It invokes
   `validation-gate.ps1` with the serialized plan, attestation and remote run
   result. It is the check proposed for future branch protection.
4. The gate compares unit ID, functional SHA, digest, normalized profiles and
   seven materialized heads. It verifies all required check results and accepts a
   skipped result only when its explicit `applicable` flag is false.
5. The gate checks the post-snapshot paths using a closed allowlist. A legacy or
   incomplete attestation is never reused; it needs a fresh validation or the
   documented migration path.
6. Archive writes its operational snapshot, flow metrics and archive intent into
   the dedicated worktree before the single archive commit. Its resume path finds
   the existing PR by the retained branch when the post-commit PR URL is not
   versioned. It requires `Immutable validation gate` and verifies remote main
   before moving Jira to Done.

## Attestation Contract

Schema version 2 contains `origin=remote`, `validationUnitId`, `functionalSha`,
`manifestDigest`, `profiles`, `requiredChecks`, `checkResults`, `runId`,
`conclusion`, `snapshotHeadSha` and `materializedHeads`. Each check result has
`name`, `conclusion` and `applicable`. Dynamic times, local paths and secrets are
excluded. Schema 1 artifacts remain historical evidence but cannot be reused by
the final gate because they lack required-check results.

## Allowlist

| Path family | Reusable after snapshot |
|---|---|
| `Docs/**`, `docs/**` | Yes |
| `openspec/changes/archive/**` | Yes |
| `openspec/specs/<capability>/spec.md` | Yes, only when synchronized by a plan explicitly marked as archive evidence |
| OpenSpec `sync.md`, `architecture-review.json`, `validation-evidence.json` | Yes |
| OpenSpec `operationalSnapshot.json`, `flow-metrics.json`, `orchestration-state.json` | Yes |
| `.cs`, project/solution, manifest, profile, `Tools/**`, workflow | No |

## Safety and rollout

The design retains the archive's managed worktree and caller snapshot checks.
It does not alter visibility or branch rules. Administrative rollout is confined
to the technical documentation and requires explicit authorization after observed
stable runs.

## PR Composition Strategy

Strategy: single_repo

Final integration PR: https://github.com/miguelurueta/DocuArchiCore/pull/533

Full reconstruct policy: final_pr_only

The final integration declaration satisfies the orchestration policy. The
workflow still selects reconstruction only when the immutable plan requires a
heavy profile; allowlisted evidence and archive reuse the prior attestation.

PR Plan:

| Order | Repo | PR Type | Validation Mode | Depends On | Merge Gate |
|---|---|---|---|---|---|
| 1 | DocuArchiCore | final_integration | full_reconstruct | none | Immutable validation gate |
