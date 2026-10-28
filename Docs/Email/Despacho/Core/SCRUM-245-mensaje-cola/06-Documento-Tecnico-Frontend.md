# Integración frontend

Enviar las referencias funcionales, destinatarios, asunto, cuerpo, CorrelationId e IdempotencyKey habituales. La empresa proviene del token (`emp`); no agregar IdEmpresa al cuerpo.

Omitir FromEmail cuando la empresa tenga un único remitente activo. Si tiene varios, enviar el correo institucional seleccionado. FromName no modifica el nombre configurado en servidor.

Ante EMAIL_SENDER_SELECTION_REQUIRED, solicitar la selección de un remitente autorizado. Ante errores de configuración 409, informar que debe revisarse la configuración de la empresa. Este cambio no agrega un endpoint para listar remitentes.

No regenerar automáticamente claves ante un conflicto de idempotencia. Un fallo de publicación puede haber dejado un correo persistido: conservar sus identificadores y seguir la recuperación operativa.
