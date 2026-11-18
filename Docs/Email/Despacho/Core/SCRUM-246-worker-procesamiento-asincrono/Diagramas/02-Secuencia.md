# Secuencia y frontera HTTP/asíncrona

```mermaid
sequenceDiagram
  participant client as Cliente EXTERNAL
  participant dispatch as ServicioDespachoCorreo CODE
  participant broker as Azure Service Bus EXTERNAL
  participant consumer as AzureServiceBusEmailConsumer CODE
  participant worker as ProcesadorMensajeCorreo CODE
  participant repo as IRepositorioCorreo CODE
  participant store as IEmailAttachmentStore CODE
  participant provider as IEmailProvider CODE
  client->>dispatch: Solicitud existente [EXTERNAL]
  Note over client,dispatch: Alias autenticado DA o WF autorizado con empresa original [CONCEPT]
  dispatch->>repo: Catalogos y remitente en destino DA [CONCEPT]
  opt Referencias de adjuntos
    dispatch->>store: Autorizar con alias origen, empresa y usuario originales [CONCEPT]
  end
  dispatch->>repo: Persistir Outbox y adjuntos atomicamente en DA [CONCEPT]
  dispatch->>broker: Publicacion durable [EXTERNAL]
  dispatch-->>client: Respuesta HTTP de encolado [EXTERNAL]
  broker->>consumer: Sobre y lock [EXTERNAL]
  consumer->>worker: ProcesarAsync(mensaje: EmailQueueMessageV1, entrega: int, alias: string, ct: CancellationToken): Task<ResultadoMensajeCorreo>
  worker->>repo: Leer Outbox y adquirir CAS [CONCEPT]
  opt Manifiesto de adjuntos persistido
    worker->>store: Verificar todos los archivos [CONCEPT]
  end
  worker->>provider: SendAsync(outbox: RaEmailOutbox, ct: CancellationToken): Task<EmailProviderResult>
  provider-->>worker: Aceptacion o rechazo confirmado [CONCEPT]
  worker->>repo: Persistir resultado condicional [CONCEPT]
  worker-->>consumer: Decision segura de settlement [CONCEPT]
  consumer->>broker: Un solo Complete, Abandon o DeadLetter [EXTERNAL]
```

CODE identifica símbolos reales; EXTERNAL identifica cliente/broker/proveedor remoto; CONCEPT identifica una decisión, no un método ficticio.

| Repositorio | Archivo | Propietario CODE | Firma |
|---|---|---|---|
| MiApp.Services | Service/Email/Queue/ProcesadorMensajeCorreo.cs | MiApp.Services.Service.Email.Queue.ProcesadorMensajeCorreo | ProcesarAsync(mensaje: EmailQueueMessageV1, entrega: int, alias: string, ct: CancellationToken): Task<ResultadoMensajeCorreo> |
| MiApp.Services | Service/Email/IEmailProvider.cs | MiApp.Services.Service.Email.IEmailProvider | SendAsync(outbox: RaEmailOutbox, ct: CancellationToken): Task<EmailProviderResult> |
