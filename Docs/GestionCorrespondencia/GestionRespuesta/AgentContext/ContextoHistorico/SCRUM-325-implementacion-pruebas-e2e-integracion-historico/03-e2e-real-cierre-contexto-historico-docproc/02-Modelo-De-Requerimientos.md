# Modelo de requerimientos

## REQ-325-01 - E2E real

El flujo debe ejecutarse contra API y base de datos reales, con JWT real. La prueba debe quedar deshabilitada por defecto y solo correr con `RUN_SCRUM325_LIVE_E2E=1`.

La corrida completa debe usar varios `id_respuesta_radicado` reales. Por defecto la prueba descubre fixtures desde `ra_context_history_document_index`; tambien se pueden fijar con `SCRUM325_ID_RESPUESTA_RADICADOS`.

## REQ-325-02 - Permiso real

El JWT usado por la prueba debe contener `perm=gcor.ctxhist.index.operar`, o el permiso configurado en `SCRUM325_REQUIRED_PERMISSION`.

## REQ-325-03 - Correlacion SQL

El `operationId` devuelto por la API debe existir en:

- `ra_docproc_job`.
- `ra_docproc_event` via join con `ra_docproc_job`.
- `ra_context_history_context_events`.
- `ra_context_history_index_operation` cuando el flujo administrativo registre operacion agrupadora.
- `ra_context_history_index_operation`, cuando aplique al endpoint ejecutado.

## REQ-325-04 - Persistencia documental

Los documentos procesados deben dejar trazabilidad de Document Processing en `ra_context_history_document_index.metadata_json` y no deben persistir fragmentos para documentos con estado distinto de `ready`.

La prueba completa debe esperar que `ra_docproc_job` salga de `queued`, `running` o `retry_pending`. Si los workers OCR/Office estan apagados y los jobs quedan colgados en cola, la prueba debe fallar.

## REQ-325-05 - Integridad de fragmentos

Los fragmentos listos deben tener `stable_source_hash`, `fragment_hash` y `sequence` unico por documento. No debe haber `fragment_hash` duplicado dentro del fixture.

Cuando `SCRUM325_REQUIRE_READY` no sea `0`, al menos un documento del fixture debe terminar `ready` y debe existir al menos un fragmento real en `ra_context_history_document_fragment`.

## REQ-325-06 - OCR/Office encapsulados

Si Document Processing enruta a OCR u Office, `ra_docproc_job.processor_type` debe referenciar `ra_ocr_job` o `ra_office_job` por `processor_job_id`. Contexto Historico no debe orquestar directamente esos servicios.

## REQ-325-07 - Concurrencia

La suite debe ejecutar varias indexaciones concurrentes controladas y validar que cada corrida tenga `operationId` unico, no deje jobs sin terminar y no duplique `fragment_id`.
