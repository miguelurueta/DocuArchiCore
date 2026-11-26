# Secuencia técnica implementada

Alcance base SCRUM-405/SCRUM-407, conservado como antecedente. Para los cinco resolutores y menú ampliado ver [diagrama vigente SCRUM-503](../../SCRUM-503-listado-documental-permisos-acciones/Diagramas/02-Secuencia.md), [inventario actual](../../SCRUM-503-listado-documental-permisos-acciones/19-Inventario-Tecnico.md) y [contrato](../05-Contratos-Api.md). Esta actualización no atribuye los resultados históricos a la ampliación.


Convención: `CODE:` identifica un símbolo compilado y exigido por `diagram-contract.json`; `EXT:` es un actor externo; `CONCEPT:` es una decisión o resultado conceptual y no se resuelve contra código. Los comentarios `CODE-REF` contienen la firma canónica que valida la prueba automática.

```mermaid
sequenceDiagram
  actor Cliente as EXT:Cliente HTTP
  participant C as CODE:ListaDocumentosRadicadosOperacionalController
  participant S as CODE:IListaDocumentosRadicadosOperacionalService
  participant M as CODE:DeleteSourceModuleCatalog
  participant X as CODE:IContextoDocumentalRadicadoService
  participant R as CODE:IContextoDocumentalRepository
  participant L as CODE:IListaDocumentosRadicadosRepository
  participant P as CODE:IStorageDeleteRestrictionPipeline
  Cliente->>C: POST query(request, cancellationToken)
  alt JWT inválido
    C-->>Cliente: HTTP 401 por middleware
  else claims obligatorios ausentes o inválidos
    C-->>Cliente: HTTP 403 GD_OPERATIONAL_DOCUMENT_LIST_FORBIDDEN
  else identidad resoluble
    C->>S: QueryAsync(request, usuarioId, defaultDbAlias, defaultWorkflowDbAlias, usuarioLogin, usuarioRadicadorId, requestId, ipAddress, cancellationToken)
    alt request inválido
      S-->>C: 400 GD_OPERATIONAL_DOCUMENT_LIST_INVALID_REQUEST
    else scope distinto de documentsOnly
      S-->>C: 422 GD_OPERATIONAL_DOCUMENT_SCOPE_UNSUPPORTED
    else fuente y resolver incompatibles
      S-->>C: 409 GD_OPERATIONAL_DOCUMENT_CONTEXT_CONFLICT
    else solicitud normalizada
      S->>M: TryNormalizePublicSource(sourceModule, out publicSource)
      M-->>S: fuente pública normalizada
      S->>M: TryNormalize(publicSource, out effectivePolicySource)
      M-->>S: RADICACION se evalúa como PRODUCCION
      S->>X: ResolveAsync(ContextoDocumentalRequest, cancellationToken)
      alt RADICACION
        X->>R: ResolveRadicacionAsync(radicado, tipo, defaultAlias, cancellationToken, usuarioId)
      else WORKFLOW
        X->>R: ResolveWorkflowTaskAsync(radicado, idRutaWorkflow, idTareaWorkflow, workflowAlias, cancellationToken)
        R-->>X: WorkflowTaskContextQueryResult
        X->>X: validar identidad, estados, actividad y WorkflowAccessMode
        X->>R: ResolveWorkflowCabinetAsync(task, workflowAlias, documentAlias, cancellationToken)
      end
      R-->>X: ContextoDocumentalQueryResult
      X-->>S: ContextoDocumentalServiceResult
      alt contexto 403, 404, 409 o 500
        S-->>C: OperationalDocumentListExecutionResult con error sanitizado
      else contexto Ready y gabinete/campo coincidentes
        S->>L: SolicitaDocumentosRelacionadosAsync(request, defaultDbAlias)
        L-->>S: AppResponses de ListaDocumentosRadicadosQueryResultDto
        loop cada fila real
          S->>P: EvaluateAsync(StorageDeleteRestrictionContext, cancellationToken)
          P-->>S: StorageDeleteRestrictionResult
        end
        S-->>C: HTTP 200 y AppResponses de object
      else gabinete o campo en conflicto
        S-->>C: 409 GD_OPERATIONAL_DOCUMENT_CONTEXT_CONFLICT
      end
    end
    C-->>Cliente: StatusCode(result.HttpStatus, result.Response)
  end
```

