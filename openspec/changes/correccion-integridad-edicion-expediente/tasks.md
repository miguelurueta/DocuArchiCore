## 1. Contract and concurrency token

- [x] 1.1 Make `EditarExpedienteRequestDto.RowVersion` required and preserve the public JSON name.
- [x] 1.2 Add a strict opaque row-version codec plus functional errors for required, invalid and stale tokens.

## 2. Authoritative edit preload

- [x] 2.1 Read `ESTADO_EXPEDIENTE` and resolve exactly one positive organigrama from the persisted area.
- [x] 2.2 Enforce state `1`, reject invalid organization context and preserve historical responsible text in edit-model.

## 3. Safe transactional update

- [x] 3.1 Carry the typed expected version and effective responsible values in the repository command.
- [x] 3.2 Apply `ID_EXPEDIENTE + fecha_registro` in one conditional update and return an explicit conflict without logging.
- [x] 3.3 Map missing/invalid versions, organization failures and atomic conflicts to stable HTTP/error contracts.

## 4. Verification and documentation

- [x] 4.1 Add focused tests for state, autorregistro, organization, responsible preservation and token validation.
- [x] 4.2 Add repository/integration evidence that concurrent requests yield one update and one conflict with one log.
- [x] 4.3 Update canonical SCRUM-402 documentation and validate builds, tests and OpenSpec strictly.
