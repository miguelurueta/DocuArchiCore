# Pruebas

## Ejecucion E2E real

```powershell
$env:RUN_SCRUM325_LIVE_E2E='1'
$env:E2E_USER='<usuario-real>'
$env:E2E_PASSWORD='<password-real>'
$env:SCRUM325_ID_RESPUESTA_RADICADOS='615,616'
$env:SCRUM325_MYSQL_CONNECTION_STRING='<connection-string>'
node --test Tools/e2e-agent/test/scrum325ContextHistoryDocumentProcessingCloseout.live.e2e.test.js
```

Opcional OCR:

```powershell
$env:SCRUM325_INCLUDE_OCR='1'
```

Precondicion de corrida completa: la API debe estar arrancada con workers OCR/Office habilitados cuando los documentos entren por cola. Si `DocumentProcessing:OcrWorker:Enabled=false` y `DocumentProcessing:OfficeWorker:Enabled=false`, la prueba fallara al detectar jobs `queued`.

Variables de control:

```powershell
$env:SCRUM325_MIN_FIXTURES='2'
$env:SCRUM325_CONCURRENCY='2'
$env:SCRUM325_WORKER_WAIT_MS='300000'
```

## SQL minimo manual

Reemplazar `<operationId>` por el valor devuelto por la prueba:

```sql
SELECT * FROM ra_docproc_job WHERE operation_id = '<operationId>';

SELECT a.*
FROM ra_docproc_artifact a
INNER JOIN ra_docproc_job j ON j.id = a.docproc_job_id
WHERE j.operation_id = '<operationId>';

SELECT e.*
FROM ra_docproc_event e
INNER JOIN ra_docproc_job j ON j.id = e.docproc_job_id
WHERE j.operation_id = '<operationId>'
ORDER BY e.created_at;

SELECT * FROM ra_ocr_job WHERE operation_id = '<operationId>';
SELECT * FROM ra_office_job WHERE operation_id = '<operationId>';

SELECT *
FROM ra_context_history_document_index
WHERE id_respuesta_radicado = 615;

SELECT f.*
FROM ra_context_history_document_fragment f
INNER JOIN ra_context_history_document_index d ON d.id = f.document_context_id
WHERE d.id_respuesta_radicado = 615
ORDER BY f.document_context_id, f.sequence;

SELECT *
FROM ra_context_history_context_events
WHERE operation_id = '<operationId>'
ORDER BY created_at;

SELECT *
FROM ra_context_history_index_operation
WHERE operation_id = '<operationId>';
```

`ra_context_history_index_operation` es evidencia opcional para este endpoint: si no hay fila, la correlacion obligatoria se conserva en `ra_context_history_context_events` y `ra_docproc_*`.

## Criterios de cierre

- La prueba no usa mocks.
- El JWT es real.
- Se procesan varios `id_respuesta_radicado`.
- Los jobs no quedan `queued`, `running` ni `retry_pending`.
- La concurrencia genera `operationId` unicos.
- Existe evidencia SQL por `operationId`.
- No hay fragmentos para documentos no `ready`.
- No hay hashes ni secuencias invalidas en fragmentos listos.
- En cierre completo, al menos un documento queda `ready` y genera fragmentos reales.

## Evidencia ejecutada

Corrida real ejecutada contra `DocuArchi.Api` local en `http://localhost:5022`:

```text
RUN_SCRUM325_LIVE_E2E=1
E2E_BASE_URL=http://localhost:5022
node --test Tools/e2e-agent/test/scrum325ContextHistoryDocumentProcessingCloseout.live.e2e.test.js
```

Resultado anterior de referencia, no suficiente como cierre completo porque los workers estaban apagados y los jobs quedaron en cola:

```text
pass 2, fail 0, skipped 0
operationId: ctx-hist-index-doc-extract-20260714214950-9771b8057d9d4513a6
idRespuestaRadicado: 615
processed: 5
pendingOcr: 5
docprocJobs: 5
docprocEvents: 10
contextEvents: 5
ocrJobs: 4
officeJobs: 1
```

