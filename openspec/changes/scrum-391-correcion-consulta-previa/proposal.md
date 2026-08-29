## Why

El preview `POST /api/radicacion/consulta-previa/copiar-datos` conserva el texto
de remitente y destinatario, pero no entrega el identificador de negocio que el
formulario de destino necesita para restaurar el selector de manera atomica.

## What Changes

- Agregar una referencia especial, opcional y aditiva por cada campo copiable
  compatible de remitente o destinatario.
- Resolver los identificadores tecnicos solo dentro del caso de uso; el endpoint
  de detalle y el request existente no se amplian.
- Validar el tercero externo por existencia y el destinatario interno por su
  estado activo, siempre con el `defaulalias` autenticado.
- Actualizar las pruebas E2E, unitarias y la documentacion tecnica existente de
  SCRUM-353 sin reabrir su OpenSpec archivado.

## Capabilities

### New Capabilities
- jira-scrum-391: Referencias especiales de remitente y destinatario en el
  preview de copiar datos de Consulta Previa.

### Modified Capabilities
- None.

## Impact

- Jira issue: https://contasoftcompany.atlassian.net/browse/SCRUM-391
- OpenSpec change path: `openspec/changes/scrum-391-correcion-consulta-previa/`
- Repositorios con codigo: `MiApp.DTOs`, `MiApp.Models`, `MiApp.Repository` y
  `MiApp.Services`.
- Repositorio coordinador: `DocuArchiCore` (OpenSpec, pruebas E2E y
  documentacion). `DocuArchi.Api` no requiere cambio de codigo: conserva el
  controller, autorizacion, OpenAPI y DI actuales.
- Backend rules reference: `openspec/context/OPSXJ_BACKEND_RULES.md`.
- Backend architecture review standard:
  `Docs/Architecture/Core/Skills/backend-architecture-review-skill-draft.md`.
