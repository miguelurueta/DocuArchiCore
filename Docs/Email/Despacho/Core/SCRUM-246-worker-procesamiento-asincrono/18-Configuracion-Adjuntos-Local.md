# Configuración y prueba local de adjuntos — 2026-11-15

## Resultado de esta etapa

Se preparó y ejecutó un envío real con un PDF sintético, usando el motor común existente. **Outbox 4 quedó ENVIADO y la operación ACS terminó Succeeded.** El usuario confirmó que recibió la prueba con adjunto. Queda pendiente confirmar que el PDF abre correctamente; no se infiere esa comprobación de la recepción ni de Succeeded. Véase [confirmación de recepción](Evidencias/attachment-local/attachment-receipt-confirmation.json).

| Dato de la prueba | Valor |
|---|---|
| Asunto | DocuArchi SCRUM-246 - Prueba con adjunto PDF |
| Archivo | Prueba-Adjuntos-DocuArchi.pdf |
| Tipo | application/pdf |
| Tamaño | 714 bytes |
| SHA-256 | 1e50608b9e72a42e28a224a5ca435032204220741dcd25123e26e38c41f7606e |
| Outbox | 4 |
| MessageId | d7b9b61e76544b439a2e02103242a4a1 |
| CorrelationId | scrum246-attach-dcfde98fc8814bb8bb586bdfbb858349 |
| Referencia opaca | 4c76fc2493104c09923bd73392e1f95c |
| Operación ACS | 7a1c2ebb-daad-4da0-8c31-0fd2ce227742 |
| Ejecución UTC | 2026-11-15 17:20:37–17:20:54 |
| Adjuntos persistidos | 1, con manifiesto verificado |
| Estado del Worker al terminar | Detenido |

## Configuración local comprobada

