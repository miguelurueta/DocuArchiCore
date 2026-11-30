# Secuencia — POST /api/document-processing/storage/operations/{operationId}/resume

Replay conserva identidad original. Resume nuevo acredita revisión/lease/estado; retry además versión física. Se registra comando privado junto a transición; puede seguir paused por gates/política.

[Guía individual](../../09-POST-Reanudar-Operacion.md) · [Índice de diagramas](README.md). La secuencia muestra el camino principal y decisiones críticas, no todos los helpers/ramas. JWT y binding preceden al action según la frontera común. Las llamadas code llevan firma exacta y propietario real; participantes external identifican DB/cliente o dependencias previas fuera de26 fuentes, con motivo en diagram-contract.json. Las selecciones/joins y transacciones se describen junto a su repositorio, sin prometer conexión distribuida con el físico.

```mermaid
sequenceDiagram
  actor external_Cliente as Consumidor autenticado [external]
  participant code_Api as StorageProcessingController [code]
  participant code_Servicio as StorageProcessingAdministrationService [code]
  participant external_DB as MySQL InnoDB [external]
  participant code_P2 as StorageProcessingAdministrativeOperationRepository [code]
  participant code_P3 as StorageProcessingAdministrativeReadRepository [code]
  participant code_P4 as StorageProcessingTextVersionService [code]
  participant code_P5 as StorageProcessingBackfillRepository [code]
  external_Cliente->>code_Api: ReanudarOperacionAsync(operationId: string, request: MiApp.DTOs.DTOs.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.ResumeStorageProcessingOperationRequestDto, token: System.Threading.CancellationToken): System.Threading.Tasks.Task<Microsoft.AspNetCore.Mvc.ActionResult<MiApp.DTOs.DTOs.Utilidades.AppResponses<MiApp.DTOs.DTOs.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.StorageProcessingOperationAcceptedDto>>>
  code_Api->>code_Servicio: ReanudarOperacionAsync(operationId: string, request: MiApp.DTOs.DTOs.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.ResumeStorageProcessingOperationRequestDto, requestId: string, token: System.Threading.CancellationToken = default): System.Threading.Tasks.Task<MiApp.DTOs.DTOs.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.StorageProcessingOperationAcceptedDto>
  code_Servicio->>code_Servicio: AcreditarAdministrador(): int
  code_Servicio->>code_Servicio: ResolverAmbito(): MiApp.Models.Models.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.StorageProcessingScope
  code_Servicio->>code_P2: ConsultarComandoAsync(scope: MiApp.Models.Models.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.StorageProcessingScope, operationId: string, cancellationToken: System.Threading.CancellationToken = default): System.Threading.Tasks.Task<MiApp.Models.Models.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.StorageProcessingAdministrativeOperation?>
  code_P2->>external_DB: SELECT original publico dentro del scope [external]
  external_DB-->>code_P2: Resultado de persistencia o causa interna preservada [external]
  code_Servicio->>code_Servicio: ResolverGabineteAsync(scope: MiApp.Models.Models.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.StorageProcessingScope, cabinet: string?, token: System.Threading.CancellationToken): System.Threading.Tasks.Task<string>
  code_Servicio->>code_P2: ConsultarComandoEquivalenteAsync(scope: MiApp.Models.Models.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.StorageProcessingScope, cabinet: string, kind: string, targetId: long?, expectedRevision: long, idempotencyKey: string, canonicalPayload: string, cancellationToken: System.Threading.CancellationToken = default): System.Threading.Tasks.Task<MiApp.Models.Models.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.StorageProcessingAdministrativeOperation?>
  code_P2->>external_DB: SELECT replay de resume para original [external]
  external_DB-->>code_P2: Resultado de persistencia o causa interna preservada [external]
  alt Replay equivalente
    code_Servicio->>code_Servicio: ProyectarAceptacion(id: string, status: string): MiApp.DTOs.DTOs.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.StorageProcessingOperationAcceptedDto
  else Resume nuevo
    opt Original retry
      code_Servicio->>code_P3: ConsultarIntencionAsync(scope: MiApp.Models.Models.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.StorageProcessingScope, intentId: long, cancellationToken: System.Threading.CancellationToken = default): System.Threading.Tasks.Task<MiApp.Models.Models.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.StorageProcessingIntent?>
      code_Servicio->>code_P4: VerificarVersionAsync(identity: MiApp.Models.Models.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.StorageProcessingIdentity, intent: MiApp.Models.Models.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.StorageProcessingIntent, cancellationToken: System.Threading.CancellationToken = default): System.Threading.Tasks.Task<bool>
    end
  code_Servicio->>code_P2: RegistrarReanudacionAsync(scope: MiApp.Models.Models.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.StorageProcessingScope, original: MiApp.Models.Models.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.StorageProcessingAdministrativeOperation, expectedRevision: long, idempotencyKey: string, verifiedContentVersion: string?, dispatchEnabled: bool, actorId: int, requestId: string, cancellationToken: System.Threading.CancellationToken = default): System.Threading.Tasks.Task<MiApp.Models.Models.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.StorageProcessingAdministrativeOperation>
    alt Backfill y gates permiten reanudacion
      code_P2->>code_P5: ReanudarBackfillEnTransaccionAsync(session: MiApp.Repository.Repositorio.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.StorageProcessingStore.Session, cabinet: string, id: long, revision: long, actorId: int, requestId: string, token: System.Threading.CancellationToken = default): System.Threading.Tasks.Task<MiApp.Models.Models.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.StorageProcessingBackfill>
    else Retry o gates aun impiden despacho
      Note over code_P2: Validar CAS lease estado y version cuando corresponde manteniendo checkpoint
    end
  code_P2->>external_DB: Confirmar comando resume privado y cambio del recurso o rollback conjunto [external]
  external_DB-->>code_P2: Resultado de persistencia o causa interna preservada [external]
    code_Servicio->>code_Servicio: ProyectarAceptacion(id: string, status: string): MiApp.DTOs.DTOs.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.StorageProcessingOperationAcceptedDto
  end
  code_Servicio-->>code_Api: DTO publico proyectado explicitamente sin mapper registrado [concept]
  code_Api->>code_Api: ProyectarRespuesta<T>(data: T, message: string): MiApp.DTOs.DTOs.Utilidades.AppResponses<T>
  code_Api-->>external_Cliente: 202 con operationId publico original con AppResponses y correlacion [concept]
  Note over code_Api,code_Servicio: Rechazos del action usan filtro local y catalogo seguro descritos en el contrato
```

Errores/alternativas completas y respuestas: documento individual. Evidencia de comportamiento: E2E-09 histórico, sin nueva ejecución por diagramar.