<!-- CODE-REF: DocuArchi.Api.Controllers.GestorDocumental.Documentos.ListaDocumentosRadicadosOperacionalController.Query(MiApp.DTOs.DTOs.GestorDocumental.Documentos.ListaDocumentosRadicados.ListaDocumentosRadicadosTreeQueryRequestDto,System.Threading.CancellationToken) : System.Threading.Tasks.Task<Microsoft.AspNetCore.Mvc.ActionResult<MiApp.DTOs.DTOs.Utilidades.AppResponses<System.Object>>> -->
<!-- CODE-REF: MiApp.Services.Service.GestorDocumental.EliminarDocumento.Restriction.DeleteSourceModuleCatalog.TryNormalizePublicSource(System.String?,System.String&) : System.Boolean -->
<!-- CODE-REF: MiApp.Services.Service.GestorDocumental.EliminarDocumento.Restriction.DeleteSourceModuleCatalog.TryNormalize(System.String?,System.String&) : System.Boolean -->
<!-- CODE-REF: MiApp.Services.Service.GestorDocumental.Documentos.ListaDocumentosRadicados.IListaDocumentosRadicadosOperacionalService.QueryAsync(MiApp.DTOs.DTOs.GestorDocumental.Documentos.ListaDocumentosRadicados.ListaDocumentosRadicadosTreeQueryRequestDto,System.Int32,System.String,System.String?,System.String,System.Nullable<System.Int32>,System.String,System.String,System.Threading.CancellationToken) : System.Threading.Tasks.Task<MiApp.Services.Service.GestorDocumental.Documentos.ListaDocumentosRadicados.OperationalDocumentListExecutionResult> -->
<!-- CODE-REF: MiApp.Services.Service.GestorDocumental.ContextoDocumental.IContextoDocumentalRadicadoService.ResolveAsync(MiApp.Services.Service.GestorDocumental.ContextoDocumental.ContextoDocumentalRequest,System.Threading.CancellationToken) : System.Threading.Tasks.Task<MiApp.Services.Service.GestorDocumental.ContextoDocumental.ContextoDocumentalServiceResult> -->
<!-- CODE-REF: MiApp.Repository.Repositorio.GestorDocumental.ContextoDocumental.IContextoDocumentalRepository.ResolveRadicacionAsync(System.String,System.String?,System.String,System.Threading.CancellationToken,System.Nullable<System.Int32>) : System.Threading.Tasks.Task<MiApp.Repository.Repositorio.GestorDocumental.ContextoDocumental.ContextoDocumentalQueryResult> -->
<!-- CODE-REF: MiApp.Repository.Repositorio.GestorDocumental.ContextoDocumental.IContextoDocumentalRepository.ResolveWorkflowTaskAsync(System.String,System.Int32,System.Int32,System.String,System.Threading.CancellationToken) : System.Threading.Tasks.Task<MiApp.Repository.Repositorio.GestorDocumental.ContextoDocumental.WorkflowTaskContextQueryResult> -->
<!-- CODE-REF: MiApp.Repository.Repositorio.GestorDocumental.ContextoDocumental.IContextoDocumentalRepository.ResolveWorkflowCabinetAsync(MiApp.Repository.Repositorio.GestorDocumental.ContextoDocumental.WorkflowTaskContext,System.String,System.String,System.Threading.CancellationToken) : System.Threading.Tasks.Task<MiApp.Repository.Repositorio.GestorDocumental.ContextoDocumental.ContextoDocumentalQueryResult> -->
<!-- CODE-REF: MiApp.Repository.Repositorio.GestorDocumental.Documentos.ListaDocumentosRadicados.IListaDocumentosRadicadosRepository.SolicitaDocumentosRelacionadosAsync(MiApp.DTOs.DTOs.GestorDocumental.Documentos.ListaDocumentosRadicados.ListaDocumentosRadicadosTreeQueryRequestDto,System.String) : System.Threading.Tasks.Task<MiApp.DTOs.DTOs.Utilidades.AppResponses<MiApp.DTOs.DTOs.GestorDocumental.Documentos.ListaDocumentosRadicados.ListaDocumentosRadicadosQueryResultDto>> -->

## Trazabilidad

| Participante | Repositorio y archivo |
|---|---|
| `CODE:ListaDocumentosRadicadosOperacionalController` | DocuArchi.Api — `Controllers/GestorDocumental/Documentos/ListaDocumentosRadicadosOperacionalController.cs` |
| `CODE:IListaDocumentosRadicadosOperacionalService` | MiApp.Services — `Service/GestorDocumental/Documentos/ListaDocumentosRadicados/ListaDocumentosRadicadosOperacionalService.cs` |
| `CODE:DeleteSourceModuleCatalog` | MiApp.Services — `Service/GestorDocumental/EliminarDocumento/Restriction/DeleteSourceModuleCatalog.cs` |
| `CODE:IContextoDocumentalRadicadoService` | MiApp.Services — `Service/GestorDocumental/ContextoDocumental/ContextoDocumentalService.cs` |
| `CODE:IContextoDocumentalRepository` | MiApp.Repository — `Repositorio/GestorDocumental/ContextoDocumental/IContextoDocumentalRepository.cs` |
| `CODE:IListaDocumentosRadicadosRepository` | MiApp.Repository — `Repositorio/GestorDocumental/Documentos/ListaDocumentosRadicados/IListaDocumentosRadicadosRepository.cs` |
| `CODE:IStorageDeleteRestrictionPipeline` | MiApp.Services — `Service/GestorDocumental/EliminarDocumento/Restriction/IStorageDeleteRestrictionPipeline.cs` |
