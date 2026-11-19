# Observabilidad y operacion

ActivitySource: MiApp.Email.Azure. Operacion: AzureEmailProvider.Send. La ruta preparada crea fallback W3C cuando no hay Activity.Current y mide tiempo monotono. Conserva provider, identificadores validados, send_result y errores controlados. CodigoProceso/NumeroRadicado solo se etiquetan si tienen 1..80 caracteres sin controles.

Log estructurado: requestId, usuarioId positivo cuando CreatedBy sea numerico, MessageId, CorrelationId, ProviderOperationId, stage=provider, operation, durationMs, errorCode, metaStatus. Un rechazo previo a validar traza omite los identificadores no confiables. El Id devuelto se registra solo despues de validarlo. No se registra el objeto Exception ni sus mensajes, cuerpos, destinatarios o credenciales. El diagnostico existente permite tipo controlado y HTTP en el span.

EMAIL_PROVIDER_CANCELLED, EMAIL_PROVIDER_TIMEOUT y EMAIL_PROVIDER_OUTCOME_UNKNOWN describen diagnostico; no ordenan reintento seguro. El Worker conserva incertidumbre para resultados posteriores al inicio del SDK. Los rechazos tempranos de SendAsync/SendWithAttachmentsAsync por manifiesto no crean el span de envio preparado.

Health check azure-email: Healthy con broker deshabilitado; Unhealthy sin credenciales presentes o con limites invalidos; Degraded con presencia local valida porque no se ha consultado Azure. No hay chequeo remoto, envio de sonda ni endpoint nuevo. Queda pendiente verificar Azure real al desplegar esta version; no se afirma que las credenciales o el dominio esten autorizados por una comprobacion de presencia.
