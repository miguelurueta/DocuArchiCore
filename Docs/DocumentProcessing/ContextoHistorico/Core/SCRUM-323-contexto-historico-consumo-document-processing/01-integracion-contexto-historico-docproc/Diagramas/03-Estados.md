# Estados

```mermaid
stateDiagram-v2
    [*] --> Pendiente: Documento historico seleccionado
    Pendiente --> JobCreado: CreateJobAsync OK
    Pendiente --> Fallido: DOCPROC_USER_REQUIRED / validacion
    JobCreado --> EnProceso: queued / processing / retry_pending
    EnProceso --> Listo: ready
    EnProceso --> PendienteRevision: low_quality / warning / pending_dependency
    EnProceso --> Fallido: unsupported / cancelled / failed
    PendienteRevision --> PendienteOCR: normalizacion historica
    JobCreado --> PendienteOCR: queued normalizado
    PendienteOCR --> [*]: metadata_json con docproc_job_id
    Listo --> [*]: extraction_status ready
    Fallido --> [*]: extraction_status failed
```

## Tabla de normalizacion

| Estado DocProc | Estado historico | Evidencia conservada |
|---|---|---|
| `ready` | `ready` | `original_status`, `processor_type`, `artifacts`. |
| `queued`, `processing`, `retry_pending` | `pending_ocr` | `docproc_job_id`, `operation_id`. |
| `low_quality`, `warning`, `pending_dependency` | `pending_ocr` | `error_code`, `user_message`, `original_status`. |
| `unsupported`, `cancelled`, `failed` | `failed` | `error_code`, `original_status`. |
| `skipped_duplicate` | `ready` | `docproc_job_id`, `original_status`. |
