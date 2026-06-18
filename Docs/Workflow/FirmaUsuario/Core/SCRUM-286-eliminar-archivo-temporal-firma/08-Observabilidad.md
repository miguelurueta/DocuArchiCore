# Observabilidad

## Eventos nuevos
No se agregan eventos ni logs en `ServiceFirmaTemporalUsuarioWorkflow` para evitar exponer tokens o rutas físicas.

## Logs existentes
`StorageUploadCleanupService` registra warning cuando no puede eliminar una firma temporal vencida.

## Datos sensibles
No deben registrarse:
- token temporal.
- JWT.
- paths físicos completos si no son necesarios para diagnóstico operativo.
- contenido de firma.
- connection strings.

## Señales operativas esperadas
- Disminución de archivos `firma_workflow_*.png` acumulados bajo `{TempRoot}/signatures`.
- Cleanup reporta conteo de removidos mediante retorno de `CleanupExpiredAsync`.

## Riesgo operativo cubierto
Si `IMemoryCache` pierde estado por reinicio, el cleanup global elimina firmas antiguas por `LastWriteTimeUtc`.
