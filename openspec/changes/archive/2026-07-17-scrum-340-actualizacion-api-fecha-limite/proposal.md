## Why

El frontend necesita recalcular la fecha limite de respuesta cuando se cambia el tipo de tramite sobre un radicado existente. El endpoint actual calcula siempre desde la fecha actual, lo cual conserva el caso de radicacion nueva pero no cubre el caso legacy donde la fecha base debe ser la fecha original del radicado.

## What Changes

- Extender `GET /api/tramite/tramites/solicitaFechaLimiteRespuesta` con query opcional `fechaBase`.
- Mantener compatibilidad total cuando `fechaBase` no se envia.
- Calcular dias habiles desde `(fechaBase ?? _todayProvider()).Date`, contando desde el dia siguiente.
- Preservar la resolucion de plantilla default, `numero_dias_vence` y feriados activos existentes.
- Sanitizar errores para no exponer `Exception.Message` al frontend.
- Agregar pruebas focales y de contrato para el endpoint.
- Crear documentacion tecnica formal del SCRUM.

## Capabilities

### New Capabilities
- jira-scrum-340: Fecha limite de respuesta soporta `fechaBase` opcional para cambio de tipo de tramite.

### Modified Capabilities
- Radicacion tramite: endpoint existente de fecha limite mantiene contrato y agrega parametro opcional compatible.

## Impact

- Jira issue: https://contasoftcompany.atlassian.net/browse/SCRUM-340
- OpenSpec change path: openspec/changes/scrum-340-actualizacion-api-fecha-limite/
- Backend rules reference: openspec/context/OPSXJ_BACKEND_RULES.md
- Backend architecture review standard: Docs/Architecture/Core/Skills/backend-architecture-review-skill-draft.md
