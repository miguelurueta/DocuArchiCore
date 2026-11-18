# Contrato HTTP efectivo de Email

Fuente: DocuArchi.Api `Controllers/Email/Despacho/ControladorCorreo.cs`, MiApp.Services `Service/Email/ServicioDespachoCorreo.cs` e interfaces/DTOs del [inventario](07-Inventario-Email-Completo.md). Este m?dulo implementa un endpoint; no hay upload, webhook ni reproceso p?blico adicional.

| Verbo | Ruta completa | M?todo exacto | Entrada | Retorno | Autorizaci?n |
|---|---|---|---|---|---|
| POST | `/api/correo/enviar` | `ControladorCorreo.EnviarAsync` | `[FromBody] SolicitudEnvioCorreoDto? request`, `CancellationToken ct` | `Task<ActionResult<AppResponses<RespuestaEnvioCorreoDto>>>` | `[Authorize]`; `defaulalias` no vac?o y `emp` entero positivo; claims de usuario y coincidencia de contexto para adjuntos |

La firma totalmente cualificada y la declaraci?n de atributos se validan autom?ticamente. RequestSizeLimit es 512000 bytes de JSON: no es el tama?o m?ximo del PDF, porque aqu? se env?an referencias, no bytes. El l?mite puede ser aplicado por el servidor antes del m?todo; no se promete siempre un AppResponses propio en ese rechazo.

## DTO de entrada y reglas

Todas las propiedades, tipos, nulabilidad y anotaciones exactas est?n en la tabla de propiedades de `07-Inventario-Email-Completo.md`. Resumen de reglas adicionales ejecutadas por el servicio:

| Campo(s) | Regla efectiva |
|---|---|
| CodigoProceso | requerido, m?ximo 80 y sin controles; cat?logo activo; determina reglas de negocio |
| EntidadNegocio / IdEntidadNegocio | requeridos, m?ximo 100; LOGIN_OTP/RECUPERACION_CLAVE requieren usuarios; NOTIFICACION_TAREA_WORKFLOW/ALERTA_VENCIMIENTO requieren workflow_tarea |
| NumeroRadicado / ReferenciaFuncional | opcionales de m?ximo 80/150; radicado pasa a obligatorio por cat?logo o proceso documental; referencia puede derivarse de entidad/proceso |
| CorrelationId | declarado required; m?ximo 120, sin controles y con ASCII alfanum?rico o - _ . :; el servicio puede generarlo si vac?o y se habilita la opci?n |
| IdempotencyKey | required en C# y `[Required, MaxLength(180)]`; el servicio interno tiene fallback de generaci?n, pero no se presupone que el endpoint admita omitir el campo requerido por model binding |
| FromEmail | selector opcional de remitente activo de emp; sintaxis y m?ximo 255; el servicio no permite un remitente libre |
| FromName | legado, m?ximo 255; nombre usado procede del remitente configurado, no de esta propiedad |
| To / Cc / Bcc | To no vac?a; listas no nulas; m?ximos de opciones; direcciones v?lidas y nombres de m?ximo 255; deduplicaci?n global sin distinguir may?sculas; una direcci?n inv?lida rechaza la solicitud completa |
| Subject | requerido, sin controles, m?ximo MaxSubjectLength (por defecto 500) |
| HtmlBody / TextBody | al menos uno no vac?o; m?ximos configurados por opci?n (por defecto 500000 caracteres cada uno) |
| ProveedorEnvio / TipoEnvio | opcionales, m?ximo 50; AZURE_ACS o CERTIMAIL y NORMAL o CERTIFICADO; cat?logo activo y compatibilidad de certificado |
| RequiereCertificado | bool; se combina con proceso/tipo; proveedor debe permitirlo; no activa por s? solo una integraci?n Certimail |
| Adjuntos | lista de referencias opacas, vac?a por defecto; null, repetidas, vac?as o exceso se rechazan; requiere opciones/store/contexto y proveedor AZURE_ACS; verifica contexto/manifiesto/archivos completos |

`EnablePartialSuccess` es compatibilidad, no admisi?n parcial de destinatarios inv?lidos en la implementaci?n revisada. `EnableRecipientExistenceValidation` necesita una implementaci?n que devuelva IsSupported; la registrada por defecto es Disabled. No se afirma comprobaci?n real de existencia de buzones.

El controlador rechaza CR/LF en cabeceras y referencias antes de llamar al servicio. No toma alias, empresa o usuario de propiedades a?adidas al JSON: se obtienen del contexto autenticado. Las anotaciones del DTO, las reglas del controlador y las del servicio son niveles distintos.

## Respuestas y mapeo implementado

