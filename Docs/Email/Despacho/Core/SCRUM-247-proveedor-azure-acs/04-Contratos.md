# Contratos y compatibilidad

No aplica: endpoints nuevos o modificados, autorizacion HTTP nueva y DTOs HTTP nuevos. POST /api/correo/enviar mantiene su contrato; el resultado asincrono de ACS no se traduce en una nueva respuesta HTTP de esa peticion.

Se conservan IEmailProvider.SendAsync, IEmailAttachmentProvider.SendWithAttachmentsAsync, IEmailProviderResolver.Resolve y EmailProviderResult. El constructor publicado del adaptador con options/logger/client sigue disponible; se agrega sobrecarga con mapper opcional, comprobada mediante DI y reflexion. La funcion devuelve aceptacion con ProviderMessageId o rechazo local permanente; excepciones remotas conservan identidad, HTTP y cancelacion.

EmailAcsOptions sigue en Service/Email/AzureCommunicationServicesEmailProvider.cs. El bloque EmailDispatch:AzureAcs agrega TimeoutSeconds=30, MaxBodyLength=500000 y MaxSubjectLength=500. MaxBodyLength limita cada cuerpo, no HTML+texto juntos ni bytes ACS. SenderAddress sigue siendo compatibilidad; FromEmail siempre procede de Outbox.

Los contratos internos de adjuntos y sus propiedades/tipos se inventarian completos porque soportan el adaptador. Las implementaciones Denied conservan cierre por defecto: scanner false; source EMAIL_ATTACHMENT_SOURCE_UNAVAILABLE. No se construye autorizacion a partir de un path del cliente.

El adaptador no recibe HttpContext ni consulta alias, tablas, roles o filtros SQL. La seguridad de empresa/usuario/documento es responsabilidad del flujo anterior descrito en SCRUM-246; los rechazos de formato del mapper no equivalen a esa autorizacion.
