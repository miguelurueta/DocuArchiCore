## Why

La solución backend se compila desde siete repositorios hermanos. La CI actual reconstruye la topología, pero hace `fetch` de las puntas de los satélites sin fijar su SHA. Como resultado, un mismo PR puede ser validado contra dependencias distintas. Además, `publish -Resume` modifica la rama funcional, el detector clasifica el diff acumulado del PR y archive no es reanudable cuando los artefactos activos ya se movieron.

## What Changes

- Versionar un manifest de snapshot funcional a partir de `repo-catalog.json`; materializar los siete repositorios backend con SHA verificadas y `checkout --detach` antes de restaurar o compilar.
- Fijar el SDK con `global.json` y adaptar CI para clasificar solamente el commit entrante: documentación/evidencia se omite de forma visible, tooling ejecuta su suite y código o configuración de build reconstruye la solución completa.
- Convertir `publish -Resume` en una consulta remota de solo lectura; separar toda mutación en comandos iniciales o banderas explícitas.
- Detectar un archive existente antes de exigir artefactos activos, persistir evidencia/métricas en el archive y aceptar `skipped` solamente en el modo que declara la validación no aplicable.
- Añadir pruebas focales y documentación de operación para los contratos anteriores.

## Capabilities

### New Capabilities

- `reproducible-multirepo-build-manifest`: snapshot verificable de la topología backend.
- `incoming-commit-ci-classification`: decisión de CI por el diff que activó el evento.

### Modified Capabilities

- `jira-scrum-372`: trazabilidad del cambio y restricciones de tooling OPSXJ.
- `orchestrate-publish-resume`: reconciliación remota sin mutar el PR funcional.
- `orchestrate-archive`: reanudación idempotente, evidencia y métricas durables.

## Impact

- Rutas modificadas: `Tools/jira-open`, `.github/workflows`, `global.json`, OpenSpec y documentación de arquitectura.
- Repositorios satélite: no se modifican; se usan solo como fuentes de SHA y durante la compilación integradora.
- No hay API, controller, DTO, modelo, persistencia, DI ni contrato HTTP afectados.
- El detalle de diseño parte de PROMPT-10 y sustituye las tareas genéricas creadas por `orchestrate:new`.
