# API y errores del remitente

`POST /api/correo/enviar` requiere autenticación y claims `defaulalias`, `emp` (entero positivo). La empresa se toma exclusivamente del token.

`FromEmail` es opcional. Omitirlo selecciona el único remitente activo; proporcionarlo selecciona un correo configurado para esa empresa. `FromName` se mantiene por compatibilidad, pero el valor persistido procede de `nombre_remitente`.

| Código | HTTP | Resultado |
|---|---|---|
| EMAIL_COMPANY_REQUIRED | 401 en controlador | Contexto empresarial ausente o inválido. |
| EMAIL_ALIAS_REQUIRED | 401 | Alias ausente. |
| EMAIL_DATABASE_ALIAS_INVALID | 400 | Alias distinto al configurado para esta cola; rechazo previo a consultas, persistencia y publicacion. |
| EMAIL_SENDER_NOT_CONFIGURED | 409 | No existe remitente activo para la selección. |
| EMAIL_SENDER_SELECTION_REQUIRED | 400 | Varios activos; indicar FromEmail. |
| EMAIL_SENDER_CONFIGURATION_INVALID | 409 | Revisar configuración institucional. |
| EMAIL_REPOSITORY_ERROR | 503 | Fallo de consulta/persistencia. |
| EMAIL_IDEMPOTENCY_CONFLICT | 409 | La clave corresponde a otro contenido resuelto. |
| EMAIL_QUEUE_PUBLISH_ERROR | 503 | Outbox persistido; resultado de publicación desconocido, requiere recuperación. |

Los errores conservan AppResponses, errors[].Code, errors[].UserMessage y meta.RequestId, sin datos técnicos crudos. El contrato de respuesta exitosa no cambia. El selector no autoriza remitentes externos o de otras empresas.
