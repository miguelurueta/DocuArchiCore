# Modelo De Requerimientos

## Actores

- Document Processing.
- Office worker alojado en `DocuArchi.Api`.
- Operador backend que habilita `DocumentProcessing:OfficeWorker`.

## Reglas

- `Enabled=false` no procesa jobs y registra `office_worker_hosted_disabled`.
- `Enabled=true` ejecuta batch inicial y luego cada `PollIntervalSeconds`.
- Cada iteracion procesa como maximo `MaxBatchSize`.
- No se reprocesa `ready` sin retry explicito.
- `queued` y `retry_pending` son estados ejecutables.
- `failed` puede pasar a `retry_pending`.
- `queued` y `retry_pending` pueden pasar a `cancelled`.
- `processing` no se cancela matando procesos externos.

## Criterios De Aceptacion

- Document Processing encola Office para extensiones Office.
- Worker procesa `ra_office_job` y sincroniza `ra_docproc_job`.
- Reportes agrupan por estado, error, proveedor, extension y chunks.
- DI registra servicios y hosted service.
- Build y pruebas focales pasan.
