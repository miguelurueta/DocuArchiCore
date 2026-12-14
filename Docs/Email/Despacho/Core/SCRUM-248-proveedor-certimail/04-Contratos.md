# Contratos y errores

Estado al 2026-11-23: incremento local implementado y probado; publicacion parcial en PR borrador; sin activacion del transporte Certimail.

PrepararEnvioCertificadoAtomicoAsync devuelve AppResponses<bool>: success=true/data=true confirma preparacion local; success=true/data=false indica reserva perdida. No confirma envio. La cancelacion se propaga.

Codigos: EMAIL_CERTIFIED_PREPARATION_INVALID, EMAIL_CERTIFIED_TRANSACTION_UNAVAILABLE, EMAIL_CERTIFIED_EVIDENCE_CONFLICT (409 interno), EMAIL_CERTIFIED_SCHEMA_UNSUPPORTED (412 interno), EMAIL_CERTIFIED_PREPARATION_FAILED (500 interno). No son endpoints HTTP nuevos. La causa tecnica se conserva internamente sin serializar SQL, conexion o credenciales.

La evidencia se recibe ya preparada. El llamador futuro debe determinar destinatarios, roles, autorizacion y completitud; este metodo no inventa un sufijo certificado. El alias debe proceder del contexto confiable existente.
