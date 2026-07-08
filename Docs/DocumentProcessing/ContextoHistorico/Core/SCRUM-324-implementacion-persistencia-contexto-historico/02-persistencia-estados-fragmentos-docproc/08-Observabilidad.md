# Observabilidad

## Eventos

| Evento | Cuando ocurre |
|---|---|
| ctx_hist_docproc_result_received | Se recibe resultado de Document Processing para persistir. |
| ctx_hist_doc_quality_rejected | El guard rechaza texto. |
| ctx_hist_fragment_persisted | Se inserta fragmento valido. |
| ctx_hist_fragment_skipped | Se omite fragmento por estado, calidad o duplicado. |
| ctx_hist_status_updated | Se actualiza estado del documento historico. |

## Campos

- `requestId`
- `usuarioId`
- `operationId`
- `idRespuestaRadicado`
- `documentContextId`
- `docprocJobId`
- `processorType`
- `processorJobId`
- `stableSourceId`
- `status`
- `errorCode`
- `durationMs` en logs

## Sanitizacion

No se registra:

- tokens
- passwords
- connection strings
- SQL sensible
- contenido documental completo en payload de eventos
