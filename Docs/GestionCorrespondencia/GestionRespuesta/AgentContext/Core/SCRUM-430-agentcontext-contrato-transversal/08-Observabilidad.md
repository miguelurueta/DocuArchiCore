# Observabilidad y operación

Correlación HTTP requestId conservada, identidad de evidencia contextRequestId generada por servidor. Logs de operaciones tocadas: stage, operation, errorCode, metaStatus, durationMs, usuarioId resuelto cuando pertinente. No registrar radicado, destinatario, texto, filtros completos, prompts, SQL sensible, rutas, tokens o connection strings.

Errores públicos mantienen diagnóstico seguro en Production, meta.Metadata cuando existe contexto útil. Ausencia de causa no se rellena artificialmente. Pruebas observan respuesta y logging correlacionados, no solo stdout. No prometer Console sin cambio frontend.

Flag AgentContext:HistoricalContract:Enabled=false por defecto. Habilitación exige ámbito configurado y EvidenceRetentionDays positivo, esquema revisado y aceptación HTTP/DB/E2E. No elegir TTL productivo en este refinamiento. La reversión deshabilita extensión/conserva registros. Purga y generación son operaciones futuras, no automatismos añadidos aquí.
