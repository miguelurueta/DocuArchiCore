# Observabilidad

El flujo mantiene trazabilidad por:

- `operationId`
- `stableSourceId`
- `sourceType`
- `processorType`
- `ra_docproc_job.id`
- `ra_docproc_job.processor_job_id`
- eventos `ra_docproc_event`
- estado especializado en `ra_office_job`

No se debe registrar:

- contenido textual documental;
- rutas fisicas en respuestas externas;
- connection strings;
- tokens o credenciales;
- SQL sensible.
