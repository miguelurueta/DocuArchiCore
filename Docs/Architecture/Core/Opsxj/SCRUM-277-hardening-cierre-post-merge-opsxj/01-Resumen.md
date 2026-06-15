# SCRUM-277 - Hardening Cierre Post-Merge OPSXJ

## Objetivo

Endurecer el cierre post-merge del flujo OPSXJ para que `opsxj:orchestrate:archive` pueda archivar cambios mergeados por squash, valide condiciones criticas antes de mutar archivos y no dependa exclusivamente de metadata fragil en PR o commits para cambios de tooling.

## Alcance

- Tooling OPSXJ en `Tools/jira-open`.
- Flujo `opsxj:orchestrate:publish`.
- Flujo `opsxj:orchestrate:archive`.
- Guard de cambios en `Tools/jira-open`.
- Documentacion tecnica del flujo.

## Fuera de alcance

- APIs runtime.
- Servicios de negocio.
- Repositorios de datos.
- Contratos HTTP o JSON.
- E2E funcional de modulos de negocio.

## Resultado esperado

- `publish` detecta estrategias de PR que `archive` rechazaria.
- `archive` acepta PRs mergeados por squash cuando GitHub reporta el PR como mergeado.
- `archive` ejecuta validaciones de merge antes de limpieza y mutaciones.
- El guard de tooling acepta evidencia versionada mediante `tooling-governance.json`.
