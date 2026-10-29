## Why

SCRUM-450 y SCRUM-451 registran intenciones durables y manifiestos confirmados, pero todavía no despachan automáticamente todos los archivos a DocumentProcessing. SCRUM-452 implementa la fase 3: extracción compartida, asíncrona, recuperable y versionada sobre los procesadores OCR/Office existentes.

## What Changes

- Reclamar intenciones con lease, límite distribuido por base/perfil, política efectiva y reintentos acotados.
- Despachar un job idempotente por archivo del manifiesto sin usar la rama síncrona ni modificar originales.
- Agregar disponibilidad documental y referencias a resultados OCR/Office existentes; rechazar resultados obsoletos, parciales o sin artefactos como completos.
- Implementar el ejecutor interno de backfill explícito con checkpoint durable; las APIs administrativas corresponden a la fase 4.
- Conservar contratos públicos del GET de jobs y comprobar ERR-01..08 en su respuesta serializada en Production.

## Capabilities

### New Capabilities
- jira-scrum-452: Despacho y extracción compartida de almacenamiento con recuperación e idempotencia.

### Modified Capabilities
- DocumentProcessing/OCR/Office: ampliar los servicios y coordinadores existentes manteniendo sus consumidores.

## Impact

- Jira issue: https://contasoftcompany.atlassian.net/browse/SCRUM-452
- OpenSpec change path: openspec/changes/scrum-452-03-ocr-almacenamiento-worker-y-extraccio/
- Backend rules reference: openspec/context/OPSXJ_BACKEND_RULES.md
- Backend architecture review standard: Docs/Architecture/Core/Skills/backend-architecture-review-skill-draft.md
- Contexto multi-repo regenerado: openspec/context/multi-repo-context.md.
- Norma de errores: Docs/Architecture/Core/REGLA-DIAGNOSTICO-ERRORES-API.md.
- Documentación propia: Docs/DocumentProcessing/IntegracionAlmacenamientoContextoSolicitud/Core/SCRUM-452-worker-extraccion-compartida/README.md.
- Dependencias: fases SCRUM-450 y SCRUM-451. Models, Repository, Services y API requieren cambios; DTOs solo si la inspección demuestra una adición compatible necesaria. Abstractions permanece de consulta.
- No incluye React, nuevas APIs administrativas, búsqueda, adaptador de Solicitud, activación productiva ni despliegue.
