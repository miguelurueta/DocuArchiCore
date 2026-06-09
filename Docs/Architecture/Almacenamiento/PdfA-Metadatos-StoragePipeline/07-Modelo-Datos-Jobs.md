# Modelo de datos conceptual - jobs de procesamiento documental

## 1. Tabla propuesta

Nombre conceptual:

```text
storage_document_processing_job
```

## 2. Columnas

| Columna | Tipo sugerido | Requerido | Descripcion |
| --- | --- | --- | --- |
| `id` | bigint | Si | Identificador del job. |
| `id_almacen` | int/bigint | Si | Documento almacenado. |
| `request_id` | varchar(120) | Si | Request original. |
| `process_type` | varchar(60) | Si | `PDF_A_CONVERSION`, `EMBED_METADATA`, `VALIDATE_PDFA`. |
| `status` | varchar(40) | Si | Estado del job. |
| `attempt_count` | int | Si | Intentos ejecutados. |
| `max_attempts` | int | Si | Maximo de intentos. |
| `next_retry_at` | datetime/null | No | Fecha de reintento. |
| `last_error_code` | varchar(120)/null | No | Codigo tecnico. |
| `last_error_message` | varchar(1000)/null | No | Mensaje resumido. |
| `payload_json` | text/json | Si | Politica, rutas, metadata y parametros. |
| `locked_by` | varchar(120)/null | No | Worker que tomo el job. |
| `locked_until` | datetime/null | No | Lease para concurrencia. |
| `created_at` | datetime | Si | Creacion. |
| `started_at` | datetime/null | No | Inicio del intento. |
| `completed_at` | datetime/null | No | Finalizacion exitosa. |
| `updated_at` | datetime | Si | Ultima actualizacion. |

## 3. Indices recomendados

| Indice | Columnas | Motivo |
| --- | --- | --- |
| `idx_job_status_retry` | `status`, `next_retry_at` | Worker busca pendientes. |
| `idx_job_id_almacen` | `id_almacen` | Consulta por documento. |
| `idx_job_request` | `request_id` | Trazabilidad. |
| `idx_job_type_status` | `process_type`, `status` | Monitoreo por tipo de proceso. |

## 4. Concurrencia

Para evitar doble procesamiento:

```text
TryAcquireNextAsync
  -> selecciona job PENDING/RETRY_PENDING vencido
  -> set RUNNING
  -> set locked_by
  -> set locked_until
  -> commit
```

Si el worker muere, `locked_until` permite liberar jobs colgados.

## 5. Payload conceptual

```json
{
  "idAlmacen": 12345,
  "sourcePath": "ruta-final-documento.pdf",
  "targetProfile": "PDF/A-2B",
  "metadata": {
    "gabinete": "CONTABIL",
    "sourceModule": "WORKFLOW",
    "requestId": "abc"
  },
  "policyName": "workflow-contabil"
}
```

## 6. API administrativa futura

```text
GET  /api/document-processing/jobs?status=FAILED
POST /api/document-processing/jobs/{jobId}/retry
POST /api/gestor-documental/almacenamiento/{idAlmacen}/processing/retry
```

