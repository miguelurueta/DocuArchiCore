# Secuencia — POST /api/document-processing/storage/intents/{intentId}/retry

Replay equivalente precede nueva comprobación física. Para comando nuevo se exige última intención fallida recuperable, versión actual y lease/revisión compatibles. Conserva jobIDs/snapshots; el worker consume retry_requested.

[Guía individual](../../06-POST-Reintento.md) · [Índice de diagramas](README.md). La secuencia muestra el camino principal y decisiones críticas, no todos los helpers/ramas. JWT y binding preceden al action según la frontera común. Las llamadas code llevan firma exacta y propietario real; participantes external identifican DB/cliente o dependencias previas fuera de26 fuentes, con motivo en diagram-contract.json. Las selecciones/joins y transacciones se describen junto a su repositorio, sin prometer conexión distribuida con el físico.

```mermaid
sequenceDiagram
  actor external_Cliente as Consumidor autenticado [external]
  participant code_Api as StorageProcessingController [code]
  participant code_Servicio as StorageProcessingAdministrationService [code]
  participant external_DB as MySQL InnoDB [external]
  participant code_P2 as StorageProcessingAdministrativeReadRepository [code]
  participant code_P3 as StorageProcessingAdministrativeOperationRepository [code]
  participant code_P4 as StorageProcessingTextVersionService [code]
  external_Cliente->>code_Api: SolicitarReintentoIntencionAsync(intentId: long, request: MiApp.DTOs.DTOs.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.RetryStorageProcessingIntentRequestDto, token: System.Threading.CancellationToken): System.Threading.Tasks.Task<Microsoft.AspNetCore.Mvc.ActionResult<MiApp.DTOs.DTOs.Utilidades.AppResponses<MiApp.DTOs.DTOs.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.StorageProcessingOperationAcceptedDto>>>
  code_Api->>code_Servicio: SolicitarReintentoIntencionAsync(intentId: long, request: MiApp.DTOs.DTOs.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.RetryStorageProcessingIntentRequestDto, requestId: string, token: System.Threading.CancellationToken = default): System.Threading.Tasks.Task<MiApp.DTOs.DTOs.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.StorageProcessingOperationAcceptedDto>
  code_Servicio->>code_Servicio: AcreditarAdministrador(): int
  code_Servicio->>code_Servicio: ResolverAmbito(): MiApp.Models.Models.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.StorageProcessingScope
  code_Servicio->>code_P2: ConsultarIntencionAsync(scope: MiApp.Models.Models.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.StorageProcessingScope, intentId: long, cancellationToken: System.Threading.CancellationToken = default): System.Threading.Tasks.Task<MiApp.Models.Models.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.StorageProcessingIntent?>
  code_P2->>external_DB: SELECT intencion del scope [external]
  external_DB-->>code_P2: Resultado de persistencia o causa interna preservada [external]
  Note over code_Servicio: ResolveAsync previo acredita identidad de gabinete y documento
  code_Servicio->>code_P3: ConsultarComandoEquivalenteAsync(scope: MiApp.Models.Models.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.StorageProcessingScope, cabinet: string, kind: string, targetId: long?, expectedRevision: long, idempotencyKey: string, canonicalPayload: string, cancellationToken: System.Threading.CancellationToken = default): System.Threading.Tasks.Task<MiApp.Models.Models.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.StorageProcessingAdministrativeOperation?>
  code_P3->>external_DB: SELECT admin_operation por clave y payload canonicos [external]
  external_DB-->>code_P3: Resultado de persistencia o causa interna preservada [external]
  alt Existe replay equivalente
    code_Servicio->>code_Servicio: ProyectarAceptacion(id: string, status: string): MiApp.DTOs.DTOs.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.StorageProcessingOperationAcceptedDto
  else Comando nuevo
    code_Servicio->>code_P4: VerificarVersionAsync(identity: MiApp.Models.Models.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.StorageProcessingIdentity, intent: MiApp.Models.Models.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.StorageProcessingIntent, cancellationToken: System.Threading.CancellationToken = default): System.Threading.Tasks.Task<bool>
    Note over code_P4: Ultima intencion y VerifySetAsync previo sin admision ni escritura
  code_Servicio->>code_P3: RegistrarReintentoAsync(identity: MiApp.Models.Models.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.StorageProcessingIdentity, intentId: long, expectedRevision: long, idempotencyKey: string, verifiedContentVersion: string, dispatchEnabled: bool, actorId: int, requestId: string, cancellationToken: System.Threading.CancellationToken = default): System.Threading.Tasks.Task<MiApp.Models.Models.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.StorageProcessingAdministrativeOperation>
  code_P3->>external_DB: Transaccion CAS lease estado retry_requested y admin_operation [external]
  external_DB-->>code_P3: Resultado de persistencia o causa interna preservada [external]
    code_Servicio->>code_Servicio: ProyectarAceptacion(id: string, status: string): MiApp.DTOs.DTOs.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.StorageProcessingOperationAcceptedDto
  end
  code_Servicio-->>code_Api: DTO publico proyectado explicitamente sin mapper registrado [concept]
  code_Api->>code_Api: ProyectarRespuesta<T>(data: T, message: string): MiApp.DTOs.DTOs.Utilidades.AppResponses<T>
  code_Api-->>external_Cliente: 202 operacion durable y Location con AppResponses y correlacion [concept]
  Note over code_Api,code_Servicio: Rechazos del action usan filtro local y catalogo seguro descritos en el contrato
```

Errores/alternativas completas y respuestas: documento individual. Evidencia de comportamiento: E2E-06 histórico, sin nueva ejecución por diagramar.
