## Context

- Jira issue key: SCRUM-215
- Jira summary: IMPLEMENTACION-API-ELIMINAR
- Jira URL: https://contasoftcompany.atlassian.net/browse/SCRUM-215

## Context Reference

- openspec/context/multi-repo-context.md
- openspec/context/OPSXJ_BACKEND_RULES.md

## Problem Statement

The current repository has SCRUM-214 archived as documentation baseline and parity reference for Delete StorageEngineV2. SCRUM-215 must refine and implement only the API entry phase for `EliminarDocumento` without executing DB/FS delete logic.

Key problem to solve in this change:

1. Define a canonical HTTP delete entrypoint in a dedicated domain path (`EliminarDocumento`) without breaking existing `AlmacenamientoDocumental` routes.
2. Enforce mandatory claims (`defaulalias`, `usuarioid`), runtime validation, requestId propagation and feature toggle gate (`DELETE_STORAGE_ENGINE_V2`).
3. Keep strict reuse policy: existing services remain in place and are consumed, never moved or duplicated.
4. Establish a clean boundary (`Controller -> UseCase`) that is ready for later phases (Restriction Pipeline, Snapshot, Transaction, Physical, Compensation) but does not implement them in SCRUM-215.

## Scope

In scope:

- API contract `DELETE /api/gestor-documental/eliminar-documento/{idAlmacen:long}`.
- New controller in `DocuArchi.Api/Controllers/GestorDocumental/EliminarDocumento/`.
- UseCase boundary in `MiApp.Services/Service/GestorDocumental/EliminarDocumento/`.
- Internal request model enrichment from claims/header/IP.
- AppResponses mapping, controlled exceptions and structured logging.
- DI wiring for new boundary.
- Unit tests for controller and use case boundary.
- Documentation update under `Docs/GestorDocumental/EliminarDocumento/StorageEngine/`.

Out of scope:

- Restriction rules implementation.
- Snapshot builder and source-of-truth persistence reads.
- Transaction coordinator and DB delete mutation.
- Physical delete (DIG/XML/FXL).
- Post-commit compensation.

## Target Architecture (This Phase Only)

Flow:

1. Controller receives route `idAlmacen`.
2. Controller resolves claims, requestId and IP.
3. Controller validates feature toggle and basic runtime input.
4. Controller builds `StorageDeleteRequest` (internal model).
5. UseCase executes boundary validation and returns controlled response.
6. UseCase delegates to future orchestrator contract placeholder (if injected), without implementing delete logic in this phase.

Responsibility boundaries:

- Controller: HTTP, claims, headers, toggle, response mapping.
- UseCase: application boundary, runtime validation, response normalization.
- Future Orchestrator: deferred to next ticket.

## Compatibility and Reuse Rules

Mandatory reuse (without relocation):

- `ClaimValidationService`
- `IpHelperL`
- `FeatureToggleService`
- Existing AppResponses conventions in API layer

Prohibited in SCRUM-215:

- Duplicating claim parsing logic.
- Copying implementation from `AlmacenamientoDocumental` into new domain.
- Introducing SQL or repository operations in controller/use case.

## API Contract Decisions

- Method: `DELETE`
- Route: `/api/gestor-documental/eliminar-documento/{idAlmacen:long}`
- Body: none
- Required claims: `defaulalias`, `usuarioid`
- Optional header: `X-Request-Id` (generated when absent)
- Response type: `AppResponses<StorageDeleteResult?>`

Status mapping for this phase:

- `200`: boundary accepted (placeholder successful flow)
- `400`: validation/runtime input issues
- `403`: claims/authorization gate failure
- `409`: business placeholder propagated from future orchestration contract
- `500`: unexpected controlled exception

## Observability Baseline

Required structured fields:

- `requestId`
- `idAlmacen`
- `usuarioid`
- `alias`
- `ipAddress`
- `featureToggleState`
- `durationMs`

Log events:

- request received
- claims validated
- feature evaluated
- boundary executed
- controlled failure

## Testing Strategy (This Phase)

Minimum test sets:

1. Controller validation:
   - missing alias claim
   - missing usuarioid claim
   - invalid idAlmacen
   - toggle disabled
2. Request metadata:
   - requestId generated when missing
   - requestId propagated from header
3. UseCase:
   - null/invalid request
   - controlled AppResponses mapping
4. Regression safety:
   - no impact to existing upload/storage endpoints

## Risks and Mitigations

- Risk: scope creep into DB/FS logic.
  - Mitigation: explicit out-of-scope and no repository mutations in this change.
- Risk: route conflict with existing domain.
  - Mitigation: canonical separated path under `EliminarDocumento`.
- Risk: duplicated cross-cutting logic.
  - Mitigation: mandatory reuse of claim/toggle/IP services.

## Approach

- Refine OpenSpec artifacts (`design/spec/tasks`) with phase-specific, testable requirements.
- Keep SCRUM-215 constrained to API boundary implementation.
- Preserve parity and sequencing with archived SCRUM-214 baseline.
- Validate with `openspec.cmd validate scrum-215-implementacion-api-eliminar --strict`.
