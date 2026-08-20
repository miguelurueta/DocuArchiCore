## Context

- Jira: SCRUM-384 — RECONSTRUCCION-INTEGRADA-MANIFIESTO.
- Decision source: Modelo multi-repo §5.4, RF-12 to RF-25, RNF-03 and RNF-04.
- Previous delivery: SCRUM-382 provides the normalized manifest, dependency,
  validation-plan and attestation contracts; SCRUM-383 prevents
  `orchestrate:new` from materializing satellites.

## Context Reference

- `openspec/context/multi-repo-context.md`
- `openspec/context/repo-catalog.json`
- `Docs/Architecture/MultiRepo/Prompts/PROMPT-09-reconstruir-workspace-completo-desde-repos-git.md`
- `Docs/Architecture/MultiRepo/Prompts/Implementacion-Integracion-MultiRepo/PROMPT-12-manifest-reconstruccion-integrada-segura.md`

## Design

`multirepo-manifest.ps1` remains the sole manifest implementation. It imports
the SCRUM-382 normalization helpers and makes the final-manifest contract
operational: seven catalog repositories, canonical remotes, 40-hex SHA,
`functional_commit`, normalized digest and a source classification. A temporary
bare Git scratch repository verifies an SHA from the authorized remote without
mutating a development checkout. A final source is an allowed merged base or a
named, explicitly approved integration branch; an open dependency can never be
used as a final input.

`workspace-reconstruct.ps1` retains its legacy bootstrap orchestration when no
manifest is provided. With `-ManifestPath`, it validates the target before any
write, creates or reuses only a managed integration workspace, and delegates
all Git materialization to `multirepo-manifest.ps1`. The coordinator is cloned
under the dedicated workspace like every other repository; the caller checkout
is read only. In `-DryRun`, the manifest command produces a plan and no
directory, marker, clone, fetch or checkout is performed.

The integration profile is JSON-versioned and contains the SDK source,
authorized restore/build templates and a reference to a received validation
plan. It deliberately does not duplicate .NET or Node test lists; Prompt 13
supplies the plan and Prompt 14 consumes the same profile in CI.

## Safety and compatibility

- Legacy reconstruction keeps its existing public parameters and behavior.
- Manifest reconstruction rejects the coordinator, its parent workspace and
  unmanaged non-empty destinations.
- Existing managed destinations must contain only catalog repositories, have
  matching origins and no dirty Git state.
- Git tests create bare repositories only beneath the test temporary root;
  neither tests nor production code contact GitHub to prove a fixture.
- Reports use canonical repository names and SHAs, never credentials, local
  absolute paths or raw Git output.

## PR Composition Strategy

Strategy: single_repo

Topology template: none

Final integration PR: DocuArchiCore coordinator PR

Full reconstruct policy: final_pr_only

PR Plan:

| Order | Repo | PR Type | Validation Mode | Depends On | Merge Gate |
|---|---|---|---|---|---|
| 1 | DocuArchiCore | final_integration | full_reconstruct | none (SCRUM-382 y SCRUM-383 archivados) | validation required by branch policy |

## Verification

The focused suite uses seven local bare remotes. It proves cardinality,
canonical remote/name/SHA rejection, inaccessible SHA, immutable materialized
heads after a satellite advances, a dirty caller workspace, unsafe targets,
non-mutating dry run and sanitized profile/report fields. Existing manifest,
workspace reconstruction, contract and dependency-state suites remain part of
the regression set.
