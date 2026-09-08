# Contratos API

No se crea endpoint nuevo.

## Endpoint Existente

- Metodo: `POST`
- Ruta: `api/GestionCorrespondencia/respuestas/contexto-historico/indexacion/extraer-documentos`
- Controller: `RespuestaHistoricalContextIndexacionController`
- Permiso: `gcor.ctxhist.index.operar`
- Request: `RespuestaHistoricalDocumentExtractionRunRequestDto`
- Response: `AppResponses<RespuestaHistoricalDocumentExtractionRunResponseDto>`

## Comportamiento Nuevo

El mismo endpoint ahora puede procesar documentos Office descubiertos en `ra_context_history_document_index`:

- `.docx`: `ready` con fragmentos si el texto es usable.
- `.xlsx`: `ready` con fragmentos si hay celdas con valores usables.
- `.doc`: `ready` solo si LibreOffice esta habilitado y convierte correctamente; si no, `unsupported`.

## Codigos Nuevos

| Codigo | Estado | Escenario |
|---|---|---|
| `CTX_HIST_DOC_OFFICE_DOCX_READER_FAILED` | `failed` | DOCX corrupto o no compatible. |
| `CTX_HIST_DOC_OFFICE_XLSX_READER_FAILED` | `failed` | XLSX corrupto o no compatible. |
| `CTX_HIST_DOC_LEGACY_DOC_CONVERTER_UNAVAILABLE` | `unsupported` | LibreOffice no configurado o conversion deshabilitada. |
| `CTX_HIST_DOC_LEGACY_DOC_CONVERSION_FAILED` | `failed` | LibreOffice no genera DOCX convertido. |
| `CTX_HIST_DOC_LEGACY_DOC_CONVERSION_TIMEOUT` | `failed` | Timeout del proceso externo. |
