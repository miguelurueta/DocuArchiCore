## Context

- Jira issue key: SCRUM-229
- Jira summary: AGENTE-PRUEBAS-E2E
- Jira URL: https://contasoftcompany.atlassian.net/browse/SCRUM-229
- Target folder: `Tools/e2e-agent`
- Reference docs:
  - `Docs/Architecture/AgentePruebasE2E/README.md`
  - `Docs/Architecture/AgentePruebasE2E/01-PROMPT-MVP-Probe-Tecnico.md`
  - `openspec/context/OPSXJ_BACKEND_RULES.md`

## Problem Statement

Se necesita una herramienta repetible para validar tecnicamente las APIs sin depender de colecciones Postman manuales. El MVP debe descubrir endpoints desde Swagger, autenticarse por JWT, probar contratos HTTP de forma segura, clasificar resultados y generar evidencia. La herramienta debe evitar operaciones destructivas por defecto y proteger secretos.

## Architecture

```text
Tools/e2e-agent
  package.json
  README.md
  .gitignore
  config.local.example.json
  src/
    cli.js
    config.js
    auth.js
    flowRunner.js
    flowPlanner.js
    flowRegistry.js
    concurrencyRunner.js
    businessRules.js
    openapi.js
    payloadFactory.js
    probeRunner.js
    httpClient.js
    reporter.js
    masking.js
    utils.js
  reports/
  fixtures/
    files/
```

### Component responsibilities

| Component | Responsibility |
| --- | --- |
| `cli.js` | Parsear argumentos, coordinar flujo y exit codes. |
| `config.js` | Cargar JSON, resolver variables de entorno, validar runtime. |
| `auth.js` | Ejecutar login, resolver `tokenPath`, mantener JWT en memoria. |
| `flowPlanner.js` | Inferir un plan de pasos desde Swagger/OpenAPI y configuracion opcional. |
| `flowRegistry.js` | Resolver definiciones de flujo declarativas sin hardcodear controllers. |
| `flowRunner.js` | Ejecutar planes genericos: parametros, payloads, extraccion de IDs y pasos encadenados. |
| `concurrencyRunner.js` | Ejecutar probes o flows genericos en paralelo y calcular metricas. |
| `businessRules.js` | Cargar matrices declarativas de reglas no destructivas para endpoints criticos. |
| `openapi.js` | Leer Swagger/OpenAPI y normalizar endpoints. |
| `payloadFactory.js` | Generar path/query/body minimos desde schemas. |
| `probeRunner.js` | Ejecutar probes, respetar dry-run, denylist y metodos destructivos. |
| `httpClient.js` | Cliente axios con timeout, headers y medicion de duracion. |
| `reporter.js` | Generar JSON/HTML en `reports/`. |
| `masking.js` | Sanitizar passwords, JWT, cookies, Authorization y connection strings. |
| `utils.js` | Utilidades de paths, timestamps, glob matching y JSON path. |

## Runtime Flow

```text
CLI
 ├─ load config
 ├─ resolve env vars
 ├─ validate config
 ├─ login
 ├─ fetch swagger
 ├─ discover endpoints
 ├─ classify endpoints
 ├─ dry-run?
 │   ├─ yes: report only
 │   └─ no: execute safe probes
 ├─ write JSON/HTML report
 └─ exit code
```

## Configuration

`config.local.example.json` MUST include:

```json
{
  "baseUrl": "http://localhost:5022",
  "openApiUrl": "/swagger/v1/swagger.json",
  "environment": "local",
  "auth": {
    "loginUrl": "/api/accout/ValidaUserAplicacion",
    "method": "POST",
    "tokenPath": "data.token",
    "body": {
      "IdEmpresa": 1,
      "IdModulo": 1,
      "User": "${E2E_USER}",
      "Password": "${E2E_PASSWORD}"
    }
  },
  "probe": {
    "includeMethods": ["GET", "POST", "PUT", "DELETE", "PATCH"],
    "allowDestructiveMethods": false,
    "defaultRequiresAuth": true,
    "timeoutMs": 15000,
    "maxEndpoints": 0,
    "requestDelayMs": 0,
    "failOnUnexpected500": true
  }
}
```

## Command Surface

Windows-safe commands MUST be documented:

```bash
npm.cmd --prefix Tools/e2e-agent install
npm.cmd --prefix Tools/e2e-agent run probe -- --config config.local.json
```

Cross-platform commands MAY also be documented:

```bash
npm --prefix Tools/e2e-agent install
npm --prefix Tools/e2e-agent run probe -- --config config.local.json
```

Dry-run:

```bash
npm.cmd --prefix Tools/e2e-agent run probe -- --config config.local.json --dry-run
```

Full agent command:

```bash
npm.cmd --prefix Tools/e2e-agent run e2e-agent -- --config config.local.json --flow auto --env local --no-interactive
```

Concurrency:

```bash
npm.cmd --prefix Tools/e2e-agent run e2e-agent -- --config config.local.json --flow auto --concurrency 20 --duration 30s --no-interactive
```

## Probe Strategy

### Dry-run

Dry-run MUST authenticate and read Swagger, but MUST NOT call discovered business endpoints. It produces endpoint discovery and classification evidence.

Allowed network calls in dry-run:

- `auth.loginUrl`
- `openApiUrl`

### Safe probe

For executable endpoints:

1. If protected, call without token and expect `401` or `403`.
2. Call with valid token and generated params/body where supported.
3. For `POST`, `PUT`, `PATCH`, call with `{}` when content type is JSON and verify no `500`.

