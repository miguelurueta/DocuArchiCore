# Diagnóstico del envío incierto — 2026-11-14

Actualización posterior: el usuario confirmó que el dominio está conectado al recurso ACS correcto. La brecha de diagnóstico identificada en esta revisión se corrigió después en [Diagnóstico controlado del proveedor](16-Diagnostico-Controlado-Proveedor.md); este documento conserva el resultado de la inspección anterior al cambio.

## Conclusión sustentada

El intento real guardó/publicó la solicitud y el Worker adquirió Outbox 1. El flujo terminó en el bloque de excepción de la llamada al proveedor, con `ENVIO_INCIERTO` / `EMAIL_PROVIDER_OUTCOME_UNKNOWN` y sin ProviderMessageId. La causa original precisa no quedó registrada: no se puede atribuir de forma concluyente el fallo histórico a una clave inválida, una respuesta HTTP particular o un error DNS.

Se encontró una brecha concreta de diagnóstico en el código: `ProcesadorMensajeCorreo.ProcesarAsync` captura la excepción de `provider.SendAsync` sin conservar su tipo/estado HTTP ni emitir un diagnóstico equivalente. El adaptador ACS registra identificadores únicamente cuando la llamada retorna correctamente. La herramienta usó NullLogger y no tuvo una captura independiente de la excepción. Por tanto, el código persistido describe incertidumbre; no es la causa técnica original.

## Recorrido inspeccionado

1. `ServicioDespachoCorreo.SolicitarEnvioAsync`: validación de empresa/proceso/proveedor/tipo/remitente, idempotencia, inserción transaccional y publicación. La solicitud real retornó success=true.
2. `RepositorioCorreo` / `DapperCrudEngine`: fila persistida en la base local propia `email_s246_local`, sin escrituras en DA.
3. `ServicioColaCorreo` / `AzureServiceBusMessageBus`: publicación real en la cola exclusiva confirmada por el usuario.
4. `EmailDispatchWorkerHostedService` / `AzureServiceBusEmailConsumer`: recepción real y scope por mensaje.
5. `ProcesadorMensajeCorreo`: CAS a ENVIANDO; versión final 2, que incluye publicación y adquisición. La versión no representa dos llamadas al proveedor.
6. `AzureCommunicationServicesEmailProvider.SendCoreAsync`: la ruta hacia `EmailClient.SendAsync(WaitUntil.Started, ...)` no retornó una aceptación confirmada.
7. Bloque `catch` del procesador: persistencia de ENVIO_INCIERTO antes de DLQ. Inspección posterior: mensaje propio localizado por MessageId/CorrelationId, razón `provider_outcome_unknown`; Worker detenido.

El bloque atrapado también abarca preparación/resolución del cliente dentro del adaptador; sin la excepción original no se puede demostrar que el POST histórico haya alcanzado Azure. La reconstrucción actual acota esa frontera, pero no reescribe lo ocurrido.

## Comprobaciones nuevas sin repetir el correo

