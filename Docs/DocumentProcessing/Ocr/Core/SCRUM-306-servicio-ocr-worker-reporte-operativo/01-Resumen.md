# SCRUM-306 - Servicio OCR worker y reporte operativo

## Resumen

SCRUM-306 implementa la capa interna para encolar, tomar, ejecutar y reportar jobs OCR asincronos sobre la tabla existente `ra_ocr_job`.

No crea API publica, no crea controller OCR, no modifica Swagger y no expone rutas fisicas al frontend.

## Alcance

| Area | Decision |
|---|---|
| Cola | Reutiliza `ra_ocr_job` con estados `queued` y `retry_pending`. |
| Worker | Toma jobs pendientes de forma idempotente y los pasa a `processing`. |
| Procesador OCR | Se desacopla mediante `IOcrJobProcessor`; el motor real queda reemplazable. |
| Reporte operativo | Agrupa jobs por estado, error, provider, perfil, duracion y documentos grandes. |
| Persistencia | Usa `DapperCrudEngine + QueryOptions`; no introduce Entity Framework ni SQL en services. |
| API publica | No aplica. |
| Frontend | No consume directamente; debe esperar API Document Processing superior. |

## Repos Impactados

| Repo | Cambio |
|---|---|
| `MiApp.Repository` | Extiende `IOcrJobRepository` y `OcrJobRepository` para cola, toma atomica por estado, finalizacion, retry, cancelacion y consulta operativa. |
| `MiApp.Services` | Agrega modelos y servicios internos en `Service/DocumentProcessing/Ocr/Workers/`. |
| `DocuArchi.Api` | Registra DI modular en `RespuestaHistoricalContextServiceCollectionExtensions`. |
| `DocuArchiCore` | Agrega pruebas, E2E, OpenSpec y documentacion tecnica. |

## Fuera De Alcance

- No implementa motor OCR base.
- No crea hosted service productivo.
- No crea API publica ni contratos frontend.
- No modifica tablas ni migraciones.
- No implementa artefactos PDF/A ni retencion; eso pertenece a SCRUM-305.

