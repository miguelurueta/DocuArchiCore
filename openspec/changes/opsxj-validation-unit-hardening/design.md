## Context

See [proposal.md](proposal.md) for the motivation. The current detector finds
the first active `build-manifest.json` and then falls back to the newest
archive; it therefore has no causal link between an incoming PR and its
manifest. The reusable workflow configures Node but does not install
`Tools/e2e-agent` dependencies. `orchestrate:status` reads persisted state that
can lag GitHub, and archived state treats missing metrics and obsolete PR
composition checks as warnings.

The current repository is the coordinator only. Its physical multi-repository
topology, project references and canonical remotes are in
`openspec/context/multi-repo-context.md`; backend governance remains in
`openspec/context/OPSXJ_BACKEND_RULES.md`. This change modifies no API, DTO,
database, service or satellite source code.

## Context Reference

`openspec/context/multi-repo-context.md` was regenerated for this proposal.
The immutable reconstruction continues to materialize `DocuArchiCore` with
`DocuArchi.Api`, `DocuArchiCore.Abstractions`, `MiApp.DTOs`, `MiApp.Models`,
`MiApp.Repository` and `MiApp.Services` at catalog-authorized SHAs. CI receives
read access through a least-privilege credential or approved runner; repository
visibility is never part of dependency resolution.

## Goals / Non-Goals

**Goals:**

- Make one validation unit the sole authority for a functional CI run.
- Preserve causal validation evidence after final PR merge and through archive.
- Make failures classifiable and retries idempotent.
- Separate a ticket's focal signal from global-regression noise.
- Make archive state measurable, reconciled and truthful.

**Non-Goals:**

- Rewrite the application or change SCRUM-391's functional implementation.
- Treat a waiver as a way to hide failed CI or waive integrity/security/build
  failures.
- Retroactively invent metrics unavailable in historical runs.
- Automatically remove user worktrees or arbitrary `.tmp` content.

## Decisions

### D-01: Introduce a versioned validation-unit contract

Each functional change will contain `validation-unit.json`, adjacent to its
`build-manifest.json`. Version 2 carries identity rather than allowing CI to
discover it:

```json
{
  "schemaVersion": 2,
  "issueKey": "SCRUM-391",
  "changeName": "scrum-391-correcion-consulta-previa",
  "manifest": { "path": "openspec/changes/<change>/build-manifest.json", "digest": "sha256:..." },
  "functional": { "coordinatorSha": "<40-sha>", "materializedHeads": [] },
  "profiles": [
    { "id": "backend-build", "scope": "required" },
    { "id": "dotnet-focal", "scope": "focal", "selectors": [] },
    { "id": "node-e2e-focal", "scope": "focal", "selectors": [] }
  ],
  "finalIntegration": { "repository": "miguelurueta/DocuArchiCore", "pr": null, "headSha": null, "mergeSha": null },
  "unitId": "sha256:..."
}
```

The generator computes `unitId` from canonical JSON excluding the field itself.
The contract validator rejects unknown profiles, duplicate selectors, relative
path escapes, stale digest, unauthorized repository/remotes and null identity
on a functional unit. Commands are not free text: each profile maps to a
versioned runner implementation and selectors are data.

**Why:** a change-scoped contract is reproducible and reviewable. The current
`find | head` approach is neither.

**Alternative rejected:** pick the newest or only active manifest. Multiple
active changes make that inherently nondeterministic; adding sort order only
makes the wrong result repeatable.

### D-02: Resolve CI input solely from the exact event range

The detector parses the whole PR range. It chooses either one
`validation-unit.json`/manifest pair in that range, one explicit archive unit,
or the documentation-only path; anything else is blocked. `workflow_dispatch`
requires a typed `validation_unit_path` input. The fallback scan of active and
archived manifests is removed.

For a docs-only commit, the detector emits `docs-structure` without a manifest.
For a functional unit, it validates the contract before allocating the heavy
runner. Thus no arbitrary old manifest can affect restore or `NuGet.config`.

### D-03: Preserve evidence as a GitHub check bound to the integration PR

At CI completion, the gate creates a durable check run named
`OPSXJ Validation Unit / <unitId-short>` on the final integration PR head SHA.
Its external ID and structured output contain unit ID, manifest digest,
materialized SHA fingerprint, per-profile conclusions and workflow/run URL.
The static `Merge policy gate` remains the branch-protection check.

`orchestrate:reconcile` obtains the final PR's head SHA, merge SHA and durable
unit check from GitHub, verifies that the merged SHA is an ancestor of the
archive base, and persists those observed facts. Archive CI then verifies the
same check and identity. Actions artifacts are optional diagnostics only, never
the archive's required proof; their expiration cannot make a valid merge
unarchivable.

**Alternative rejected:** recover an artifact by `runId` from
`orchestration-state.json`. SCRUM-391 demonstrates that the run ID can be
empty/stale, and artifact retention is not durable evidence.

### D-04: Use a declarative profile matrix and an aggregate result file