- Base propia de pruebas: MySQL 8.0.45, loopback 33460, alias email_local y base email_s246_local. Se comprobaron las columnas de manifiesto y relación antes de preparar el envío. No se aplicó otro DDL ni se modificó DA.
- Almacenamiento: `C:\imagenesda\GestorDocumental\DocuArchiCore\.local\email-tests\attachments`. Se verificaron ruta propia sin reparse points, escritura con flush durable, lectura y retirada de una sonda temporal propia.
- Antivirus: ClamAV portable/ClamD local en 127.0.0.1:33310. Freshclam actualizó correctamente las firmas oficiales y ClamD aceptó RELOAD. El PDF real de la prueba pasó el scanner y el control EICAR en memoria fue detectado. No se escribió un archivo EICAR ni se enviaron documentos a un antivirus externo.
- Límites conservados: PDF únicamente, máximo 20 archivos, 5 MiB por archivo y presupuesto local de mensaje codificado de 9 MiB. Esta prueba usa un solo PDF pequeño. Azure documenta un tamaño total de solicitud de 10 MB; [límites oficiales](https://learn.microsoft.com/en-us/azure/communication-services/concepts/service-limits). PDF es un [tipo admitido](https://learn.microsoft.com/en-us/azure/communication-services/concepts/email/email-attachment-allowed-mime-types).

## Recorrido real y frontera de la prueba

`AttachmentTestFixture.Source` genera únicamente este PDF para el contexto sintético exacto: empresa 2, usuario 9, alias email_local, proceso TEST y la identidad de negocio de esta ejecución. No consulta gabinete ni acepta rutas proporcionadas por el usuario. Este adaptador pertenece a la herramienta de pruebas; el default `DeniedEmailAttachmentSource` de la API permanece intacto.

`FileEmailAttachmentStore.PrepareAsync` creó la copia, la analizó con `ClamAvEmailAttachmentScanner` y calculó su hash. `DescribeAsync` verificó contexto e integridad. `ServicioDespachoCorreo` persistió Outbox, idempotencia, estado y adjunto mediante Repository/Dapper. Se verificó la relación con `ObtenerAdjuntosAsync` y la huella de manifiesto antes de iniciar el consumidor.

`EmailDispatchWorkerHostedService` ejecutó el consumidor de producción con scopes por mensaje. `ProcesadorMensajeCorreo` cargó las relaciones, verificó el archivo y llamó a `AzureCommunicationServicesEmailProvider.SendWithAttachmentsAsync`. El adaptador incorporó los bytes del archivo a ACS. No se usaron mocks del proveedor, scanner, almacenamiento ni repositorio en el envío real.

La activación fue solo del proceso de prueba. `EmailDispatch:Attachments:Enabled` y `Broker:UseAzureServiceBus` del perfil privado permanecen false. Esto no habilita adjuntos de trámites ni constituye un despliegue general de productores/consumidores. La API HTTP completa no se inició en esta prueba.

## Conservación y respaldo

Se preguntó al usuario qué conservación desea: mantener los archivos, o eliminar los de envíos exitosos a los 30/90 días conservando los fallidos/inciertos. Al registrar esta evidencia aún no se había recibido esa elección.

Mientras se define, RetentionDays continúa null y no se ejecuta borrado automático. Ese campo del perfil es metadata operativa; rellenarlo no implementa por sí solo una limpieza TTL. Los archivos comprometidos y preparados se conservan. Una futura eliminación requerirá una política acordada y coordinación con persistencia/productores concurrentes; esta etapa no declara resuelto ese ciclo.

Después de finalizar el proceso de envío se abrió el adjunto con el store real desde otro proceso, se compararon sus bytes con el PDF sintético y se verificó nuevamente el manifiesto. Se creó y comparó una copia propia de `.bin` y `.json` en `.local/email-tests/attachments-backup/outbox-4`. Es un respaldo local en el mismo disco, sin validación de recuperación ante pérdida del disco ni de almacenamiento compartido entre servidores.

## Protección de ejecuciones anteriores

Se conservaron los dos mensajes históricos de DLQ y los Outbox 1/2 en ENVIO_INCIERTO. Outbox 3 sigue ENVIADO. La inspección posterior verificó sus identidades y estados. No se reenvió ninguno.

El nuevo journal `acs-attachment-journal.json` se creó y se hizo flush antes de preparar/persistir el nuevo despacho. Una invocación posterior fue bloqueada en configuración con EMAIL_TEST_JOURNAL_EXISTS_NO_RESEND y dispatchAttempted=false; la evidencia del envío satisfactorio no se sobrescribió.

## Validación y pendientes

- 32 pruebas aprobadas, 0 fallidas, 0 omitidas: autorización del fixture y regresión de scanner, despacho y Worker con adjuntos. Incluyen 12 casos nuevos que impiden usar otros orígenes/contextos o el gabinete y prueban que el default de negocio continúa denegado. No se suman a suites anteriores superpuestas.
- Herramienta compilada con cero errores y cinco advertencias existentes.
- Prueba real con archivo, persistencia, scanner y ACS satisfactoria hasta el resultado del proveedor.
- Lectura posterior y respaldo local verificados; sin escrituras DB ni eliminación de archivos en esa inspección.

Quedan la confirmación del archivo recibido/abierto, la elección e implementación de conservación/limpieza, las condiciones operativas de almacenamiento/despliegue y el resto de criterios del ticket. La conexión documental por trámite continúa diferida por decisión del usuario. No se cierran casillas por una recepción aún no confirmada: **49 completas y 14 pendientes** al registrar esta etapa.

## Evidencia

[Preparación](Evidencias/attachment-local/acs-attachment-preparation.json) · [envío real](Evidencias/attachment-local/acs-attachment-result.json) · [lectura y respaldo](Evidencias/attachment-local/acs-attachment-inspection.json) · [antivirus actualizado](Evidencias/attachment-local/attachment-scanner-update.json) · [bloqueo de repetición](Evidencias/attachment-local/acs-attachment-reentry-blocked.json) · [pruebas](Evidencias/attachment-local/attachment-local-configuration.trx) · [manifiesto](Evidencias/attachment-local/manifest.json).

[PDF sintético de referencia](Evidencias/attachment-local/Prueba-Adjuntos-DocuArchi.pdf). Contiene solo texto de prueba; no incluye datos de negocio.


## Confirmacion final del destinatario

El usuario confirmo la recepcion del correo con adjunto y que el PDF abre correctamente. La prueba 10.8 queda completada: envio, recepcion y apertura verificados. Conteo actualizado: **50 tareas completas y 13 pendientes**. Se conservan los reportes originales como instantaneas anteriores a estas confirmaciones. Falta acordar la conservacion; no se habilito borrado automatico.
