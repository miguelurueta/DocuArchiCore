# Prueba real sin adjuntos — 2026-11-14

El usuario confirmó que la cola configurada es exclusiva de pruebas y autorizó continuar el recorrido descrito. Se registró esa confirmación en `Testing:ServiceBusQueueIsolated` del perfil privado. Las credenciales y direcciones no se incluyen en esta evidencia.

## Preparación y alcance

Se comprobó nuevamente que la cola y DLQ estaban vacías. Se configuró el remitente indicado por el usuario en la fila sintética de empresa 2, exclusivamente en MySQL loopback puerto 33460, base `email_s246_local`. No se modificó DA.

Se ejecutó una sola solicitud sintética, sin adjuntos, dirigida al buzón configurado por el usuario. Asunto: **DocuArchi SCRUM-246 - Prueba sin adjuntos**.

Recorrido real:

```text
Herramienta operativa (sin HTTP)
  -> ServicioDespachoCorreo
  -> RepositorioCorreo -> DapperCrudEngine -> MySQL local / Outbox
  -> ServicioColaCorreo -> AzureServiceBusMessageBus -> cola exclusiva Azure
  -> EmailDispatchWorkerHostedService -> AzureServiceBusEmailConsumer
  -> ProcesadorMensajeCorreo -> AzureCommunicationServicesEmailProvider
```

No se usó un proveedor simulado. Se inició únicamente el Worker de despacho de esta herramienta, con scopes reales por mensaje; no la API completa ni el Worker de recuperación. Activación limitada al proceso, concurrencia 1, prefetch 0 y presupuesto persistente de 2 versiones (una de publicación y una de adquisición para proveedor). No se activaron adjuntos ni se cambiaron permanentemente los flags de IIS/perfil.

## Resultado real: inconcluso, no aprobado como entrega

- Solicitud persistida y publicada correctamente: Outbox **1**, MessageId `17c75a0c931249438917e70adf806dc2`.
- Run/CorrelationId: `scrum246-real-9a457de56c914407889d8f0a2db13135`.
- El Worker llegó a la llamada del proveedor, que lanzó una excepción. El diagnóstico persistido es `EMAIL_PROVIDER_OUTCOME_UNKNOWN`; no identifica por sí solo una credencial inválida, remitente rechazado o fallo de red.
- Estado durable: **ENVIO_INCIERTO**, versión CAS **2**, sin ProviderMessageId.
- Cola activa: **0** mensajes después del procesamiento. DLQ: **1** mensaje. La inspección posterior confirmó que es el de esta ejecución y su razón es `provider_outcome_unknown`.
- El Worker se detuvo al finalizar la prueba. No se reenvió el correo ni se eliminó/reprocesó el mensaje de DLQ.
- No hay operación de ACS identificada para consultar su estado. La aceptación del proveedor y la recepción del buzón siguen sin confirmación.

El código histórico del reporte `EMAIL_TEST_NOT_ACCEPTED_MANUAL_REVIEW_NO_RESEND` representa falta de aceptación **confirmada**, no un rechazo remoto demostrado. No debe interpretarse como prueba de que el correo no pudo haber sido enviado.

## Protección y verificación

Antes del despacho se creó con `FileMode.CreateNew` y flush durable el journal privado `.local/email-tests/real-send-journal.json`. Se verificó su protección invocando de nuevo la herramienta: retornó `EMAIL_TEST_JOURNAL_EXISTS_NO_RESEND` en configuración, con `dispatchAttempted=false`, sin nueva llamada al proveedor. La evidencia del intento original se conservó. Esta comprobación del guard es satisfactoria; no convierte el envío inconcluso en aprobado.

La inspección posterior fue de solo lectura: Outbox exacto y Peek de DLQ, sin retirar mensajes. La herramienta compiló con cero errores y cinco advertencias existentes. OpenSpec se validó en modo estricto.

## Pendiente de conciliación

Se preguntó al usuario si recibió el correo, incluyendo revisión de spam. Al registrar este documento no se había recibido respuesta. Incluso una confirmación negativa de buzón no demuestra rechazo definitivo de ACS ni autoriza por sí sola un reenvío automático.

Para esclarecer la causa hace falta evidencia del recurso ACS que permita determinar el resultado de esta solicitud. El diagnóstico sanitizado actual no conserva el tipo/HTTP de la excepción original y no permite atribuirle una causa específica. No se debe repetir Send para reconstruir ese dato ni cambiar Outbox a reenviable sin conciliar el posible envío. El journal, la fila y el mensaje de DLQ quedan conservados.

No se cierran 4.3/6.3 ni 10.8: faltan escenarios Azure del Worker y recepción con adjuntos. Se mantienen **49 tareas completas y 14 pendientes**.

## Evidencia sanitizada

- [Preparación](Evidencias/real-email-local/real-send-preparation.json).
- [Intento real](Evidencias/real-email-local/real-send-result.json).
- [Inspección posterior](Evidencias/real-email-local/real-send-inspection.json).
- [Protección contra segundo envío](Evidencias/real-email-local/real-send-reentry-blocked.json).

Comandos ejecutados, cada modo por separado:

```powershell
dotnet Tools/email-attachments-ops/bin/Debug/net10.0/EmailAttachmentOps.dll --config .local/email-tests/email.local.json --prepare-local-email-test
dotnet Tools/email-attachments-ops/bin/Debug/net10.0/EmailAttachmentOps.dll --config .local/email-tests/email.local.json --send-local-email-test
dotnet Tools/email-attachments-ops/bin/Debug/net10.0/EmailAttachmentOps.dll --config .local/email-tests/email.local.json --inspect-local-email-test
```

El segundo comando corresponde al intento ya efectuado y permanece bloqueado por el journal; no es una instrucción de reenvío.
