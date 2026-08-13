## Context

- Jira: `SCRUM-373` — E2E-CONFIGURABLE.
- Repositorio: `DocuArchiCore`.
- Fuente de verdad E2E: `Tools/e2e-agent/`.
- Referencias inspeccionadas: `README.md`, `config.local.example.json`, `src/cli.js`, `flowRegistry.js`, `flowRunner.js`, `auth.js`, `httpClient.js`, `loadRunner.js`, `loadScheduler.js`, `loadGuards.js`, `loadReporter.js`, runners vivos SCRUM-293/325/362/364 y pruebas de carga/concurrencia.
- Reglas aplicables: `openspec/context/OPSXJ_BACKEND_RULES.md` y `Docs/Architecture/Core/Skills/backend-architecture-review-skill-draft.md`.

La política backend se aplica por exclusión: no habrá Controller, DTO, Model, Service, Repository, AutoMapper, SQL, DI ni contrato HTTP de la aplicación. Por tanto, `AppResponses`, `requestId` público y el patrón de errores de API no aplican a código de producto; la herramienta seguirá enmascarando tokens, secretos y cadenas de conexión en su evidencia.

## Decisiones

### Inventario

Se añadirá `src/e2eInventory.js` y el comando `e2e:inventory`. Solo lee artefactos versionados de `Tools/e2e-agent` y documentación E2E seleccionada bajo `Docs/`; no carga `config.local.json`, no usa `dotenv`, ni realiza solicitudes. Su salida contiene `schemaVersion`, `scope`, `findings`, `summary` y `recommendations`, ordenados por ruta para que sea estable.

Las categorías son `live_e2e`, `declared_flow`, `generic_flow`, `load`, `unit_concurrency`, `contract` y `documentation`. Los runners vivos se descubren por convención de archivo y contenido, nunca por una lista manual de SCRUM.

### Escenarios declarativos

Los escenarios se almacenarán en `Tools/e2e-agent/scenarios/*.scenario.json`. No contienen base URL, usuario, contraseña, token ni conexión. Referencian un alias de `authProfiles` en `config.local.json`.

`src/scenarioSchema.js` valida versión, identificador, claims, pasos, expectativas y aprobaciones. `src/scenarioRunner.js` usa `auth.js`, `httpClient.js`, `contractValidator.js` y `masking.js`. `scenario:dry` solo valida y planifica; `scenario:run` requiere configuración local. Un paso mutante necesita `--allow-mutations`, una justificación y un payload seguro/`dryRun`; `DELETE` requiere además aprobación de escenario, configuración y `--allow-destructive`.

### Carga por identidad

`authProfiles` define alias locales con sobreescrituras del login base. Con `--auth-per-user`, el comando de carga exige `load.authProfiles`, asigna un alias distinto a cada usuario virtual y usa un resolvedor de token por usuario virtual. La carga sin esa bandera conserva el token único actual y su reporte lo identifica como tal. No se afirma concurrencia RBAC multiidentidad sin la bandera y perfiles suficientes.

### Integración OPSXJ

Se modifica solo la tarea 6.5 y la comprobación de prompts E2E. El script produce texto que exige el inventario y el registro de la decisión; no conoce escenarios, no ejecuta Node y no toca ambientes locales. Se actualizarán sus pruebas PowerShell para verificar el texto y la ausencia de invocación del agente.

## Flujo

```mermaid
flowchart LR
  Ticket[Ticket / prompt] --> Orq[opsxj:orchestrate:new]
  Orq --> Task[Tarea: inventario y evidencia]
  Task --> Inventory[e2e:inventory local]
  Inventory --> Decision{Capacidad existente}
  Decision -->|runner vivo| Live[Ejecutar runner focal autorizado]
  Decision -->|flujo genérico| Flow[flow:dry / flow:auto]
  Decision -->|semántica RBAC| Scenario[scenario:dry / scenario:run]
  Decision -->|carga| Load[flow:load con perfiles aislados]
  Scenario --> Evidence[Evidencia sanitizada]
  Load --> Evidence
  Live --> Evidence
```

## Riesgos y mitigaciones

| Riesgo | Mitigación |
|---|---|
| Inventario revela secretos de archivos locales | Solo explora rutas versionadas permitidas y nunca lee `config.local.json`, `.env` ni reportes. |
| Mutación accidental | Denegación por defecto, doble aprobación y validación de esquema. |
| Carga declarada multiidentidad con token compartido | Perfiles únicos obligatorios y pruebas de aislamiento de token. |
| OPSXJ acumula responsabilidad E2E | Solo renderiza y valida texto; no ejecuta el inventario. |
| Runners vivos pierden cobertura | No se reemplazan; las pruebas nuevas se agregan alrededor de módulos reutilizables. |

## PR Composition Strategy

Strategy: single_repo

Topology template: none

Final integration PR: https://github.com/miguelurueta/DocuArchiCore/pull/506

Full reconstruct policy: final_pr_only

PR Plan:

| Order | Repo | PR Type | Validation Mode | Depends On | Merge Gate |
|---|---|---|---|---|---|
| 1 | DocuArchiCore | final_integration | full_reconstruct | none | Una única actualización del PR #506; la CI se ejecuta solo tras el push final. |
