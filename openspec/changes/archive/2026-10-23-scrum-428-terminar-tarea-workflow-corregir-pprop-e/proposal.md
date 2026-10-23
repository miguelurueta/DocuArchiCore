## Why

SCRUM-428 corrige la pérdida de causa en `POST /api/workflow/tareas/{idTarea}/terminaciones`: requisitos documentales incumplidos o no evaluables se convierten en HTTP 503, la fábrica omite las violaciones y los logs confunden correlación HTTP con idempotencia. Hallazgos revalidados el 2026-10-23 en `refinement.md` y `evidence/exploration-baseline.json`.

## What Changes

- Propagar causas tipadas desde el evaluador hasta la respuesta HTTP, reutilizando estados, catálogo y AppError existentes.
- Reclasificar sólo los rechazos documentales: incumplimiento → 422; configuración incompleta → 409. Conservar los demás Code/status y el significado de message.
- Añadir diagnóstico controlado en meta.Metadata y detalles funcionales permitidos después del error principal.
- Reutilizar el contexto HTTP de correlación, sin cambiar idempotencia ni fingerprint.
- Distinguir fallos secundarios de rollback conservando el error principal.
- Exigir descripción no vacía en todo fallo; preservar Cause de consultas/escrituras y distinguir fallo SQL de consulta exitosa sin filas, sin publicar textos crudos del proveedor.
- Mantener un catálogo documental de Code/HTTP, significados, causas técnicas y acciones, con cobertura contra los códigos emitidos.
- Extender suites y runners existentes, con HTTP Production, persistencia real, fixtures propios y evidencia verificable.
- Documentar en una carpeta propia de SCRUM-428 enlazando la arquitectura previa.

## Capabilities

### New Capabilities
- `jira-scrum-428`: clasificación, propagación, diagnóstico seguro y correlación de errores del comando existente de terminación Workflow.

### Modified Capabilities
- Ninguna migración general de APIs.

## Impact

| Repo | Cambio previsto |
|---|---|
| MiApp.Models | Correlación aditiva del comando y diagnóstico interno, sin modelo de tabla. |
| MiApp.Repository | Preservar causa de consultas/escrituras y rollback secundario MySQL/SQL Server, sin SQL/DDL nuevo. |
| MiApp.Services | Evaluación/preparación/resultados, fábrica de errores existente y logs. |
| DocuArchi.Api | Contexto HTTP, mapping server-only y DI modular del mismo endpoint. |
| DocuArchiCore | Pruebas, Tools/e2e-agent, documentación y OpenSpec. |
| DTOs / Abstractions / Web | Sin cambio de código; reutilizar contratos. React sólo inspección de compatibilidad. |

Fuera de alcance: lectores documentales faltantes, reglas nuevas, UI, preview Normal/Final, workers, outbox nuevo, flags, DryRun, DDL y cierre directo SCRUM-422. El outbox existente sólo se observa para verificar efectos.

Jira: https://contasoftcompany.atlassian.net/browse/SCRUM-428 · PR: https://github.com/miguelurueta/DocuArchiCore/pull/730.

Aplican `openspec/context/OPSXJ_BACKEND_RULES.md`, el estándar de arquitectura y ERR-01..08 de `Docs/Architecture/Core/REGLA-DIAGNOSTICO-ERRORES-API.md`. Estado: planificación, sin corrección runtime ni pruebas funcionales aprobadas.
