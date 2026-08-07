## Purpose

Expone la ruta Workflow efectiva del estado activo en la raíz de la respuesta,
separada de la configuración documental y sin romper consumidores publicados.

## ADDED Requirements

### Requirement: Effective workflow route at response root

The active-state endpoint SHALL expose `IdRutaWorkflow` directly in `data`,
alongside `IdTareaWorkflow`, as a nullable integer representing the route
associated with the active workflow task.

#### Scenario: Active task resolves to a workflow route

- **WHEN** the active Radicación row has a positive workflow task and its route
  is available in the Workflow database
- **THEN** `data.IdRutaWorkflow` equals the route associated with that task

#### Scenario: Active task route is unavailable

- **WHEN** the active row has no task, the Workflow alias is unavailable, or
  the active task has no valid route
- **THEN** `data.IdRutaWorkflow` is null and is not replaced by configured
  document metadata

### Requirement: Configured document route remains semantically separate

The endpoint SHALL preserve `IdRutaWorkflowConfigurada` only as nullable
document configuration metadata, independent from the effective workflow route.

#### Scenario: Effective and configured routes differ

- **WHEN** the route of the active task differs from the document-type route
- **THEN** `data.IdRutaWorkflow` returns the task route and
  `data.ContextoDocumental.IdRutaWorkflowConfigurada` returns the configured
  document route

### Requirement: Additive migration for the nested effective route

The endpoint SHALL preserve the published
`data.ContextoDocumental.IdRutaWorkflow` field during the compatibility
transition, with the same value as `data.IdRutaWorkflow` and explicit
deprecation documentation.

#### Scenario: Existing consumer reads the legacy field

- **WHEN** an existing consumer reads
  `data.ContextoDocumental.IdRutaWorkflow`
- **THEN** it receives the same nullable effective route as
  `data.IdRutaWorkflow` without a removed or renamed response field

#### Scenario: Consumer migrates to the root field

- **WHEN** a consumer adopts the current contract
- **THEN** it reads the effective route from `data.IdRutaWorkflow` and treats
  the nested effective-route field as deprecated

### Requirement: Document-oriented contextual boundary

The endpoint SHALL document `ContextoDocumental` as the container for cabinet,
procedure and document-configuration metadata, while the nested effective route
exists only as a deprecated compatibility alias during this transition.

#### Scenario: New integration reads workflow data

- **WHEN** a new client needs the active workflow route
- **THEN** it obtains it from the root `data.IdRutaWorkflow` rather than from
  `ContextoDocumental`
