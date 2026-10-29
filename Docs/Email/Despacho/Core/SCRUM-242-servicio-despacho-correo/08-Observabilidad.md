# Observabilidad

ActivitySource: MiApp.Email.Service; operacion EmailService.RequestDispatch. SolicitarEnvioAsync conserva Activity.TraceId existente y crea Activity W3C de respaldo si no existe contexto. Las etapas implementadas incluyen validation, catalogs, sender, idempotency, persistence y publish; operation identifica la llamada en curso. Logs del servicio registran requestId, stage, operation, durationMs, errorCode y metaStatus, sin adjuntar excepciones crudas.

El Controller HTTP existente resuelve usuarioId confiable y registra su contexto correlacionado; no se inventa usuarioId desde IdEntidadNegocio dentro del servicio. ConsultarEstadosAsync conserva su propio requestId o el TraceId ambiental y no recibe un parametro de empresa.

EmailFailureDiagnostics publica metadatos seguros y distingue causa primaria de secundaria. No registrar cuerpos, listas de destinatarios, claves de idempotencia, tokens, passwords, cadenas de conexion, SQL ni rutas internas. La auditoria SQL generica de consultas/escrituras de correo esta desactivada.

El broker y la recuperacion reales se describen en [observabilidad y alcance de SCRUM-245](../SCRUM-245-mensaje-cola/09-Alcance-y-Casos-De-Uso.md). No se promete exactly-once ni que una cancelacion post-commit revierta las escrituras.
