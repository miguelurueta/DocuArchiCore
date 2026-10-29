# Integración Frontend de SCRUM-244

Consumir únicamente POST /api/correo/enviar con autenticación del host. Los claims confiables defaulalias y emp pertenecen al token; el cliente no selecciona empresa ni alias mediante el JSON. DTOs completos y campos obligatorios en [07-Inventario-Tecnico](07-Inventario-Tecnico.md); estados exactos en [05-Contratos-Api](05-Contratos-Api.md).

| Resultado | Acción de interfaz |
|---|---|
| 200 nuevo | Informar despacho aceptado; conservar MessageId, CorrelationId e IdEmailOutbox; no mostrar entregado |
| 200 FueIdempotente=true | Mostrar resultado existente; no asumir una nueva publicación |
| 400 o 401 del controlador | Mostrar UserMessage disponible y solicitar corrección/autenticación |
| 409 | Distinguir configuración de remitente y conflicto de idempotencia mediante Code |
| 503 con persisted=true | Informar registro existente con publicación incierta; conservar identificadores; no reintentar con una clave nueva automáticamente |
| 500/503 restantes | Mostrar mensaje seguro y conservar meta.RequestId para soporte |
| Rechazo del host | Aceptar que no siempre llega AppResponses; manejar 401/400/413 y respuesta vacía |

Enviar x-request-id opcional con identificador no sensible. El método lo coloca en meta.Metadata.xRequestId solo cuando recibe resultado del servicio. No es un header de respuesta garantizado. No reenviar secretos ni cuerpos completos a telemetría. No hay soporte contractual de archivos adjuntos en este request.

Cancelar la solicitud HTTP no garantiza deshacer un commit ni una publicación. El endpoint no expone consulta de estados ni recuperación de cola. No se ha validado la experiencia de usuario ni el host desplegado en esta revisión.
