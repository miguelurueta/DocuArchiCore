# Observabilidad

## Eventos/logs nuevos

| Evento | Emisor | Momento | Campos |
|---|---|---|---|
| `ctx_hist_docproc_request_created` | Adapter | Antes de crear request DocProc | `requestId`, `operationId`, `idRespuestaRadicado`, `stableSourceId`, `sourceType`, `gabinete`, `idDocumento` |
| `ctx_hist_docproc_submitted` | Adapter | Despues de `CreateJobAsync` | `docprocJobId`, `processorType`, `status` |
| `ctx_hist_docproc_mapping_started` | Adapter | Antes de mapear `GetJobAsync` | `docprocJobId`, `status`, `processorType` |
| `ctx_hist_docproc_completed` | Adapter | Fin exitoso/controlado | `durationMs`, `status`, `errorCode` |
| `ctx_hist_docproc_failed` | Adapter | Excepcion controlada | `durationMs`, `errorCode` |

## Campos obligatorios cubiertos

| Campo SKILL | Cubierto | Donde |
|---|---|---|
| `requestId` | Si | Logs adapter, contexto API, metadata. |
| `usuarioId` | Si | Propagado en opciones y request DocProc. |
| `operationId` | Si | Metadata y logs. |
| `stableSourceId` | Si | Request, logs, metadata. |
| `durationMs` | Si | Logs adapter. |
| `errorCode` | Si | Result mapper, logs y metadata. |
| `metaStatus` | Parcial | AppResponses existentes del endpoint. |
| `Code` | Si | `ErrorCode` funcional. |
| `UserMessage` | Si | Resultado normalizado y metadata. |

## Metadata persistida

`ra_context_history_document_index.metadata_json.document_processing` contiene:

```json
{
  "id_respuesta_radicado": 615,
  "id_anexo_respuesta": null,
  "stable_source_id": "string",
  "docproc_job_id": 123,
  "processor_type": "OCR|OFFICE|PDF_TEXT|UNSUPPORTED",
  "processor_job_id": null,
  "operation_id": "ctx-hist-index-doc-extract-*",
  "normalized_status": "pending_ocr",
  "original_status": "queued",
  "error_code": null,
  "success": true,
  "artifacts": []
}
```

## Sanitizacion

No se registran:

- tokens
- passwords
- connection strings
- contenido documental
- SQL sensible
- rutas fisicas expuestas por API publica

El E2E valida que el flujo no dependa de mocks y que no cree fragmentos falsos.

## Correlacion operativa

Para soporte, usar:

1. `requestId` del `AppResponses.meta`.
2. `operationId` de la respuesta.
3. `docproc_job_id` en metadata historica.
4. Eventos `ra_docproc_event` por `docproc_job_id`.

