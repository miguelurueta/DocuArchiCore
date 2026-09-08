# Observabilidad

## Logs De Operacion

`RespuestaHistoricalContextIndexacionController` registra:

- `endpoint`
- `requestId`
- `operationId`
- `usuarioId`
- `alias`
- `success`
- `status`
- conteos principales

`RespuestaHistoricalDocumentExtractionAdminService` registra:

- `requestId`
- `operationId`
- `alias`
- `selected`
- `processed`
- `ready`
- `pendingOcr`
- `unsupported`
- `failed`
- `skipped`
- `dryRun`
- `force`
- `durationMs`

## Eventos

`IRespuestaHistoricalDocumentExtractionService` inserta evento por documento procesado cuando `dryRun=false`:

```text
event_type=document_extraction
event_status=ready|failed|unsupported|pending_ocr|skipped
```

Para calidad textual baja, el evento debe quedar con:

```text
event_status=pending_ocr
error_code=CTX_HIST_DOC_LOW_TEXT_QUALITY
```

Este caso cubre PDFs digitalizados o con mapa de glyphs sin texto Unicode legible. El servicio no expone el texto corrupto; solo registra el estado, codigo funcional y mensaje sanitizado.

## Datos Prohibidos En Logs/API

- Texto documental completo.
- Fragmentos completos.
- Bytes.
- Paths fisicos.
- URLs temporales.
- Tokens.
- Passwords.
- Connection strings.
- SQL sensible.

## Estados Terminales

Despues de una ejecucion real, los documentos seleccionados deben terminar en:

- `ready`
- `pending_ocr`
- `unsupported`
- `failed`
- `skipped`
- `skipped_duplicate`

No deben permanecer en `pending`.

## Alertas Operativas

Debe tratarse como alerta operativa cualquier incremento de:

- `pending_ocr` con `CTX_HIST_DOC_LOW_TEXT_QUALITY`: documento requiere OCR o reprocesamiento de origen.
- `pending_ocr` por imagen/TIF: OCR pendiente, fuera del alcance de SCRUM-297.
- `failed` con error de ruta/archivo: revisar almacenamiento fisico.

Los documentos en `pending_ocr`, `unsupported` o `failed` no deben tener filas persistidas en `ra_context_history_document_fragment`. Si existen, el reporte SQL de evidencia debe considerarlo inconsistencia de indice y se debe reejecutar `extraer-documentos` con `force=true` para limpiar fragmentos obsoletos.
