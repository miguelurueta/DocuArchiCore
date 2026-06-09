# Estados, fallas y reintentos

## 1. Estados del documento

| Estado | Descripcion |
| --- | --- |
| `StoredOriginal` | Documento original almacenado correctamente. |
| `ProcessingDocument` | Existen procesos documentales pendientes. |
| `ProcessingPdfA` | Conversion PDF/A en ejecucion. |
| `PdfAConverted` | Conversion PDF/A completada. |
| `WritingMetadata` | Metadata embebida en ejecucion. |
| `MetadataWritten` | Metadata embebida completada. |
| `Ready` | Documento final listo. |
| `PdfAConversionFailed` | Fallo conversion PDF/A. |
| `MetadataWriteFailed` | Fallo metadata embebida. |
| `ProcessingFailed` | Fallo definitivo de procesamiento documental. |

## 2. Estados del job

| Estado | Descripcion |
| --- | --- |
| `PENDING` | Job creado y esperando ejecucion. |
| `RUNNING` | Worker tomo el job. |
| `COMPLETED` | Job finalizado correctamente. |
| `RETRY_PENDING` | Job fallo, pero queda reintento programado. |
| `FAILED` | Job fallo y agoto reintentos. |
| `CANCELLED` | Job cancelado por operacion administrativa. |

## 3. Proceso de reintento

```text
PENDING
  -> RUNNING
  -> COMPLETED

PENDING
  -> RUNNING
  -> RETRY_PENDING
  -> RUNNING
  -> COMPLETED

PENDING
  -> RUNNING
  -> RETRY_PENDING
  -> RUNNING
  -> FAILED
```

## 4. Politica de errores

| Error | Accion |
| --- | --- |
| Archivo no encontrado | `FAILED`, requiere soporte. |
| PDF corrupto | `FAILED` o `RETRY_PENDING` segun politica. |
| Error transitorio de libreria | `RETRY_PENDING`. |
| Timeout | `RETRY_PENDING`. |
| Metadata invalida | `FAILED`, requiere correccion de payload/politica. |
| Perfil PDF/A no soportado | `FAILED`, error de configuracion. |

## 5. Observabilidad minima

Cada intento debe registrar:

- `jobId`
- `idAlmacen`
- `requestId`
- `processType`
- `attemptCount`
- `durationMs`
- `status`
- `errorCode`
- `errorMessage`
- `workerId`

## 6. Regla de no perdida

```text
La falla de PDF/A o metadata embebida no debe eliminar el documento original.
```

El documento original queda disponible para soporte, auditoria y reprocesamiento.

