# SCRUM-325 - E2E real y cierre Contexto Historico Document Processing

## Objetivo

Cerrar la integracion de Contexto Historico con `IDocumentProcessingService` mediante una prueba E2E viva, trazabilidad SQL y documentacion tecnica. El cambio no introduce API publica nueva; valida el flujo existente:

```text
RespuestaHistoricalDocumentExtractionService
  -> IRespuestaHistoricalDocumentProcessingAdapter
  -> IDocumentProcessingService
  -> ra_docproc_*
  -> ra_context_history_*
```

## Alcance

- Prueba E2E viva en `Tools/e2e-agent/test/scrum325ContextHistoryDocumentProcessingCloseout.live.e2e.test.js`.
- Validacion de JWT real y permiso `gcor.ctxhist.index.operar`.
- Validacion SQL de `ra_docproc_job`, `ra_docproc_artifact`, `ra_docproc_event`, `ra_context_history_document_index`, `ra_context_history_document_fragment`, `ra_context_history_context_events` y `ra_context_history_index_operation`.
- Validacion condicional de `ra_ocr_job` y `ra_office_job` cuando existan jobs especializados referenciados por Document Processing.

## Fuera de alcance

- No crea controllers, DTOs, repositorios ni servicios nuevos.
- No migra OCR ni Office fuera de Document Processing.
- No expone rutas fisicas, texto completo ni artefactos internos al frontend.
- No valida ni implementa SCRUM-294. La API tool-calling `POST /api/GestionCorrespondencia/respuestas/contexto-historico` es otro alcance y no es prerrequisito para probar la indexacion real por Document Processing.
