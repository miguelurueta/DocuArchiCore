# Documento técnico frontend

## Objetivo

Adaptar la presentación al resultado aditivo de notificación sin cambiar la solicitud de terminación ni tratar una alarma de correo como fallo de la tarea.

## Tabla de flujo

| Respuesta | Estado UI | Acción |
|---|---|---|
| HTTP 200 sin alarma | Éxito | Confirmar terminación |
| HTTP 200 con `notificacion.estado=Alarma` | Éxito con advertencia | Confirmar terminación y mostrar alarma |
| HTTP distinto de 200 | Error de transición | Aplicar manejo existente |
| `tipo=Final`, sucesora nula | Finalizada | No navegar a una sucesora inexistente |

## Request

Enviar el body existente y `Idempotency-Key`; no agregar empresa, destinatarios o remitente.

## Response

Leer `idTareaCerrada`, `idTareaSucesora`, `idEstadoCreado`, `tipo` y el objeto nullable `notificacion`.

El frontend conserva el endpoint y body de terminación. Debe seguir enviando `Idempotency-Key` y no debe enviar empresa, destinatarios, remitente, proveedor, tipo de envío ni una decisión `Final`; todos son datos del servidor.

En HTTP 200 debe interpretar `data.notificacion`:

- `Aceptada`: mostrar la terminación como exitosa; opcionalmente conservar IDs técnicos para soporte.
- `Alarma`: mostrar la terminación como exitosa con advertencia de notificación; no ofrecer reintento de la terminación como si hubiera fallado.
- `NoSolicitada` o nulo por compatibilidad: éxito normal sin confirmación de correo.

`idTareaSucesora = null` con `tipo = Final` es un cierre final válido. `idEstadoCreado` identifica el estado final; el frontend no debe inventar una tarea sucesora.

No debe mostrar ni registrar cuerpos, correos, JWT, connection strings o detalles internos. `MessageId`, `CorrelationId` y `codigoAlarma` son los únicos datos de diagnóstico previstos en la respuesta.

## Estados UI

Procesando, éxito, éxito con alarma y error de transición. No existe estado “entregado”: la respuesta solo acredita aceptación inmediata del servicio.

## Manejo de errores

Los HTTP de error mantienen el catálogo existente. En HTTP 200 con alarma no se debe relanzar automáticamente la terminación; un reintento manual debe conservar la misma clave.

## Valores que frontend debe conservar

Durante el request: `Idempotency-Key`. Para soporte opcional: `requestId`, `idTareaCerrada`, `idEstadoCreado`, `messageId`, `correlationId` y `codigoAlarma`, sujetos a la política de telemetría.

## Seguridad

No persistir JWT, correos, contenido del mensaje ni datos de infraestructura. No permitir que el cliente elija empresa o destino.

## Checklist

- Mantener request y ruta existentes.
- Aceptar `notificacion` nula por compatibilidad.
- Mostrar alarma sin negar el éxito.
- Tratar Final sin sucesora como válido.
- No afirmar entrega física.
