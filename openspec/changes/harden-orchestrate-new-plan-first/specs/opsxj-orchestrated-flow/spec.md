## ADDED Requirements

### Requirement: Orchestrated new must fail safe on an incomplete execution plan
`opsxj:orchestrate:new` MUST validate the ticket execution plan before creating an OpenSpec change, orchestration state, branch, commit, remote branch, pull request, Jira transition, or Jira comment.

#### Scenario: Required plan section is absent
- **WHEN** the Jira ticket omits a required execution-plan section or retains a placeholder value
- **THEN** `opsxj:orchestrate:new` returns a clear blocking error that identifies the missing section
- **AND THEN** it creates no OpenSpec change, branch, commit, push, pull request, Jira transition, or Jira comment

#### Scenario: Plan contradicts declared repository impact
- **WHEN** a repository marked as implementation-required is absent from the PR plan, is marked read-only, or conflicts with a declared dependency
- **THEN** `opsxj:orchestrate:new` rejects the ticket before local or remote publication
- **AND THEN** the error identifies the inconsistent repository and the corrective action

### Requirement: Orchestrated new must use one validated execution plan
The system MUST derive repository impact, PR composition, dependency resolution, generated artifacts, and orchestration state from one validated representation of the ticket.

#### Scenario: Explicit repository plan is present
- **WHEN** the ticket declares implementation repositories
- **THEN** the generated impact matrix uses those repositories and their declared impact type
- **AND THEN** lexical keyword detection does not add undeclared implementation repositories

#### Scenario: Ticket source is read once
- **WHEN** `opsxj:orchestrate:new` processes a ticket
- **THEN** all orchestration decisions use the same loaded ticket snapshot
- **AND THEN** a second Jira retrieval cannot produce a divergent repository or dependency plan during that execution

### Requirement: Orchestrated new must preserve recoverable publication state
The system MUST preserve an idempotent, validated orchestration state before coordinator publication and MUST reuse existing coordinator publication evidence on retry.

#### Scenario: Coordinator publication fails after state persistence
- **WHEN** branch push or pull-request creation fails after the validated orchestration state is persisted
- **THEN** Jira is not transitioned and no Jira PR comment is added
- **AND THEN** a retry reuses the same change, state, branch, and existing pull request when available

## MODIFIED Requirements

### Requirement: Orchestrated sync must classify repo impact
El sistema SHALL registrar el tipo de impacto real de cada repositorio a partir de un plan de ejecución validado y usarlo para decidir si debe abrir PR o sólo mantener trazabilidad.

#### Scenario: Repo requires implementation
- **WHEN** el plan validado declara que un repo requiere un cambio funcional real
- **THEN** `sync.md` lo marca como `implementation_required`
- **AND THEN** el flujo exige branch, commit y PR para ese repo durante la publicación correspondiente

#### Scenario: Repo only needs traceability
- **WHEN** el plan validado declara que un repo sólo participa como dependencia técnica o de trazabilidad
- **THEN** `sync.md` lo marca como `traceability_only`
- **AND THEN** el flujo no obliga a crear un PR sin diff funcional

#### Scenario: Execution plan is incomplete
- **WHEN** no existe un plan de ejecución completo y consistente
- **THEN** el flujo no crea ni actualiza `sync.md`
- **AND THEN** la detección léxica sólo puede usarse para diagnóstico, nunca para publicar u orquestar cambios
