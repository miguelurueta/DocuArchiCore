# Observabilidad

Campos: requestId, usuarioId, stage, durationMs, metaStatus, contexto solicitado/resuelto, fuente, idTipoTramite, dirección, política y cantidad. Eventos: recepción API, resolución, consulta de reglas, consulta de política, resultado y excepción.

Prohibido registrar SQL, tokens, passwords, connection strings, contenido documental o datos personales completos. La respuesta usa el factory existente para sanitizar SQL, rutas, secretos y stack trace.
