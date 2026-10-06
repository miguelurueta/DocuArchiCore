# SCRUM-390 — Observabilidad

## Fase y stage

Las fases observables son validación/autorización, tarea, procedencia, conectores y desenlace.

`ConsultarTransicionesDisponiblesService` registra `preview.complete`, `preview.validation` y `preview.unexpected` con `usuarioId`, `idTarea`, `durationMs`, `errorCode` y `metaStatus` según corresponda. El controlador genera `requestId` desde `Activity.TraceId`, `HttpContext.TraceIdentifier` o un GUID seguro.

No se registran token de autenticación, `tokenVersion`, contraseña, connection string, SQL ni contenido documental. El detalle de excepción sólo va al logger del servidor en el fallo inesperado; el cliente recibe el catálogo sanitizado.

No se añadieron métricas ni trazas distribuidas nuevas; cualquier dashboard o alerta operativa queda fuera de este corte.
