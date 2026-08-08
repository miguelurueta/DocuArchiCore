# jira-scrum-362 Specification

## Purpose
TBD - created by archiving change scrum-362-permisos-claim-base-administracion. Update Purpose after archive.
## Requirements
### Requirement: Traceability to Jira issue
The system MUST keep traceability between this OpenSpec change and Jira issue SCRUM-362.

#### Scenario: Change references Jira issue
- **WHEN** a reviewer opens the change artifacts
- **THEN** proposal and design identify Jira issue SCRUM-362

### Requirement: Backend update rules baseline
Backend update requests MUST follow repository, architecture and testing constraints defined in openspec/context/OPSXJ_BACKEND_RULES.md.

#### Scenario: Missing implementation constraints
- **WHEN** proposal/design/tasks are reviewed
- **THEN** they explicitly include route confirmation, interface policy, DI registration, AppResponses/try-catch, Code/UserMessage/requestId error contract, sanitization and test requirements

### Requirement: Emit effective administrative permissions in the canonical JWT claim
The Gestor Documental login flow MUST resolve the authenticated internal user
and the server-resolved database alias, then append each effective active
administrative permission as an individual `perm` claim without removing or
renaming legacy permissions.

#### Scenario: Active user profile emits distinct administrative claims
- **WHEN** an authenticated `id_Remit_Dest_Int` has one or more active profiles
  that grant active administrative permissions in the server-resolved alias
- **THEN** the resulting JWT contains one ordinal-distinct `perm` claim per
  active `ADM_*` code and retains its legacy permission claims

#### Scenario: User has no administrative profile
- **WHEN** the authenticated internal user has no active RBAC profile
- **THEN** login succeeds with its legacy claims and emits zero `ADM_*` claims

### Requirement: Administrative source fails closed
The system MUST distinguish a successful empty RBAC result from an unavailable
or incompatible RBAC source. An unavailable source MUST grant no administrative
claim, MUST not run DDL/migrations/seeds/repairs, and MUST emit sanitized
structured observability without exposing technical details to the login client.

#### Scenario: RBAC repository is unavailable
- **WHEN** any required RBAC query fails or the schema is unavailable
- **THEN** no `ADM_*` claim is added, legacy authentication remains compatible,
  and observability records requestId, usuarioId, durationMs, errorCode and
  metaStatus without token, SQL, password or connection-string data

### Requirement: Preserve generic permission authorization
`CurrentUserService.HasPermission()` and existing authorization policies MUST
recognize administrative permissions from the canonical `perm` claim without
an `ADM_*` branch, profile-name claim, frontend-supplied permission, or a
second claim type.

#### Scenario: Administrative claim is evaluated generically
- **WHEN** a JWT contains `perm=ADM_MENU_VER`
- **THEN** `HasPermission("ADM_MENU_VER")` returns true using the same generic
  claim lookup used by legacy permissions

### Requirement: Fresh login is the first-phase revocation boundary
Profile, permission, or assignment changes MUST only affect a newly issued
token in this phase. Tokens issued before the change retain their claims until
their normal JWT expiration and this restriction MUST be documented.

#### Scenario: Assignment changes after a token was issued
- **WHEN** an RBAC assignment is granted or revoked after login
- **THEN** a new login resolves current permissions while the existing token is
  not modified or silently revalidated

