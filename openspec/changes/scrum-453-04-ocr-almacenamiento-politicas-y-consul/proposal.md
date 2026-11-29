## Why

SCRUM-450 a SCRUM-452 entregaron política durable, almacenamiento y extracción común OCR/Office. Falta administrar políticas mediante HTTP y consultar resultados por gabinete con permisos vigentes y versión exacta. SCRUM-453 cierra el núcleo antes de integrar Solicitud.

## What Changes

- Administración de política base/override, pausa, intenciones, reintento y backfill con concurrencia, auditoría e idempotencia.
- Lectura documental y búsqueda textual acotada por gabinete; autorización y versión antes de conteos y paginación.
- Reutilizar workers, manifiestos y fragmentos existentes; demostrar almacenamiento → extracción → consulta HTTP autorizada en Production.
- Sin React, motor/worker adicional, OCR dentro de HTTP ni activación productiva automática. Preservar APIs existentes.

## Capabilities

### New Capabilities
- jira-scrum-453: Administración y consulta autorizada de extracción común por gabinete.

### Modified Capabilities
- None. Nuevas rutas aditivas; mantener almacenamiento y /api/document-processing/jobs.

## Impact

- Jira: https://contasoftcompany.atlassian.net/browse/SCRUM-453.
- Código: DocuArchi.Api, MiApp.DTOs, MiApp.Models, MiApp.Repository y MiApp.Services. Coordinación/pruebas/SQL/docs: DocuArchiCore.
- Rutas confirmadas por fase 04: DocumentProcessing/IntegracionAlmacenamientoContextoSolicitud en cada capa. DI modular existente.
- Fuentes: refinement.md, design.md y contexto-inicial.md. Documentación propia: Docs/DocumentProcessing/IntegracionAlmacenamientoContextoSolicitud/Core/SCRUM-453-politicas-consulta-autorizada/.
- Referencias obligatorias: openspec/context/OPSXJ_BACKEND_RULES.md; openspec/context/multi-repo-context.md; Docs/Architecture/Core/Skills/backend-architecture-review-skill-draft.md; Docs/Architecture/Core/REGLA-DIAGNOSTICO-ERRORES-API.md (ERR-01..08); Docs/Architecture/Core/REGLA-LEGIBILIDAD-METODOS.md (LEG-01..08); Docs/Architecture/Core/REGLA-VALIDACION-DOCUMENTAL-LOCAL.md (DOC-01..08).
