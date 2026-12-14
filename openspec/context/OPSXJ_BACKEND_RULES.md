# OPSXJ Backend Rules

Use these rules for OpenSpec update requests created with `opsxj:new`.

New `opsxj:orchestrate:new` changes MUST adopt `documentation-radiography-policy: v1` and `qualityPolicy: radiografia-v1` in every documentation scope, following [the local documentation norm](../../Docs/Architecture/Core/REGLA-VALIDACION-DOCUMENTAL-LOCAL.md#calidad-obligatoria-para-cambios-nuevos-radiografia-v1). Require a function summary with source paths, real class members, a sequence per API including HTTP filters/helpers, a zoom viewer with SVG/PNG and current semantic/visual evidence. Record real E2E inputs/outputs and database before/after when execution is claimed, and SQL scripts when applicable. The existing local publication gate enforces the policy; do not add CI tasks or treat structural validation as runtime proof.

At implementation closure apply [DOC-01 to DOC-08](../../Docs/Architecture/Core/REGLA-VALIDACION-DOCUMENTAL-LOCAL.md): validate existing documentation locally against code, signatures, inventory, use cases and required diagrams. Preserve CI; do not add remote jobs. Require current local evidence before publication for changes adopting this policy. Structural correspondence does not prove complete behavior fidelity.

Apply [LEG-01 to LEG-08](../../Docs/Architecture/Core/REGLA-LEGIBILIDAD-METODOS.md) to new or modified production C# methods, interface signatures and constructors (including primary constructors). Require descriptive Spanish action/object names, useful XML summaries, exact nonempty parameter documentation and meaningful returns. Preserve framework/dependency/compatible contract names only with per-member justification. Validate affected source and record semantic acceptance with current member hashes in `architecture-review.json.codeReadabilityReview`; prompt review alone is insufficient. Include this norm explicitly in handoffs to sibling repositories. Do not rename untouched historical code.

For new APIs or explicit error-contract/handling changes, apply [ERR-01 to ERR-08](../../Docs/Architecture/Core/REGLA-DIAGNOSTICO-ERRORES-API.md) and include its link in cross-repository handoffs. Existing equivalent error contracts require compatibility evidence, not a general migration. Text review does not certify runtime behavior.

## Repository Requirements

- Use `DocuArchi.Api` structure as the baseline for new backend development.
- Respect existing Controllers organization.
- Ask for target route before creating new Controllers.
- Use `MiApp.DTOs` structure as the baseline for DTOs.
- Ask for target route before creating new DTOs.
- Use `MiApp.Models` structure as the baseline for Models.
- Ask for target route before creating new Models.
- Request table structure in requirements before creating a new model.
- Use `MiApp.Repository` structure as the baseline for repositories.
- Ask for target route before creating new repository functions.
- All functions must have interfaces to support unit testing.
- Use `MiApp.Services` structure as the baseline for services.
- Ask for target route before creating new service functions.
- All functions must have interfaces to support unit testing.

## General Requirements

- Register all interface-based functions in `DocuArchi.Api/Program.cs`.
- Services must be registered below `// Services (L)`.
- Repositories must be registered below `// Repositories (R)`.
- Keep interface and class in the same file following current project pattern.
- New APIs must follow: `ApiController + Service + AutoMapper + Repository`.
- Register mappings in `AutoMapperProfile` following current mapping style.
- APIs must return `AppResponses`.
- Wrap all functions in `try/catch`.
- New or updated APIs must separate technical errors from user-visible errors.
- API error responses must include a functional `Code`, a user-safe `UserMessage`, and a traceable `requestId`.
- API implementations must not expose raw `ex.Message`, SQL, stack traces, physical paths, tokens, secrets, or connection strings to frontend-facing messages.
- Critical APIs must use or extend a catalog/factory error pattern such as `ErrorCatalog`, `ErrorDescriptor`, and `ErrorResponseFactory` with sanitization tests.
- Apply architecture principles: SoC, low coupling, high cohesion, SOLID.

## Testing Requirements

- Generate automated tests for .NET backend with Dapper + MySQL using real architecture:
  - `Controller -> Service -> Repo`
- Test types required:
  - Unit Tests (mock interfaces, do not mock Dapper)
  - Integration Tests (real MySQL with Testcontainers/Docker, include minimal `schema.sql` and `seed.sql`)
  - Contract Tests (OpenSpec)
- Validate response contract shape: `Success/message/data/meta/errors`.
- Validate error contract shape: `errors[].Code`, `errors[].UserMessage`, and `meta.RequestId` or equivalent `requestId`.
- If Docker is unavailable, mark integration tests as skipped with explicit message.
- Keep interfaces in the same file as class.

## Minimum Cases

- Service Unit:
  - `Repo Success=false` or `Data=null` -> Service `Success=false` + empty data
  - `Repo Success=true` -> Service `Success=true` + `Message="OK"` + mapped data
  - `Repo throw` -> Service `Success=false` + sanitized technical message + `Code` + `UserMessage` + `requestId` + empty data
- Repo Integration:
  - No restriction and `ValueAuto` matches -> list <=10 and concatenated `texValue`
  - `fecha_limite_acceso` past -> user omitted
  - `fecha_limite_acceso` future -> user included
  - no results -> `[{idValue:-1, texValue:""}]` with `Success=true`
- Contract:
  - `TramiteController` endpoints must validate `AppResponses<T>` shape
  - Validate behavior when claim `defaulalias` is missing

## Deliverables

- `tests/...UnitTests/*.cs`
- `tests/...IntegrationTests/*.cs`
- `tests/.../Database/schema.sql`
- `tests/.../Database/seed.sql`
- MySQL Testcontainers fixture
- `dotnet test` passing

## Construccion y revision de errores API
Aplicar ERR-01..08 durante diseno, implementacion y pruebas, segun Docs/Architecture/Core/REGLA-DIAGNOSTICO-ERRORES-API.md. Registrar apiErrorReview en architecture-review.json con evidencia de codigo, pruebas ejecutadas y resultados. Incluir estas obligaciones en traspasos a repos hermanos. Un PASS de prompt-review no aprueba implementacion.
