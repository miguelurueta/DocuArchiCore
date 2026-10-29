# Contratos API

Sanitizacion: la factory reutiliza StorageErrorResponseFactory.Sanitize; limpia secretos antes de limitar la longitud. Para causas desconocidas devuelve detalle null. La prueba HTTP comprueba que respuestas y logs no contienen datos sensibles.

## APLICABILIDAD / CONTRATO DE ERRORES

Tipo: API existente. Frontera inspeccionada: `DocuArchi.Api/Controllers/DocumentProcessing/Core/DocumentProcessingController.cs`, GET `/api/document-processing/jobs/{jobId}`. Usa ApiController, Authorize y `AppResponses<DocumentProcessingJobStatusDto?>`; alias resuelto mediante claim `defaulalias`. Éxito devuelve message `OK`; ausencia devuelve `DOCPROC_JOB_NOT_FOUND` con 404; claim ausente usa `DOCPROC_ALIAS_REQUIRED` con 400; catch usa `DOCPROC_GET_FAILED` con 500. No se ha cambiado este comportamiento.

El POST existente devuelve 202 `Accepted` y debe conservar compatibilidad si se comparte el camino interno de creación. La integración automática no obtiene permiso para aceptar paths/alias libres desde clientes ni para ejecutar sync. Nuevos endpoints de política/backfill/consulta pertenecen a fase 4.

Norma obligatoria: [ERR-01..08](../../../../Architecture/Core/REGLA-DIAGNOSTICO-ERRORES-API.md). Inspeccionar servicio, serializador, consumidor y factory existentes; separar código funcional de diagnóstico técnico sanitizado, preservar causa principal, sanitizar antes de truncar y correlacionar requestId/logs. Diagnóstico seguro disponible en Production; conservar message, Code y HTTP status. Probar respuesta HTTP serializada para causas conocida/desconocida y resultado fallido sin excepción, secundarios aplicables, datos sensibles y compatibilidad.

La revisión es `existing_api_errors`. `StorageProcessingDispatchHttpTests` ejecuta GET HTTP serializado en Production con servicio y repositorio reales, sustituyendo el resultado del motor de acceso para inyectar causas conocidas/desconocidas, fallo sin excepción y compensación secundaria. Comprueba códigos, mensajes, status, correlación y ausencia de secretos/rutas/contenido. El resultado focal de 23 pruebas pasó; la revisión con hashes finales sigue pendiente.

El GET usa `DocumentProcessingErrorResponseFactory`, descriptores de dominio y el sanitizador existente de almacenamiento. Añade `meta.Metadata.Stage`, `Operation`, `TechnicalCode`, `TechnicalDetail` y `SecondaryFailure` cuando se conocen. Un job fallido encontrado sigue siendo una consulta exitosa: HTTP 200 y message `OK`; no se transforma en HTTP 500. Las rutas físicas de artefactos siguen excluidas del DTO. Los logs del GET contienen identificadores, duración y códigos controlados; una falla del logger no reemplaza la respuesta primaria.

Autenticación: `[Authorize]` del controller existente; Claim `defaulalias` resuelve base. Request GET: identificador long en ruta y CancellationToken, sin body. Response: AppResponses tipado, job/estado/artefactos o error controlado. La serialización exacta y autorización por identidad se deben comprobar antes de editar, sin conceder acceso por la existencia de un job.

| Codigos HTTP observados en controller | Codigos Funcionales | Significado |
|---|---|---|
| 200 | sin error | job encontrado, message OK |
| 400 | DOCPROC_ALIAS_REQUIRED | claim requerido ausente |
| 404 | DOCPROC_JOB_NOT_FOUND | job no encontrado |
| 500 | DOCPROC_GET_FAILED | fallo controlado de consulta |

Compatibilidad: los cuatro status/códigos anteriores y la forma de éxito se verifican en HTTP. El POST y su camino síncrono histórico se conservan; `CreateStorageJobAsync` impone despacho asíncrono mediante un contrato tipado separado. Sanitización: la prueba usa un secreto mayor que el límite y un sufijo seguro, comprobando que el secreto se elimina antes del truncado. No hay endpoint nuevo de backfill ni cambio de DTO público.
