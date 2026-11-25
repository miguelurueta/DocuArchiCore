## Why

Workflow y Radicación necesitan actualizar la tipología de un documento existente con permisos independientes, acceso al recurso acreditado y persistencia coherente. El catálogo actual consulta tipologías, pero no constituye una autorización de escritura ni preserva una identidad de regla por cada elemento público.

## What Changes

- Crear una API de actualización para Workflow/Radicación con selección positiva o null explícito y rechazo del campo omitido.
- Aplicar la clasificación de la regla del trámite en una selección positiva; conservar clasificación al quitar tipología cuando la política vigente lo permite.
- Incorporar permisos independientes de Workflow, Radicación y Producción, conservando el permiso de Migración y corrigiendo sus metadatos afectados.
- Construir componentes compartidos de resolución, autorización, restricciones, persistencia, auditoría y coordinación SQL/XML para reutilización posterior.
- Entregar pruebas, E2E y documentación propias de SCRUM-500, con evidencia ERR-01..08, LEG-01..08 y DOC-01..08.
- Completar primero las verificaciones V-01..V-10 y confirmar las rutas propuestas. No implementar las APIs de Producción/Migración de SCRUM-501/SCRUM-502.

Restricción expresa D-16 del usuario: no modificar almacenamiento existente (código, contratos, comportamiento, registros DI, configuración ni esquema de soporte). Su revisión es una fuente de contexto, no una autorización para corregirlo. El nuevo recorrido de actualización de tipología y su recuperación pertenecen a los componentes propios de SCRUM-500; reutilizar capacidades existentes sin alterar su comportamiento. No convertir los hallazgos del almacenamiento en dependencias de corrección para este ticket.

## Capabilities

### New Capabilities
- jira-scrum-500: Actualización de tipología documental en Workflow/Radicación con controles de acceso, integridad y diagnóstico verificables.

### Modified Capabilities
- None.

## Impact

- Jira issue: https://contasoftcompany.atlassian.net/browse/SCRUM-500
- OpenSpec change path: openspec/changes/scrum-500-prompt-04-api-workflow-radicaci-n-y-comp/
- Backend rules reference: openspec/context/OPSXJ_BACKEND_RULES.md
- Multi-repo context: openspec/context/multi-repo-context.md, regenerado desde los checkouts primarios para SCRUM-500.
- Implementación prevista: DocuArchi.Api, MiApp.DTOs, MiApp.Models (perfiles y modelos necesarios), MiApp.Services, MiApp.Repository; pruebas y documentación en DocuArchiCore.
- Cierre previo y evidencia: Docs/GestorDocumental/TipologiasDocumentales/WorkflowRadicacion/Core/SCRUM-500-actualizacion-tipologia-workflow-radicacion/00-Cierre-Tecnico-Previo.md.
- Legibilidad de metodos: Docs/Architecture/Core/REGLA-LEGIBILIDAD-METODOS.md (LEG-01..08).
- Backend architecture review standard: Docs/Architecture/Core/Skills/backend-architecture-review-skill-draft.md
