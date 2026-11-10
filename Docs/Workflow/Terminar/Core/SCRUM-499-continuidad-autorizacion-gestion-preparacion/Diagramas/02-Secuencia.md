# Secuencia de entrega y consulta

```mermaid
sequenceDiagram
  participant code_repository as PreparacionRespuestaRepository [code]
  participant external_a as A: actor del alta [external]
  participant external_terminacion as API de terminacion existente [external]
  participant external_b as B: responsable operativo [external]
  participant code_controller as PreparacionRespuestaController [code]
  participant code_service as PreparacionRespuestaService [code]
  external_a->>external_terminacion: POST gestionado con preview e idempotencia - SCRUM-418 [external]
  external_terminacion-->>external_a: Entrega atomica con origen cerrado y sucesor asignado a B [external]
  Note over external_a,external_b: IDs Gestion y Workflow distintos - propietario del alta A preservado
  external_b->>code_controller: Get(idRespuestaRadicado: long, idTareaWf: long, ct: System.Threading.CancellationToken): System.Threading.Tasks.Task<Microsoft.AspNetCore.Mvc.ActionResult<MiApp.DTOs.DTOs.Utilidades.AppResponses<MiApp.DTOs.DTOs.GestionCorrespondencia.GestionRespuesta.Core.Preparacion.PreparacionRespuestaDto?>>>
  code_controller->>code_service: Preparar(respuestaId: long, tareaId: long, actor: MiApp.Services.Service.GestionCorrespondencia.GestionRespuesta.Core.Preparacion.ActorPreparacion, requestId: string, ct: System.Threading.CancellationToken = default): System.Threading.Tasks.Task<MiApp.DTOs.DTOs.Utilidades.AppResponses<MiApp.DTOs.DTOs.GestionCorrespondencia.GestionRespuesta.Core.Preparacion.PreparacionRespuestaDto?>>
  code_service->>code_repository: Contexto(respuestaId: long, alias: string, ct: System.Threading.CancellationToken): System.Threading.Tasks.Task<MiApp.Models.Models.GestionCorrespondencia.GestionRespuesta.Core.Preparacion.ContextoPreparacionRow?>
  code_repository-->>code_service: IdResponsable e IdPropietario toman ID_REMIT_DEST_INT [concept]
  code_service->>code_service: ValidarAsignacionWorkflowAsync(contexto: MiApp.Models.Models.GestionCorrespondencia.GestionRespuesta.Core.Preparacion.ContextoPreparacionRow, actor: MiApp.Services.Service.GestionCorrespondencia.GestionRespuesta.Core.Preparacion.ActorPreparacion, ct: System.Threading.CancellationToken): System.Threading.Tasks.Task<(string? Codigo, string Motivo)>
  code_service-->>code_controller: Preparacion o error seguro correlacionado [concept]
  code_controller-->>external_b: HTTP 200/400/403/409/500 con no-store y X-Request-Id [concept]
```
