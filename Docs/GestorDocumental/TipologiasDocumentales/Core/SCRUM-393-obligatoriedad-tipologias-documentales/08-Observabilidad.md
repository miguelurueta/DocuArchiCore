# Observabilidad

Campos: requestId, usuarioId, stage, durationMs, metaStatus, contexto solicitado/resuelto, fuente, idTipoTramite, dirección, política y cantidad. Eventos: recepción API, resolución, consulta de reglas, consulta de política, resultado y excepción.

Prohibido registrar SQL, tokens, passwords, connection strings, contenido documental o datos personales completos. La respuesta usa el factory existente para sanitizar SQL, rutas, secretos y stack trace.

## Logs por fase y error

| Fase | Log | Campos |
|---|---|---|
| `api.start` | solicitud recibida | requestId, contexto |
| `api.claims` | validación de identidad | requestId, field; nunca token |
| `service.repository` | despacho | contextos, fuente, alias lógico |
| `tipologias.rules.query` | detalle consultado | trámite, dirección, filas |
| `tipologias.policy.query` | política consultada | trámite, dirección, boolean |
| `tipologias.v2.result` | cierre | durationMs, metaStatus, conteo |
| `service.v2` | error | errorCode, requestId, durationMs; excepción solo en log interno |
