## Context

- Jira issue key: SCRUM-230
- Jira summary: ANGENTE-TEST-E2E-FLOW-PLANER
- Jira URL: https://contasoftcompany.atlassian.net/browse/SCRUM-230
- Base implementation: SCRUM-229 generic E2E agent in `Tools/e2e-agent`
- Reference docs:
  - `Docs/Architecture/AgentePruebasE2E/README.md`
  - `Docs/Architecture/AgentePruebasE2E/02-PROMPT-Motor-Generico-Flows.md`
  - `openspec/context/OPSXJ_BACKEND_RULES.md`

## Problem Statement

The generic E2E agent can discover Swagger endpoints, plan flows, run declarative steps, use fixtures, execute basic concurrency and emit reports. It still lacks enterprise hardening required before broader QA/CI use:

- Runtime response contract validation is not centralized.
- The runner can execute too fast against local/QA APIs without rate limiting.
- Repeated failures do not degrade/stop the run through a circuit breaker.
- Swagger is fetched every run without cache controls.
- Endpoint dependency type is not explicitly classified.
- Created resources do not carry ownership metadata.
- Reports do not yet expose planner/auth/swagger/flow durations or hardening metrics.

## Architecture

Extend `Tools/e2e-agent`:

```text
Tools/e2e-agent/
  src/
    contractValidator.js
    rateLimiter.js
    circuitBreaker.js
    openApiCache.js
    dependencyClassifier.js
```

Modify existing modules:

| Module | Change |
| --- | --- |
| `config.js` | Validate `rateLimit`, `openApiCache`, `circuitBreaker` and contract options. |
| `openapi.js` | Use optional cache and attach dependency type to endpoints. |
| `probeRunner.js` | Validate response contract and pass requests through rate limiter/circuit breaker. |
| `flowRunner.js` | Validate response contract, track ownership and use rate limiter/circuit breaker. |
| `concurrencyRunner.js` | Include circuit/rate metrics in summary. |
| `reporter.js` | Emit contract, rate, circuit, duration and ownership sections. |
| `README.md` / docs | Document new config and result classifications. |

## Configuration

Extend `config.local.example.json`:

```json
{
  "contractValidation": {
    "enabled": true,
    "requireMeta": false,
    "requireErrors": false,
    "appResponseShape": true
  },
  "rateLimit": {
    "enabled": true,
    "requestsPerSecond": 10,
    "burst": 20
  },
  "openApiCache": {
    "enabled": true,
    "ttlMinutes": 5
  },
  "circuitBreaker": {
    "enabled": true,
    "maxConsecutiveFailures": 10
  }
}
```

Defaults must be conservative and backward-compatible. Existing configs without these sections continue to work.

## Runtime Contract Validation

`contractValidator.js` validates response shape when JSON is returned.

Expected `AppResponses` fields:

```text
success
message
data
meta
errors
```

Rules:

- If `success` or `message` is missing on a JSON `AppResponses`-like response, classify `contract_invalid`.
- If `meta` is required by config and missing, classify `metadata_missing`.
- If `errors` is required by config and missing, classify `response_incomplete`.
- If `success=false` but there is no error detail when errors are required, classify `response_incomplete`.
- The validator must not expose sensitive payloads in reports.

The validator returns:

```json
{
  "valid": false,
  "classification": "contract_invalid",
  "issues": [
    {
      "field": "success",
      "message": "Missing success field"
    }
  ]
}
```

## Dependency Classification

`dependencyClassifier.js` classifies endpoints using path, tag and operationId:

- `auth`
- `storage`
- `workflow`
- `correspondence`
- `shared`
- `unknown`

This classification helps reporting and future planner heuristics. It must not block execution by itself.

## OpenAPI Cache

`openApiCache.js` caches Swagger JSON under `.tmp/openapi-cache`.

Cache key:

```text
baseUrl + openApiUrl
```

Rules:

- Use cache when enabled and TTL has not expired.
- Refetch when TTL expires.
- Refetch when URL changes.
- Report cache `hit`, `miss` or `disabled`.
- Do not cache credentials or tokens.

## Rate Limiter

`rateLimiter.js` controls request pacing.

Requirements:

- Token-bucket or equivalent simple limiter.
- Respect `requestsPerSecond`.
- Respect `burst`.
- Work for probe, flow and concurrency.
- Track `throttledRequests` and `delayedRequests`.
- Compose with existing `requestDelayMs`.

## Circuit Breaker

`circuitBreaker.js` stops execution after too many consecutive critical failures.

Critical failures:

- `unexpected_500`
- `auth_failed`
- `contract_invalid`
- request transport failure

When open:

- Remaining steps are classified `blocked_by_policy`.
- Flow/report status becomes `degraded` or `failed` depending on failures.
- Report includes `circuitBreaker.opened=true`.

## Resource Governance

Every created resource entry must include:

```json
{
  "type": "flowOutput",
  "ownership": "agent_created",
  "cleanupEligible": false
}
```

Allowed ownership:

- `agent_created`
- `pre_existing`
- `unknown`

Cleanup remains conservative:

- Only `agent_created` resources can ever be cleanup candidates.
- No cleanup implementation is required in this ticket.

## Reporting

Extend JSON/HTML reports with:

- `plannerDurationMs`
- `swaggerParseDurationMs`
- `authDurationMs`
- `flowExecutionDurationMs`
- `contractValidationFailures`
- `rateLimit`
- `circuitBreaker`
- `openApiCache`
- `createdResources[].ownership`
- `degraded` status when circuit breaker opens

Existing report fields must remain backward-compatible.

## Testing Strategy

Use `node:test`.

Add focused tests for:

- Contract validator valid/invalid responses.
- `metadata_missing`.
- `response_incomplete`.
- Endpoint dependency classification.
- OpenAPI cache hit/miss/expired.
- Rate limiter delay metrics.
- Circuit breaker open state.
- Probe integration with contract validation.
- Flow resource ownership.
- Reporter includes new sections.

Run:

```bash
npm.cmd --prefix Tools/e2e-agent test
openspec.cmd validate scrum-230-angente-test-e2e-flow-planer
```

## Open Questions

- Should `requireMeta` become true by default later for all DocuArchi APIs?
- Should contract validation be strict only for `application/json` responses?
- Should cache be disabled automatically when `environment=local`?

These do not block implementation if defaults remain backward-compatible.
