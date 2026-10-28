# Consumo real, persistencia y settlement

Convencion y limites: [alcance](../09-Alcance-y-Casos-De-Uso.md). Las flechas conceptuales describen decisiones; las llamadas de codigo usan firmas compiladas.

```mermaid
sequenceDiagram
    participant external_Broker as Azure Service Bus SDK y broker [external]
    participant code_AzureServiceBusEmailConsumer as AzureServiceBusEmailConsumer [code]
    participant code_ProcesadorMensajeCorreo as ProcesadorMensajeCorreo [code]
    participant code_IRepositorioCorreo as IRepositorioCorreo [code]
    participant code_IEmailProviderResolver as IEmailProviderResolver [code]
    participant code_IEmailProvider as IEmailProvider [code]
    external_Broker->>code_AzureServiceBusEmailConsumer: ProcessMessageAsync(args: ProcessMessageEventArgs): Task
    alt JSON invalido o IDs sobre y payload diferentes
    Note over code_AzureServiceBusEmailConsumer: [concept] invalid_payload autoriza DLQ
    else sobre valido
    code_AzureServiceBusEmailConsumer->>code_ProcesadorMensajeCorreo: ProcesarAsync(mensaje: EmailQueueMessageV1, entrega: int, alias: string, ct: CancellationToken): Task<ResultadoMensajeCorreo>
    Note over code_ProcesadorMensajeCorreo: [concept] El consumidor depende de IProcesadorMensajeCorreo, DI resuelve esta implementacion
    Note over code_ProcesadorMensajeCorreo: [concept] Id en rango INT y referencias requeridas, invalido autoriza DLQ
    code_ProcesadorMensajeCorreo->>code_IRepositorioCorreo: ObtenerOutboxPorIdAsync(idEmailOutbox: int, defaultDbAlias: string, cancellationToken: CancellationToken = default): Task<AppResponses<RaEmailOutbox?>>
    alt no hay fila o falla repositorio
    Note over code_ProcesadorMensajeCorreo: [concept] outbox_not_found sin ACK ni DLQ
    else identidad o proveedor no coincide
    Note over code_ProcesadorMensajeCorreo: [concept] outbox_envelope_mismatch autoriza DLQ
    else ENVIADO
    Note over code_ProcesadorMensajeCorreo: [concept] already_sent autoriza ACK sin invocar proveedor
    else ENVIO_INCIERTO o FALLIDO u otro estado no enviable
    Note over code_ProcesadorMensajeCorreo: [concept] manual_review_required o outbox_state_not_sendable autoriza DLQ
    else ENVIANDO
    Note over code_ProcesadorMensajeCorreo: [concept] outbox_in_flight abandona sin enviar
    else EN_COLA o PUBLICADO o REINTENTO o PUBLICANDO
    code_ProcesadorMensajeCorreo->>code_IRepositorioCorreo: ActualizarEstadoOutboxCondicionalAsync(entity: RaEmailOutbox, estadoEsperado: string, intentoEsperado: int, defaultDbAlias: string, cancellationToken: CancellationToken = default): Task<AppResponses<bool>>
    alt reserva perdida o update fallido
    Note over code_ProcesadorMensajeCorreo: [concept] outbox_claim_lost sin envio
    else reserva ENVIANDO con intento incrementado
    code_ProcesadorMensajeCorreo->>code_IEmailProviderResolver: Resolve(providerCode: string): IEmailProvider
    code_ProcesadorMensajeCorreo->>code_IEmailProvider: SendAsync(outbox: RaEmailOutbox, ct: CancellationToken): Task<EmailProviderResult>
    alt proveedor acepta
    code_ProcesadorMensajeCorreo->>code_IRepositorioCorreo: ActualizarEstadoOutboxCondicionalAsync(entity: RaEmailOutbox, estadoEsperado: string, intentoEsperado: int, defaultDbAlias: string, cancellationToken: CancellationToken = default): Task<AppResponses<bool>>
    Note over code_ProcesadorMensajeCorreo: [concept] Persistir ENVIADO habilita ACK, fallo intenta ENVIO_INCIERTO sin ACK
    else proveedor rechaza
    code_ProcesadorMensajeCorreo->>code_IRepositorioCorreo: ActualizarEstadoOutboxCondicionalAsync(entity: RaEmailOutbox, estadoEsperado: string, intentoEsperado: int, defaultDbAlias: string, cancellationToken: CancellationToken = default): Task<AppResponses<bool>>
    Note over code_ProcesadorMensajeCorreo: [concept] DeliveryCount mayor o igual MaxRetries: FALLIDO y DLQ solo si update confirmado, antes REINTENTO
    else excepcion no cancelacion
    code_ProcesadorMensajeCorreo->>code_IRepositorioCorreo: ActualizarEstadoOutboxCondicionalAsync(entity: RaEmailOutbox, estadoEsperado: string, intentoEsperado: int, defaultDbAlias: string, cancellationToken: CancellationToken = default): Task<AppResponses<bool>>
    Note over code_ProcesadorMensajeCorreo: [concept] ENVIO_INCIERTO, DLQ solo si update confirmado
    end
    end
    end
    end
    alt Resultado Confirmar
    code_AzureServiceBusEmailConsumer->>external_Broker: [external] CompleteMessageAsync sobre el lock recibido
    else Resultado EnviarDlq
    code_AzureServiceBusEmailConsumer->>external_Broker: [external] DeadLetterMessageAsync con Codigo
    else ninguno
    code_AzureServiceBusEmailConsumer->>external_Broker: [external] Task.Delay RetryDelaySeconds y AbandonMessageAsync
    end
    Note over code_AzureServiceBusEmailConsumer: [concept] Cancelacion se propaga, excepcion de procesamiento da consumer_failed, settlement fuera del catch
```

