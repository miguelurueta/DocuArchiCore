# Resolucion de proveedor y mensaje ACS

Convencion y limites: [alcance](../09-Alcance-y-Casos-De-Uso.md). Las flechas conceptuales describen decisiones; las llamadas de codigo usan firmas compiladas.

```mermaid
sequenceDiagram
    participant code_ProcesadorMensajeCorreo as ProcesadorMensajeCorreo [code]
    participant code_EmailProviderResolver as EmailProviderResolver [code]
    participant code_AzureCommunicationServicesEmailProvider as AzureCommunicationServicesEmailProvider [code]
    participant code_EmailAcsOptions as EmailAcsOptions [code]
    participant code_CertimailEmailProvider as CertimailEmailProvider [code]
    participant code_AzureCommunicationEmailMapper as AzureCommunicationEmailMapper [code]
    participant external_ACS as Azure Communication Services SDK [external]
    code_ProcesadorMensajeCorreo->>code_EmailProviderResolver: Resolve(providerCode: string): IEmailProvider
    alt codigo no registrado
    Note over code_EmailProviderResolver: [concept] InvalidOperationException tratada por procesador como resultado desconocido
    else AZURE_ACS
    code_ProcesadorMensajeCorreo->>code_AzureCommunicationServicesEmailProvider: SendAsync(outbox: RaEmailOutbox, ct: CancellationToken): Task<EmailProviderResult>
    code_AzureCommunicationServicesEmailProvider->>code_EmailAcsOptions: IsValid(): bool
    alt faltan credenciales
    Note over code_AzureCommunicationServicesEmailProvider: [concept] EMAIL_PROVIDER_CONFIGURATION_MISSING sin SDK
    else configurado
    code_AzureCommunicationServicesEmailProvider->>code_AzureCommunicationServicesEmailProvider: EnviarCorreoPreparadoAsync(outbox: RaEmailOutbox, attachments: IReadOnlyList<EmailAttachmentContent>, ct: CancellationToken): Task<EmailProviderResult>
    code_AzureCommunicationServicesEmailProvider->>code_EmailAcsOptions: ValidarLimitesLocales(): bool
    code_AzureCommunicationServicesEmailProvider->>code_AzureCommunicationEmailMapper: IntentarPrepararMensaje(outbox: RaEmailOutbox, attachments: IReadOnlyList<EmailAttachmentContent>, options: EmailAcsOptions, out message: EmailMessage, out errorCode: string): bool
    Note over code_AzureCommunicationEmailMapper: [concept] NORMAL/AZURE_ACS sin certificado, traza y remitente persistidos, JSON To/Cc/Bcc y cuerpos validos
    alt mapa o limites invalidos
    Note over code_AzureCommunicationServicesEmailProvider: [concept] rechazo local permanente antes del SDK
    else mensaje preparado
    opt No hay cliente inyectado
    code_AzureCommunicationServicesEmailProvider->>code_AzureCommunicationServicesEmailProvider: CrearClienteSinReintentos(options: EmailAcsOptions): EmailClient
    end
    Note over code_AzureCommunicationServicesEmailProvider: [concept] MaxRetries cero al crear cliente y timeout vinculado al llamador
    code_AzureCommunicationServicesEmailProvider->>external_ACS: [external] SendAsync con WaitUntil.Started, EmailMessage y token vinculado
    Note over code_AzureCommunicationServicesEmailProvider: [concept] excepcion remota o Id invalido se propaga y conserva incertidumbre
    external_ACS-->>code_AzureCommunicationServicesEmailProvider: [external] EmailSendOperation.Id, aceptacion no equivale a entrega
    code_AzureCommunicationServicesEmailProvider-->>code_ProcesadorMensajeCorreo: [concept] EmailProviderResult con Success y ProviderMessageId
    end
    end
    else CERTIMAIL
    code_ProcesadorMensajeCorreo->>code_CertimailEmailProvider: SendAsync(outbox: RaEmailOutbox, ct: CancellationToken): Task<EmailProviderResult>
    code_CertimailEmailProvider-->>code_ProcesadorMensajeCorreo: [concept] Success false y CERTIMAIL_INTEGRATION_BLOCKED sin llamada externa
    end
```

