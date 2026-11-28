# SCRUM-488 — 02-Secuencia

Convención: [code] símbolo C# real; [external] actor externo; [concept] condición o resultado, sin ocultar componentes.

```mermaid
sequenceDiagram
participant external_actor as Actor autenticado [external]
participant code_controller as RadicationCompletionPolicyController [code]
participant code_service as RadicationCompletionPolicyService [code]
participant code_repository as RadicationCompletionPolicyRepository [code]
participant code_gateway as WorkflowTerminationPolicyGateway [code]
participant code_factory as RadicationCompletionPolicyErrorResponseFactory [code]
external_actor->>code_controller: GetPolicy(idEstadoRadicado: long, cancellationToken: System.Threading.CancellationToken): System.Threading.Tasks.Task<Microsoft.AspNetCore.Mvc.ActionResult<MiApp.DTOs.DTOs.Utilidades.AppResponses<MiApp.DTOs.DTOs.Radicacion.Terminar.RadicationCompletionPolicyDto>>>
code_controller->>code_service: GetAsync(idEstadoRadicado: long, idUsuarioGestion: int, defaultDbAlias: string, defaultWorkflowAlias: string?, requestId: string, cancellationToken: System.Threading.CancellationToken): System.Threading.Tasks.Task<MiApp.DTOs.DTOs.Utilidades.AppResponses<MiApp.DTOs.DTOs.Radicacion.Terminar.RadicationCompletionPolicyDto>>
code_service->>code_repository: ConsultarPoliticaTerminacionRadicacionAsync(idEstadoRadicado: long, defaultDbAlias: string, diagnostico: MiApp.Repository.Repositorio.DataAccess.DatabaseOperationDiagnostics?, cancellationToken: System.Threading.CancellationToken): System.Threading.Tasks.Task<MiApp.DTOs.DTOs.Utilidades.AppResponses<MiApp.Models.Models.Radicacion.Terminar.RadicationCompletionPolicyRecord>>
code_service->>code_gateway: ResolveAsync(request: MiApp.Models.Models.Radicacion.Terminar.WorkflowTerminationPolicyRequest, cancellationToken: System.Threading.CancellationToken): System.Threading.Tasks.Task<MiApp.Models.Models.Radicacion.Terminar.WorkflowTerminationPolicyResolution>
code_service->>code_factory: CrearRespuestaError<T>(code: string, requestId: string, field: string? = null, diagnostico: MiApp.Models.Models.Radicacion.Terminar.RadicationCompletionPolicyDiagnostic? = null): MiApp.DTOs.DTOs.Utilidades.AppResponses<T>
```
