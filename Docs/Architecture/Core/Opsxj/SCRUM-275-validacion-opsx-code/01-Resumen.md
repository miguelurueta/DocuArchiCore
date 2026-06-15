# SCRUM-275 - Validacion OPSX Code

## Objetivo

Integrar el estandar `backend-architecture-review` al flujo OPSXJ para que los cambios OpenSpec nazcan con tareas arquitectonicas correctas y para que `opsxj:orchestrate:publish` no publique sin evidencia de revision vigente.

## Alcance

- Tooling `Tools/jira-open/opsxj.ps1`.
- Plantilla generada por `opsxj:orchestrate:new`.
- Gate previo a `opsxj:orchestrate:publish`.
- Pruebas del tooling OPSXJ.
- Documentacion tecnica del flujo.

## No Alcance

- No cambia runtime funcional de API.
- No cambia contratos HTTP ni JSON.
- No cambia `sync.md`.
- No cambia `orchestrate:archive`.
- No migra deuda historica fuera del diff.
- No ejecuta E2E porque el cambio es de tooling/gobernanza.
