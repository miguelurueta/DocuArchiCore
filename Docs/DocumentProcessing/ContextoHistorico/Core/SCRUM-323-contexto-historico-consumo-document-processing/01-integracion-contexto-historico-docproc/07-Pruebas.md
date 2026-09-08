# Pruebas

## Resumen

| Tipo | Comando | Resultado |
|---|---|---|
| Build/focal .NET | `dotnet test .\tests\TramiteDiasVencimiento.Tests\TramiteDiasVencimiento.Tests.csproj --filter "RespuestaHistoricalDocumentProcessingAdapterTests|RespuestaHistoricalContextDependencyInjectionTests"` | 12/12 OK |
| E2E live | `$env:RUN_SCRUM323_LIVE_E2E='1'; $env:E2E_BASE_URL='http://localhost:5022'; npm.cmd --prefix Tools/e2e-agent test -- test/scrum323ContextHistoryDocumentProcessing.live.e2e.test.js` | 2/2 OK |
| OpenSpec | `openspec.cmd validate scrum-323-contexto-histrico-consumo-document-proce` | Valido |

## Pruebas focales

Ruta:

`DocuArchiCore/tests/TramiteDiasVencimiento.Tests/RespuestaHistoricalDocumentProcessingAdapterTests.cs`

Casos:

- `RequestFactory_FromDocumentIndex_CreaStoredDocumentConMetadataFuncional`
- `ResultMapper_MapStatus_RespetaEstadosHistoricosExistentes`

Validan:

- `stored-document` con gabinete/idDocumento.
- Metadata `operationId` y `operation_id`.
- Propagacion `UsuarioId`.
- Mapeo `ready`, `queued`, `processing`, `retry_pending`, `low_quality`, `warning`, `pending_dependency`, `unsupported`, `cancelled`, `skipped_duplicate`.

Ruta:

`DocuArchiCore/tests/TramiteDiasVencimiento.Tests/RespuestaHistoricalContextDependencyInjectionTests.cs`

Valida:

- Registro scoped de factory.
- Registro scoped de mapper.
- Registro scoped de `IRespuestaHistoricalDocumentProcessingAdapter`.

## E2E live real

Ruta agente:

`Tools/e2e-agent/test/scrum323ContextHistoryDocumentProcessing.live.e2e.test.js`

Escenario probado:

1. Cargar configuracion real de `Tools/e2e-agent/config.local.json`.
2. Reutilizar conexion DB real desde `DocuArchi.Api/appsettings.Development.json`, clave `ConnectionStrings:MySqlConnection_DA`.
3. Hacer login real con JWT.
4. Validar permiso `gcor.ctxhist.index.operar`.
5. Ejecutar endpoint existente `POST /api/GestionCorrespondencia/respuestas/contexto-historico/indexacion/extraer-documentos`.
6. Procesar fixture real `id_respuesta_radicado = 615`.
7. Validar jobs en `ra_docproc_job`.
8. Validar eventos en `ra_docproc_event`.
9. Validar trazabilidad en `ra_context_history_document_index.metadata_json`.
10. Validar cero fragmentos para documentos no `ready`.

Resultado obtenido:

- Total: 2
- Superadas: 2
- Fallidas: 0
- Duracion aproximada: 55 segundos
- `operation_id`: `ctx-hist-index-doc-extract-20260708154301-b4b2a7c74bd24a1a89`
- Jobs reales: 5 en `ra_docproc_job`
- Estado DocProc final observado: `queued`

## Evidencia SQL

```sql
SELECT operation_id, COUNT(*) jobs, MIN(status) min_status, MAX(status) max_status
FROM ra_docproc_job
WHERE operation_id LIKE 'ctx-hist-index-doc-extract-%'
GROUP BY operation_id
ORDER BY MAX(id) DESC
LIMIT 1;
```

Resultado resumido:

```text
ctx-hist-index-doc-extract-20260708154301-b4b2a7c74bd24a1a89 | 5 | queued | queued
```

Queries cubiertas por el test:

```sql
SELECT COUNT(*)
FROM ra_context_history_document_index
WHERE id_respuesta_radicado = 615;

SELECT COUNT(*)
FROM ra_docproc_job
WHERE operation_id = @operationId;

SELECT COUNT(*)
FROM ra_docproc_event e
INNER JOIN ra_docproc_job j ON j.id = e.docproc_job_id
WHERE j.operation_id = @operationId;

SELECT COUNT(*)
FROM ra_context_history_document_index
WHERE id_respuesta_radicado = 615
  AND metadata_json LIKE '%docproc_job_id%';

SELECT COUNT(*)
FROM ra_context_history_document_index d
INNER JOIN ra_context_history_document_fragment f ON f.document_context_id = d.id
WHERE d.id_respuesta_radicado = 615
  AND d.extraction_status <> 'ready';
```

## Pruebas no ejecutadas y motivo

| Prueba | Estado | Motivo |
|---|---|---|
| Full suite completa | No ejecutada en este cierre | Cambio focal multi-repo; se ejecuto filtro proporcional y E2E live real. |
| Repository tests nuevos | No aplica | No se crearon repositories ni SQL/DDL. |
| Contract tests API nueva | No aplica | No se creo API publica nueva ni DTO publico nuevo. |

## Cobertura alternativa

- E2E live cubre API existente, DB real, DocProc real y tablas reales.
- Focales cubren factory, mapper y DI.
- OpenSpec valida artefactos de cambio.

