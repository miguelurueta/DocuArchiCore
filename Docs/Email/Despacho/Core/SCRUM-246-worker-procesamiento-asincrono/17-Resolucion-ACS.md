# Resolución del envío ACS

## Resultado verificado

La prueba corregida completó el recorrido real **ServicioDespachoCorreo → Repository/Dapper → MySQL local/Outbox → Azure Service Bus → EmailDispatchWorkerHostedService → AzureServiceBusEmailConsumer → ProcesadorMensajeCorreo → AzureCommunicationServicesEmailProvider**.

| Evidencia de la prueba final | Valor |
|---|---|
| Fecha UTC | 2026-11-14 23:51:24–23:51:35 |
| Outbox | 3 |
| Estado persistido | ENVIADO |
| MessageId | 7f007e60b5c34f61b1b5dc517937cdb6 |
| CorrelationId | scrum246-acs-fixed-382aeceff2ee4192ab747f589cb7e410 |
| Operación ACS | 98940071-6b24-463d-8b61-29402d43b85c |
| Estado final consultado en ACS | Succeeded |
| Asunto | DocuArchi SCRUM-246 - ACS corregido |
| Cola activa al finalizar | 0 mensajes |
| DLQ al finalizar | 2 mensajes históricos protegidos |
| Worker | Iniciado para la prueba y detenido al finalizar |
| Confirmación del buzón | Recepción confirmada expresamente por el usuario |

Succeeded y ENVIADO prueban el resultado técnico del recorrido hasta ACS. El usuario confirmó expresamente que recibió este correo. La confirmación independiente está registrada en [recepción del buzón](Evidencias/acs-resolution/mailbox-receipt-confirmation.json); los reportes originales conservan los valores capturados antes de esa respuesta.

## Causas comprobadas y correcciones

### 1. Resolución DNS del equipo

El DNS del adaptador rechazaba consultas de los hosts configurados de Service Bus y ACS con **9005 / DNS_ERROR_RCODE_REFUSED**. En .NET se observó SocketException/HostNotFound. Las mismas consultas realizadas contra 1.1.1.1 y 8.8.8.8 devolvieron direcciones válidas. La prueba temporal de desactivar IPv6 solo en procesos de diagnóstico no eliminó el problema y se retiró.

Se aplicaron dos reglas NRPT locales con los FQDN exactos de los recursos configurados. No se cambió el DNS general del adaptador. El plan fue validado antes de aplicar y las identidades de las reglas propias se guardaron en `.local/email-tests/azure-dns-rules.json`. La comprobación posterior resolvió ambos hosts por DNS nativo y HTTPS respondió desde .NET.

Comandos de operación, en PowerShell con permisos administrativos cuando se aplica/revierte:

```powershell
& ./Tools/email-attachments-ops/Set-LocalAzureDns.ps1          # plan de solo lectura
& ./Tools/email-attachments-ops/Set-LocalAzureDns.ps1 -Apply   # solo los dos hosts configurados
& ./Tools/email-attachments-ops/Set-LocalAzureDns.ps1 -Undo    # solo las reglas propias guardadas
```

La reversión no se ejecutó: la corrección se conserva en el equipo de pruebas.

### 2. Dominio incorrecto en la dirección remitente

Después de corregir DNS, una prueba independiente llegó al proveedor y conservó **HTTP 404** en el diagnóstico nuevo de Outbox 2. Una solicitud REST independiente, con otra identidad y protección contra repetición, confirmó el error específico **DomainNotLinked** y el mensaje de que el dominio remitente no estaba vinculado. No fue aceptada por ACS.

La sesión de Visual Studio inicialmente tenía cero suscripciones en su directorio predeterminado. Consultando los directorios ya accesibles se localizó la suscripción correcta y se verificó el recurso por coincidencia exacta de host. No se solicitó otro inicio de sesión ni se exportaron tokens.

Recurso consultado: `comm-prueba-communication.unitedstates.communication.azure.com`. El dominio sí estaba conectado, como indicó el usuario, pero la dirección configurada contenía un segmento adicional:

| Campo | Dominio |
|---|---|
| Dirección configurada originalmente | 17af405f-b3d8-4d35-9ca2-c1b6b7302c81.us2.azurecomm.net |
| fromSenderDomain devuelto por Azure | 17af405f-b3d8-4d35-9ca2-c1b6b7302c81.azurecomm.net |
| mailFromSenderDomain devuelto por Azure | 17af405f-b3d8-4d35-9ca2-c1b6b7302c81.azurecomm.net |

