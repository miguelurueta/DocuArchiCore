# jira-scrum-293 Specification

## Purpose
TBD - created by archiving change scrum-293-agente-resp-context-history-api-index. Update Purpose after archive.
## Requirements
### Requirement: Traceability to Jira issue
The system MUST keep traceability between this OpenSpec change and Jira issue SCRUM-293.

#### Scenario: Change references Jira issue
- **WHEN** a reviewer opens the change artifacts
- **THEN** proposal and design identify Jira issue SCRUM-293

### Requirement: Backend update rules baseline
Backend update requests MUST follow repository, architecture and testing constraints defined in openspec/context/OPSXJ_BACKEND_RULES.md.

#### Scenario: Missing implementation constraints
- **WHEN** proposal/design/tasks are reviewed
- **THEN** they explicitly include route confirmation, interface policy, DI registration, AppResponses/try-catch and test requirements

### Requirement: Administrative historical context indexation API
The system MUST expose internal administrative HTTP endpoints under `api/GestionCorrespondencia/respuestas/contexto-historico/indexacion/*` to operate historical context construction without modifying the read-only tool-calling query endpoint.

#### Scenario: Administrative endpoints are available
- **WHEN** an authorized technical operator calls the indexation API
- **THEN** the API exposes `POST backfill`, `POST reindexar`, `POST reconciliar`, `GET estado` and `POST reintentar-fallidos`
- **AND** the existing `POST api/GestionCorrespondencia/respuestas/contexto-historico` endpoint remains read-only and does not trigger construction jobs

#### Scenario: Controller respects architecture boundary
- **WHEN** the controller receives any administrative request
- **THEN** it validates authentication, technical permission, `defaulalias`, `usuarioid`, limits and request shape
- **AND** it delegates operational execution to `IRespuestaHistoricalContextIndexacionAdminService`
- **AND** it does not contain SQL, direct repository access, document extraction, checkpoint mutation or batch loops

### Requirement: Administrative operation contracts
Mutable administrative operations MUST return `AppResponses<RespuestaHistoricalIndexacionOperationResponseDto>` with sanitized operational evidence.

#### Scenario: Backfill request is accepted or completed
- **WHEN** `POST .../indexacion/backfill` receives a valid request
- **THEN** it uses bounded `batchSize`, optional range, optional `tramiteDocumento`, `dryRun`, `force` and `reason`
- **AND** `force=true` without `reason` is rejected
- **AND** `dryRun=true` does not persist context data or advance checkpoints

#### Scenario: Reindex request is processed
- **WHEN** `POST .../indexacion/reindexar` receives a valid `idRespuestaRadicado`
- **THEN** the service reprocesses only that response range
- **AND** it records a `reindexed` event without deleting prior events

#### Scenario: Reconciliation request is bounded
- **WHEN** `POST .../indexacion/reconciliar` is called
- **THEN** it requires a time window or ID range
- **AND** `maxRegistros` is bounded by an internal maximum
- **AND** `dryRun=true` reports operational results without modifying the read model

#### Scenario: Retry failed request is bounded
- **WHEN** `POST .../indexacion/reintentar-fallidos` is called
- **THEN** it queries only failed operational events within the configured maximum
- **AND** it records `retry_failed` events for auditability

### Requirement: Operational status endpoint
The system MUST expose sanitized operational status for historical context indexation.

#### Scenario: Status is queried
- **WHEN** `GET .../indexacion/estado` is called by an authorized technical operator
- **THEN** the response includes latest checkpoint, current mode, capability, recent operations, pending count, failed count, stale count, lag evidence, sanitized recent errors and average duration
- **AND** it does not expose document content, bytes, physical paths, temporary URLs, tokens, passwords, connection strings or sensitive SQL

### Requirement: Operational persistence and events
Administrative operations MUST use existing Dapper repository boundaries for operational persistence.

#### Scenario: Operation is recorded
- **WHEN** an administrative operation runs
- **THEN** it writes or reads operational data through repositories based on `IDapperCrudEngine`, `DapperCrudEngine` and `QueryOptions`
- **AND** operation summaries use `ra_context_history_index_operation`
- **AND** detailed events use `ra_context_history_context_events.operation_id` as the logical operation correlation

### Requirement: Technical security and observability
The administrative API MUST require explicit technical authorization and emit sanitized operational logs.

#### Scenario: Technical permission is missing
- **WHEN** a caller is authenticated but does not have an accepted technical role or permission claim
- **THEN** the controller returns a forbidden `AppResponses<T>` response with `CTX_HIST_INDEX_FORBIDDEN`

#### Scenario: Operation is logged
- **WHEN** any administrative endpoint completes
- **THEN** logs include `requestId`, `operationId`, `usuarioId`, `defaultDbAlias`, endpoint, mode, `dryRun`, `force`, success and meta status
- **AND** logs do not include document content, extracted text, bytes, physical paths, URLs, tokens, passwords, connection strings or sensitive SQL

### Requirement: Technical documentation path
Technical documentation for this change MUST use the ContextoHistorico documentation path requested for SCRUM-293.

#### Scenario: Documentation is created or updated
- **WHEN** technical documentation is produced for SCRUM-293
- **THEN** the documentation is placed under `Docs/<Dominio>/<Componente>/AgentContext/ContextoHistorico/SCRUM-000-resumen-del-asunto/`
- **AND** the canonical API operation document is placed under `Docs/Architecture/GestionRespuesta/Respuestas/AgentContext/ContextoHistorico/API-Operativa-Indexacion-Contexto-Historico.md`