The reusable workflow first reconstructs the frozen workspace and runs one
bootstrap step per selected runtime. Node uses
`npm ci --prefix Tools/e2e-agent`; `actions/setup-node` caches using that
lockfile. The profile runner executes all selected profiles with captured exit
status and emits `profile-results.json` even when one fails. The gate consumes
that file and produces a result for build, unit focal, E2E focal, E2E global
and tooling independently.

`dotnet-focal` and `node-e2e-focal` selectors are part of the unit contract.
The scheduled workflow owns `dotnet-regression-global` and
`node-e2e-regression-global`; it does not run as a side effect of a focal PR.

**Alternative rejected:** one global `dotnet test`/`node --test` command in the
PR gate. It gives a false attribution boundary and stops at the first error.

### D-05: Treat state as a projection of a monotonic event log

`orchestration-state.json` gets `lifecycleEvents[]`, each with sequence,
transition, UTC instant, source, remote fingerprint and correlation ID. The
state and `sync.md` are projections. `orchestrate:reconcile <issue>` is
read-only; `--write` atomically writes both projections only when the semantic
remote fingerprint differs, and appends an audit record without secrets.

Archive invokes read-only reconciliation before its single archive commit. A
metrics reducer derives phase durations, retries and blocker causes from the
events and remote PR/check timestamps. Unknown historic time is represented as
`not_available` plus reason—never as zero. Archive validation requires both
the snapshot and schema-valid metrics. Archived status returns `N/A` for gates
that only govern active publication.

### D-06: Make the policy gate the sole merge decision and formalize waiver

`waiver.json` is versioned under the change and contains waiver ID, PR number,
head SHA, allowed check IDs/failure codes, reason, substitute test evidence,
approver, approval source, created/expiry timestamps and scope. CI verifies
the approver against the configured team/Code Owners and rejects expiry,
mismatch or a non-waivable category. It reports the original check red and the
policy gate as `WAIVED`; the archive records that fact.

Manifest identity, source integrity, undeclared gitlinks, security checks,
bootstrap failures and compilation failures are non-waivable. A waiver has a
short configured maximum lifetime and is one PR/head only.

### D-07: Replace temporary public repositories with explicit capacity

Remove `-TemporaryPublicRepos`, all visibility mutation functions, related
tests and documentation. The CI configuration selects either paid private
GitHub-hosted capacity or a private ephemeral self-hosted runner label, while
the existing fine-grained read token accesses satellite repositories. Absence
of capacity is a classified operational failure; it cannot mutate visibility.

### D-08: Split orchestration into phase contracts

`discover` writes a normalized issue/impact/dependency snapshot; `propose`
creates OpenSpec artifacts; `apply` owns approved workspace preparation;
`publish` owns PRs and validation; `reconcile` projects remote facts; `archive`
only closes a reconciled unit. `orchestrate:new` becomes a compatibility
wrapper for `discover → propose` and stops before any remote mutation.

Each phase records its input contract digest and output digest. A retry with
the same input yields `unchanged`; changed input is a new explicit decision,
not an implicit reinterpretation.

### D-09: Remove the malformed gitlink safely

`.tmp/DocuArchiCore.Front` is an index entry with mode `160000`, but the
repository has no `.gitmodules`; it is not a valid submodule. The remediation
removes that exact path from the index, adds an anchored `.tmp/` ignore rule,
and adds a preflight scan that rejects undeclared gitlinks. It does not recurse
delete `.tmp` or any local working directory.

## Risks / Trade-offs

- [Dynamic durable check needs `checks: write`] → grant only to the trusted
  workflow and verify check external ID against the unit contract.
- [Multiple profile results make a run longer] → retain shared reconstruction,
  run independent profiles after bootstrap and reserve full regression for
  scheduled capacity.
- [Historical archives lack event data] → backfill only GitHub-observable facts
  and explicitly label unavailable durations; no synthetic success.
- [Removal of temporary-public option exposes capacity gaps] → provision runner
  capacity before making the compatibility path fail closed.
- [A waiver may be abused] → bind it to SHA, authorized reviewer, category and
  expiry, and make it visible in the only required merge-policy result.

## Migration Plan

1. Add contract validators and fixture tests in shadow mode; emit the selected
   unit and profile results without changing branch protection.
2. Repair the tracked gitlink and add the hygiene preflight. Introduce
   `validation-unit.json` v2 for every new functional change; old units remain
   readable only for historical status.
3. Add durable unit checks, reconciliation and metrics reducer. Backfill
   SCRUM-391 through a metadata-only repair PR using GitHub facts for #554;
   unavailable historic timing is labelled, not invented.
4. Provision private CI capacity, remove visibility mutations and make the
   new `Merge policy gate` required. Enable the waiver verifier at the same
   time; no implicit admin bypass is part of the flow.
5. Replace `orchestrate:new` remote side effects with phase commands, publish
   migration guidance, and remove the legacy manifest resolver after the first
   release cycle.

Rollback is configuration-first: retain parsing support for v1 status and
disable the new required check only if the previous protected workflow remains
available. Never restore visibility mutation or heuristic archive-manifest
selection.

## Open Questions

None. Runner choice is a deployment configuration (paid private hosted versus
approved ephemeral self-hosted), not a behavior that changes this design.
