# SQL De Evidencia Y Tablas Afectadas

## Tablas Afectadas

| Tabla | Uso |
| --- | --- |
| `ra_respuesta_radicado` | Fuente de respuesta historica. |
| `IMP03GESTIONTMP` | Documentos principales por `IDREGISTRORESP`. |
| `CORRESPO` | Documentos relacionados por `ENLASE = RADICADO`. |
| `ra_anexos_respuesta` | Anexos de respuesta. |
| `ra_context_history_document_index` | Estado documental, errores OCR y metadata. |
| `ra_context_history_document_fragment` | Fragmentos consumibles por el agente cuando OCR queda `ready`. |
| `ra_context_history_context_events` | Eventos OCR/documentales auditables. |
| `ra_context_history_index_operation` | Resumen operativo de extracciones. |

## Estado Documental OCR

```sql
SELECT
  id,
  id_respuesta_radicado,
  source_type,
  id_anexo_respuesta,
  id_documento,
  gabinete,
  extraction_status,
  extraction_error_code,
  extraction_error_message,
  fragment_count,
  last_attempt_at,
  metadata_json
FROM ra_context_history_document_index
WHERE id_respuesta_radicado = 615
ORDER BY id;
```

## Pendientes OCR

```sql
SELECT
  id_respuesta_radicado,
  source_type,
  id_documento,
  gabinete,
  extraction_status,
  extraction_error_code,
  extraction_error_message,
  last_attempt_at,
  fragment_count
FROM ra_context_history_document_index
WHERE extraction_status = 'pending_ocr'
ORDER BY last_attempt_at DESC, id_respuesta_radicado, id;
```

## Validar Que No Hay Fragmentos Corruptos

```sql
SELECT
  di.id,
  di.id_respuesta_radicado,
  di.source_type,
  di.id_documento,
  di.gabinete,
  di.extraction_status,
  di.extraction_error_code,
  COUNT(df.id) AS fragmentos_persistidos
FROM ra_context_history_document_index di
LEFT JOIN ra_context_history_document_fragment df
  ON df.document_context_id = di.id
WHERE di.extraction_status IN ('pending_ocr', 'unsupported', 'failed')
GROUP BY
  di.id,
  di.id_respuesta_radicado,
  di.source_type,
  di.id_documento,
  di.gabinete,
  di.extraction_status,
  di.extraction_error_code
HAVING COUNT(df.id) > 0;
```

Resultado esperado: 0 filas.

## Fragmentos OCR Listos

```sql
SELECT
  di.id_respuesta_radicado,
  di.source_type,
  di.id_documento,
  di.gabinete,
  di.extraction_status,
  di.fragment_count,
  df.fragment_id,
  df.sequence,
  JSON_EXTRACT(df.metadata_json, '$.ocr.provider') AS ocr_provider,
  JSON_EXTRACT(df.metadata_json, '$.ocr.meanConfidence') AS ocr_mean_confidence,
  LEFT(df.fragment_text, 300) AS fragment_preview
FROM ra_context_history_document_index di
INNER JOIN ra_context_history_document_fragment df
  ON df.document_context_id = di.id
WHERE di.id_respuesta_radicado = 615
ORDER BY di.id, df.sequence;
```

## Eventos OCR

```sql
SELECT
  operation_id,
  event_type,
  event_status,
  id_respuesta_radicado,
  id_documento,
  gabinete,
  error_code,
  error_message,
  created_at
FROM ra_context_history_context_events
WHERE id_respuesta_radicado = 615
  AND event_type = 'document_extraction_ocr'
ORDER BY created_at DESC;
```

## Evidencia E2E 615

Resultado observado en SCRUM-299:

| Metrica | Valor |
| --- | --- |
| `processed` | 1 |
| `ready` | 1 |
| `pendingOcr` | 0 |
| `unsupported` | 0 |
| `failed` | 0 |
| `skipped` | 0 |
| `fragmentCount` | 1 |
| `ocrProcessed` | 1 |
| `ocrReady` | 1 |
| `ocrPending` | 0 |
| `ocrFailed` | 0 |

Documento OCR real listo:

```text
stableSourceId=historico:principal:615:CORRESPO:9706
status=ready
errorCode=null
ocrAttempted=true
ocrProvider=OcrMyPdfLocal
fragmentCount=1
```
