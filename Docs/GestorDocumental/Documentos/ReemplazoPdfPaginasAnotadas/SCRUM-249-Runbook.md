# SCRUM-249 Runbook

## Validacion local

1. Restaurar paquetes si es necesario.
2. Ejecutar build de `MiApp.Services`.
3. Ejecutar build de `DocuArchi.Api`.
4. Ejecutar pruebas focales del controller y del procesador PDF.
5. Ejecutar `openspec.cmd validate scrum-249-implementacion-api-actualiza-paginas-pdf`.

## Validacion E2E

1. Actualizar `Tools/e2e-agent/config.local.json`.
2. Configurar credenciales fuera de git.
3. Confirmar fixture de documento PDF no firmado.
4. Confirmar un PDF anotado de una sola pagina por cada pagina a reemplazar.
5. Ejecutar `flow:dry` para revisar plan.
6. Verificar que el request final use `RutaTemporalId` por item de `Paginas`.
7. Ejecutar `flow:auto --allow-mutations`.
8. Guardar reportes JSON/HTML como evidencia SCRUM-249.

## Rollback operativo

Usar la ruta de respaldo registrada en response y auditoria para restaurar el PDF anterior si la auditoria indica reemplazo fisico exitoso con error posterior.

## Limpieza de temporales

- `usr_*`: se elimina despues de reemplazo exitoso; si el usuario abandona el flujo, se elimina por TTL.
- `replacement-prepared`: se elimina despues de reemplazo exitoso; si queda por error o interrupcion, se elimina por TTL.
- `replacement-versions`: no se elimina por el job de temporales. Es respaldo operativo y debe tener politica de retencion separada.
- Configuracion: `StorageUpload:TtlMinutes` define antiguedad maxima y `StorageUpload:CleanupIntervalMinutes` define frecuencia del job.

Si se observa crecimiento de `C:\AppData\DocuArchiApi\temp`, revisar logs de `StorageUploadCleanupHostedService` y confirmar que la API este ejecutando el hosted service.
