## Why

Después de que un PR satélite se fusiona, el diff local puede desaparecer y el publish histórico puede reducir erróneamente un cambio real a `traceability_only`. Esto obliga a reconstruir manualmente la secuencia de PR, checks y merges.

## What Changes

- Agregar `-Resume` y habilitar `-AutoMerge` explícito en `opsxj:orchestrate:publish`.
- Reconciliar el estado versionado con GitHub antes de evaluar diffs.
- Mantener los nodos `implementation_required` cuando su PR fue fusionado.
- Controlar dependencias, reintento único de CI por SHA y proyección compatible de `sync.md`.
- Agregar pruebas focales y documentación de operación/observabilidad.

## Impact

- Jira: SCRUM-370.
- Código: `Tools/jira-open/opsxj.ps1` y prueba focal de publish.
- Documentación: `Docs/Architecture/orquestador/Core/SCRUM-370-publish-resume-opsxj/`.
- No modifica APIs, DTOs, modelos, DI, repositorios ni bases de datos.

## Compatibility

La invocación de `opsxj:orchestrate:publish` sin `-Resume` conserva su ruta histórica. Las transiciones remotas y el merge automático solo ocurren con banderas explícitas.
