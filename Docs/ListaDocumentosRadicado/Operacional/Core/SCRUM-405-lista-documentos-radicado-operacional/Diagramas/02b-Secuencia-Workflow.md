# Secuencia operacional WORKFLOW

Alcance base SCRUM-405/SCRUM-407, conservado como antecedente. Para los cinco resolutores y menú ampliado ver [diagrama vigente SCRUM-503](../../SCRUM-503-listado-documental-permisos-acciones/Diagramas/02-Secuencia.md), [inventario actual](../../SCRUM-503-listado-documental-permisos-acciones/19-Inventario-Tecnico.md) y [contrato](../05-Contratos-Api.md). Esta actualización no atribuye los resultados históricos a la ampliación.


Convención: `EXT:` actor externo, `CODE:` símbolo compilado y `CONCEPT:` decisión o resultado. Solo `EXT:` y `CONCEPT:` se excluyen de la resolución estructural.

<!-- CODE-REF: DocuArchi.Api.Controllers.GestorDocumental.Documentos.ListaDocumentosRadicadosOperacionalController.Query(MiApp.DTOs.DTOs.GestorDocumental.Documentos.ListaDocumentosRadicados.ListaDocumentosRadicadosTreeQueryRequestDto,System.Threading.CancellationToken) : System.Threading.Tasks.Task<Microsoft.AspNetCore.Mvc.ActionResult<MiApp.DTOs.DTOs.Utilidades.AppResponses<System.Object>>> -->
<!-- CODE-REF: MiApp.Services.Service.GestorDocumental.Documentos.ListaDocumentosRadicados.IListaDocumentosRadicadosOperacionalService.QueryAsync(MiApp.DTOs.DTOs.GestorDocumental.Documentos.ListaDocumentosRadicados.ListaDocumentosRadicadosTreeQueryRequestDto,System.Int32,System.String,System.String?,System.String,System.Nullable<System.Int32>,System.String,System.String,System.Threading.CancellationToken) : System.Threading.Tasks.Task<MiApp.Services.Service.GestorDocumental.Documentos.ListaDocumentosRadicados.OperationalDocumentListExecutionResult> -->
<!-- CODE-REF: MiApp.Repository.Repositorio.GestorDocumental.ContextoDocumental.IContextoDocumentalRepository.ResolveWorkflowTaskAsync(System.String,System.Int32,System.Int32,System.String,System.Threading.CancellationToken) : System.Threading.Tasks.Task<MiApp.Repository.Repositorio.GestorDocumental.ContextoDocumental.WorkflowTaskContextQueryResult> -->
<!-- CODE-REF: MiApp.Repository.Repositorio.GestorDocumental.ContextoDocumental.IContextoDocumentalRepository.ResolveWorkflowCabinetAsync(MiApp.Repository.Repositorio.GestorDocumental.ContextoDocumental.WorkflowTaskContext,System.String,System.String,System.Threading.CancellationToken) : System.Threading.Tasks.Task<MiApp.Repository.Repositorio.GestorDocumental.ContextoDocumental.ContextoDocumentalQueryResult> -->

```mermaid
sequenceDiagram
  actor Cliente as EXT: Cliente
  participant API as CODE: ListaDocumentosRadicadosOperacionalController
  participant S as CODE: IListaDocumentosRadicadosOperacionalService
  participant C as CODE: IContextoDocumentalRadicadoService
  participant R as CODE: IContextoDocumentalRepository
  participant L as CODE: IListaDocumentosRadicadosRepository
  Cliente->>API: POST query (WORKFLOW, ruta, tarea)
  API->>API: validar JWT, login y defaulaliaswf
  API->>S: QueryAsync(request, identidad, aliases, login, requestId, CT)
  S->>C: ResolveAsync(contexto WORKFLOW)
  C->>R: ResolveWorkflowTaskAsync(radicado, ruta, tarea, workflowAlias, CT)
  R->>R: validar ruta y nombre de tabla seguro
  R->>R: leer tarea canónica en estados_tarea_workflow y DAT_ADIC_TAR{ruta}
  R-->>C: tarea, radicado, gabinete, usuario, actividad y estados
  C->>C: validar identidad, actividad y estados comunes
  alt WORKFLOW_INBOX
    C->>C: exigir TipoActividad=ENLASE o EstadoModuloRadicado=0
  else GESTION_RESPUESTA
    C->>C: exigir EstadoModuloRadicado=1
  end
  alt GESTION_RESPUESTA y asignación no directa
    C-->>S: Forbidden
    S-->>Cliente: 403 GD_OPERATIONAL_DOCUMENT_LIST_FORBIDDEN
  else WORKFLOW_INBOX y tarea ajena
    C-->>S: Forbidden
    S-->>Cliente: 403 GD_OPERATIONAL_DOCUMENT_LIST_FORBIDDEN
  else mismatch o ambigüedad
    R-->>S: Conflict
    S-->>Cliente: 409 GD_OPERATIONAL_DOCUMENT_CONTEXT_CONFLICT
  else asignación autorizada
    C->>R: ResolveWorkflowCabinetAsync(task, workflowAlias, documentAlias, CT)
    R-->>C: contexto único y ENLASE válido
    S->>L: SolicitaDocumentosRelacionadosAsync(request canónico, alias documental)
    L-->>S: filas y total
    S-->>Cliente: 200 AppResponses tabla/filas con capacidades por fila
  end
```

No existe fallback a RADICACION. `Tipo` es incompatible con WORKFLOW; ruta y tarea son obligatorias. `wf_gestion_tarea_usuario` no concede acceso: solo puede usarse en pruebas para demostrar que el historial no sustituye la asignación vigente.
