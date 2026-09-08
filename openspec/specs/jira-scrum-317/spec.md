# jira-scrum-317 Specification

## Purpose
TBD - created by archiving change scrum-317-actualizacion-api-lista-documentos-anexo. Update Purpose after archive.
## Requirements
### Requirement: Traceability to Jira issue
The system MUST keep traceability between this OpenSpec change and Jira issue SCRUM-317.

#### Scenario: Change references Jira issue
- **WHEN** a reviewer opens the change artifacts
- **THEN** proposal and design identify Jira issue SCRUM-317

### Requirement: Backend update rules baseline
Backend update requests MUST follow repository, architecture and testing constraints defined in openspec/context/OPSXJ_BACKEND_RULES.md.

#### Scenario: Missing implementation constraints
- **WHEN** proposal/design/tasks are reviewed
- **THEN** they explicitly include route confirmation, interface policy, DI registration, AppResponses/try-catch and test requirements

### Requirement: Legacy endpoint compatibility
The system MUST keep the legacy endpoint `GET /api/GestionCorrespondencia/solicita-documentos-adjuntos-respuesta-radicado?idRespuestaRadicado={id}` returning `AppResponses<List<DocumentoAdjuntoRespuestaRadicadoDto>>`.

#### Scenario: Legacy route returns anexos respuesta
- **WHEN** an authenticated caller sends a valid `idRespuestaRadicado`, `defaulalias` and numeric `usuarioid`
- **THEN** the endpoint returns only records from `ra_anexos_respuesta` filtered by `ra_respuesta_radicado_ID_RESPUESTA_RADICADO`
- **AND** it does not call the generic `ListaDocumentosRadicados` query.

### Requirement: Canonical REST endpoint
The system MUST expose `GET /api/gestion-correspondencia/respuestas/{idRespuestaRadicado}/documentos-adjuntos` with a paginated response.

#### Scenario: Canonical route returns paginated contract
- **WHEN** the caller sends `page`, `pageSize`, `sortField`, `sortDir` and `includeTotal`
- **THEN** the response is `AppResponses<DocumentoAdjuntoRespuestaRadicadoListDto>`
- **AND** `data.Items` contains `TipoAdjunto = AnexoRespuesta`, `PermiteVisualizar`, `PermiteEliminar`, `IdImagen`, `Gabinete` and `NombreArchivo`.

### Requirement: Claim and access validation
Both endpoints MUST validate `defaulalias`, numeric positive `usuarioid`, positive `idRespuestaRadicado` and an explicit access guard before returning canonical data.

#### Scenario: Missing or invalid claims
- **WHEN** `defaulalias` is missing, `usuarioid` is missing/non-numeric, or `idRespuestaRadicado <= 0`
- **THEN** the API returns a validation response and does not query annex rows.

#### Scenario: Unauthorized response
- **WHEN** the access guard determines the response radicado is not available to the caller
- **THEN** the canonical endpoint returns HTTP 403 with `meta.Status = forbidden`.

### Requirement: Pagination and sorting
The canonical listing MUST normalize pagination and allow only safe sort fields.

#### Scenario: Pagination defaults and max page size
- **WHEN** page/pageSize are omitted or invalid
- **THEN** page defaults to 1 and pageSize defaults to 25
- **AND** pageSize is capped at 100.

#### Scenario: Sort allowlist
- **WHEN** sortField is not one of `idAnexoRespuesta`, `idImagen`, `nombreArchivo`, `gabinete`
- **THEN** the service normalizes sorting to `idAnexoRespuesta DESC`.

### Requirement: Repository implementation
Repository reads MUST use `DapperCrudEngine` and `QueryOptions`; SQL values MUST be passed through filters/parameters, not concatenated.

#### Scenario: Repository query shape
- **WHEN** the repository builds the listing query
- **THEN** `QueryOptions.TableName` is `ra_anexos_respuesta`
- **AND** `Filters["ra_respuesta_radicado_ID_RESPUESTA_RADICADO"]` equals the requested response id
- **AND** `Limit`, `Offset`, and `OrderByFields` represent normalized pagination/sort.

