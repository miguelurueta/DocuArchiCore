# jira-scrum-289 Specification

## Purpose
TBD - created by archiving change scrum-289-agente-resp-context-history-backfil. Update Purpose after archive.
## Requirements
### Requirement: Traceability to Jira issue
The system MUST keep traceability between this OpenSpec change and Jira issue SCRUM-289.

#### Scenario: Change references Jira issue
- **WHEN** a reviewer opens the change artifacts
- **THEN** proposal and design identify Jira issue SCRUM-289

### Requirement: Backend update rules baseline
Backend update requests MUST follow repository, architecture and testing constraints defined in openspec/context/OPSXJ_BACKEND_RULES.md.

#### Scenario: Missing implementation constraints
- **WHEN** proposal/design/tasks are reviewed
- **THEN** they explicitly include route confirmation, interface policy, DI registration, AppResponses/try-catch and test requirements

### Requirement: Historical response backfill batch service
The system MUST provide a reentrant batch service for historical response context backfill without executing it inside an HTTP request.

#### Scenario: Run a dry-run batch
- **WHEN** the backfill service receives valid options with `dryRun=true`
- **THEN** it reads the effective source batch and returns batch metrics
- **AND** it does not insert operation, context index, document index, event or checkpoint records

#### Scenario: Force execution requires reason
- **WHEN** the backfill service receives `force=true` without `reason`
- **THEN** it rejects the request before reading source data

### Requirement: Historical response source filtering
The source repository MUST read historical response rows by bounded batches and only include effective responses.

#### Scenario: Query effective responses
- **WHEN** a batch is requested
- **THEN** the source query targets `ra_respuesta_radicado`
- **AND** applies `FECHA_RESPUESTA IS NOT NULL`
- **AND** orders by `ID_RESPUESTA_RADICADO` ascending
- **AND** limits the batch size to a safe configured value

### Requirement: Historical document identity
The system MUST build deterministic stable source identifiers for historical response documents.

#### Scenario: Main response document identity
- **WHEN** the source row has `ID_IMAGEN_RESPUESTA`
- **THEN** the main document identity is `historico:principal:{idRespuestaRadicado}:IMP03GESTIONTMP:{idDocumento}`

#### Scenario: Attachment document identity
- **WHEN** an attachment document is resolved
- **THEN** the attachment identity is `historico:anexo:{idRespuestaRadicado}:{idAnexoRespuesta}:{gabinete}:{idDocumento}`

### Requirement: Backfill documentation and validation evidence
The change MUST document implementation details, contracts, tests, diagrams and residual risks in the `ContextoHistorico` documentation route.

#### Scenario: Documentation is reviewed
- **WHEN** a reviewer opens the SCRUM-289 documentation route
- **THEN** it includes technical changes, function parameters, API status, frontend impact, diagrams, tests and PR evidence

