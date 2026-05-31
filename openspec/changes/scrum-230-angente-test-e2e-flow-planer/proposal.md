## Why

SCRUM-229 dejo implementado el agente E2E generico con `probe`, `e2e-agent --flow auto`, planner, flows declarativos, fixtures, concurrencia basica y reportes extendidos. SCRUM-230 debe endurecer ese motor para uso enterprise agregando validacion de contrato runtime, control de carga, circuit breaker, cache OpenAPI y mejor trazabilidad de dependencias/recursos.

El objetivo no es crear controllers .NET ni flujos hardcodeados; es completar capacidades transversales del agente en `Tools/e2e-agent`.

## What Changes

- Agregar `contractValidator.js` para validar respuestas `AppResponses`.
- Agregar clasificaciones `contract_invalid`, `response_incomplete`, `metadata_missing` y `source_of_truth_inconsistent`.
- Integrar contract validation en `probeRunner` y `flowRunner`.
- Agregar cache OpenAPI con TTL configurable.
- Agregar `rateLimiter.js` para controlar requests por segundo, burst y delay.
- Agregar `circuitBreaker.js` para cortar ejecuciones degradadas por fallas consecutivas.
- Clasificar endpoints por tipo de dependencia: `auth`, `storage`, `workflow`, `correspondence`, `shared`, `unknown`.
- Extender gobierno de recursos con `ownership: agent_created | pre_existing | unknown`.
- Extender reportes JSON/HTML con duraciones de planner/swagger/auth/flow, fallas de contrato, metricas de rate limiting, circuit breaker y ownership.
- Agregar pruebas unitarias enfocadas con `node:test`.

## Out of Scope

- Flujos hardcodeados por controller.
- Conexion obligatoria a BD.
- IA externa embebida.
- Nuevos controllers, DTOs, services o repositories .NET.
- Cleanup destructivo automatico.
- `DELETE` automatico.
- Mutaciones/destructivos en production.

## Capabilities

### New Capabilities

- `jira-scrum-230`: Endurecimiento enterprise del agente E2E generico: contract validation, rate limiting, circuit breaker, OpenAPI cache y governance de recursos.

### Modified Capabilities

- `jira-scrum-229`: El motor generico existente se extiende sin romper comandos ni reportes actuales.

## Impact

- Jira issue: https://contasoftcompany.atlassian.net/browse/SCRUM-230
- OpenSpec change path: `openspec/changes/scrum-230-angente-test-e2e-flow-planer/`
- Implementacion destino: `Tools/e2e-agent/`
- Documentacion relacionada:
  - `Docs/Architecture/AgentePruebasE2E/README.md`
  - `Docs/Architecture/AgentePruebasE2E/02-PROMPT-Motor-Generico-Flows.md`
  - `Tools/e2e-agent/README.md`
  - `Tools/e2e-agent/docs/CONFIGURACION.md`
- Reglas de referencia: `openspec/context/OPSXJ_BACKEND_RULES.md`.
