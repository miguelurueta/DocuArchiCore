## Context

See `proposal.md` for motivation and `specs/jira-scrum-402/spec.md` for observable behavior. The current read projects `ESTADO_ARCHIVO_EXPEDIENTE` as the functional state, leaves `IdOrganigrama` unresolved, maps a missing responsible lookup to destructive nulls, and compares an optional timestamp token before the transaction. The existing transactional repository and exact-update engine already support multiple parameterized filters and can enforce the version predicate without schema changes.

## Context Reference

- `openspec/context/multi-repo-context.md` defines the coordinator and satellite topology.
- `openspec/context/OPSXJ_BACKEND_RULES.md` requires repository ownership, controller/service/repository separation, modular DI, `AppResponses<T>`, sanitized errors and tests.
- Dependency direction for this change is `MiApp.DTOs` → `MiApp.Repository` → `MiApp.Services` → `DocuArchi.Api`; `DocuArchiCore` coordinates specs, documentation and cross-repo tests only.

## Goals / Non-Goals

**Goals:**

- Make edit authorization fail closed on the persisted functional state.
- Reconstruct a coherent edit model from authoritative persisted relationships.
- Preserve historical responsible data unless replacement is explicit.
- Guarantee optimistic concurrency in the write statement and transaction.
- Keep public routes and the cycle identity contract compatible.

**Non-Goals:**

- No database migration, new endpoint or change to expediente creation.
- No explicit responsible deletion; that requires a future unambiguous intent field.
- No expansion of ownership, public-state or manager permissions.
- No SCRUM-414 capability changes, subseries ordering, Editor, Workflow or Radicación work.

## Decisions

### 1. Functional state is read directly and evaluated strictly

`GetForEditAsync` projects `ESTADO_EXPEDIENTE`. The policy returns true only for value `1`; physical archive state is not consumed by authorization. This preserves legacy meaning and fails closed for all unexpected values. Keeping both `0` and `1` was rejected because it treats a closed expediente as editable.

### 2. Organization is derived from the persisted area

After reading the expediente, the repository resolves distinct positive `Registro_Organigrama_Id_Organigrama` values for `CODIGO_AREA_TRD`. Exactly one value is required. The service maps absence or ambiguity to `EXPEDIENTE_EDIT_ORGANIZATION_INVALID` and never trusts an organization supplied by the browser for precarga. Adding a new persisted organization column was rejected because the existing relationship is authoritative.

### 3. Null responsible means preserve, not clear

The initial read retains historical name and identification even when no unique active ID exists. During update, a positive requested ID uses backend-resolved values; null carries forward the persisted values protected by the same row version. Reusing null for both preservation and deletion was rejected as ambiguous and destructive.

### 4. RowVersion is an opaque encoded database timestamp

The DTO and service require a non-empty token. A dedicated codec encodes the exact `fecha_registro` value without timezone conversion and decodes only the supported opaque representation. The decoded `DateTime` is passed typed to the repository. Raw client strings never enter SQL predicates. Exposing or accepting free-form timestamps was rejected because formatting and timezone conversions undermine equality.

### 5. Concurrency is enforced by one conditional update

The transactional update filters by both `ID_EXPEDIENTE` and the decoded original `fecha_registro`. A successful update assigns a new timestamp guaranteed to differ at whole-second precision. Zero affected rows returns an explicit conflict result, skips the log and rolls back. A preliminary read remains useful for validation but is not the concurrency guarantee. `SELECT` followed by update-by-ID was rejected because two requests can pass the read.

### 6. Errors remain functional and transport mapping stays centralized

Missing and malformed tokens use distinct 400 codes; invalid organization uses 422; stale versions use `EXPEDIENTE_EDIT_CONCURRENCY` and HTTP 409. Repository technical failures continue as sanitized 500 responses. Controllers only translate the established error code and do not implement domain rules.

### 7. Repository and testing constraints

- Productive files remain in their owning satellite repositories; no productive code is added to `DocuArchiCore`.
- SQL remains parameterized through `QueryOptions` and transactional Dapper engines.
- DI changes, if needed, remain in `GestionExpedientesServiceCollectionExtensions`.
- Tests cover policy, codec, validation, edit-model mapping, responsible preservation, conditional filters, conflict/log behavior and a MySQL integration path when infrastructure is available.

## Risks / Trade-offs

- [Legacy `fecha_registro` precision varies by tenant] → preserve the exact read value for the predicate and generate a next value at a compatibility-safe precision that is strictly newer.
- [Historical area has no unique organization] → fail with a controlled code instead of returning a misleading partial model.
- [Database engines may report zero changed rows for identical values] → always change `fecha_registro`, so a matching version produces an affected row.
- [Cross-repo deployment order] → merge and deploy DTOs, Repository, Services, API and coordinator evidence in dependency order.

## Migration Plan

1. Build and test each satellite against the coordinated worktree snapshot.
2. Merge in dependency order: DTOs, Repository, Services, API, Core.
3. Deploy the backend as one compatible unit; the frontend must resend the opaque token already returned by edit-model.
4. Roll back the coordinated commits together if production reveals an unsupported timestamp representation; no data migration is required.
