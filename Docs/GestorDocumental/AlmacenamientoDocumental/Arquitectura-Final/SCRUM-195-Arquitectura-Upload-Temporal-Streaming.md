# SCRUM-195 - Arquitectura Upload Temporal Streaming

## Objetivo arquitectónico
Desacoplar la recepción de binario del endpoint de almacenamiento final mediante una fase previa de carga temporal por chunks.

## Principio aplicado
- Endpoint final `POST /almacenamiento` conserva contrato por referencia (`RutaTemporalId`, `ArchivoTemporalId`).
- Carga binaria se mueve a endpoints especializados `upload-temporal/*`.

## Componentes
- `IStorageLargeUploadService` / `StorageLargeUploadService`
  - Orquesta init/chunk/status/complete/cancel.
- `IStorageUploadSessionStore` / `StorageUploadSessionStore`
  - Persistencia de metadata de sesión en disco (`session.json`).
- `IStorageUploadPathResolver` / `StorageUploadPathResolver`
  - Resolución segura de rutas bajo raíz temporal configurable.
- `IStorageUploadCleanupService` / `StorageUploadCleanupService`
  - Limpieza TTL de sesiones vencidas.

## Flujo resumido
1. Cliente inicia sesión de upload.
2. Cliente envía chunks `application/octet-stream`.
3. Servicio registra chunks recibidos y tamaño acumulado.
4. Cliente solicita `complete`; el servicio ensambla, valida hash/tamaño y elimina la carpeta `chunks` completada conservando archivo final y metadata.
5. Cliente invoca `POST /almacenamiento` con referencias.
6. UseCase valida estado `COMPLETED` y continúa con Storage Engine.
7. Después de almacenamiento físico exitoso, `StoragePhysicalPhaseExecutor` elimina la sesión temporal consumida con `DeleteCompletedAsync`.

## Decisiones
- Se mantiene compatibilidad con flujo actual del orchestrator.
- Se reutiliza resolución de archivo temporal por `rutaTemporalId + archivoTemporalId`.
- Se incorpora `StoragePaths:Temp` para despliegues configurables (IIS/entornos productivos).
- La limpieza de `chunks` ocurre en `CompleteAsync` porque el archivo ensamblado ya es la unidad consumida por StorageEngineV2.
- La limpieza de la sesión completada ocurre después de que el archivo temporal fue consumido correctamente por la fase física.
- Un fallo de limpieza post-consumo se registra como warning y no cambia una respuesta exitosa de almacenamiento.

## Integración SCRUM-250

Cuando el almacenamiento final incluye `AnexoRespuesta`, el flujo temporal no cambia:

```text
init -> chunk(s) -> complete -> POST /almacenamiento con AnexoRespuesta
```

La relación `ra_anexos_respuesta` se crea dentro de la transacción de DB del almacenamiento, no en los endpoints de upload temporal.

El frontend debe conservar el nombre original del archivo seleccionado y enviarlo en:

```json
{
  "AnexoRespuesta": {
    "IdRespuestaRadicado": 777,
    "NombreArchivo": "archivo-seleccionado-por-el-usuario.pdf"
  }
}
```

Ese nombre se persiste truncado a 120 caracteres en `ra_anexos_respuesta.nombre_archivo`.

## Riesgos abiertos
- E2E real de limpieza temporal depende de API local, credenciales y fixtures de almacenamiento disponibles.
- Política separada de rate-limit y quotas por usuario aún pendiente (task 5.5).
- Limpieza TTL está implementada, pero requiere operación programada para ejecución periódica.
