# Observabilidad

ActivitySource: MiApp.Email.Service. Operacion: EmailService.RequestDispatch. Cada solicitud usa Activity.TraceId existente o un GUID como requestId. Etapas: validation, catalogs, idempotency, persistence y publish. Se registran stage, durationMs, errorCode y metaStatus; el MessageId generado se agrega a la actividad tras persistir.

No se registran cuerpos, listas de destinatarios, claves de idempotencia, passwords, tokens, connection strings, contenido documental ni SQL sensible. Las excepciones no se adjuntan al log del servicio. Los IDs de negocio no se agregan indiscriminadamente a la telemetria.

Limitacion: usuarioId no esta en el contrato del servicio ni se inyecta un contexto autenticado; no se inventa a partir de IdEntidadNegocio. El consumidor futuro debe aportar contexto confiable mediante un scope de logging. Propagacion de CorrelationId a broker/trazas y metricas de recuperacion requieren EMAIL-05.

CancellationToken se propaga. La cancelacion anterior al commit revierte la transaccion; posterior al commit conserva el Outbox, aunque el consumidor reciba OperationCanceledException. La ausencia de confirmacion no acredita que el broker no recibio el mensaje.