| Comprobación | Resultado y límite |
|---|---|
| Credencial ACS y endpoint actuales | GET firmado HMAC a una operación de lectura del recurso devolvió HTTP 200. Se consultaron solo cabeceras, sin leer/listar datos de números telefónicos. Valida autenticación general del recurso, no autorización del remitente para Email. |
| Reloj | Diferencia de aproximadamente 1 segundo respecto a Date de Azure; sin indicio actual de desfase relevante. |
| Variables de entorno | No estaban presentes overrides de proceso para la conexión ACS, su endpoint/clave, remitente/destinatario de pruebas o la conexión MySQL local revisados. |
| Remitente persistido | Coincide con el perfil y el remitente activo de empresa 2 al comparar direcciones sin diferencia de mayúsculas. |
| Normalización | El servicio convierte FromEmail a minúsculas. La diferencia exacta `DoNotReply`/`donotreply` es observable; no hay evidencia de que causara el fallo remoto. |
| Destinatario y proveedor | Un único destinatario, coincidente con el configurado; proveedor AZURE_ACS. |
| Adjuntos | Cantidad cero y manifiesto nulo. |
| Reconstrucción offline | Proveedor real + SDK real con el Outbox existente. Pasó validación/preparación y llegó a un transporte que interrumpe antes de HTTP. POST, ruta Email Send y cabeceras de autorización/hash/fecha presentes. Cero HTTP externos y cero escrituras DB. No valida aceptación remota. |
| Consulta ACS de operación inexistente | Agotó espera. Este ID nunca se obtuvo de un envío real; no demuestra invalidez de credenciales ni fallo del Send histórico. |
| DNS local | Las consultas TXT/CNAME revisadas retornaron error 9005 (operación rechazada), no prueba de registros inexistentes. |
| DNS público por HTTPS | Consulta TXT del dominio remitente con respuesta DNS exitosa y SPF presente. Esto no certifica verificación/vinculación del dominio al recurso ACS. Los selectores DKIM genéricos probados no certifican la configuración de un dominio administrado por Azure. |

La clave decodifica a 63 bytes y la consulta autenticada dio 200: su longitud no justifica declarar que esté truncada. No se modificaron las credenciales ni se regeneraron claves.

## Pendiente para identificar la causa original

Hace falta comprobar en el recurso ACS de la cadena de conexión que el dominio del MailFrom esté conectado en **Email > Domains** y, si existen, consultar los registros de Azure correspondientes al intento de **2026-11-14 14:22:08–14:22:15 UTC**. No hay Azure CLI, contexto Az ni conector de gestión Azure disponibles en esta sesión. La clave de datos de ACS no sustituye una sesión de administración ARM para consultar linkedDomains o Log Analytics.

Se preguntó al usuario si el remitente fue copiado del MailFrom de Azure; no había respuesta al registrar este diagnóstico. La vinculación pendiente es una comprobación, no una causa demostrada. Microsoft requiere un dominio verificado conectado al recurso Communication Services antes del envío; [procedimiento oficial](https://learn.microsoft.com/en-us/azure/communication-services/quickstarts/email/connect-email-communication-resource).

Para futuros intentos hace falta preservar diagnósticos controlados: etapa, tipo de excepción, estado HTTP si existe, razón de transporte y request ID validado. Deben mantenerse excluidos mensajes crudos, cuerpo, destinatarios, encabezados de autorización y credenciales. Esta revisión no cambió el comportamiento productivo ni inventó el error histórico ausente.

## Estado conservado y evidencia

Outbox 1 sigue ENVIO_INCIERTO, versión 2, sin identificador del proveedor. Se confirmó nuevamente el mensaje propio en DLQ a las 15:05:40 UTC. No se envió otro correo, no se retiró el mensaje ni se borró el journal de protección.

- [Autenticación de solo lectura](Evidencias/send-failure-diagnostic/acs-authentication-diagnostic.json).
- [Reconstrucción offline](Evidencias/send-failure-diagnostic/local-send-offline-diagnostic.json).
- [Consulta de operación inexistente](Evidencias/send-failure-diagnostic/acs-authenticated-read-diagnostic.json).
- [Códigos DNS locales](Evidencias/send-failure-diagnostic/sender-dns-detailed.json).
- [Inspección posterior](Evidencias/send-failure-diagnostic/real-send-inspection.json).

Herramienta compilada con cero errores y cinco advertencias existentes. No se contó este diagnóstico como entrega aprobada ni se cerraron tareas operativas: 49 completas, 14 pendientes.

Referencias técnicas: [firma HMAC ACS](https://learn.microsoft.com/en-us/azure/communication-services/tutorials/hmac-header-tutorial), [lectura autenticada utilizada](https://learn.microsoft.com/en-us/rest/api/communication/phonenumbers/phone-numbers/list-phone-numbers?view=rest-communication-phonenumbers-2025-06-01), [código DNS 9005](https://learn.microsoft.com/en-us/windows/win32/debug/system-error-codes--9000-11999-).
