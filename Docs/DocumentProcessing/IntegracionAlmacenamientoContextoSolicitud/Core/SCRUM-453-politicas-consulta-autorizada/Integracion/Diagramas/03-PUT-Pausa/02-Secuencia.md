# Secuencia — PUT /api/document-processing/storage/pause

No valida motor/perfil para permitir detener nuevas ejecuciones. Pausa base prevalece. Despausar no inicia backfill ni interrumpe por fuerza un proveedor en curso.

[Guía individual](../../03-PUT-Pausa.md) · [Índice de diagramas](README.md). La secuencia muestra el camino principal y decisiones críticas, no todos los helpers/ramas. JWT y binding preceden al action según la frontera común. Las llamadas code llevan firma exacta y propietario real; participantes external identifican DB/cliente o dependencias previas fuera de26 fuentes, con motivo en diagram-contract.json. Las selecciones/joins y transacciones se describen junto a su repositorio, sin prometer conexión distribuida con el físico.

```mermaid
sequenceDiagram
  actor external_Cliente as Consumidor autenticado [external]
  participant code_Api as StorageProcessingController [code]
  participant code_Servicio as StorageProcessingAdministrationService [code]
  participant external_DB as MySQL InnoDB [external]
  participant external_Politicas as StorageProcessingPolicyRepository previo450 [external]
  external_Cliente->>code_Api: ActualizarPausaAsync(request: MiApp.DTOs.DTOs.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.UpdateStorageProcessingPauseRequestDto, token: System.Threading.CancellationToken): System.Threading.Tasks.Task<Microsoft.AspNetCore.Mvc.ActionResult<MiApp.DTOs.DTOs.Utilidades.AppResponses<MiApp.DTOs.DTOs.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.StorageProcessingPauseDto>>>
  code_Api->>code_Servicio: ActualizarPausaAsync(request: MiApp.DTOs.DTOs.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.UpdateStorageProcessingPauseRequestDto, requestId: string, token: System.Threading.CancellationToken = default): System.Threading.Tasks.Task<MiApp.DTOs.DTOs.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.StorageProcessingPauseDto>
  code_Servicio->>code_Servicio: AcreditarAdministrador(): int
  code_Servicio->>code_Servicio: ResolverAmbito(): MiApp.Models.Models.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.StorageProcessingScope
  code_Servicio->>code_Servicio: ResolverGabineteAsync(scope: MiApp.Models.Models.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.StorageProcessingScope, cabinet: string?, token: System.Threading.CancellationToken): System.Threading.Tasks.Task<string>
  code_Servicio->>external_Politicas: GetAsync de politica base y override cuando procede [external]
  external_Politicas->>external_DB: SELECT ra_docproc_storage_policy por scope y cabinet [external]
  external_DB-->>external_Politicas: Resultado de persistencia o causa interna preservada [external]
  Note over code_Servicio: Conservar modo perfil y limites sin validar motor
  code_Servicio->>external_Politicas: SaveAsync con expectedRevision actor y requestId [external]
  external_Politicas->>external_DB: CAS de policy y policy_audit en transaccion unica con rollback [external]
  external_DB-->>external_Politicas: Resultado de persistencia o causa interna preservada [external]
  Note over code_Servicio: Proyeccion inline de StorageProcessingPauseDto con pausa efectiva
  code_Servicio-->>code_Api: DTO publico proyectado explicitamente sin mapper registrado [concept]
  code_Api->>code_Api: ProyectarRespuesta<T>(data: T, message: string): MiApp.DTOs.DTOs.Utilidades.AppResponses<T>
  code_Api-->>external_Cliente: 200 paused effectivePaused y revision con AppResponses y correlacion [concept]
  Note over code_Api,code_Servicio: Rechazos del action usan filtro local y catalogo seguro descritos en el contrato
```

Errores/alternativas completas y respuestas: documento individual. Evidencia de comportamiento: E2E-03 histórico, sin nueva ejecución por diagramar.
