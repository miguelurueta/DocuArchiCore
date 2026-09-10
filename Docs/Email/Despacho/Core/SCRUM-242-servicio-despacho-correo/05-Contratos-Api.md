# Contratos de servicio y API

No hay endpoints nuevos ni cambios de Swagger/HTTP en SCRUM-242. Se conserva IServicioCorreo. Los consumidores del nuevo IServiceDespachoCorreo deben registrarse solo con infraestructura real disponible y aportar un alias autorizado por la frontera de autenticacion; el servicio no recibe claims ni identifica por si mismo al usuario.

Solicitud: reutiliza SolicitudEnvioCorreoDto. Aunque CorrelationId e IdempotencyKey son required en C#, valores vacios permiten solicitar generacion segun opciones al invocar este servicio; no se modifica la validacion de endpoints existentes ni la anotacion Required del DTO.

Respuesta: AppResponses<T> conserva success/message/data/meta/errors. El exito parcial usa meta.Status=partial_success y meta.Metadata.PartialSuccess=true, sin agregar propiedades a RespuestaEnvioCorreoDto. Replay conserva los IDs y estado final del Outbox original, con FueIdempotente=true; no garantiza que una publicacion previa incierta se haya completado.

Error de cola posterior al commit: success=false, data conserva IdEmailOutbox/MessageId/CorrelationId y metadata incluye persisted=true, recoveryRequired=true, publicationOutcome=unknown. La reserva se mantiene; no se crean nuevas identidades. La recuperacion real sigue pendiente de EMAIL-05/06.

Errores: errors contiene AppError con Code, Message y UserMessage seguros; meta.RequestId permite seguimiento. Codigos de validacion de contenido/destinatarios/proceso/radicado/workflow/usuario/proveedor/tipo/correlacion/opciones; EMAIL_IDEMPOTENCY_CONFLICT para clave incompatible; EMAIL_REPOSITORY_ERROR, EMAIL_SERVICE_ERROR y EMAIL_QUEUE_PUBLISH_ERROR para fallos controlados. No se exponen ex.Message, SQL, rutas, stack traces ni secretos. OperationCanceledException se propaga y debe tratarse como cancelacion en el consumidor.

Cola: reutiliza MiApp.DTOs.DTOs.Email.Queue.EmailQueueMessageV1, con IdEmailOutbox long, IDs persistidos, trazabilidad, proveedor, tipo, requisito de certificado y CreatedAtUtc. PublicarAsync debe enrutar a correo.enviar.v1. CorrelationId no es clave de deduplicacion del broker.
