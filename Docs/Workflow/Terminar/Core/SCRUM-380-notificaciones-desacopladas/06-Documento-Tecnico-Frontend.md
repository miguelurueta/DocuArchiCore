# Documento técnico frontend

El frontend conserva el endpoint y body de terminación. Debe seguir enviando `Idempotency-Key` y no debe enviar empresa, destinatarios, remitente, proveedor, tipo de envío ni una decisión `Final`; todos son datos del servidor.

En HTTP 200 debe interpretar `data.notificacion`:

- `Aceptada`: mostrar la terminación como exitosa; opcionalmente conservar IDs técnicos para soporte.
- `Alarma`: mostrar la terminación como exitosa con advertencia de notificación; no ofrecer reintento de la terminación como si hubiera fallado.
- `NoSolicitada` o nulo por compatibilidad: éxito normal sin confirmación de correo.

`idTareaSucesora = null` con `tipo = Final` es un cierre final válido. `idEstadoCreado` identifica el estado final; el frontend no debe inventar una tarea sucesora.

No debe mostrar ni registrar cuerpos, correos, JWT, connection strings o detalles internos. `MessageId`, `CorrelationId` y `codigoAlarma` son los únicos datos de diagnóstico previstos en la respuesta.
