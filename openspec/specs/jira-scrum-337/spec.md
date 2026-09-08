# jira-scrum-337 Specification

## Purpose
TBD - created by archiving change scrum-337-implementacion-contrato-terceros. Update Purpose after archive.
## Requirements
### Requirement: Traceability to Jira issue
The system MUST keep traceability between this OpenSpec change and Jira issue SCRUM-337.

#### Scenario: Change references Jira issue
- **WHEN** a reviewer opens the change artifacts
- **THEN** proposal and design identify Jira issue SCRUM-337

### Requirement: Backend update rules baseline
Backend update requests MUST follow repository, architecture and testing constraints defined in openspec/context/OPSXJ_BACKEND_RULES.md.

#### Scenario: Missing implementation constraints
- **WHEN** proposal/design/tasks are reviewed
- **THEN** they explicitly include route confirmation, interface policy, DI registration, AppResponses/try-catch and test requirements

### Requirement: Terceros permission contract
The terceros/remitentes backend MUST expose UI permission flags derived from JWT claims, not from request mode or frontend-provided values.

#### Scenario: Formulario crear includes JWT permissions
- **WHEN** `POST /api/PlantillaRadicado/terceros/formulario` is called with `modo=crear`
- **AND** the JWT contains `ra.interna.tercero.adicionar`
- **THEN** the response includes `data.Permisos.PuedeAdicionar = true`
- **AND** the remaining flags reflect the other JWT claims.

#### Scenario: Formulario editar requires edit permission
- **WHEN** formulario is called with `modo=editar`
- **AND** the JWT does not contain `ra.interna.tercero.editar`
- **THEN** the API returns `AppResponses<TerceroFormularioResponseDto>` with `meta.Status = TERCEROS_PERMISOS_FORBIDDEN`.

### Requirement: Backend authorization for terceros mutations
The backend MUST enforce tercero permissions before executing create, edit or delete mutations.

#### Scenario: Create without permission is blocked
- **WHEN** `POST /api/PlantillaRadicado/terceros` is called without `ra.interna.tercero.adicionar`
- **THEN** the service operation is not invoked
- **AND** the response is `TERCEROS_PERMISOS_FORBIDDEN`.

#### Scenario: Edit without permission is blocked
- **WHEN** `PUT /api/PlantillaRadicado/terceros/{idRegistro}` is called without `ra.interna.tercero.editar`
- **THEN** the service operation is not invoked
- **AND** the response is `TERCEROS_PERMISOS_FORBIDDEN`.

#### Scenario: Delete without permission is blocked
- **WHEN** `DELETE /api/PlantillaRadicado/terceros/{idRegistro}` is called without `ra.interna.tercero.eliminar`
- **THEN** the service operation is not invoked
- **AND** the response is `TERCEROS_PERMISOS_FORBIDDEN`.

### Requirement: Sensitive autocomplete permission
The terceros autocomplete endpoint MUST require at least one tercero permission because it can expose tercero/remitente data.

#### Scenario: Autocomplete without tercero permissions is blocked
- **WHEN** `POST /api/PlantillaRadicado/terceros/campos/autocomplete` is called
- **AND** the JWT has no tercero permission claim
- **THEN** the API returns `TERCEROS_PERMISOS_FORBIDDEN`
- **AND** no autocomplete query is delegated.

### Requirement: Permission source traceability
The permission implementation MUST keep traceability to the existing RA claim-loading path.

#### Scenario: Claims source remains existing profile
- **WHEN** a reviewer inspects the implementation
- **THEN** the claims are sourced from `perfilar_usuario_radicador` through the existing `RadicacionClaimsBuilder`
- **AND** no new table, model or repository is required for SCRUM-337.

