# Estados persistidos del Outbox

No confundir con EstadoEnvio de la respuesta HTTP, que conserva ENVIANDO al publicar. ENVIADO significa aceptación inicial, no entrega. FALLIDO y ENVIO_INCIERTO requieren revisión; no se dibuja una conciliación automática inexistente. La cancelación de OTP históricos fue una operación auditada, no un nuevo estado CANCELADO.

Convención: `[CODE]` símbolo resuelto contra código; `[EXTERNAL]` actor/sistema externo; `[CONCEPT]` estado o regla, nunca método inventado. Las llamadas CODE incluyen tipos totalmente cualificados. Flechas discontinuas son resultados.

```mermaid
stateDiagram-v2
  state "[CONCEPT] EN_COLA" as concept_EN_COLA
  state "[CONCEPT] PUBLICADO" as concept_PUBLICADO
  state "[CONCEPT] PUBLICANDO" as concept_PUBLICANDO
  state "[CONCEPT] ENVIANDO" as concept_ENVIANDO
  state "[CONCEPT] REINTENTO" as concept_REINTENTO
  state "[CONCEPT] ENVIADO" as concept_ENVIADO
  state "[CONCEPT] FALLIDO" as concept_FALLIDO
  state "[CONCEPT] ENVIO_INCIERTO" as concept_ENVIO_INCIERTO
  [*] --> concept_EN_COLA
  concept_EN_COLA --> concept_PUBLICADO: Publicación y CAS confirmados
  concept_EN_COLA --> concept_ENVIANDO: Consumidor adquiere CAS
  concept_PUBLICADO --> concept_ENVIANDO: Consumidor adquiere CAS
  concept_REINTENTO --> concept_ENVIANDO: Presupuesto disponible y CAS
  concept_PUBLICANDO --> concept_ENVIANDO: Entrega antes del CAS de publicación
  concept_EN_COLA --> concept_PUBLICANDO: Recuperación de fila vencida
  concept_REINTENTO --> concept_PUBLICANDO: Recuperación con presupuesto
  concept_PUBLICANDO --> concept_PUBLICANDO: Nueva reserva si vencida
  concept_PUBLICANDO --> concept_PUBLICADO: Republicación y CAS
  concept_PUBLICANDO --> concept_REINTENTO: Error al republicar
  concept_ENVIANDO --> concept_ENVIADO: ACS acepta y CAS persiste
  concept_ENVIANDO --> concept_REINTENTO: Rechazo o preparación transitoria
  concept_ENVIANDO --> concept_FALLIDO: Rechazo permanente o agotamiento
  concept_ENVIANDO --> concept_ENVIO_INCIERTO: Excepción, persistencia incierta o recuperación de envío vencido
  concept_REINTENTO --> concept_FALLIDO: Presupuesto agotado
  concept_EN_COLA --> concept_FALLIDO: Presupuesto agotado
  concept_PUBLICADO --> concept_FALLIDO: Presupuesto agotado
  concept_PUBLICANDO --> concept_FALLIDO: Presupuesto agotado
  concept_ENVIADO --> [*]
  concept_FALLIDO --> [*]
  concept_ENVIO_INCIERTO --> [*]
```

## Trazabilidad

| Repositorio | Ruta relativa | Símbolo CODE | Firma exacta |
|---|---|---|---|
| MiApp.Services | Service/Email/Queue/ProcesadorMensajeCorreo.cs | MiApp.Services.Service.Email.Queue.ProcesadorMensajeCorreo | ProcesarAsync(mensaje: MiApp.DTOs.DTOs.Email.Queue.EmailQueueMessageV1, entrega: int, alias: string, ct: System.Threading.CancellationToken): System.Threading.Tasks.Task<MiApp.Services.Service.Email.Queue.ResultadoMensajeCorreo> |
| MiApp.Services | Service/Email/Queue/EmailOutboxRecoveryService.cs | MiApp.Services.Service.Email.Queue.EmailOutboxRecoveryService | RecuperarAsync(defaultDbAlias: string, ct: System.Threading.CancellationToken): System.Threading.Tasks.Task<int> |
| MiApp.Services | Service/Email/Queue/ProcesadorMensajeCorreo.cs | MiApp.Services.Service.Email.Queue.ProcesadorMensajeCorreo | ProcesarAsync(mensaje: EmailQueueMessageV1, entrega: int, alias: string, ct: CancellationToken): Task<ResultadoMensajeCorreo> |
| MiApp.Services | Service/Email/Queue/EmailOutboxRecoveryService.cs | MiApp.Services.Service.Email.Queue.EmailOutboxRecoveryService | RecuperarAsync(defaultDbAlias: string, ct: CancellationToken): Task<int> |
