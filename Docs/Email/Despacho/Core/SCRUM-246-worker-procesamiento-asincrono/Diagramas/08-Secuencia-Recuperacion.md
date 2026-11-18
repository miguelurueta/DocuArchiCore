# Recuperación segura de publicación



Convención: `[CODE]` símbolo resuelto contra código; `[EXTERNAL]` actor/sistema externo; `[CONCEPT]` estado o regla, nunca método inventado. Las llamadas CODE incluyen tipos totalmente cualificados. Flechas discontinuas son resultados.

```mermaid
sequenceDiagram
  participant external_host as [EXTERNAL] Host y temporizador
  participant code_worker as [CODE] MiApp.Services.Service.Email.Queue.EmailOutboxRecoveryWorker
  participant code_recovery as [CODE] MiApp.Services.Service.Email.Queue.EmailOutboxRecoveryService
  participant code_repo as [CODE] MiApp.Repository.Repositorio.Email.IRepositorioCorreo
  participant code_queue as [CODE] MiApp.Services.Service.Email.Queue.IServicioColaCorreo
  external_host->>code_worker: ExecuteAsync(ct: System.Threading.CancellationToken): System.Threading.Tasks.Task
  code_worker->>code_recovery: RecuperarAsync(defaultDbAlias: string, ct: System.Threading.CancellationToken): System.Threading.Tasks.Task<int>
  Note over code_recovery: [CONCEPT] Alias igual al configurado, plazo >=60, filas vencidas
  code_recovery->>code_repo: ObtenerOutboxPendientePublicacionAsync(pageSize: int, defaultDbAlias: string, cancellationToken: System.Threading.CancellationToken = default): System.Threading.Tasks.Task<MiApp.DTOs.DTOs.Utilidades.AppResponses<System.Collections.Generic.List<MiApp.Models.Models.Email.RaEmailOutbox>>>
  loop Por fila candidata
    alt REINTENTO agotado
      Note over code_recovery: [CONCEPT] Intentar CAS a FALLIDO, sin publicar
    else ENVIANDO vencido
      Note over code_recovery: [CONCEPT] CAS a ENVIO_INCIERTO, conciliación manual
    else EN_COLA / REINTENTO / PUBLICANDO recuperable
  code_recovery->>code_repo: ActualizarEstadoOutboxCondicionalAsync(entity: MiApp.Models.Models.Email.RaEmailOutbox, estadoEsperado: string, intentoEsperado: int, defaultDbAlias: string, cancellationToken: System.Threading.CancellationToken = default): System.Threading.Tasks.Task<MiApp.DTOs.DTOs.Utilidades.AppResponses<bool>>
      alt Reserva CAS obtenida
  code_recovery->>code_queue: PublicarAsync(mensaje: MiApp.DTOs.DTOs.Email.Queue.EmailQueueMessageV1, ct: System.Threading.CancellationToken): System.Threading.Tasks.Task
  code_recovery->>code_repo: ActualizarEstadoOutboxCondicionalAsync(entity: MiApp.Models.Models.Email.RaEmailOutbox, estadoEsperado: string, intentoEsperado: int, defaultDbAlias: string, cancellationToken: System.Threading.CancellationToken = default): System.Threading.Tasks.Task<MiApp.DTOs.DTOs.Utilidades.AppResponses<bool>>
        Note over code_recovery: [CONCEPT] PUBLICADO si CAS confirma, REINTENTO ante fallo de publicación
      else Reserva perdida
        Note over code_recovery: [CONCEPT] No publicar
      end
    end
  end
  code_recovery-->>code_worker: [CONCEPT] Cantidad de publicaciones con estado confirmado
  Note over code_worker: [CONCEPT] Espera intervalo, cancelación termina, error controlado continúa
```

## Trazabilidad

| Repositorio | Ruta relativa | Símbolo CODE | Firma exacta |
|---|---|---|---|
| MiApp.Services | Service/Email/Queue/EmailOutboxRecoveryWorker.cs | MiApp.Services.Service.Email.Queue.EmailOutboxRecoveryWorker | ExecuteAsync(ct: System.Threading.CancellationToken): System.Threading.Tasks.Task |
| MiApp.Services | Service/Email/Queue/EmailOutboxRecoveryService.cs | MiApp.Services.Service.Email.Queue.EmailOutboxRecoveryService | RecuperarAsync(defaultDbAlias: string, ct: System.Threading.CancellationToken): System.Threading.Tasks.Task<int> |
| MiApp.Repository | Repositorio/Email/IRepositorioCorreo.cs | MiApp.Repository.Repositorio.Email.IRepositorioCorreo | ObtenerOutboxPendientePublicacionAsync(pageSize: int, defaultDbAlias: string, cancellationToken: System.Threading.CancellationToken = default): System.Threading.Tasks.Task<MiApp.DTOs.DTOs.Utilidades.AppResponses<System.Collections.Generic.List<MiApp.Models.Models.Email.RaEmailOutbox>>> |
| MiApp.Repository | Repositorio/Email/IRepositorioCorreo.cs | MiApp.Repository.Repositorio.Email.IRepositorioCorreo | ActualizarEstadoOutboxCondicionalAsync(entity: MiApp.Models.Models.Email.RaEmailOutbox, estadoEsperado: string, intentoEsperado: int, defaultDbAlias: string, cancellationToken: System.Threading.CancellationToken = default): System.Threading.Tasks.Task<MiApp.DTOs.DTOs.Utilidades.AppResponses<bool>> |
| MiApp.Services | Service/Email/Queue/IServicioColaCorreo.cs | MiApp.Services.Service.Email.Queue.IServicioColaCorreo | PublicarAsync(mensaje: MiApp.DTOs.DTOs.Email.Queue.EmailQueueMessageV1, ct: System.Threading.CancellationToken): System.Threading.Tasks.Task |
| MiApp.Services | Service/Email/Queue/EmailOutboxRecoveryWorker.cs | MiApp.Services.Service.Email.Queue.EmailOutboxRecoveryWorker | MiApp.Services.Service.Email.Queue.EmailOutboxRecoveryWorker |
| MiApp.Services | Service/Email/Queue/EmailOutboxRecoveryService.cs | MiApp.Services.Service.Email.Queue.EmailOutboxRecoveryService | MiApp.Services.Service.Email.Queue.EmailOutboxRecoveryService |
| MiApp.Repository | Repositorio/Email/IRepositorioCorreo.cs | MiApp.Repository.Repositorio.Email.IRepositorioCorreo | MiApp.Repository.Repositorio.Email.IRepositorioCorreo |
| MiApp.Services | Service/Email/Queue/IServicioColaCorreo.cs | MiApp.Services.Service.Email.Queue.IServicioColaCorreo | MiApp.Services.Service.Email.Queue.IServicioColaCorreo |