## Trazabilidad

| Repositorio | Ruta relativa | Simbolo |
|---|---|---|
| MiApp.Services | [Service/Email/Queue/ProcesadorMensajeCorreo.cs](../../../../../../../MiApp.Services/Service/Email/Queue/ProcesadorMensajeCorreo.cs) | `MiApp.Services.Service.Email.Queue.ProcesadorMensajeCorreo` |
| MiApp.Services | [Service/Email/CertimailEmailProvider.cs](../../../../../../../MiApp.Services/Service/Email/CertimailEmailProvider.cs) | `MiApp.Services.Service.Email.EmailProviderResolver` |
| MiApp.Services | [Service/Email/AzureCommunicationServicesEmailProvider.cs](../../../../../../../MiApp.Services/Service/Email/AzureCommunicationServicesEmailProvider.cs) | `MiApp.Services.Service.Email.AzureCommunicationServicesEmailProvider` |
| MiApp.Services | [Service/Email/AzureCommunicationServicesEmailProvider.cs](../../../../../../../MiApp.Services/Service/Email/AzureCommunicationServicesEmailProvider.cs) | `MiApp.Services.Service.Email.EmailAcsOptions` |
| MiApp.Services | [Service/Email/CertimailEmailProvider.cs](../../../../../../../MiApp.Services/Service/Email/CertimailEmailProvider.cs) | `MiApp.Services.Service.Email.CertimailEmailProvider` |

## Firmas participantes

| Propietario | Archivo | Firma exacta |
|---|---|---|
| `MiApp.Services.Service.Email.EmailProviderResolver` | MiApp.Services/`Service/Email/CertimailEmailProvider.cs` | `Resolve(providerCode: string): IEmailProvider` |
| `MiApp.Services.Service.Email.AzureCommunicationServicesEmailProvider` | MiApp.Services/`Service/Email/AzureCommunicationServicesEmailProvider.cs` | `SendAsync(outbox: RaEmailOutbox, ct: CancellationToken): Task<EmailProviderResult>` |
| `MiApp.Services.Service.Email.EmailAcsOptions` | MiApp.Services/`Service/Email/AzureCommunicationServicesEmailProvider.cs` | `IsValid(): bool` |
| `MiApp.Services.Service.Email.CertimailEmailProvider` | MiApp.Services/`Service/Email/CertimailEmailProvider.cs` | `SendAsync(outbox: RaEmailOutbox, ct: CancellationToken): Task<EmailProviderResult>` |
| `MiApp.Services.Service.Email.EmailAcsOptions` | MiApp.Services/`Service/Email/AzureCommunicationServicesEmailProvider.cs` | `ValidarLimitesLocales(): bool` |
| `MiApp.Services.Service.Email.AzureCommunicationServicesEmailProvider` | MiApp.Services/`Service/Email/AzureCommunicationServicesEmailProvider.cs` | `EnviarCorreoPreparadoAsync(outbox: RaEmailOutbox, attachments: IReadOnlyList<EmailAttachmentContent>, ct: CancellationToken): Task<EmailProviderResult>` |
| `MiApp.Services.Service.Email.Providers.Azure.AzureCommunicationEmailMapper` | MiApp.Services/`Service/Email/Providers/Azure/AzureCommunicationEmailMapper.cs` | `IntentarPrepararMensaje(outbox: RaEmailOutbox, attachments: IReadOnlyList<EmailAttachmentContent>, options: EmailAcsOptions, out message: EmailMessage, out errorCode: string): bool` |
| `MiApp.Services.Service.Email.AzureCommunicationServicesEmailProvider` | MiApp.Services/`Service/Email/AzureCommunicationServicesEmailProvider.cs` | `CrearClienteSinReintentos(options: EmailAcsOptions): EmailClient` |

Actualizado con autorizacion del usuario en SCRUM-247. Detalle y limites: [SCRUM-247](../../SCRUM-247-proveedor-azure-acs/00-Alcance.md). Los nueve diagramas de SCRUM-246 permanecen intactos.
