## Context

See `proposal.md` for the motivation. The effective route is already resolved
from `INICIO_TAREAS_WORKFLOW.Rutas_Workflow_id_Ruta` by using the server claim
`defaulaliaswf`. The DTO currently places that value under
`ContextoDocumental`, while `IdTareaWorkflow` is at the root of the response.

The established configured-route field is sourced independently from
`tipo_doc_entrante.id_ruta`; it is document metadata and must never be used as
a fallback for the effective route.

## Context Reference

- `openspec/context/multi-repo-context.md`: `MiApp.DTOs` is referenced by
  `MiApp.Services`, `DocuArchi.Api` and the coordinator test project.
- `openspec/context/OPSXJ_BACKEND_RULES.md`: retain `AppResponses`, the
  existing sanitised error contract, interfaces and unit/contract testing.
- Affected repositories are `MiApp.DTOs`, `MiApp.Services`, `DocuArchi.Api`
  for integration validation, and `DocuArchiCore` for tests, OpenSpec and
  technical documentation.

## Goals / Non-Goals

**Goals:**

- Add an additive root-level effective-route field beside `IdTareaWorkflow`.
- Preserve the distinction between effective workflow state and document
  configuration.
- Preserve existing JSON consumers while documenting their migration target.
- Update the existing SCRUM-365 technical contract, unit/contract tests and
  live E2E expectations.

**Non-Goals:**

- No new endpoint, controller, query, table, model or database migration.
- No new workflow lookup or change to the `defaulaliaswf` claim behavior.
- No removal of the published nested route field in this compatibility release.
- No UI consumer change in this scope.

## Decisions

### Add root DTO property and retain a deprecated compatibility alias

`RadicacionPendienteEstadoActivoDto.IdRutaWorkflow` will receive the existing
resolved effective-route value. `ContextoDocumental.IdRutaWorkflow` stays in
this release as a deprecated JSON compatibility alias with the exact same
nullable value.

This is chosen over immediately moving/removing the nested field because the
endpoint already publishes it and the request requires additive compatibility.
The clean no-duplication target requires a later versioned contract or an
explicit breaking-change approval after consumers migrate.

### Keep configured route in document context

`IdRutaWorkflowConfigurada` remains in `ContextoDocumental` because it is
document-type configuration from `tipo_doc_entrante.id_ruta`. It remains
nullable and never substitutes `IdRutaWorkflow`.

### Reuse the existing neutral workflow resolver

The service continues to call `IWorkflowRouteLookupService` using the active
task and server Workflow alias. No document repository may query workflow
tables directly and no controller may access persistence.

### No controller implementation change

The endpoint already delegates the required claims and returns the generic
DTO. Swagger changes automatically from the DTO shape; the API project is
compiled and its Swagger endpoint is validated to prove this integration.

## Risks / Trade-offs

- [Temporary duplicate effective-route values] -> Document the nested field as
  deprecated, add contract assertions of equality and define the root property
  as the only target for new consumers.
- [External consumers may rely on naming/casing] -> Preserve the existing web
  JSON naming policy: C# `IdRutaWorkflow` serializes as `IdRutaWorkflow` because the API
  intentionally preserves PascalCase for DTO properties.
- [Workflow alias or route missing] -> Keep the established controlled metadata
  statuses and return null; do not use configured metadata as a fallback.
- [Cross-repository reference mismatch] -> Build the full workspace and validate
  Swagger after the DTO and service projects compile.

## Migration Plan

1. Publish the root `IdRutaWorkflow` as an additive field.
2. Keep the nested field with a deprecation note in the API contract and
   technical documentation.
3. Migrate known consumers and E2E assertions to the root field.
4. Before any removal, inventory consumers and create a versioned endpoint or
   obtain explicit approval for a breaking change.

## Publication Gate

As of 2026-08-07, all implementation tasks and local validations are complete, but the
change remains uncommitted and unmerged in the affected repositories. It MUST NOT be
archived as a delivered remote change or treated as deployed until coordinated commits,
pull requests, CI validations and merges complete for `MiApp.DTOs`, `MiApp.Services` and
`DocuArchiCore`. The live E2E evidence is local integration evidence and must be repeated
from the merged artifact.

## Open Questions

- The date or version for retiring the deprecated nested field remains a product
  decision; it does not alter this additive implementation or its task breakdown.