Esa corrida valida trazabilidad y enrutamiento, pero no terminalidad ni chunks. La suite actual falla si se repite esa condicion con `SCRUM325_REQUIRE_READY` activo.

Corrida de cierre completa ejecutada contra `DocuArchi.Api` local en `http://localhost:5000` con workers activos:

```text
RUN_SCRUM325_LIVE_E2E=1
E2E_BASE_URL=http://localhost:5000
SCRUM325_ID_RESPUESTA_RADICADOS=615
SCRUM325_MIN_FIXTURES=1
SCRUM325_MAX_FIXTURES=1
SCRUM325_HTTP_TIMEOUT_MS=180000
node --test Tools/e2e-agent/test/scrum325ContextHistoryDocumentProcessingCloseout.live.e2e.test.js
```

Resultado de cierre terminal:

```text
PASS prevalidacion live
PASS multi-fixture-terminal
operationId: ctx-hist-index-doc-extract-20260715135515-635fe11a6e84464895
idRespuestaRadicado: 615
processed: 5
ready: 5
pendingOcr: 0
docprocJobs: 5
docprocArtifacts: 9
docprocEvents: 15
contextEvents: 15
readyDocuments: 5
readyFragments: 5
statusSummary: OCR:ready=4, OFFICE:ready=1
log: Tools/e2e-agent/reports/scrum-325-context-history-docproc-closeout-live/node-test-20260715T085221.log
```

La prueba de concurrencia se ejecuto aislada con `SCRUM325_MAX_DOCUMENTOS=1` y `SCRUM325_BATCH_SIZE=1` para reducir duracion sin cambiar la validacion de operationIds concurrentes:

```text
PASS concurrency
operationId[1]: ctx-hist-index-doc-extract-20260715141442-4fac061a177b41beb6
operationId[2]: ctx-hist-index-doc-extract-20260715141442-4c514e731da542319a
concurrency: 2
processed por corrida: 1
docprocJobs por corrida: 1
docprocArtifacts por corrida: 1
docprocEvents por corrida: 3
contextEvents por corrida: 3
readyDocuments: 5
readyFragments: 5
statusSummary: OFFICE:ready=1
log: Tools/e2e-agent/reports/scrum-325-context-history-docproc-closeout-live/node-test-concurrency-20260715T091319.log
```

Corrida complementaria de APIs administrativas de indexacion ejecutada contra `DocuArchi.Api` local en `http://localhost:5000`:

```text
RUN_SCRUM325_ADMIN_APIS_LIVE_E2E=1
E2E_BASE_URL=http://localhost:5000
SCRUM325_ID_RESPUESTA_RADICADO=615
node --test Tools/e2e-agent/test/scrum325ContextHistoryIndexacionAdminApis.live.e2e.test.js
```

Resultado:

```text
PASS admin APIs live
estado: documentos=6, fragmentosPersistidos=5
backfill dryRun operationId: ctx-hist-index-backfill-20260715151442-793199a3df064c11a1cbf, processed=1
reconciliar dryRun operationId: ctx-hist-index-reconciliation-20260715151442-831ee6e81abd4ab, processed=1
reindexar operationId: ctx-hist-index-reindex-20260715151442-4276328848ed45d49fa0d7, processed=1, failed=0
reintentar-fallidos no-match operationId: ctx-hist-index-retry-20260715151505-6f6673a2b3b646d48d029e59, processed=0, failed=0
log: Tools/e2e-agent/reports/scrum-325-context-history-admin-apis-live/node-test-20260715T101430.log
```

SCRUM-294 no fue invocado en esta prueba porque el ticket esta pendiente y pertenece al endpoint de consulta tool-calling, no al cierre E2E de indexacion por Document Processing.