### Destructive methods

`DELETE` MUST NOT run by default.

When `allowDestructiveMethods=false`, `DELETE` endpoints are classified:

```text
classification = not_executable
reason = destructive_method_disabled
```

`POST`, `PUT` and `PATCH` are allowed in MVP unless denied by config, but the design leaves room for future `allowMutatingMethods=false`.

## Endpoint Discovery

The OpenAPI parser MUST extract:

- path,
- method,
- operationId,
- tags,
- security,
- path params,
- query params,
- request body schema,
- content types,
- documented responses.

If Swagger does not explicitly mark security, use `probe.defaultRequiresAuth=true`, except for auth/swagger endpoints.

## Payload Generation

Default values:

| Schema/type | Value |
| --- | --- |
| `string` | `"probe"` |
| `integer` | `1` |
| `number` | `1` |
| `boolean` | `true` |
| `array` | one generated item |
| `object` | required properties only |
| nullable optional | `null` only when safe |

Field-specific values:

| Field | Value |
| --- | --- |
| `NombreOriginal` | `"probe.pdf"` |
| `Extension` | `".pdf"` |
| `TamanoBytes` | `1024` |
| `NumeroChunks` | `1` |
| `IdEmpresa` | `1` |
| `IdModulo` | `1` |
| `UsuarioId` | `1` |

Path params:

- `id`, `idAlmacen`, `*Id` -> `1`
- `guid`, `requestId` -> generated GUID
- string path param -> `"probe"`
- unresolved required path param -> `missing_path_param`

Query params:

- Required query params are generated from schema.
- Optional query params are omitted.
- Unresolved required query param -> `missing_required_schema`.

## Content-Type Handling

Supported in MVP:

- `application/json`
- `text/plain`

Classify as `unsupported_content_type` unless explicitly allowed by a declared/generic flow policy:

- `multipart/form-data`
- `application/octet-stream`

## Classifications

The agent MUST classify each endpoint/probe result using:

- `passed`
- `warning`
- `business_or_validation`
- `auth_failed`
- `unexpected_500`
- `not_executable`
- `swagger_error`
- `missing_path_param`
- `unsupported_content_type`
- `missing_required_schema`

Critical failures:

- `unexpected_500` when `failOnUnexpected500=true`
- `auth_failed` for protected endpoints with valid token

## Exit Codes

```text
0 = passed
1 = critical execution failures: unexpected_500 or protected endpoint auth_failed
2 = config, initial auth or swagger failure
```

## Security

The agent MUST NOT:

- print passwords,
- persist full JWT,
- persist real login body,
- persist secrets,
- persist connection strings,
- execute `DELETE` by default,
- mutate DB directly.

The agent MUST mask:

- `Password`,
- `Authorization`,
- JWT-looking values,
- `Cookie`,
- `Set-Cookie`,
- connection strings.

## Reporting

The agent MUST generate:

```text
Tools/e2e-agent/reports/api-probe-{timestamp}.summary.json
Tools/e2e-agent/reports/api-probe-{timestamp}.report.html
```

JSON report MUST include:

- `runId`,
- `environment`,
- `baseUrl`,
- `startedAt`,
- `finishedAt`,
- `status`,
- `summary`,
- `auth`,
- `endpoints`,
- `failures`,
- `warnings`.

HTML report MUST include:

- summary,
- endpoint table,
- status filters,
- critical errors,
- basic metrics.

## Generic flow execution

JWT is the only fixed step. After login, the agent MUST build a generic flow plan using:

```text
OpenAPI paths
HTTP methods
path/query params
request/response schemas
operationId/tags
response values extracted from previous steps
optional declarative config
```

The flow planner MUST NOT require a hardcoded controller implementation. For example, a storage-like flow can be inferred when endpoints expose route patterns such as:

```text
init -> chunk/upload -> status -> complete -> final POST
```

If inference is ambiguous, the agent MUST mark the plan as `needs_input` or use an optional flow definition from config. Mutating or destructive steps MUST require explicit local configuration such as `allowMutations=true` or `allowDestructiveMethods=true`.

## Concurrency execution

When `--concurrency` is greater than `1`, the agent MUST run the selected generic probe or flow plan in parallel for the requested duration or at least one iteration per worker. The report MUST include total requests, successful/failed requests, error rate, requests per second and latency percentiles.

## Business rule matrix

The agent MUST support declarative business-rule matrices per endpoint. These matrices are not required to be hardcoded in code; they MAY live in config/docs and are reported as `not_executed` until the agent has safe input data.

## Implemented generic flow guidance

The README MUST explain that business flows are handled by the generic planner or by declarative config, not by hardcoded controller modules.

A storage-like flow is an example of an inferable/declarative shape:

```text
init upload -> upload chunk -> status -> complete -> almacenar documento
```

The documented command MUST use the generic flow engine:

```bash
npm.cmd --prefix Tools/e2e-agent run e2e-agent -- --config config.local.json --flow auto --dry-run
```

If inference is ambiguous, the agent reports `needs_input` and recommendations for defaults or declarative flow mappings.

## Open Questions

- Which endpoints should be denylisted by default beyond destructive `DELETE`?
- Should `POST/PUT/PATCH` probes be disabled by default in QA environments?
- Should first implementation include unit tests only or a small local fixture OpenAPI for contract tests?

These questions do not block MVP if defaults are conservative and documented.
