## Why

Se requiere acelerar la creacion de cambios OpenSpec basados en Jira para reducir trabajo manual y mantener consistencia.

## What Changes

- Blindar el contrato del endpoint legacy de anexos de respuesta radicada para que `data[]` incluya `NombreArchivo`.
- Confirmar que `NombreArchivo` proviene de `ra_anexos_respuesta.nombre_archivo`.
- Actualizar documentacion existente de SCRUM-162 y crear documentacion tecnica SCRUM-328.
- Agregar pruebas focales de repository, service y controllers para evitar regresion del contrato.

## Capabilities

### New Capabilities
- jira-scrum-328: Inicio de cambio OpenSpec originado en Jira issue SCRUM-328.

### Modified Capabilities
- GestionCorrespondencia/GestionRespuesta: contrato de anexos de respuesta radicada.

## Impact

- Jira issue: https://contasoftcompany.atlassian.net/browse/SCRUM-328
- OpenSpec change path: openspec/changes/scrum-328-aculiza-api-lista-anexos/
- Backend rules reference: openspec/context/OPSXJ_BACKEND_RULES.md
- Backend architecture review standard: Docs/Architecture/Core/Skills/backend-architecture-review-skill-draft.md
