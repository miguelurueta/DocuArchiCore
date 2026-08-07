# jira-scrum-365 Specification

## Purpose

Corregir el contexto documental de estado activo de Radicación para distinguir
la ruta Workflow efectiva de la ruta configurada del tipo documental.

## Requirements

### Requirement: Traceability to Jira issue
The system MUST keep traceability between this OpenSpec change and Jira issue SCRUM-365.

#### Scenario: Change references Jira issue
- **WHEN** a reviewer opens the change artifacts
- **THEN** proposal and design identify Jira issue SCRUM-365

### Requirement: Backend update rules baseline
Backend update requests MUST follow repository, architecture and testing constraints defined in openspec/context/OPSXJ_BACKEND_RULES.md.

#### Scenario: Missing implementation constraints
- **WHEN** proposal/design/tasks are reviewed
- **THEN** they explicitly include route confirmation, interface policy, DI registration, AppResponses/try-catch, Code/UserMessage/requestId error contract, sanitization and test requirements

### Requirement: Resolve the effective workflow route for an active state
The active-state endpoint MUST return the workflow route stored for its active workflow task when `id_tarea_workflow` is positive.

#### Scenario: Active state has a workflow task
- **WHEN** the active Radicacion row contains a positive task identifier
- **THEN** the effective route is resolved from `INICIO_TAREAS_WORKFLOW.Rutas_Workflow_id_Ruta` using the server workflow alias

#### Scenario: Workflow task route is unavailable
- **WHEN** the active row has a task but its route cannot be resolved
- **THEN** the response returns a null effective route and does not replace it with configured metadata

### Requirement: Preserve configured route metadata separately
The endpoint MUST return `tipo_doc_entrante.id_ruta` only as configured route metadata.

#### Scenario: Configured and effective routes differ
- **WHEN** the task route differs from the type-document route
- **THEN** both values are returned in separate nullable contract properties
