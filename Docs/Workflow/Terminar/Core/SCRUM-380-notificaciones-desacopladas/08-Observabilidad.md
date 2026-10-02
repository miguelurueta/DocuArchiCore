# Observabilidad

El servicio registra de forma estructurada: `requestId`, `taskId`, `createdStateId`, `messageId` y código de resultado. No registra destinatarios, `Subject`, `HtmlBody`, `TextBody`, excepciones con contenido, credenciales o connection strings.

Resultados principales: `EMAIL_ACCEPTED`, `EMAIL_NOTIFICATION_PENDING`, `EMAIL_NOTIFICATION_NOT_CONFIGURED`, `EMAIL_NOTIFICATION_CONTEXT_UNAVAILABLE`, `EMAIL_NOTIFICATION_NO_RECIPIENT`, `EMAIL_PARTIAL_SUCCESS`, rechazo seguro del servicio o `EMAIL_NOTIFICATION_ERROR`.

La trazabilidad funcional se forma con `TaskId`, `CreatedStateId`, `CorrelationId`, `IdempotencyKey`, `IdEmailOutbox` y `MessageId`. La consulta del estado físico posterior corresponde al servicio de correo mediante `ConsultarEstadosAsync`; no bloquea la terminación.
