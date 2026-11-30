# Secuencia administrativa de retry

Precondición: permiso/actor/scope acreditados en servicio. Replay equivalente regresa antes de comprobación física posterior; para comando nuevo, verificación de versión precede registro y transacción vuelve a validar CAS/lease/estado. Backfill/resume comparten sesión de comando con la persistencia existente; detalle en Implementacion/Persistencia-Y-Transacciones.md. HTTP no invoca proveedor ni crea otra cola.

```mermaid
sequenceDiagram
  actor external_Operador as Administrador autenticado [external]
  participant code_Adm0 as StorageProcessingController [code]
  participant code_Adm1 as StorageProcessingAdministrationService [code]
  participant code_Adm2 as IStorageProcessingAdministrativeOperationRepository [code]
  participant external_DB as MySQL InnoDB [external]
  external_Operador->>code_Adm0: SolicitarReintentoIntencionAsync(intentId: long, request: MiApp.DTOs.DTOs.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.RetryStorageProcessingIntentRequestDto, token: System.Threading.CancellationToken): System.Threading.Tasks.Task<Microsoft.AspNetCore.Mvc.ActionResult<MiApp.DTOs.DTOs.Utilidades.AppResponses<MiApp.DTOs.DTOs.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.StorageProcessingOperationAcceptedDto>>>
  code_Adm0->>code_Adm1: SolicitarReintentoIntencionAsync(intentId: long, request: MiApp.DTOs.DTOs.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.RetryStorageProcessingIntentRequestDto, requestId: string, token: System.Threading.CancellationToken = default): System.Threading.Tasks.Task<MiApp.DTOs.DTOs.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.StorageProcessingOperationAcceptedDto>
  code_Adm1->>code_Adm2: ConsultarComandoEquivalenteAsync(scope: MiApp.Models.Models.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.StorageProcessingScope, cabinet: string, kind: string, targetId: long?, expectedRevision: long, idempotencyKey: string, canonicalPayload: string, cancellationToken: System.Threading.CancellationToken = default): System.Threading.Tasks.Task<MiApp.Models.Models.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.StorageProcessingAdministrativeOperation?>
  alt Replay equivalente
    code_Adm2-->>code_Adm1: Operacion original sin nueva transicion [concept]
  else Comando nuevo
    code_Adm1->>code_Adm1: Verificacion pura de version fisica [concept]
    code_Adm1->>code_Adm2: RegistrarReintentoAsync(identity: MiApp.Models.Models.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.StorageProcessingIdentity, intentId: long, expectedRevision: long, idempotencyKey: string, verifiedContentVersion: string, dispatchEnabled: bool, actorId: int, requestId: string, cancellationToken: System.Threading.CancellationToken = default): System.Threading.Tasks.Task<MiApp.Models.Models.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.StorageProcessingAdministrativeOperation>
    code_Adm2->>external_DB: Transaccion: CAS lease estado + retry_requested + comando [external]
    external_DB-->>code_Adm2: Commit conjunto o rollback con causa preservada [external]
  end
  code_Adm1-->>code_Adm0: DTO de aceptacion durable [concept]
  code_Adm0-->>external_Operador: 202 y Location original y worker ejecuta despues [external]
```
