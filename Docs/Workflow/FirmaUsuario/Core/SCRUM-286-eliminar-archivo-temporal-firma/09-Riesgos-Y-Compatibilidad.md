# Riesgos y compatibilidad

## Compatibilidad
- Sin cambios de endpoint.
- Sin cambios de DTO.
- Sin cambios de repository.
- Sin cambios de DI.
- Sin cambio funcional para frontend.

## Riesgos mitigados
- Acumulación indefinida de firmas temporales.
- Tokens expirados sin lifecycle físico.
- Reinicio de proceso que pierde cache pero conserva archivos.

## Riesgos residuales
- Si el cleanup hosted service no corre por configuración externa, las firmas vencidas no se barrerán hasta que se ejecute.
- Si otro proceso bloquea el archivo, el cleanup registrará warning y lo intentará en una ejecución futura.

## Rollback
Revertir los cambios en `ServiceFirmaTemporalUsuarioWorkflow` y `StorageUploadCleanupService` restauraría el comportamiento previo, pero reintroduciría el leak.