El usuario remitente autorizado **DoNotReply** coincidió de forma única. Se construyó el plan con ese username y el fromSenderDomain devuelto por Azure; no se infirió a partir del nombre del recurso ni se agregó una región.

Se corrigieron únicamente:

- `EmailDispatch:Testing:SenderEmail` en `.local/email-tests/email.local.json`.
- `ra_email_configuracion_empresa.from_email`, empresa **2**, en **email_s246_local**, loopback **33460**, mediante SQL parametrizado.

La dirección autorizada usa `DoNotReply@17af405f-b3d8-4d35-9ca2-c1b6b7302c81.azurecomm.net`. El servicio mantiene su normalización de mayúsculas existente al persistir nuevos correos.

Se respaldó el perfil privado antes del cambio. Se comprobaron sin cambios las credenciales de ACS, Service Bus y MySQL, además del destinatario. **No se modificó ningún recurso Azure ni fue necesario reconectar el dominio.**

Las versiones REST 2025-09-01 y 2023-03-31 reconocieron la ruta al validar solicitudes sin destinatarios. El envío final utilizó el adaptador y SDK existentes; no se cambió de paquete ni se fijó otra versión de API como supuesto remedio.

## Conservación de los intentos anteriores

Los Outbox 1 y 2 conservan ENVIO_INCIERTO y sus mensajes en DLQ. Antes de la prueba final se verificaron sus identidades exactas en la base y mediante Peek. El nuevo correo tuvo otra identidad, otro asunto y otro journal; no se reescribieron snapshots para reenviarlos. El intento REST de diagnóstico tampoco se repitió.

Se probó que una nueva invocación del modo corregido es bloqueada por `acs-corrected-journal.json`, con dispatchAttempted=false y sin sobrescribir la evidencia exitosa. Las banderas persistentes de broker y adjuntos continúan desactivadas; la activación del Worker fue exclusiva del proceso de prueba.

La excepción inicial de Outbox 1 no se reconstruye retroactivamente. Las evidencias posteriores demuestran los dos problemas de configuración encontrados y el recorrido exitoso tras corregirlos.

## Evidencia y límites de validación

- [Comparación de resolutores](Evidencias/acs-resolution/dns-resolver-comparison.json).
- [Aplicación DNS](Evidencias/acs-resolution/azure-dns-fix-result.json) y [validación posterior](Evidencias/acs-resolution/azure-network-after-dns-fix.json).
- [Rechazo HTTP conservado](Evidencias/acs-resolution/acs-diagnostic-result.json).
- [Rechazo específico DomainNotLinked](Evidencias/acs-resolution/acs-rest-diagnostic-result.json).
- [Dominio y username consultados en ARM antes de corregir](Evidencias/acs-resolution/acs-management-inspection-before-correction.json).
- [Corrección local](Evidencias/acs-resolution/acs-sender-correction-result.json) y [preparación](Evidencias/acs-resolution/acs-corrected-preparation.json).
- [Prueba final real](Evidencias/acs-resolution/acs-corrected-result.json).
- [Bloqueo de repetición](Evidencias/acs-resolution/acs-corrected-reentry-blocked.json) y [verificación de seguridad operativa](Evidencias/acs-resolution/acs-resolution-safety-check.json).
- [Manifiesto](Evidencias/acs-resolution/manifest.json).

La herramienta compila con cero errores y cinco advertencias existentes. La prueba real satisfactoria sustituye hipótesis por evidencia, pero no es una nueva suite unitaria ni acredita el endpoint HTTP: la API completa no se inició. Las 80 pruebas del diagnóstico del proveedor quedaron registradas en la etapa anterior y no se sumaron otra vez.

La prueba fue sin adjuntos. Permanecen los criterios de adjuntos, conservación, Azure Worker/replay/lock, despliegue y cierre descritos en tasks.md. No se cierran automáticamente casillas operativas: **49 completas y 14 pendientes**.

Fuentes técnicas: [código DNS 9005](https://learn.microsoft.com/en-us/windows/win32/debug/system-error-codes--9000-11999-), [reglas NRPT](https://learn.microsoft.com/en-us/powershell/module/dnsclient/add-dnsclientnrptrule), [dominios conectados a ACS](https://learn.microsoft.com/en-us/azure/communication-services/quickstarts/email/connect-email-communication-resource).
