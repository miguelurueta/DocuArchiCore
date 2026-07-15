# Cambios tecnicos

## E2E agent

Se agrega:

```text
Tools/e2e-agent/test/scrum325ContextHistoryDocumentProcessingCloseout.live.e2e.test.js
```

La prueba reutiliza los helpers existentes de login, configuracion, cliente HTTP, `runFlow` y `mysqlQuery.ps1`.

## Flujo validado

La prueba ejecuta:

```text
POST /api/GestionCorrespondencia/respuestas/contexto-historico/indexacion/extraer-documentos
```

con `idRespuestaRadicado` real, por defecto `615`, o el valor de `SCRUM325_ID_RESPUESTA_RADICADO`.

## Tablas validadas

- `ra_docproc_job`
- `ra_docproc_artifact`
- `ra_docproc_event`
- `ra_context_history_document_index`
- `ra_context_history_document_fragment`
- `ra_context_history_context_events`
- `ra_context_history_index_operation`, cuando el endpoint registre operacion agrupadora
- `ra_ocr_job`, si existe la tabla
- `ra_office_job`, si existe la tabla

Nota de compatibilidad: la tabla real de eventos de Contexto Historico es `ra_context_history_context_events` en plural.
