# Observabilidad

Todas las respuestas conservan envelope y `meta.RequestId`. Los logs registran operación, etapa, duración, usuario técnico e identificador funcional, sin credenciales ni texto buscado del autocomplete. El E2E final mide duración del autocomplete (p95 25 ms) y registra conteos/IDs técnicos sanitizados. Errores de alcance o visibilidad no revelan datos de otra área.

Etapas relevantes: controller total, resolución de scope/contexto, consulta de catálogos, validación de clasificación, transacción y XML. Campos permitidos: `requestId`, etapa, duración, usuarioId, IDs técnicos y conteos. Prohibidos: token, contraseña, connection string, SQL, ruta física, stack trace público, nombre/identificación buscados y contenido documental.

`400/403/404/422/500` preservan código funcional, mensaje seguro, `UserMessage` y RequestId. El autocomplete registra campo enum y conteo, nunca `texto`. El POST registra fase y resultado, no payload completo.
