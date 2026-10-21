# Integración Frontend

Consumir POST /api/correo/enviar según [05-Contratos-Api](05-Contratos-Api.md). Autenticación y claims confiables defaulalias/emp proceden del host; no son campos de entrada. La solicitud no soporta adjuntos.

| Resultado | Acción |
|---|---|
| 200 nuevo o replay | Mostrar despacho aceptado o existente; conservar identificadores; no afirmar entrega |
| 400/401 de la acción | Mostrar UserMessage y corregir entrada o sesión |
| 409 | Identificar conflicto de idempotencia por Code |
| 503 con persisted=true | Conservar identificadores; publicación incierta; no crear automáticamente una nueva clave |
| 500/503 restante | Mensaje seguro y meta.RequestId para soporte |
| Error automático del host | Admitir respuesta sin AppResponses, incluyendo 400/401/413 |

x-request-id opcional se refleja en metadata de resultados del servicio, no en un header de respuesta garantizado. Cancelar HTTP no revierte necesariamente un commit. El endpoint no expone recuperación ni consulta de estado.
