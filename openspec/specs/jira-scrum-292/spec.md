# jira-scrum-292 Specification

## Purpose
TBD - created by archiving change scrum-292-agente-resp-context-history-gobierno. Update Purpose after archive.
## Requirements
### Requirement: Traceability to Jira issue
The system MUST keep traceability between this OpenSpec change and Jira issue SCRUM-292.

#### Scenario: Change references Jira issue
- **WHEN** a reviewer opens the change artifacts
- **THEN** proposal and design identify Jira issue SCRUM-292

### Requirement: Backend update rules baseline
Backend update requests MUST follow repository, architecture and testing constraints defined in openspec/context/OPSXJ_BACKEND_RULES.md.

#### Scenario: Missing implementation constraints
- **WHEN** proposal/design/tasks are reviewed
- **THEN** they explicitly include route confirmation, interface policy, DI registration, AppResponses/try-catch and test requirements

### Requirement: Historical context governance states
The historical response context governance layer MUST expose deterministic `contextStatus` rules for `ready`, `partial`, `empty`, `stale`, and `failed`.

#### Scenario: Context is ready
- **WHEN** compatible historical context exists, required primary documents are processed or not required, and no blocking extraction or synchronization error exists
- **THEN** the context status is `ready`
- **AND** the response includes minimum metadata explaining the status rule, source evidence and tool-calling impact

#### Scenario: Context is partial
- **WHEN** useful historical context exists but documents, attachments, extraction or indexing are incomplete
- **THEN** the context status is `partial`
- **AND** the response includes technical warnings that allow the caller to avoid treating the context as fully reliable

#### Scenario: Context is empty
- **WHEN** no compatible historical context exists for the authorized filters
- **THEN** the context status is `empty`
- **AND** the response does not expose document content, physical paths or SQL details

#### Scenario: Context is stale
- **WHEN** the read model is behind the source data or checkpoint
- **THEN** the context status is `stale`
- **AND** the response exposes freshness evidence without exposing sensitive source content

#### Scenario: Context failed
- **WHEN** a technical error prevents trusting the historical context
- **THEN** the context status is `failed`
- **AND** the error uses the project error catalog conventions with `requestId`, `Code` and `UserMessage`

### Requirement: Historical context quality and prioritization
The governance layer MUST calculate quality, completeness, freshness and classification confidence scores and MUST prioritize candidates using stable identifiers before weaker classification fields.

#### Scenario: Scores are calculated
- **WHEN** historical context candidates are evaluated
- **THEN** the result includes `qualityScore`, `completenessScore`, `freshnessScore` and `classificationConfidence`
- **AND** low scores are explainable by missing documents, failed extraction, stale data or weak classification evidence

#### Scenario: Candidates are prioritized by evidence
- **WHEN** multiple historical candidates are available
- **THEN** exact `idRespuestaRadicado` evidence has priority over `idTareaWf`, `radicado`, `TRAMITE_DOCUMENTO` and recency
- **AND** `TRAMITE_DOCUMENTO` is never used as the only unique identifier

### Requirement: Possible misclassification detection
The governance layer MUST detect possible user misclassification without changing the source transaction classification.

#### Scenario: Candidate exists in another tramite
- **WHEN** a relevant historical candidate is found under a different `TRAMITE_DOCUMENTO`
- **THEN** the result includes `possibleMisclassification`
- **AND** the result includes `candidateTramites`
- **AND** the source tramite is not modified automatically

### Requirement: Semantic search remains optional and governed
Semantic search or embeddings MUST NOT be required for the MVP and, if designed, MUST be bounded by structured filters and permissions.

#### Scenario: MVP runs without semantic search
- **WHEN** semantic search infrastructure is unavailable
- **THEN** the MVP still works with relational read model queries and deterministic rules

#### Scenario: Semantic search is proposed
- **WHEN** semantic retrieval is enabled in a later phase
- **THEN** retrieval is scoped first by permissions, metadata, `TRAMITE_DOCUMENTO`, `radicado`, task or response identifiers
- **AND** semantic ranking is applied only over authorized fragments
- **AND** the design documents what text is vectorized, where it is stored, how it is versioned and how it combines with relational filters

### Requirement: Retention, versioning and reconstruction policy
The implementation MUST define retention, versioning, reindexing and reconstruction rules for historical context data.

#### Scenario: Retention policy is evaluated
- **WHEN** operational events, summaries or fragments are candidates for deletion
- **THEN** records are retained unless an approved retention policy allows deletion
- **AND** the decision is auditable

#### Scenario: Algorithm version changes
- **WHEN** extraction, scoring or governance logic changes version
- **THEN** affected read model records can be marked for reindexing
- **AND** the read model can be reconstructed from source data without losing audit evidence

### Requirement: Governance observability and sensitive data controls
The governance layer MUST emit operational evidence without logging sensitive document data.

#### Scenario: Governance event is recorded
- **WHEN** historical context is evaluated
- **THEN** logs or events include `requestId` or `correlationId`, `usuarioId` when available, `idRespuestaRadicado`, `contextStatus`, scores, `possibleMisclassification`, `durationMs`, `errorCode` and `metaStatus`
- **AND** events that reference sources include stable source or fragment identifiers when applicable

#### Scenario: Sensitive data is excluded from logs
- **WHEN** governance logs or events are written
- **THEN** they do not include tokens, passwords, connection strings, document content, sensitive SQL, bytes, physical paths or full extracted text

### Requirement: Technical documentation path
Technical documentation for this change MUST use the AgentContext documentation path.

#### Scenario: Documentation is created or updated
- **WHEN** technical documentation is produced for SCRUM-292
- **THEN** the documentation is placed under `Docs/<Dominio>/<Componente>/AgentContext/SCRUM-000-resumen-del-asunto/`
- **AND** the context-history governance document is placed under `Docs/Architecture/GestionRespuesta/Respuestas/AgentContext/ContextoHistorico/Gobierno-Calidad-Operacion-Contexto-Historico.md`

