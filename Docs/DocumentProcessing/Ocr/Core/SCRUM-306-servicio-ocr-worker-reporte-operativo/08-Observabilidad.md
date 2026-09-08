# Observabilidad

Eventos obligatorios implementados:

| Evento | Componente | Campos |
|---|---|---|
| `ocr_job_queued` | `OcrJobQueueService` | `operationId`, `stableSourceId`, `ocrJobId`, `provider`, `priority`. |
| `ocr_job_started` | `OcrJobWorker` | `operationId`, `stableSourceId`, `ocrJobId`, `attemptCount`. |
| `ocr_job_completed` | `OcrJobWorker` | `operationId`, `stableSourceId`, `ocrJobId`, `finalStatus`, `durationMs`. |
| `ocr_job_failed` | `OcrJobWorker` | `operationId`, `stableSourceId`, `ocrJobId`, `errorCode`, `durationMs`. |
| `ocr_job_retry_scheduled` | `OcrJobQueueService` | `ocrJobId`, `requestedBy`, `forceRetryReady`, `reason`. |
| `ocr_job_cancelled` | `OcrJobQueueService` | `ocrJobId`, `requestedBy`, `reason`. |

## Sanitizacion

No registrar:

- tokens
- passwords
- connection strings
- contenido documental
- SQL sensible
- rutas fisicas en respuestas publicas

## Metricas Derivadas

El reporte operativo calcula:

- total OCR
- listos
- fallidos
- low quality
- pendientes/retry
- tiempo promedio
- errores por `error_code`
- documentos grandes
- agrupacion por provider/perfil

