# SQL De Evidencia Y Tablas Afectadas

## Tablas Afectadas

| Tabla | Uso |
| --- | --- |
| `ra_respuesta_radicado` | Fuente de respuesta historica. |
| `IMP03GESTIONTMP` | Fuente documental principal por `IDREGISTRORESP`. |
| `CORRESPO` | Fuente documental relacionada por `ENLASE = RADICADO`. |
| `ra_anexos_respuesta` | Anexos de respuesta, cuando existen en el flujo. |
| `ra_context_history_context_index` | Indice de contexto por respuesta. |
| `ra_context_history_document_index` | Indice documental y estado de extraccion. |
| `ra_context_history_document_fragment` | Fragmentos consumibles por el agente. |
| `ra_context_history_context_events` | Eventos auditables por operacion/documento. |
| `ra_context_history_index_operation` | Resumen de operaciones administrativas. |
| `ra_context_history_context_checkpoint` | Checkpoints de backfill/reconciliacion. |

## Respuesta Caso Real 615

```sql
SELECT
  ID_RESPUESTA_RADICADO,
  RADICADO,
  RADICADO_RESPUESTA,
  ID_IMAGEN,
  GABINETE,
  ID_IMAGEN_RESPUESTA,
  GABINETE_RESPUESTA,
  UPDATED_AT
FROM ra_respuesta_radicado
WHERE ID_RESPUESTA_RADICADO = 615;
```

## Documentos Descubiertos

```sql
SELECT
  id,
  id_respuesta_radicado,
  id_anexo_respuesta,
  source_type,
  stable_source_id,
  id_documento,
  gabinete,
  extraction_status,
  extraction_error_code,
  extraction_error_message,
  fragment_count,
  last_attempt_at
FROM ra_context_history_document_index
WHERE id_respuesta_radicado = 615
ORDER BY gabinete, id_documento, source_type, stable_source_id;
```

## Duplicados Fisicos

```sql
SELECT
  id_respuesta_radicado,
  gabinete,
  id_documento,
  COUNT(*) AS fuentes,
  GROUP_CONCAT(stable_source_id ORDER BY stable_source_id SEPARATOR ' | ') AS stable_sources
FROM ra_context_history_document_index
WHERE id_respuesta_radicado = 615
GROUP BY id_respuesta_radicado, gabinete, id_documento
HAVING COUNT(*) > 1;
```

## Fragmentos Persistidos

```sql
SELECT
  di.id_respuesta_radicado,
  di.stable_source_id,
  di.id_documento,
  di.gabinete,
  di.extraction_status,
  di.fragment_count,
  df.fragment_id,
  df.sequence,
  LEFT(df.fragment_text, 200) AS fragment_preview
FROM ra_context_history_document_index di
LEFT JOIN ra_context_history_document_fragment df
  ON df.document_context_id = di.id
WHERE di.id_respuesta_radicado = 615
ORDER BY di.id, df.sequence;
```

Validacion agregada al API de estado para E2E real:

```sql
SELECT
  COUNT(*) AS fragmentos_persistidos
FROM ra_context_history_document_index di
INNER JOIN ra_context_history_document_fragment df
  ON df.document_context_id = di.id
WHERE di.id_respuesta_radicado = 615;
```

El campo `fragmentosPersistidos` de `GET /estado?idRespuestaRadicado=615&maxDocumentos=20` debe corresponder al conteo real de `ra_context_history_document_fragment`.

## Fragmentos Corruptos Bloqueados

Los documentos que terminan en `pending_ocr`, `unsupported` o `failed` no deben conservar fragmentos consumibles por el agente:

```sql
SELECT
  di.id,
  di.id_respuesta_radicado,
  di.source_type,
  di.id_documento,
  di.gabinete,
  di.extraction_status,
  di.extraction_error_code,
  di.fragment_count,
  COUNT(df.id) AS fragmentos_persistidos
FROM ra_context_history_document_index di
LEFT JOIN ra_context_history_document_fragment df
  ON df.document_context_id = di.id
WHERE di.id_respuesta_radicado = 615
  AND di.extraction_status IN ('pending_ocr', 'unsupported', 'failed')
GROUP BY
  di.id,
  di.id_respuesta_radicado,
  di.source_type,
  di.id_documento,
  di.gabinete,
  di.extraction_status,
  di.extraction_error_code,
  di.fragment_count
HAVING COUNT(df.id) > 0
   OR COALESCE(di.fragment_count, 0) > 0;
```

Resultado esperado:

```text
0 filas
```

Evidencia real SCRUM-297 para `idRespuestaRadicado=615`:

```text
id=4, id_documento=9706, gabinete=CORRESPO, extraction_status=pending_ocr,
extraction_error_code=CTX_HIST_DOC_LOW_TEXT_QUALITY, fragment_count=0,
fragmentos_persistidos=0.
```

## Pendientes Despues De Extraccion

```sql
SELECT
  extraction_status,
  COUNT(*) AS total
FROM ra_context_history_document_index
WHERE id_respuesta_radicado = 615
GROUP BY extraction_status
ORDER BY extraction_status;
```

La operacion real `dryRun=false` debe dejar `pending = 0` para los documentos seleccionados.

El reporte operativo de pendientes OCR se obtiene con:

```sql
SELECT
  id_respuesta_radicado,
  id,
  source_type,
  id_documento,
  gabinete,
  stable_source_id,
  extraction_error_code,
  extraction_error_message,
  last_attempt_at
FROM ra_context_history_document_index
WHERE extraction_status = 'pending_ocr'
ORDER BY last_attempt_at DESC, id DESC;
```

## Eventos Auditables

```sql
SELECT
  operation_id,
  event_type,
  event_status,
  id_respuesta_radicado,
  id_anexo_respuesta,
  id_documento,
  gabinete,
  error_code,
  error_message,
  created_at,
  processed_at
FROM ra_context_history_context_events
WHERE id_respuesta_radicado = 615
  AND event_type = 'document_extraction'
ORDER BY created_at DESC, id DESC
LIMIT 50;
```

## Operaciones

```sql
SELECT
  operation_id,
  operation_type,
  operation_status,
  request_id,
  default_db_alias,
  dry_run,
  force,
  batch_size,
  max_registros,
  processed_count,
  skipped_count,
  failed_count,
  started_at,
  finished_at,
  created_at
FROM ra_context_history_index_operation
WHERE operation_type = 'document_extraction'
ORDER BY created_at DESC
LIMIT 20;
```
