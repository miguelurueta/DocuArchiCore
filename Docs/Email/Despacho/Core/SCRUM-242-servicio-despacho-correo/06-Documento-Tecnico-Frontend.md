# Impacto frontend

SCRUM-242 es un servicio interno sin UI ni endpoint nuevo. El consumidor HTTP ya implementado y su autorizacion/codigos reales estan documentados en [SCRUM-244/245](../SCRUM-245-mensaje-cola/05-Contratos-Api.md).

El cliente usa la misma clave de idempotencia para reintentar la misma intencion y muestra UserMessage/requestId. Aceptacion persistida, publicacion y entrega son estados distintos. Un replay no acredita entrega. Un error post-commit conserva la identidad y puede requerir recuperacion; no generar una clave nueva automaticamente.

La empresa se obtiene del contexto autenticado, no de un campo de autoridad del cliente. FromEmail solo selecciona un remitente autorizado. Un destinatario invalido rechaza la solicitud completa; no se promete exito parcial por EnablePartialSuccess.
