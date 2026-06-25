# Observabilidad

## Logs

El flujo conserva logs de `RespuestaHistoricalDocumentExtractionService` por lote y agrega logs sanitizados del extractor Office/conversor.

Campos relevantes:

- `operationId`
- `requestId`
- `stableSourceId`
- `documentContextId`
- `idDocumento`
- `extension`
- `extractionStatus`
- `errorCode`
- `durationMs`

## Eventos

Se reutiliza `ra_context_history_context_events` con:

- `event_type=document_extraction`
- `event_status=ready|pending_ocr|unsupported|failed|skipped`
- `error_code`
- `id_respuesta_radicado`
- `id_documento`
- `gabinete`

## Datos Prohibidos En Logs/API

- Texto completo.
- Fragmentos completos.
- Paths fisicos o temporales completos.
- Bytes.
- Tokens, passwords, connection strings.
- Stdout/stderr completo de LibreOffice.
