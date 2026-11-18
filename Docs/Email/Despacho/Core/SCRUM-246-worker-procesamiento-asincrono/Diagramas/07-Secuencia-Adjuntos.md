# Preparación autorizada y verificación de adjuntos

No se implementó un controlador público de preparación. ClamAvEmailAttachmentScanner comprueba firma PDF y usa ClamD local por INSTREAM; DeniedEmailAttachmentScanner rechaza cuando no está configurado. No existe borrado automático de adjuntos persistidos.

Convención: `[CODE]` símbolo resuelto contra código; `[EXTERNAL]` actor/sistema externo; `[CONCEPT]` estado o regla, nunca método inventado. Las llamadas CODE incluyen tipos totalmente cualificados. Flechas discontinuas son resultados.

```mermaid
sequenceDiagram
  participant external_productor as [EXTERNAL] Productor interno confiable, sin endpoint upload
  participant code_store as [CODE] MiApp.Services.Service.Email.Attachments.FileEmailAttachmentStore
  participant code_source as [CODE] MiApp.Services.Service.Email.Attachments.IEmailAttachmentSource
  participant code_scanner as [CODE] MiApp.Services.Service.Email.Attachments.IEmailAttachmentScanner
  participant external_fs as [EXTERNAL] Volumen Email .bin y .json
  external_productor->>code_store: PrepareAsync(request: MiApp.Services.Service.Email.Attachments.EmailAttachmentSourceRequest, context: MiApp.Services.Service.Email.Attachments.EmailAttachmentContext, ct: System.Threading.CancellationToken): System.Threading.Tasks.Task<string>
  Note over code_store: [CONCEPT] Enabled, contexto, nombre seguro y MIME permitido
  code_store->>code_source: OpenAuthorizedAsync(request: MiApp.Services.Service.Email.Attachments.EmailAttachmentSourceRequest, context: MiApp.Services.Service.Email.Attachments.EmailAttachmentContext, ct: System.Threading.CancellationToken): System.Threading.Tasks.Task<System.IO.Stream>
  Note over code_source: [CONCEPT] DI por defecto usa DeniedEmailAttachmentSource, no abre gabinete
  alt Fuente autoriza
  code_store->>external_fs: [EXTERNAL] Crear .bin exclusivo, acotar tamaño y calcular SHA256
  code_store->>code_scanner: IsSafeAsync(content: System.IO.Stream, contentType: string, ct: System.Threading.CancellationToken): System.Threading.Tasks.Task<bool>
  alt Seguro y manifiesto válido
    code_store->>external_fs: [EXTERNAL] Persistir .json de contexto y metadatos, flush
    code_store-->>external_productor: [CONCEPT] Referencia opaca de 32 hex
  else Error, malware, tamaño o cancelación
    code_store->>external_fs: [EXTERNAL] Intentar eliminar solo archivos nuevos de esta preparación
    code_store-->>external_productor: [CONCEPT] Excepción controlada o cancelación
  end
  else Fuente denegada o no disponible
    code_store-->>external_productor: [CONCEPT] EMAIL_ATTACHMENT_SOURCE_UNAVAILABLE, sin crear copia
  end
  external_productor->>code_store: DescribeAsync(reference: string, context: MiApp.Services.Service.Email.Attachments.EmailAttachmentContext, ct: System.Threading.CancellationToken): System.Threading.Tasks.Task<MiApp.Services.Service.Email.Attachments.PreparedEmailAttachment>
  Note over code_store: [CONCEPT] Compara contexto completo y referencia, lee metadatos limitados
  code_store->>code_store: ReadVerifiedAsync(metadata: MiApp.Models.Models.Email.RaEmailOutboxAdjunto, ct: System.Threading.CancellationToken): System.Threading.Tasks.Task<MiApp.Services.Service.Email.Attachments.EmailAttachmentContent>
  Note over code_store: [CONCEPT] Tamaño y SHA256 deben coincidir, no analiza de nuevo con ClamD
  code_store-->>external_productor: [CONCEPT] PreparedEmailAttachment o error de acceso/integridad
```

## Trazabilidad

| Repositorio | Ruta relativa | Símbolo CODE | Firma exacta |
|---|---|---|---|
| MiApp.Services | Service/Email/Attachments/FileEmailAttachmentStore.cs | MiApp.Services.Service.Email.Attachments.FileEmailAttachmentStore | PrepareAsync(request: MiApp.Services.Service.Email.Attachments.EmailAttachmentSourceRequest, context: MiApp.Services.Service.Email.Attachments.EmailAttachmentContext, ct: System.Threading.CancellationToken): System.Threading.Tasks.Task<string> |
| MiApp.Services | Service/Email/Attachments/EmailAttachmentContracts.cs | MiApp.Services.Service.Email.Attachments.IEmailAttachmentSource | OpenAuthorizedAsync(request: MiApp.Services.Service.Email.Attachments.EmailAttachmentSourceRequest, context: MiApp.Services.Service.Email.Attachments.EmailAttachmentContext, ct: System.Threading.CancellationToken): System.Threading.Tasks.Task<System.IO.Stream> |
| MiApp.Services | Service/Email/Attachments/EmailAttachmentContracts.cs | MiApp.Services.Service.Email.Attachments.IEmailAttachmentScanner | IsSafeAsync(content: System.IO.Stream, contentType: string, ct: System.Threading.CancellationToken): System.Threading.Tasks.Task<bool> |
| MiApp.Services | Service/Email/Attachments/FileEmailAttachmentStore.cs | MiApp.Services.Service.Email.Attachments.FileEmailAttachmentStore | DescribeAsync(reference: string, context: MiApp.Services.Service.Email.Attachments.EmailAttachmentContext, ct: System.Threading.CancellationToken): System.Threading.Tasks.Task<MiApp.Services.Service.Email.Attachments.PreparedEmailAttachment> |
| MiApp.Services | Service/Email/Attachments/FileEmailAttachmentStore.cs | MiApp.Services.Service.Email.Attachments.FileEmailAttachmentStore | ReadVerifiedAsync(metadata: MiApp.Models.Models.Email.RaEmailOutboxAdjunto, ct: System.Threading.CancellationToken): System.Threading.Tasks.Task<MiApp.Services.Service.Email.Attachments.EmailAttachmentContent> |
| MiApp.Services | Service/Email/Attachments/FileEmailAttachmentStore.cs | MiApp.Services.Service.Email.Attachments.FileEmailAttachmentStore | MiApp.Services.Service.Email.Attachments.FileEmailAttachmentStore |
| MiApp.Services | Service/Email/Attachments/EmailAttachmentContracts.cs | MiApp.Services.Service.Email.Attachments.IEmailAttachmentSource | MiApp.Services.Service.Email.Attachments.IEmailAttachmentSource |
| MiApp.Services | Service/Email/Attachments/EmailAttachmentContracts.cs | MiApp.Services.Service.Email.Attachments.IEmailAttachmentScanner | MiApp.Services.Service.Email.Attachments.IEmailAttachmentScanner |