## Trazabilidad

| Repositorio | Ruta relativa | Simbolo |
|---|---|---|
| MiApp.Services | [Service/Email/Queue/AzureServiceBusEmailConsumer.cs](https://github.com/miguelurueta/MiApp.Services/blob/9c8dbc2dc007d7546fda92a4cde7e3aadcb9fe7a/Service/Email/Queue/AzureServiceBusEmailConsumer.cs) | `MiApp.Services.Service.Email.Queue.AzureServiceBusEmailConsumer` |
| MiApp.Services | [Service/Email/Queue/ProcesadorMensajeCorreo.cs](https://github.com/miguelurueta/MiApp.Services/blob/9c8dbc2dc007d7546fda92a4cde7e3aadcb9fe7a/Service/Email/Queue/ProcesadorMensajeCorreo.cs) | `MiApp.Services.Service.Email.Queue.ProcesadorMensajeCorreo` |
| MiApp.Repository | [Repositorio/Email/IRepositorioCorreo.cs](https://github.com/miguelurueta/MiApp.Repository/blob/fc6accf44d350b892ffd00cd7f3728ba3b6bc3a9/Repositorio/Email/IRepositorioCorreo.cs) | `MiApp.Repository.Repositorio.Email.IRepositorioCorreo` |
| MiApp.Services | [Service/Email/IEmailProvider.cs](https://github.com/miguelurueta/MiApp.Services/blob/9c8dbc2dc007d7546fda92a4cde7e3aadcb9fe7a/Service/Email/IEmailProvider.cs) | `MiApp.Services.Service.Email.IEmailProviderResolver` |
| MiApp.Services | [Service/Email/IEmailProvider.cs](https://github.com/miguelurueta/MiApp.Services/blob/9c8dbc2dc007d7546fda92a4cde7e3aadcb9fe7a/Service/Email/IEmailProvider.cs) | `MiApp.Services.Service.Email.IEmailProvider` |

## Firmas participantes

| Propietario | Archivo | Firma exacta |
|---|---|---|
| `MiApp.Services.Service.Email.Queue.AzureServiceBusEmailConsumer` | MiApp.Services/`Service/Email/Queue/AzureServiceBusEmailConsumer.cs` | `ProcessMessageAsync(args: ProcessMessageEventArgs): Task` |
| `MiApp.Services.Service.Email.Queue.ProcesadorMensajeCorreo` | MiApp.Services/`Service/Email/Queue/ProcesadorMensajeCorreo.cs` | `ProcesarAsync(mensaje: EmailQueueMessageV1, entrega: int, alias: string, ct: CancellationToken): Task<ResultadoMensajeCorreo>` |
| `MiApp.Repository.Repositorio.Email.IRepositorioCorreo` | MiApp.Repository/`Repositorio/Email/IRepositorioCorreo.cs` | `ObtenerOutboxPorIdAsync(idEmailOutbox: int, defaultDbAlias: string, cancellationToken: CancellationToken = default): Task<AppResponses<RaEmailOutbox?>>` |
| `MiApp.Repository.Repositorio.Email.IRepositorioCorreo` | MiApp.Repository/`Repositorio/Email/IRepositorioCorreo.cs` | `ActualizarEstadoOutboxCondicionalAsync(entity: RaEmailOutbox, estadoEsperado: string, intentoEsperado: int, defaultDbAlias: string, cancellationToken: CancellationToken = default): Task<AppResponses<bool>>` |
| `MiApp.Services.Service.Email.IEmailProviderResolver` | MiApp.Services/`Service/Email/IEmailProvider.cs` | `Resolve(providerCode: string): IEmailProvider` |
| `MiApp.Services.Service.Email.IEmailProvider` | MiApp.Services/`Service/Email/IEmailProvider.cs` | `SendAsync(outbox: RaEmailOutbox, ct: CancellationToken): Task<EmailProviderResult>` |

Se representa la implementacion resuelta por DI para la unica llamada a IProcesadorMensajeCorreo.ProcesarAsync. El handler usa `DeliveryCount` del broker para comparar `MaxRetries` (predeterminado de comparacion 1 si null); no representa un contador propio de reintentos separado. Un error de settlement se propaga y no provoca un segundo settlement dentro del catch.
