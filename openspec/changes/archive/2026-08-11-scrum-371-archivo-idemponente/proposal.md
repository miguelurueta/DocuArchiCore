## Why

El cierre de un cambio OPSXJ dependía de una evidencia local ignorada, y una
reanudación de archive podía volver a evaluar artefactos que ya habían sido
movidos al worktree de archive. Esto hacía que un cierre multi-repo requiriera
intervención manual y no dejaba métricas durables.

## What Changes

- Versionar `validation-evidence.json` junto al cambio OpenSpec y conservar la
  ubicación histórica como caché compatible.
- Hacer `opsxj:orchestrate:archive -Resume` y `-AutoMerge` reentrantes: un
  archive preparado reutiliza su worktree y PR, verifica checks antes del merge
  y solo actualiza Jira después de comprobar `origin/main`.
- Persistir el contrato de archive y crear `flow-metrics.json` con las fases
  operativas; `orchestrate:status -Output json` las expone para cambios
  archivados.
- Aislar la concurrencia de CI por repositorio y PR, y publicar un resumen de
  ejecución de GitHub Actions.

## Scope

El único repositorio con código es `DocuArchiCore`, en `Tools/jira-open` y el
workflow de GitHub Actions. Los repositorios satélite quedan como
`traceability_only`; no se crean APIs, DTOs, modelos, servicios ni repositorios
de negocio.

## Impact

- Jira: [SCRUM-371](https://contasoftcompany.atlassian.net/browse/SCRUM-371)
- Coordinator PR: https://github.com/miguelurueta/DocuArchiCore/pull/501
- Contrato afectado: CLI/JSON de `opsxj:validation:evidence`,
  `opsxj:orchestrate:archive` y `opsxj:orchestrate:status`.
