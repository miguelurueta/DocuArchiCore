# Resolucion de proveedor y mensaje ACS

Convencion y limites: [alcance](../09-Alcance-y-Casos-De-Uso.md). Las flechas conceptuales describen decisiones; las llamadas de codigo usan firmas compiladas.

```mermaid
sequenceDiagram
    participant code_ProcesadorMensajeCorreo as ProcesadorMensajeCorreo [code]
    participant code_EmailProviderResolver as EmailProviderResolver [code]
    participant code_AzureCommunicationServicesEmailProvider as AzureCommunicationServicesEmailProvider [code]
    participant code_EmailAcsOptions as EmailAcsOptions [code]
    participant code_CertimailEmailProvider as CertimailEmailProvider [code]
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
    code_AzureCommunicationServicesEmailProvider->>code_AzureCommunicationServicesEmailProvider: IsAddress(value: string?, maximumLength: int): bool
    Note over code_AzureCommunicationServicesEmailProvider: [concept] FromEmail persistido requerido, control chars rechazados antes de Trim, sin fallback SenderAddress
    code_AzureCommunicationServicesEmailProvider->>code_AzureCommunicationServicesEmailProvider: TryParseRecipients(json: string?, out addresses: List<EmailAddress>): bool
    Note over code_AzureCommunicationServicesEmailProvider: [concept] To/Cc/Bcc arrays de strings u objetos Email/email, invalido rechaza todo, To vacio rechaza
    alt remitente o destinatarios invalidos
    Note over code_AzureCommunicationServicesEmailProvider: [concept] EMAIL_PROVIDER_SENDER_INVALID o EMAIL_PROVIDER_RECIPIENTS_INVALID o EMAIL_RECIPIENTS_EMPTY
    else contenido valido
    opt No hay cliente inyectado
    code_AzureCommunicationServicesEmailProvider->>code_AzureCommunicationServicesEmailProvider: CreateClient(options: EmailAcsOptions): EmailClient
    end
    code_AzureCommunicationServicesEmailProvider->>external_ACS: [external] SendAsync con WaitUntil.Started, EmailMessage y CancellationToken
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
| MiApp.Services | [Service/Email/Queue/ProcesadorMensajeCorreo.cs](https://github.com/miguelurueta/MiApp.Services/blob/9c8dbc2dc007d7546fda92a4cde7e3aadcb9fe7a/Service/Email/Queue/ProcesadorMensajeCorreo.cs) | `MiApp.Services.Service.Email.Queue.ProcesadorMensajeCorreo` |
| MiApp.Services | [Service/Email/CertimailEmailProvider.cs](https://github.com/miguelurueta/MiApp.Services/blob/9c8dbc2dc007d7546fda92a4cde7e3aadcb9fe7a/Service/Email/CertimailEmailProvider.cs) | `MiApp.Services.Service.Email.EmailProviderResolver` |
| MiApp.Services | [Service/Email/AzureCommunicationServicesEmailProvider.cs](https://github.com/miguelurueta/MiApp.Services/blob/9c8dbc2dc007d7546fda92a4cde7e3aadcb9fe7a/Service/Email/AzureCommunicationServicesEmailProvider.cs) | `MiApp.Services.Service.Email.AzureCommunicationServicesEmailProvider` |
| MiApp.Services | [Service/Email/AzureCommunicationServicesEmailProvider.cs](https://github.com/miguelurueta/MiApp.Services/blob/9c8dbc2dc007d7546fda92a4cde7e3aadcb9fe7a/Service/Email/AzureCommunicationServicesEmailProvider.cs) | `MiApp.Services.Service.Email.EmailAcsOptions` |
| MiApp.Services | [Service/Email/CertimailEmailProvider.cs](https://github.com/miguelurueta/MiApp.Services/blob/9c8dbc2dc007d7546fda92a4cde7e3aadcb9fe7a/Service/Email/CertimailEmailProvider.cs) | `MiApp.Services.Service.Email.CertimailEmailProvider` |

## Firmas participantes

| Propietario | Archivo | Firma exacta |
|---|---|---|
| `MiApp.Services.Service.Email.EmailProviderResolver` | MiApp.Services/`Service/Email/CertimailEmailProvider.cs` | `Resolve(providerCode: string): IEmailProvider` |
| `MiApp.Services.Service.Email.AzureCommunicationServicesEmailProvider` | MiApp.Services/`Service/Email/AzureCommunicationServicesEmailProvider.cs` | `SendAsync(outbox: RaEmailOutbox, ct: CancellationToken): Task<EmailProviderResult>` |
| `MiApp.Services.Service.Email.EmailAcsOptions` | MiApp.Services/`Service/Email/AzureCommunicationServicesEmailProvider.cs` | `IsValid(): bool` |
| `MiApp.Services.Service.Email.AzureCommunicationServicesEmailProvider` | MiApp.Services/`Service/Email/AzureCommunicationServicesEmailProvider.cs` | `IsAddress(value: string?, maximumLength: int): bool` |
| `MiApp.Services.Service.Email.AzureCommunicationServicesEmailProvider` | MiApp.Services/`Service/Email/AzureCommunicationServicesEmailProvider.cs` | `TryParseRecipients(json: string?, out addresses: List<EmailAddress>): bool` |
| `MiApp.Services.Service.Email.AzureCommunicationServicesEmailProvider` | MiApp.Services/`Service/Email/AzureCommunicationServicesEmailProvider.cs` | `CreateClient(options: EmailAcsOptions): EmailClient` |
| `MiApp.Services.Service.Email.CertimailEmailProvider` | MiApp.Services/`Service/Email/CertimailEmailProvider.cs` | `SendAsync(outbox: RaEmailOutbox, ct: CancellationToken): Task<EmailProviderResult>` |
