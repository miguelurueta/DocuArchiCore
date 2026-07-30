## Why

El usuario necesita copiar datos de un radicado consultado hacia el formulario activo de radicacion sin persistir automaticamente un nuevo radicado y sin migrar controles legacy WebForms.

## What Changes

- Agregar `POST /api/radicacion/consulta-previa/copiar-datos`.
- Agregar DTOs publicos de request/response para preparacion de copia.
- Agregar modelos internos y servicio de accion para validar, cargar origen/destino, mapear campos y detectar sobrescritura.
- Reutilizar BE-03 detalle y BE-01 estructura; no agregar SQL nuevo en repository.
- Agregar errores funcionales `CONSULTA_PREVIA_COPIAR_*`.
- Agregar pruebas focales y E2E real con evidencia.
- Crear documentacion tecnica enterprise en `Docs/Radicacion/ConsultaPrevia/Core/SCRUM-353-copiar-datos-radicado-consulta-previa/`.

## Capabilities

### New Capabilities
- jira-scrum-353: Preparar copia de datos de radicado consultado para formulario de radicacion.

### Modified Capabilities
- None.

## Impact

- Jira issue: https://contasoftcompany.atlassian.net/browse/SCRUM-353
- OpenSpec change path: openspec/changes/scrum-353-api-copiar-datos-consulta-previa/
- Backend rules reference: openspec/context/OPSXJ_BACKEND_RULES.md
- Backend architecture review standard: Docs/Architecture/Core/Skills/backend-architecture-review-skill-draft.md
