# Secuencia

```mermaid
sequenceDiagram
participant external_worker as Worker existente [external]
participant code_provider as AzureCommunicationServicesEmailProvider [code]
participant code_mapper as AzureCommunicationEmailMapper [code]
participant external_azure as SDK ACS 1.1.0 y Azure [external]
external_worker->>code_provider: SendWithAttachmentsAsync(outbox: MiApp.Models.Models.Email.RaEmailOutbox, attachments: System.Collections.Generic.IReadOnlyList<MiApp.Services.Service.Email.Attachments.EmailAttachmentContent>, ct: System.Threading.CancellationToken): System.Threading.Tasks.Task<MiApp.Services.Service.Email.EmailProviderResult>
alt conteo cero/distinto o nombre inseguro
code_provider-->>external_worker: EMAIL_ATTACHMENT_INVALID permanente [concept]
else adjuntos validos
code_provider->>code_provider: EnviarCorreoPreparadoAsync(outbox: MiApp.Models.Models.Email.RaEmailOutbox, attachments: System.Collections.Generic.IReadOnlyList<MiApp.Services.Service.Email.Attachments.EmailAttachmentContent>, ct: System.Threading.CancellationToken): System.Threading.Tasks.Task<MiApp.Services.Service.Email.EmailProviderResult>
alt credenciales ausentes o limites invalidos
code_provider-->>external_worker: rechazo local permanente [concept]
else opciones presentes y limites validos
code_provider->>code_mapper: IntentarPrepararMensaje(outbox: MiApp.Models.Models.Email.RaEmailOutbox, attachments: System.Collections.Generic.IReadOnlyList<MiApp.Services.Service.Email.Attachments.EmailAttachmentContent>, options: MiApp.Services.Service.Email.EmailAcsOptions, out message: Azure.Communication.Email.EmailMessage?, out errorCode: string?): bool
alt mapa rechazado
code_mapper-->>code_provider: false y codigo controlado [concept]
else mensaje preparado
code_provider->>code_provider: CrearClienteSinReintentos(options: MiApp.Services.Service.Email.EmailAcsOptions): Azure.Communication.Email.EmailClient
code_provider->>external_azure: EmailClient.SendAsync WaitUntil.Started, token vinculado [external]
alt operacion con Id valido
external_azure-->>code_provider: aceptacion sin confirmacion de entrega [external]
code_provider-->>external_worker: EmailProviderResult Success true [concept]
else timeout, cancelacion, error remoto o Id invalido
code_provider-->>external_worker: misma excepcion, Worker conserva incertidumbre [concept]
end
end
end
end
```

Trazabilidad: nodos y firmas en `../diagram-contract.json`; rutas en el inventario.
