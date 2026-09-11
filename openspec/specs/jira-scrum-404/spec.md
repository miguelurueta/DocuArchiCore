# jira-scrum-404 Specification

## Purpose
TBD - created by archiving change scrum-404-correccion-campo-radicado. Update Purpose after archive.
## Requirements
### Requirement: RQ-01 Semántica explícita del contexto
The system MUST keep `resolutionSource=RADICACION|WORKFLOW`, `sourceModule=CONSULTA` and `campoRadicado=ENLASE` independent and MUST NOT infer one from another.

#### Scenario: Contexto de Radicación válido
- **WHEN** an authorized caller supplies a radicado, `resolutionSource=RADICACION`, an optional matching `tipo`, and omitted or `CONSULTA` sourceModule
- **THEN** the API resolves only Radicación and returns `sourceModule=CONSULTA`, `campoRadicado=ENLASE` and `documentRelationScope=documentsOnly`

#### Scenario: Fuente ausente o módulo incorrecto
- **WHEN** `resolutionSource` is absent or `sourceModule` differs from `CONSULTA`
- **THEN** the API returns a sanitized catalogued `400` and does not infer a resolver

### Requirement: RQ-02 Relación documental canónica
The system MUST use `ENLASE` as the document-to-radicado relation field; `detalle_gabienete.CAMPO_RADICADO=1` MUST remain an independent storage/indexing concern.

#### Scenario: Índice funcional diferente
- **WHEN** a cabinet configures `NUMERORADICA`, `RECIBOCAJA` or another functional radicado index
- **THEN** context and listing still use `ENLASE` for document relation

### Requirement: RQ-03 Validación física fail-closed
The system MUST validate through trusted metadata that the resolved cabinet physically contains `ENLASE` before returning a ready context.

#### Scenario: Columna ausente
- **WHEN** the resolved cabinet lacks `ENLASE`
- **THEN** the API returns `500 GD_DOCUMENT_CONTEXT_CONFIGURATION_INVALID` without trying alternative columns or exposing infrastructure details

### Requirement: RQ-04 Consulta segura y sin mutaciones
The listing boundary MUST revalidate identity, canonical resource context and CONSULTA policy rather than trust client parameters.

#### Scenario: Contexto interno y parámetros legacy manipulados
- **WHEN** a caller supplies a radicado, an explicit resolutionSource and omits or tampers with legacy cabinet/relation-field values
- **THEN** the server resolves cabinet and `ENLASE` internally, ignores those client values and never enables add, edit, sign, replace or delete

#### Scenario: Listado originado en Workflow
- **WHEN** a caller supplies `resolutionSource=WORKFLOW`, valid route/task identifiers and an authenticated workflow alias
- **THEN** the server selects only the Workflow resolver and does not query Radicación as fallback

### Requirement: RQ-05 Compatibilidad, observabilidad y errores
The correction MUST preserve the endpoint/envelope, sanitized error catalog, requestId and structured telemetry, and classify known invalid metadata as configuration errors.

#### Scenario: Consumidor compatible
- **WHEN** a caller uses the explicit contract
- **THEN** response shape and CONSULTA read-only behavior remain backward compatible

### Requirement: RQ-06 Evidencia verificable
The change MUST include focal, contract, repository, security and live API E2E evidence following `openspec/context/OPSXJ_BACKEND_RULES.md`.

#### Scenario: Gate final real
- **WHEN** implementation is complete
- **THEN** `2500496700021` completes GET-to-POST with at least one document and `2600496700085` has its real outcome recorded without fabricated expectations

