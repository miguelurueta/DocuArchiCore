## Why

El manifiesto actual fija una parte de la topología, pero puede tomar HEADs no
verificados y materializar sobre el workspace de desarrollo. Eso hace que una
validación local o CI pueda consumir fuentes distintas y altera el entorno de
trabajo de quien integra.

## What Changes

- Completar el contrato v1 de `build-manifest.json` con digest normalizado,
  siete repositorios backend, SHA inmutable y remote autorizado.
- Hacer que el generador acepte únicamente una base fusionada o una rama de
  integración aprobada y verifique alcanzabilidad sin consultar GitHub real
  durante las pruebas.
- Extender el único comando existente `opsxj:workspace:reconstruct` para
  materializar el manifiesto sólo en un workspace dedicado y gestionado.
- Definir un perfil integrado versionado para SDK, restore Release, build y
  recepción del plan de pruebas que consumen los Prompts 13 y 14.
- Añadir fixtures Git bare locales, pruebas de no mutación y documentación.

## Non-goals

- No se cambia la interfaz pública de `opsxj:orchestrate:new`, CI, archive ni
  se crean cambios en repositorios satélite.
- No se ejecuta una validación funcional completa ni se implementa la
  atestación remota; pertenecen a los Prompts 13 a 15.
- No se añade un bootstrap o reconstructor paralelo.

## Capabilities

### New Capabilities

- `jira-scrum-384`: manifiesto funcional inmutable y reconstrucción integrada
  segura en workspace dedicado.

### Modified Capabilities

- `jira-scrum-382`: los contratos de manifiesto y perfil se consumen de forma
  operativa por los comandos existentes.

## Impact

- Jira: SCRUM-384 — RECONSTRUCCION-INTEGRADA-MANIFIESTO.
- Código: `Tools/jira-open/multirepo-manifest.ps1`,
  `Tools/jira-open/workspace-reconstruct.ps1` y pruebas locales.
- Contexto: `openspec/context/multi-repo-context.md`, catálogo y contratos de
  SCRUM-382.
- Consumidores posteriores: Prompts 13 a 15.
