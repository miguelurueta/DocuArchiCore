# Secuencia de consulta y resolución

Alcance: lectura/contexto y presentación del menú. Las validaciones de negocio y ejecución pertenecen a cada módulo. [Inventario](../19-Inventario-Tecnico.md), [casos](../20-Casos-De-Uso.md) y [evidencia runtime aislada](../Evidencias/025-resolutores-referencias-pruebas.json).

```mermaid
sequenceDiagram
  participant external_Cliente as Cliente autenticado [external]
  participant code_Controller as ListaDocumentosRadicadosOperacionalController [code]
  participant code_Servicio as ListaDocumentosRadicadosOperacionalService [code]
  participant code_Contexto as IContextoDocumentalRadicadoService [code]
  participant code_Referencia as IReferenciasContextoListadoRepository [code]
  participant code_Repositorio as IListaDocumentosRadicadosRepository [code]
  external_Cliente->>code_Controller: Query(request: MiApp.DTOs.DTOs.GestorDocumental.Documentos.ListaDocumentosRadicados.ListaDocumentosRadicadosTreeQueryRequestDto, cancellationToken: System.Threading.CancellationToken = default): System.Threading.Tasks.Task<Microsoft.AspNetCore.Mvc.ActionResult<MiApp.DTOs.DTOs.Utilidades.AppResponses<object>>>
  code_Controller->>code_Servicio: QueryAsync(request: MiApp.DTOs.DTOs.GestorDocumental.Documentos.ListaDocumentosRadicados.ListaDocumentosRadicadosTreeQueryRequestDto, usuarioId: int, defaultDbAlias: string, defaultWorkflowDbAlias: string?, usuarioLogin: string, usuarioRadicadorId: int?, requestId: string, ipAddress: string, cancellationToken: System.Threading.CancellationToken = default): System.Threading.Tasks.Task<MiApp.Services.Service.GestorDocumental.Documentos.ListaDocumentosRadicados.OperationalDocumentListExecutionResult>
  code_Servicio->>code_Contexto: ResolveAsync(request: MiApp.Services.Service.GestorDocumental.ContextoDocumental.ContextoDocumentalRequest, cancellationToken: System.Threading.CancellationToken): System.Threading.Tasks.Task<MiApp.Services.Service.GestorDocumental.ContextoDocumental.ContextoDocumentalServiceResult>
  Note over code_Contexto,code_Referencia: Ejemplo PRODUCCION. El módulo de origen valida sus reglas de expediente y acciones.
  code_Contexto->>code_Referencia: ResolverReferenciaProduccionAsync(referencia: MiApp.Models.Models.GestorDocumental.ContextoDocumental.ReferenciaOrigenDocumental, alias: string, cancelacion: System.Threading.CancellationToken): System.Threading.Tasks.Task<MiApp.Repository.Repositorio.GestorDocumental.ContextoDocumental.ContextoDocumentalQueryResult>
  code_Referencia-->>code_Contexto: [concept] Referencias persistidas o rechazo técnico
  code_Contexto-->>code_Servicio: [concept] Contexto y causa interna opcional excluida de JSON
  code_Servicio->>code_Repositorio: SolicitaDocumentosRelacionadosAsync(request: MiApp.DTOs.DTOs.GestorDocumental.Documentos.ListaDocumentosRadicados.ListaDocumentosRadicadosTreeQueryRequestDto, defaultDbAlias: string): System.Threading.Tasks.Task<MiApp.DTOs.DTOs.Utilidades.AppResponses<MiApp.DTOs.DTOs.GestorDocumental.Documentos.ListaDocumentosRadicados.ListaDocumentosRadicadosQueryResultDto>>
  Note over code_Servicio,code_Repositorio: Filas y total comparten ID resuelto. WF/RA conservan ENLASE.
  code_Repositorio-->>code_Servicio: [concept] Filas y total o causa interna
  code_Servicio-->>code_Controller: [concept] AppResponses compatible con menú y referencias
  code_Controller-->>external_Cliente: [concept] HTTP compatible y diagnóstico seguro
```

| Nodo | Repo | Ruta | Tipo o motivo |
|---|---|---|---|
| external_Cliente | No aplica | No aplica | Actor fuera de los archivos productivos documentados; interacción HTTP o módulo destino separado. |
| code_Controller | DocuArchi.Api | Controllers/GestorDocumental/Documentos/ListaDocumentosRadicadosOperacionalController.cs | DocuArchi.Api.Controllers.GestorDocumental.Documentos.ListaDocumentosRadicadosOperacionalController |
| code_Servicio | MiApp.Services | Service/GestorDocumental/Documentos/ListaDocumentosRadicados/ListaDocumentosRadicadosOperacionalService.cs | MiApp.Services.Service.GestorDocumental.Documentos.ListaDocumentosRadicados.ListaDocumentosRadicadosOperacionalService |
| code_Contexto | MiApp.Services | Service/GestorDocumental/ContextoDocumental/ContextoDocumentalService.cs | MiApp.Services.Service.GestorDocumental.ContextoDocumental.IContextoDocumentalRadicadoService |
| code_Referencia | MiApp.Repository | Repositorio/GestorDocumental/ContextoDocumental/ReferenciasContextoListadoRepository.cs | MiApp.Repository.Repositorio.GestorDocumental.ContextoDocumental.IReferenciasContextoListadoRepository |
| code_Repositorio | MiApp.Repository | Repositorio/GestorDocumental/Documentos/ListaDocumentosRadicados/IListaDocumentosRadicadosRepository.cs | MiApp.Repository.Repositorio.GestorDocumental.Documentos.ListaDocumentosRadicados.IListaDocumentosRadicadosRepository |
