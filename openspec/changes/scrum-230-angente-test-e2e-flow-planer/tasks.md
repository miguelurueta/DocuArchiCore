## 1. Discovery and Scope

- [x] 1.1 Revisar SCRUM-230 y confirmar que el alcance es `Tools/e2e-agent`, no backend .NET.
- [x] 1.2 Confirmar que `openspec/context/OPSXJ_BACKEND_RULES.md` queda referenciado como politica, pero no se crean Controllers/DTOs/Models.
- [x] 1.3 Revisar implementacion SCRUM-229 para ubicar puntos de extension: `openapi.js`, `probeRunner.js`, `flowRunner.js`, `reporter.js`, `config.js`.

## 2. Spec and Design Refinement

- [x] 2.1 Completar `proposal.md` con objetivo enterprise del agente E2E.
- [x] 2.2 Completar `design.md` con arquitectura de contract validation, cache, rate limiter, circuit breaker y ownership.
- [x] 2.3 Completar `specs/jira-scrum-230/spec.md` con escenarios testables.
- [x] 2.4 Validar OpenSpec antes de implementar.

## 3. Runtime Contract Validation

- [x] 3.1 Crear `src/contractValidator.js`.
- [x] 3.2 Agregar config `contractValidation` con defaults backward-compatible.
- [x] 3.3 Integrar contract validation en `probeRunner.js`.
- [x] 3.4 Integrar contract validation en `flowRunner.js`.
- [x] 3.5 Agregar clasificaciones `contract_invalid`, `response_incomplete`, `metadata_missing`, `source_of_truth_inconsistent`.

## 4. OpenAPI Cache and Dependency Classification

- [x] 4.1 Crear `src/openApiCache.js` con TTL y cache key por `baseUrl + openApiUrl`.
- [x] 4.2 Integrar cache opcional en `openapi.js`.
- [x] 4.3 Crear `src/dependencyClassifier.js`.
- [x] 4.4 Enriquecer endpoints descubiertos con `dependencyType`.
- [x] 4.5 Reportar estado de cache `hit/miss/disabled`.

## 5. Rate Limiter and Circuit Breaker

- [x] 5.1 Crear `src/rateLimiter.js`.
- [x] 5.2 Integrar rate limiter en requests de probe/flow/concurrency sin romper `requestDelayMs`.
- [x] 5.3 Crear `src/circuitBreaker.js`.
- [x] 5.4 Integrar circuit breaker en `probeRunner.js`, `flowRunner.js` y `concurrencyRunner.js`.
- [x] 5.5 Reportar `throttledRequests`, `delayedRequests`, circuit state y degraded flows.

## 6. Resource Governance and Reporting

- [x] 6.1 Agregar `ownership` y `cleanupEligible` a `createdResources`.
- [x] 6.2 Extender JSON report con duraciones: `plannerDurationMs`, `swaggerParseDurationMs`, `authDurationMs`, `flowExecutionDurationMs`.
- [x] 6.3 Extender JSON/HTML report con contract failures, rate limiter, circuit breaker, OpenAPI cache y ownership.
- [x] 6.4 Actualizar `config.local.example.json`.
- [x] 6.5 Actualizar `Tools/e2e-agent/README.md` y `Tools/e2e-agent/docs/CONFIGURACION.md`.

## 7. Tests and Validation

- [x] 7.1 Agregar pruebas `node:test` para contract validator.
- [x] 7.2 Agregar pruebas para dependency classifier.
- [x] 7.3 Agregar pruebas para OpenAPI cache hit/miss/expired.
- [x] 7.4 Agregar pruebas para rate limiter.
- [x] 7.5 Agregar pruebas para circuit breaker.
- [x] 7.6 Agregar pruebas de integracion liviana para probe/flow reportando contract/rate/circuit/cache.
- [x] 7.7 Ejecutar `npm.cmd --prefix Tools/e2e-agent test`.
- [x] 7.8 Ejecutar `openspec.cmd validate scrum-230-angente-test-e2e-flow-planer`.
