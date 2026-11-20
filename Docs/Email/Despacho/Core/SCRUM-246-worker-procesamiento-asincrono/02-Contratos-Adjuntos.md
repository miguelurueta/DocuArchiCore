# Contratos de adjuntos

## HTTP existente

`POST /api/correo/enviar` conserva su ruta, autorización y `AppResponses<RespuestaEnvioCorreoDto>`. La propiedad opcional aditiva es:

```json
{
  "Adjuntos": ["0123456789abcdef0123456789abcdef"]
}
```

Es un fragmento, no una solicitud completa. Omitir Adjuntos equivale a `[]`. Cada referencia se obtiene de preparación interna autorizada y queda vinculada con empresa, usuario, alias, proceso, entidad e identificador de negocio.

No se envían binarios, rutas ni URLs por este DTO o por la cola. No se incorpora el almacenamiento del gabinete a los contratos nuevos.

| Código nuevo | HTTP | Comportamiento |
|---|---:|---|
| EMAIL_ATTACHMENT_ACCESS_DENIED | 403 | Contexto de la referencia incompatible o autorización rechazada. |
| EMAIL_ATTACHMENTS_DISABLED | 503 | Adjuntos deshabilitados o infraestructura no registrada. |
| EMAIL_ATTACHMENT_PROVIDER_UNAVAILABLE | 503 | Adaptador sin soporte de adjuntos. |
| EMAIL_ATTACHMENT_SOURCE_UNAVAILABLE | 503 | Falta integración autorizada del origen. |
| EMAIL_ATTACHMENT_SCANNER_UNAVAILABLE | 503 | No se pudo obtener un resultado verificable del scanner. |
| EMAIL_ATTACHMENT_STORAGE_UNAVAILABLE | 503 | La carpeta de copias no está disponible. |
| EMAIL_ATTACHMENT_INVALID / REFERENCE_INVALID / INTEGRITY_INVALID | 400 | Referencia o metadatos inválidos, o contenido diferente. |
| EMAIL_ATTACHMENT_LIMIT_EXCEEDED / CONTENT_REJECTED / MISSING | 400 | Archivos fuera de política, rechazados o ausentes. |
| EMAIL_IDEMPOTENCY_CONFLICT | 409 | Misma clave con otra solicitud o manifiesto. |

Fallos inesperados conservan EMAIL_SERVICE_ERROR/500 y proyección técnica segura. Los errores mantienen Code, UserMessage, meta.RequestId y metadatos Stage/Operation/TechnicalCode/TechnicalDetail cuando existe causa verificable. No se exponen excepciones crudas, SQL, rutas ni contenido documental.

## Inventario nuevo y ampliado

| Repositorio / archivo relativo | Contrato y responsabilidad |
|---|---|
| MiApp.Models / Models/Email/RaEmailOutboxAdjunto.cs | Modelo de la tabla nueva, una fila por archivo. |
| MiApp.Models / Models/Email/RaEmailOutbox.cs | CantidadAdjuntos y HashManifiestoAdjuntos persistidos. |
| MiApp.DTOs / DTOs/Email/Core/SolicitudEnvioCorreoDto.cs | Adjuntos: IReadOnlyList de referencias opacas, vacía por defecto. |
| MiApp.Services / Service/Email/Attachments/EmailAttachmentContracts.cs | IEmailAttachmentSource, IEmailAttachmentScanner, IEmailAttachmentContextAccessor, IEmailAttachmentStore, IEmailAttachmentProvider, contratos y excepción controlada. |
| MiApp.Services / Service/Email/Attachments/FileEmailAttachmentStore.cs | PrepareAsync(request,context,ct), DescribeAsync(reference,context,ct), ReadVerifiedAsync(metadata,ct). |
| MiApp.Services / Service/Email/Attachments/EmailAttachmentManifest.cs | Hash del conjunto, validación de nombre/metadatos/presupuesto. |
| MiApp.Services / Service/Email/Attachments/EmailAttachmentOptions.cs | Flag, raíz y política local de límites/tipos. |
| MiApp.Services / Service/Email/Attachments/ClamAvEmailAttachmentScanner.cs | Alternativa configurable ClamD INSTREAM local para PDF; no instala ni activa el daemon. |
| MiApp.Services / Service/Email/ServicioDespachoCorreo.cs | Preparación de relaciones, manifiesto, idempotencia y persistencia antes de publicar. |
| MiApp.Services / Service/Email/IdempotencyKeyFactory.cs | Compara cantidad/huella en ambos modos; conserva clave antigua sin archivos. |
| MiApp.Repository / Repositorio/Email/RepositorioCorreo.Despacho.cs | RegistrarDespachoConAdjuntosAtomicoAsync y ObtenerAdjuntosAsync; no SQL fuera del motor Dapper. |
| MiApp.Repository / Repositorio/DataAccess/DapperCrudEngine.Dispatch.cs | Inserciones parametrizadas dentro de una misma conexión y transacción. |
| MiApp.Services / Service/Email/Queue/ProcesadorMensajeCorreo.cs | Verifica manifiesto y copias antes de invocar al proveedor. |
| MiApp.Services / Service/Email/AzureCommunicationServicesEmailProvider.cs | SendWithAttachmentsAsync construye EmailAttachment con bytes; SendAsync legacy rechaza adjuntos pendientes. |
| DocuArchi.Api / Infrastructure/DependencyInjection/HttpEmailAttachmentContextAccessor.cs | Resuelve contexto desde claims autenticados, sin aceptar identidad del body. |
| DocuArchi.Api / Infrastructure/DependencyInjection/EmailServiceCollectionExtensions.cs | Opciones y dependencias con TryAddScoped; defaults de origen/scanner deniegan. |
| DocuArchi.Api / Controllers/Email/Despacho/ControladorCorreo.cs | Estados HTTP nuevos sanitizados; contrato anterior conservado. |

## Persistencia

Relación: `ra_email_outbox.id_email_outbox` (INT UNSIGNED) → 0..N `ra_email_outbox_adjunto.id_email_outbox`. UNIQUE por correo/orden. No hay FK al gabinete ni INSERT inicial de catálogo.

Se entrega el script SQL completo y probado en un MySQL desechable, incluyendo columnas del manifiesto en Outbox. La actualización de estado no puede modificar cantidad o huella. Los archivos se conservan fuera de DB; `referencia_archivo` es una clave interna generada por el servicio.
