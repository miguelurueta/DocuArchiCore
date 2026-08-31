## Context

See [proposal.md](proposal.md). The archived `jira-scrum-391` contract already
requires `campos[].referencia`. The local DTO and model have no reference
property, the repository interface has no technical-reference query, and the
service maps only visible values. Local sibling clones also do not contain the
four SHA objects recorded in the archived SCRUM-391 manifest, so they cannot be
used as evidence of the historic integration without first materializing the
real remote revisions.

## Context Reference

`openspec/context/multi-repo-context.md` is the cross-repository topology.
`MiApp.Services` consumes `MiApp.DTOs`, `MiApp.Models` and `MiApp.Repository`;
`DocuArchiCore` consumes all of them for coordinator tests. The backend rules
in `openspec/context/OPSXJ_BACKEND_RULES.md` require interfaces, safe errors,
propagated cancellation and focused unit/integration/contract coverage.

## Goals / Non-Goals

**Goals:**

- Return a validated optional reference only on the two SCRUM-391 whitelist
  pairs, preserving all existing visible-field behavior.
- Make the real SHA materialization a prerequisite for build and E2E evidence.

**Non-Goals:**

- Add IDs at the response root or change the request/HTTP route.
- Expose hidden technical columns through detail/query endpoints.
- Generalize the whitelist or create writes/transactions.

## Decisions

### D-01: Nested reference remains the public contract

Add a shared typed reference (`Rol`, `Tipo`, `Id`, `NombreCampoIdDestino`) to
the copyable DTO and its application model. JSON omits it when null. This keeps
the contract additive and lets the client apply visible value and technical ID
atomically.

### D-02: One read model for technical source identifiers

Add `GetReferenciasEspecialesOrigenAsync` to the repository interface and
implementation. It reads, with parameterized `QueryOptions`, the source
radicado constrained by radicado, template, type and authenticated alias, and
projects only `Destinatario_Externo_id_Dest_Ext` and
`Remit_Dest_Interno_id_Remit_Dest_Int`. Add an existence query for external
third parties; reuse the existing internal-user service for active status.

### D-03: Enrich after visible mapping

`BuildCampoMapping` retains its responsibility for visible compatible fields.
An asynchronous enrichment step loads the source identifiers once, validates
them, and attaches a reference only when the corresponding canonical mapped
field exists:

```text
remitente    + external exists  -> tercero_externo / Destinatario_Externo_id_Dest_Ext
destinatario + internal active  -> remitente_interno / Remit_Dest_Interno_id_Remit_Dest_Int
```

Invalid, zero, missing or inactive IDs leave the visible field untouched and
omit the reference. This avoids coupling the generic visible mapper to data
access and preserves the read-only boundary.

### D-04: Validate from the deployed source graph, not local stale clones

Before changes or tests, fetch and materialize the exact remote revisions for
the four satellite repositories plus the coordinator. The new manifest records
those verified SHAs. A build that uses stale sibling branches is not accepted
as validation evidence.

## Risks / Trade-offs

- [Source data can be incomplete] → safe omission of reference; never invent an ID.
- [Internal lookup does not accept `CancellationToken`] → check cancellation
  before and after that legacy call and register its interface evolution as a
  separate compatibility task.
- [Outdated local clones mask the fix] → immutable remote SHA reconstruction is
  mandatory before focused build/E2E.

## Migration Plan

1. Materialize and verify remote source commits in isolated worktrees.
2. Land DTO/model first, repository second, service third, then coordinator
   tests/E2E; merge in that compatible order.
3. Deploy as additive response change. Rollback consists of omitting
   `referencia`; existing clients keep consuming `valor` unchanged.