| Condici?n/c?digo | HTTP del controlador | Resultado |
|---|---|---|
| ?xito, incluido replay equivalente | 200 | AppResponses con RespuestaEnvioCorreoDto, FueIdempotente y referencias |
| request nulo o CRLF detectado | 400 | EMAIL_REQUEST_INVALID / EMAIL_CRLF_INVALID |
| alias/empresa inv?lidos en controlador | 401 | EMAIL_ALIAS_REQUIRED / EMAIL_COMPANY_REQUIRED; Authorize puede rechazar antes |
| EMAIL_SENDER_NOT_CONFIGURED / EMAIL_SENDER_CONFIGURATION_INVALID | 409 | revisar remitente configurado |
| c?digo que contiene IDEMPOTENCY_CONFLICT | 409 | clave de otra solicitud |
| EMAIL_ATTACHMENT_ACCESS_DENIED | 403 | contexto no autorizado |
| EMAIL_ATTACHMENTS_DISABLED / EMAIL_ATTACHMENT_PROVIDER_UNAVAILABLE / EMAIL_ATTACHMENT_SOURCE_UNAVAILABLE / EMAIL_ATTACHMENT_SCANNER_UNAVAILABLE / EMAIL_ATTACHMENT_STORAGE_UNAVAILABLE | 503 | dependencia o capacidad no disponible |
| EMAIL_ATTACHMENT_LIMIT_EXCEEDED / EMAIL_ATTACHMENT_CONTENT_REJECTED / EMAIL_ATTACHMENT_MISSING | 400 | contenido, tama?o o archivo |
| c?digo que contiene QUEUE o REPOSITORY | 503 | fallo de dependencia; publicaci?n puede dejar registro recuperable |
| EMAIL_RECIPIENT_VALIDATION_UNAVAILABLE | 503 | extensi?n de validaci?n no operativa |
| c?digo que contiene INVALID o REQUIRED, o EMAIL_RECIPIENT_NOT_FOUND | 400 | validaci?n del servicio; despu?s de las reglas especiales anteriores |
| otros c?digos, por ejemplo EMAIL_SENDER_SELECTION_REQUIRED ya coincide con REQUIRED | 400 | selecci?n ambigua se proyecta por la regla gen?rica REQUIRED, no por los dos c?digos especiales 409 |
| otros no contemplados, incluido EMAIL_PROCESS_NOT_FOUND o EMAIL_SERVICE_ERROR | 500 | comportamiento actual del fallback MapStatus, aunque el nombre del error sugiera otra sem?ntica |

La fila de selecci?n ambigua usa la regla exacta que contiene REQUIRED: no hay un mapeo especial a 409 ni a 500. Esta revisi?n documenta el comportamiento, sin corregir la aplicaci?n.

Tras publicaci?n aceptada, el DTO conserva EstadoEnvio=ENVIANDO; la fila intenta pasar a PUBLICADO mediante CAS y puede haber avanzado por concurrencia. Un fallo de publicaci?n devuelve error con `persisted=true`, `recoveryRequired=true`, `publicationOutcome=unknown` y datos del registro. No se concluye que la cola no recibi? el mensaje ni se repite ciegamente el proveedor.

Los errores propios mantienen Code, UserMessage y meta.RequestId; el controlador a?ade xRequestId al resultado del servicio. La cancelaci?n se propaga. No se publican excepciones crudas, SQL ni secretos. Las respuestas de autenticaci?n/model binding pueden ser del framework y no deben suponerse id?nticas al envelope propio del m?todo.

## Contrato as?ncrono y l?mites

EmailQueueMessageV1 contiene las referencias funcionales y de Outbox, no el cuerpo MIME ni archivos. La descripci?n exacta de todas sus propiedades est? en inventario. El consumidor compara MessageId/CorrelationId del SDK con V1; el procesador coteja con Outbox/proveedor.

Los c?digos de Worker (outbox_read_failed, retry_budget_exhausted, provider_outcome_unknown, etc.) no son nuevos c?digos HTTP. ENVIADO tras ACS es aceptaci?n inicial. No hay endpoint webhook ni confirmaci?n certificada conectada en el alcance. `email-worker` se registra en la infraestructura de salud sin definir una nueva ruta HTTP propia.

Los valores por defecto de adjuntos son pol?tica local: MaxAttachments=20, MaxFileBytes=5 MiB y MaxEncodedMessageBytes=9 MiB; pueden configurarse dentro de IsValid. No son una afirmaci?n de l?mites contractuales del proveedor. La revisi?n de API para publicaci?n permanece separada y no se aprueba por actualizar estos documentos.
