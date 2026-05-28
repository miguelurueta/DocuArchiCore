## Why

El componente `EliminarDocumento` requiere cierre final para quedar productivo y auditable en tres ejes:

1. Cierre funcional de restricciones que hoy no bloquean en causales críticas.
2. Normalización enterprise de errores sin ruptura de integración frontend.
3. Consolidación de documentación técnica final con arquitectura integral y diagramas por componente representativo.

## What Changes

- Endurecer reglas de restricción para shared activo y producción+radicado activo.
- Incorporar persistencia de inconsistencia en compensación post-fallo físico.
- Definir y aplicar política explícita para XML índice expediente en delete.
- Normalizar respuestas de error con catálogo de códigos estable y extensiones backward-compatible.
- Generar paquete documental final en `Docs/GestorDocumental/EliminarDocumento/StorageEngine/Arquitectura-Final/`.
- Actualizar documentación de integración frontend existente (`SCRUM-215-Integracion-Frontend-Delete-StorageEngine.md`).

## Capabilities

### Modified Capabilities

- `jira-scrum-228`: cierre funcional y operativo de la API de eliminación documental.

## Compatibility Constraints

- No romper `AppResponses` base.
- No alterar mapeo HTTP/meta.status vigente del módulo delete.
- No exponer datos sensibles en respuestas públicas.
- No introducir SQL manual.

## Impact

- Jira issue: https://contasoftcompany.atlassian.net/browse/SCRUM-228
- OpenSpec change path: `openspec/changes/scrum-228-cierre-funcional-api-eliminar-documento/`
- Repos esperados: `DocuArchiCore`, `MiApp.Services`, `MiApp.Repository`, `MiApp.Models`, `DocuArchi.Api`
- Referencias de reglas: `openspec/context/OPSXJ_BACKEND_RULES.md`
