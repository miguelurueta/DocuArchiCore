# Observabilidad

Eventos/logs agregados o usados:

- `office_worker_hosted_started`
- `office_worker_hosted_disabled`
- `office_worker_hosted_iteration`
- `office_worker_hosted_iteration_failed`
- `office_job_queued`
- `office_job_started`
- `office_job_completed`
- `office_job_failed`
- `office_job_retry_scheduled`
- `office_job_cancelled`
- `docproc_office_job_created`
- `docproc_office_worker_completed`
- `docproc_office_worker_failed`
- `docproc_office_worker_synced`

Campos relevantes:

- `operationId`
- `stableSourceId`
- `docprocJobId`
- `officeJobId`
- `durationMs`
- `errorCode`
- `finalStatus`

No se registran tokens, connection strings, SQL sensible ni contenido documental.
