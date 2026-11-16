# Contratos API

Este endurecimiento asíncrono no agrega endpoints. Conserva `POST api/correo/enviar`, Queue V1 y la ampliación opcional de referencias preparadas de adjuntos ya incorporada al cambio. Sus respuestas y códigos HTTP se documentan en [SCRUM-242](../SCRUM-242-servicio-despacho-correo/05-Contratos-Api.md), [SCRUM-244](../SCRUM-244-controlador-correo/05-Contratos-Api.md) y [contratos de adjuntos](02-Contratos-Adjuntos.md).

Los códigos internos outbox_read_failed, retry_budget_exhausted y provider_outcome_unknown describen procesamiento posterior; no son respuestas HTTP nuevas. Se conserva EMAIL_EMPRESA_REQUIRED y las pruebas de compatibilidad serializada existentes. El check `email-worker` se registra en la infraestructura de salud existente sin nueva ruta HTTP.

La revisión de errores API del cambio completo mantiene alcance existing_api_errors por la ampliación previa de adjuntos; esta etapa no transforma esa revisión pendiente en una aprobación de publicación.
