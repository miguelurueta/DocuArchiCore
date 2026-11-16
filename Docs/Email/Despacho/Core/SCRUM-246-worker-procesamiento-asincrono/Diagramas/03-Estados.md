# Estados de envío; aceptación no equivale a entrega

```mermaid
flowchart TD
  Ready["EN_COLA / PUBLICADO / PUBLICANDO / REINTENTO CONCEPT"] --> Budget{"Presupuesto disponible CONCEPT"}
  Budget -->|no| Failed["FALLIDO durable CONCEPT"]
  Budget -->|si CAS ganado| Sending["ENVIANDO CONCEPT"]
  Sending -->|aceptacion y persistencia| Sent["ENVIADO CONCEPT"]
  Sending -->|rechazo transitorio y presupuesto| Retry["REINTENTO durable CONCEPT"]
  Retry --> Budget
  Sending -->|rechazo definitivo| Failed
  Sending -->|excepcion o recuperacion vencida| Unknown["ENVIO_INCIERTO CONCEPT"]
  Unknown --> Review["Conciliacion sin reenvio automatico CONCEPT"]
  Sending -->|cancelacion o DB no disponible| Quarantine["ENVIANDO para recuperacion CONCEPT"]
```

CODE identifica símbolos reales; EXTERNAL identifica cliente/broker/proveedor remoto; CONCEPT identifica una decisión, no un método ficticio.

| Repositorio | Archivo | Propietario CODE | Firma |
|---|---|---|---|
| MiApp.Services | Service/Email/Queue/ProcesadorMensajeCorreo.cs | MiApp.Services.Service.Email.Queue.ProcesadorMensajeCorreo | ProcesarAsync(mensaje: EmailQueueMessageV1, entrega: int, alias: string, ct: CancellationToken): Task<ResultadoMensajeCorreo> |
| MiApp.Services | Service/Email/Queue/EmailOutboxRecoveryService.cs | MiApp.Services.Service.Email.Queue.EmailOutboxRecoveryService | RecuperarAsync(defaultDbAlias: string, ct: CancellationToken): Task<int> |
