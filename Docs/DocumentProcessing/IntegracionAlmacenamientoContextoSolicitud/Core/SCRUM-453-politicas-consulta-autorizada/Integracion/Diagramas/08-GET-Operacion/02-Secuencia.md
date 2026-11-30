# Secuencia — GET /api/document-processing/storage/operations/{operationId}

Es una proyección de lectura: retry usa estado de intención, backfill su estado persistido. Resume privado no es recurso público. Checkpoint opaco es informativo, no entrada de reanudación.

[Guía individual](../../08-GET-Operacion.md) · [Índice de diagramas](README.md). La secuencia muestra el camino principal y decisiones críticas, no todos los helpers/ramas. JWT y binding preceden al action según la frontera común. Las llamadas code llevan firma exacta y propietario real; participantes external identifican DB/cliente o dependencias previas fuera de26 fuentes, con motivo en diagram-contract.json. Las selecciones/joins y transacciones se describen junto a su repositorio, sin prometer conexión distribuida con el físico.

```mermaid
sequenceDiagram
  actor external_Cliente as Consumidor autenticado [external]
  participant code_Api as StorageProcessingController [code]
  participant code_Servicio as StorageProcessingAdministrationService [code]
  participant external_DB as MySQL InnoDB [external]
  participant code_P2 as StorageProcessingAdministrativeOperationRepository [code]
  participant code_P3 as StorageProcessingBackfillRepository [code]
  participant code_P4 as StorageProcessingAdministrativeReadRepository [code]
  external_Cliente->>code_Api: ConsultarOperacionAsync(operationId: string, token: System.Threading.CancellationToken): System.Threading.Tasks.Task<Microsoft.AspNetCore.Mvc.ActionResult<MiApp.DTOs.DTOs.Utilidades.AppResponses<MiApp.DTOs.DTOs.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.StorageProcessingOperationStatusDto>>>
  code_Api->>code_Servicio: ConsultarOperacionAsync(operationId: string, token: System.Threading.CancellationToken = default): System.Threading.Tasks.Task<MiApp.DTOs.DTOs.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.StorageProcessingOperationStatusDto>
  code_Servicio->>code_Servicio: AcreditarAdministrador(): int
  code_Servicio->>code_Servicio: ResolverAmbito(): MiApp.Models.Models.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.StorageProcessingScope
  code_Servicio->>code_P2: ConsultarComandoAsync(scope: MiApp.Models.Models.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.StorageProcessingScope, operationId: string, cancellationToken: System.Threading.CancellationToken = default): System.Threading.Tasks.Task<MiApp.Models.Models.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.StorageProcessingAdministrativeOperation?>
  code_P2->>external_DB: SELECT admin_operation por operation_id y scope [external]
  external_DB-->>code_P2: Resultado de persistencia o causa interna preservada [external]
  code_Servicio->>code_Servicio: ResolverGabineteAsync(scope: MiApp.Models.Models.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.StorageProcessingScope, cabinet: string?, token: System.Threading.CancellationToken): System.Threading.Tasks.Task<string>
  alt Original backfill
    code_Servicio->>code_P3: GetAsync(scope: MiApp.Models.Models.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.StorageProcessingScope, cabinet: string, id: long, token: System.Threading.CancellationToken = default): System.Threading.Tasks.Task<MiApp.Models.Models.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.StorageProcessingBackfill?>
    code_P3->>external_DB: SELECT backfill checkpoint y contadores actuales [external]
  else Original retry
    code_Servicio->>code_P4: ConsultarIntencionAsync(scope: MiApp.Models.Models.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.StorageProcessingScope, intentId: long, cancellationToken: System.Threading.CancellationToken = default): System.Threading.Tasks.Task<MiApp.Models.Models.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.StorageProcessingIntent?>
    code_P4->>external_DB: SELECT intencion y revision actual [external]
  end
  Note over code_Servicio: Mapear estado y normalizar fechas en DTO inline sin mutacion
  code_Servicio-->>code_Api: DTO publico proyectado explicitamente sin mapper registrado [concept]
  code_Api->>code_Api: ProyectarRespuesta<T>(data: T, message: string): MiApp.DTOs.DTOs.Utilidades.AppResponses<T>
  code_Api-->>external_Cliente: 200 estado actual sin mutar recurso con AppResponses y correlacion [concept]
  Note over code_Api,code_Servicio: Rechazos del action usan filtro local y catalogo seguro descritos en el contrato
```

Errores/alternativas completas y respuestas: documento individual. Evidencia de comportamiento: E2E-08 histórico, sin nueva ejecución por diagramar.
