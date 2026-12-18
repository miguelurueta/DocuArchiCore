# Resolución canónica RA/WF

Una vista del mismo POST /api/GestionCorrespondencia/solicitudes/contexto-documental. Los saltos a otras vistas son de documentación, no llamadas adicionales. Las firmas de flechas son exactas; los valores/decisiones se precisan en notas y en el TXT.

```mermaid
sequenceDiagram
participant code_ContextoDocumentalRadicadoService as ContextoDocumentalRadicadoService [code]
participant code_RadicacionContextResolver as RadicacionContextResolver [code]
participant code_WorkflowContextResolver as WorkflowContextResolver [code]
participant code_WorkflowInboxContextResolverService as WorkflowInboxContextResolverService [code]
participant code_ContextoDocumentalRepository as ContextoDocumentalRepository [code]
Note over code_ContextoDocumentalRadicadoService: Valida request interno y selecciona Source, Source duplicada falla al construir. Error/ValidationError preservan estados controlados.
alt RADICACION
code_ContextoDocumentalRadicadoService->>code_RadicacionContextResolver: ResolveAsync(request: MiApp.Services.Service.GestorDocumental.ContextoDocumental.ContextoDocumentalRequest, cancellationToken: System.Threading.CancellationToken): System.Threading.Tasks.Task<MiApp.Repository.Repositorio.GestorDocumental.ContextoDocumental.ContextoDocumentalQueryResult>
code_RadicacionContextResolver->>code_ContextoDocumentalRepository: ResolveRadicacionAsync(radicado: string, tipo: string?, defaultAlias: string, cancellationToken: System.Threading.CancellationToken, usuarioId: int? = null): System.Threading.Tasks.Task<MiApp.Repository.Repositorio.GestorDocumental.ContextoDocumental.ContextoDocumentalQueryResult>
Note over code_ContextoDocumentalRepository: ra_rad_estados_modulo_radicacion JOIN tipo_doc_entrante, radicado + radicador, consulta existencia distingue 403 de 404, ambigüedad 409.
code_RadicacionContextResolver->>code_ContextoDocumentalRepository: HasDocumentRelationFieldAsync(nombreGabinete: string, documentAlias: string, cancellationToken: System.Threading.CancellationToken): System.Threading.Tasks.Task<bool>
else WORKFLOW
code_ContextoDocumentalRadicadoService->>code_WorkflowContextResolver: ResolveAsync(request: MiApp.Services.Service.GestorDocumental.ContextoDocumental.ContextoDocumentalRequest, cancellationToken: System.Threading.CancellationToken): System.Threading.Tasks.Task<MiApp.Repository.Repositorio.GestorDocumental.ContextoDocumental.ContextoDocumentalQueryResult>
code_WorkflowContextResolver->>code_WorkflowInboxContextResolverService: ResolveAsync(idUsuarioGestion: int): System.Threading.Tasks.Task<MiApp.DTOs.DTOs.Utilidades.AppResponses<MiApp.DTOs.DTOs.Workflow.BandejaCorrespondencia.WorkflowInboxResolvedContextDto>>
Note over code_WorkflowInboxContextResolverService: Identidad Gestión activa y empresa, Relacion_Workflow, usuario/roles/permisos, fallo 403 conserva Causa privada.
code_WorkflowContextResolver->>code_ContextoDocumentalRepository: ResolveWorkflowTaskAsync(radicado: string, idRutaWorkflow: int, idTareaWorkflow: int, workflowAlias: string, cancellationToken: System.Threading.CancellationToken): System.Threading.Tasks.Task<MiApp.Repository.Repositorio.GestorDocumental.ContextoDocumental.WorkflowTaskContextQueryResult>
Note over code_WorkflowContextResolver: Exige tarea única operativa, radicado, usuario asignado, actividad de módulo y mode autorizado, no permite tarea cerrada.
code_WorkflowContextResolver->>code_ContextoDocumentalRepository: ResolveWorkflowCabinetAsync(task: MiApp.Repository.Repositorio.GestorDocumental.ContextoDocumental.WorkflowTaskContext, workflowAlias: string, documentAlias: string, cancellationToken: System.Threading.CancellationToken): System.Threading.Tasks.Task<MiApp.Repository.Repositorio.GestorDocumental.ContextoDocumental.ContextoDocumentalQueryResult>
code_ContextoDocumentalRepository->>code_ContextoDocumentalRepository: HasDocumentRelationFieldAsync(nombreGabinete: string, documentAlias: string, cancellationToken: System.Threading.CancellationToken): System.Threading.Tasks.Task<bool>
end
code_ContextoDocumentalRepository->>code_ContextoDocumentalRepository: ConsultarFilasContextoPersistidoAsync<T>(options: MiApp.Repository.DataAccess.QueryOptions, cancellationToken: System.Threading.CancellationToken): System.Threading.Tasks.Task<T[]>
Note over code_ContextoDocumentalRepository: Helper ejecutado dentro de lecturas de metadatos/ruta/tarea/gabinete, se muestra una vez. Cause + ErrorCode se conservan, detalle y orden de SQL en TXT.
Note over code_ContextoDocumentalRadicadoService: QueryStatus NotFound/Forbidden/Ambiguous/WorkflowMismatch -> 404/403/409, configuración ->500. Causa disponible permanece en resultado.
```
