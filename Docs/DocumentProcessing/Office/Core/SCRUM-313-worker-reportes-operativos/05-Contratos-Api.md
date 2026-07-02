# Contratos API

No aplica API publica nueva.

## Justificacion tecnica

SCRUM-313 implementa worker asincrono y servicios internos. No crea `Controller`, ruta HTTP, Swagger document, DTO publico ni contrato `AppResponses<T>` nuevo. El consumo funcional sigue entrando por Document Processing y los servicios internos se resuelven por DI.

## Campos del estandar API

- Metodo HTTP: No aplica.
- Ruta: No aplica.
- Controller: No aplica.
- Accion: No aplica.
- Autenticacion/autorizacion: No aplica en contrato Office directo; se hereda del endpoint Document Processing existente.
- Claims requeridos: No aplica para Office directo.
- Feature flags: `DocumentProcessing:OfficeWorker:Enabled` controla worker, no API.
- Headers relevantes: No aplica.
- Request JSON: No aplica.
- Response JSON: No aplica.
- AppResponses: No aplica nuevo contrato.
- Codigos HTTP: No aplica nuevo endpoint.
- Codigos de error funcional: errores internos `OFFICE_*` se registran en job/eventos, no como respuesta HTTP nueva.
- Validaciones: se hacen en servicios internos y repositorios.
- Ejemplos success/error: No aplica por ausencia de API publica.
- Compatibilidad hacia atras: sin cambios de rutas HTTP.

## Contratos internos

- `IDocumentProcessingService.CreateJobAsync`
- `IOfficeJobQueueService`
- `IOfficeJobWorker`
- `IDocumentProcessingOfficeWorkerCoordinator`
- `IOfficeOperationalReportService`

Frontend no consume endpoints Office nuevos. El estado visible debe seguir consultandose por la API existente de Document Processing.
