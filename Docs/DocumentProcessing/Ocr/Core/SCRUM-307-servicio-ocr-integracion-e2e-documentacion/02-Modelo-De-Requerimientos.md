# Modelo De Requerimientos

## Actores

- Frontend o modulo consumidor de Document Processing.
- Servicio interno `IDocumentProcessingService`.
- OCR interno existente.
- Operador tecnico de E2E/live.

## Precondiciones

- Existe alias de base en claim `defaulalias`.
- OCR base SCRUM-300/305/306 esta registrado.
- Para `temporary-upload`, el upload debe estar completado.
- Para E2E live, deben existir `ra_docproc_*` y `ra_ocr_*`.

## Reglas

- Document Processing decide si invoca OCR.
- Office con texto valido no debe invocar OCR.
- Repositorios usan `DapperCrudEngine + QueryOptions`.
- Rutas fisicas no se exponen al cliente externo.
- Logs no registran contenido documental ni secretos.

## Criterios De Aceptacion

- PDF/imagen se enruta a OCR.
- Office queda como no OCR o unsupported segun procesador disponible.
- `ra_docproc_job.processor_job_id` referencia `ra_ocr_job.id`.
- Artefactos OCR se reflejan en `ra_docproc_artifact`.
- E2E live consulta tablas reales.
