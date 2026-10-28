# Recuperacion por vencimiento y cuarentena

Convencion y limites: [alcance](../09-Alcance-y-Casos-De-Uso.md). Las flechas conceptuales describen decisiones; las llamadas de codigo usan firmas compiladas.

```mermaid
sequenceDiagram
    participant external_Host as Host .NET [external]
    participant code_EmailOutboxRecoveryWorker as EmailOutboxRecoveryWorker [code]
    participant code_EmailOutboxRecoveryService as EmailOutboxRecoveryService [code]
    participant code_IRepositorioCorreo as IRepositorioCorreo [code]
    participant code_IServicioColaCorreo as IServicioColaCorreo [code]
    external_Host->>code_EmailOutboxRecoveryWorker: ExecuteAsync(ct: CancellationToken): Task
    loop Hasta cancelacion, scope por ciclo
    code_EmailOutboxRecoveryWorker->>code_EmailOutboxRecoveryService: RecuperarAsync(defaultDbAlias: string, ct: CancellationToken): Task<int>
    Note over code_EmailOutboxRecoveryService: [concept] CancellationToken, alias configurado y RecoveryStaleAfterSeconds minimo 60
    code_EmailOutboxRecoveryService->>code_IRepositorioCorreo: ObtenerOutboxPendientePublicacionAsync(pageSize: int, defaultDbAlias: string, cancellationToken: CancellationToken = default): Task<AppResponses<List<RaEmailOutbox>>>
    Note over code_IRepositorioCorreo: [concept] Consulta EN_COLA/REINTENTO/PUBLICANDO/ENVIANDO, orden CreatedAt y Take pageSize
    loop Cada candidato
    alt reciente o estado no elegible
    Note over code_EmailOutboxRecoveryService: [concept] Omite, error de consulta devuelve cero
    else vencido
    code_EmailOutboxRecoveryService->>code_IRepositorioCorreo: ActualizarEstadoOutboxCondicionalAsync(entity: RaEmailOutbox, estadoEsperado: string, intentoEsperado: int, defaultDbAlias: string, cancellationToken: CancellationToken = default): Task<AppResponses<bool>>
    alt no confirma success y data
    Note over code_EmailOutboxRecoveryService: [concept] Omite competidor, no publica
    else estado anterior ENVIANDO
    Note over code_EmailOutboxRecoveryService: [concept] Reserva nueva version ENVIO_INCIERTO, no publica ni aumenta recuperados
    else reservado PUBLICANDO
    code_EmailOutboxRecoveryService->>code_IServicioColaCorreo: PublicarAsync(mensaje: EmailQueueMessageV1, ct: CancellationToken): Task
    code_EmailOutboxRecoveryService->>code_IRepositorioCorreo: ActualizarEstadoOutboxCondicionalAsync(entity: RaEmailOutbox, estadoEsperado: string, intentoEsperado: int, defaultDbAlias: string, cancellationToken: CancellationToken = default): Task<AppResponses<bool>>
    Note over code_EmailOutboxRecoveryService: [concept] PUBLICADO confirmado aumenta contador, fallo solo log
    opt Excepcion al publicar
    Note over code_EmailOutboxRecoveryService: [concept] REINTENTO condicional, cancelacion solicitada se propaga
    end
    end
    end
    end
    code_EmailOutboxRecoveryService-->>code_EmailOutboxRecoveryWorker: [concept] Cantidad de publicaciones recuperadas y persistidas
    Note over code_EmailOutboxRecoveryWorker: [concept] Excepcion se registra, espera RecoveryIntervalSeconds entre ciclos
    end
```

## Trazabilidad

| Repositorio | Ruta relativa | Simbolo |
|---|---|---|
| MiApp.Services | [Service/Email/Queue/EmailOutboxRecoveryWorker.cs](https://github.com/miguelurueta/MiApp.Services/blob/9c8dbc2dc007d7546fda92a4cde7e3aadcb9fe7a/Service/Email/Queue/EmailOutboxRecoveryWorker.cs) | `MiApp.Services.Service.Email.Queue.EmailOutboxRecoveryWorker` |
| MiApp.Services | [Service/Email/Queue/EmailOutboxRecoveryService.cs](https://github.com/miguelurueta/MiApp.Services/blob/9c8dbc2dc007d7546fda92a4cde7e3aadcb9fe7a/Service/Email/Queue/EmailOutboxRecoveryService.cs) | `MiApp.Services.Service.Email.Queue.EmailOutboxRecoveryService` |
| MiApp.Repository | [Repositorio/Email/IRepositorioCorreo.cs](https://github.com/miguelurueta/MiApp.Repository/blob/fc6accf44d350b892ffd00cd7f3728ba3b6bc3a9/Repositorio/Email/IRepositorioCorreo.cs) | `MiApp.Repository.Repositorio.Email.IRepositorioCorreo` |
| MiApp.Services | [Service/Email/Queue/IServicioColaCorreo.cs](https://github.com/miguelurueta/MiApp.Services/blob/9c8dbc2dc007d7546fda92a4cde7e3aadcb9fe7a/Service/Email/Queue/IServicioColaCorreo.cs) | `MiApp.Services.Service.Email.Queue.IServicioColaCorreo` |

## Firmas participantes

| Propietario | Archivo | Firma exacta |
|---|---|---|
| `MiApp.Services.Service.Email.Queue.EmailOutboxRecoveryWorker` | MiApp.Services/`Service/Email/Queue/EmailOutboxRecoveryWorker.cs` | `ExecuteAsync(ct: CancellationToken): Task` |
| `MiApp.Services.Service.Email.Queue.EmailOutboxRecoveryService` | MiApp.Services/`Service/Email/Queue/EmailOutboxRecoveryService.cs` | `RecuperarAsync(defaultDbAlias: string, ct: CancellationToken): Task<int>` |
| `MiApp.Repository.Repositorio.Email.IRepositorioCorreo` | MiApp.Repository/`Repositorio/Email/IRepositorioCorreo.cs` | `ObtenerOutboxPendientePublicacionAsync(pageSize: int, defaultDbAlias: string, cancellationToken: CancellationToken = default): Task<AppResponses<List<RaEmailOutbox>>>` |
| `MiApp.Repository.Repositorio.Email.IRepositorioCorreo` | MiApp.Repository/`Repositorio/Email/IRepositorioCorreo.cs` | `ActualizarEstadoOutboxCondicionalAsync(entity: RaEmailOutbox, estadoEsperado: string, intentoEsperado: int, defaultDbAlias: string, cancellationToken: CancellationToken = default): Task<AppResponses<bool>>` |
| `MiApp.Services.Service.Email.Queue.IServicioColaCorreo` | MiApp.Services/`Service/Email/Queue/IServicioColaCorreo.cs` | `PublicarAsync(mensaje: EmailQueueMessageV1, ct: CancellationToken): Task` |
