## Why

Las piezas existentes de manifest, reconstrucción, clasificación y estado cubren parte
del modelo multi-repo, pero no comparten contratos versionados ni fixtures locales.
Sin esa base, los Prompts 11 a 16 pueden introducir representaciones incompatibles de
la misma unidad de integración.

## What Changes

- Definir contratos JSON versionados para resolución de dependencias, manifiesto,
  plan de validación y atestación.
- Añadir muestras válidas/inválidas, un catálogo de siete repositorios y helpers de
  Git bare temporales que funcionen sin red.
- Añadir helpers de prueba para normalización determinista, digest y
  `validationUnitId`, clasificación y validación de contratos.
- Documentar qué entregas posteriores consumen cada contrato.

## Non-goals

- No se modifica la interfaz ni el comportamiento de `orchestrate:new`,
  `workspace:reconstruct`, CI ni archive.
- No se modifican repositorios satélite ni se consulta GitHub durante las pruebas.

## Capabilities

### New Capabilities

- `jira-scrum-382`: contratos y fixtures deterministas para la integración
  multi-repo.

### Modified Capabilities

- None.

## Impact

- Jira: SCRUM-382.
- Código y fixtures: `Tools/jira-open`.
- Consumidores posteriores: Prompts 11 a 16.
