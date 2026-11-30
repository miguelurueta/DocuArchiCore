# Secuencia — POST /api/document-processing/storage/backfills

Comando y backfill comparten sesión/commit. El checkpoint pertenece al backfill previo. HTTP no recorre documentos ni crea jobs; gates/política pueden conservar paused.

[Guía individual](../../07-POST-Backfill.md) · [Índice de diagramas](README.md). La secuencia muestra el camino principal y decisiones críticas, no todos los helpers/ramas. JWT y binding preceden al action según la frontera común. Las llamadas code llevan firma exacta y propietario real; participantes external identifican DB/cliente o dependencias previas fuera de26 fuentes, con motivo en diagram-contract.json. Las selecciones/joins y transacciones se describen junto a su repositorio, sin prometer conexión distribuida con el físico.

```mermaid
sequenceDiagram
  actor external_Cliente as Consumidor autenticado [external]
  participant code_Api as StorageProcessingController [code]
  participant code_Servicio as StorageProcessingAdministrationService [code]
  participant external_DB as MySQL InnoDB [external]
  participant code_P2 as StorageProcessingAdministrativeOperationRepository [code]
  participant code_P3 as StorageProcessingBackfillRepository [code]
  external_Cliente->>code_Api: IniciarBackfillAsync(request: MiApp.DTOs.DTOs.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.StartStorageProcessingBackfillRequestDto, token: System.Threading.CancellationToken): System.Threading.Tasks.Task<Microsoft.AspNetCore.Mvc.ActionResult<MiApp.DTOs.DTOs.Utilidades.AppResponses<MiApp.DTOs.DTOs.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.StorageProcessingOperationAcceptedDto>>>
  code_Api->>code_Servicio: IniciarBackfillAsync(request: MiApp.DTOs.DTOs.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.StartStorageProcessingBackfillRequestDto, requestId: string, token: System.Threading.CancellationToken = default): System.Threading.Tasks.Task<MiApp.DTOs.DTOs.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.StorageProcessingOperationAcceptedDto>
  code_Servicio->>code_Servicio: AcreditarAdministrador(): int
  code_Servicio->>code_Servicio: ResolverAmbito(): MiApp.Models.Models.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.StorageProcessingScope
  Note over code_Servicio: ResolveAsync previo acredita gabinete canonico
  code_Servicio->>code_P2: RegistrarBackfillAsync(identity: MiApp.Models.Models.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.StorageProcessingIdentity, idempotencyKey: string, batchSize: int, dispatchEnabled: bool, actorId: int, requestId: string, cancellationToken: System.Threading.CancellationToken = default): System.Threading.Tasks.Task<MiApp.Models.Models.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.StorageProcessingAdministrativeOperation>
  code_P2->>code_P2: RegistrarConTransicionAsync(scope: MiApp.Models.Models.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.StorageProcessingScope, cabinet: string, kind: string, targetId: long?, expectedRevision: long, idempotencyKey: string, canonicalPayload: string, actorId: int, requestId: string, transition: System.Func<MiApp.Repository.Repositorio.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.StorageProcessingStore.Session, MiApp.Models.Models.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.StorageProcessingAdministrativeOperation, System.Threading.Tasks.Task>?, cancellationToken: System.Threading.CancellationToken): System.Threading.Tasks.Task<MiApp.Models.Models.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.StorageProcessingAdministrativeOperation>
  code_P2->>code_P2: ConsultarReplayAsync(session: MiApp.Repository.Repositorio.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.StorageProcessingStore.Session, key: string, cabinet: string, payload: string): System.Threading.Tasks.Task<MiApp.Models.Models.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.StorageProcessingAdministrativeOperation?>
  code_P2->>external_DB: Buscar replay por clave y payload en transaccion [external]
  external_DB-->>code_P2: Resultado de persistencia o causa interna preservada [external]
  alt Replay equivalente
    code_P2-->>code_Servicio: Operacion original sin alta ni transicion nuevas [concept]
  else Comando nuevo
    code_P2->>code_P3: RegistrarBackfillEnTransaccionAsync(session: MiApp.Repository.Repositorio.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.StorageProcessingStore.Session, cabinet: MiApp.Models.Models.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.StorageProcessingIdentity, idempotencyKey: string, batchSize: int, actorId: int, requestId: string, token: System.Threading.CancellationToken = default, initiallyPaused: bool = false): System.Threading.Tasks.Task<MiApp.Models.Models.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.StorageProcessingBackfill>
    code_P3->>external_DB: Alta de backfill y checkpoint usando sesion prestada [external]
  code_P2->>external_DB: Insertar admin_operation y confirmar ambos o rollback conjunto [external]
  external_DB-->>code_P2: Resultado de persistencia o causa interna preservada [external]
  end
  code_Servicio->>code_Servicio: ProyectarAceptacion(id: string, status: string): MiApp.DTOs.DTOs.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.StorageProcessingOperationAcceptedDto
  code_Servicio-->>code_Api: DTO publico proyectado explicitamente sin mapper registrado [concept]
  code_Api->>code_Api: ProyectarRespuesta<T>(data: T, message: string): MiApp.DTOs.DTOs.Utilidades.AppResponses<T>
  code_Api-->>external_Cliente: 202 recorrido pending o paused con statusUrl con AppResponses y correlacion [concept]
  Note over code_Api,code_Servicio: Rechazos del action usan filtro local y catalogo seguro descritos en el contrato
```

Errores/alternativas completas y respuestas: documento individual. Evidencia de comportamiento: E2E-07 histórico, sin nueva ejecución por diagramar.
