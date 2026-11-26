# Inventario de funciones

El inventario completo vigente de métodos, propiedades, firmas y dependencias de la ampliación se encuentra en [SCRUM-503 / 19-Inventario-Tecnico.md](../SCRUM-503-listado-documental-permisos-acciones/19-Inventario-Tecnico.md), contrastado con Roslyn y las fuentes compiladas. La tabla siguiente conserva las funciones base de SCRUM-405/SCRUM-407; no es una lista exhaustiva de los cinco resolutores y helpers actuales.

| Repo | Clase/interfaz | Método exacto | Parámetros principales | Retorno | Dependencias |
|---|---|---|---|---|---|
| DocuArchi.Api | `ListaDocumentosRadicadosOperacionalController` | `Query` | `ListaDocumentosRadicadosTreeQueryRequestDto`, `CancellationToken` | `Task<ActionResult<AppResponses<object>>>` | claims, service, `IIpHelper` |
| MiApp.Services | `IListaDocumentosRadicadosOperacionalService` | `QueryAsync` | request, `int usuarioId`, aliases, login, `int? usuarioRadicadorId`, requestId, IP, CT | `Task<OperationalDocumentListExecutionResult>` | contexto, listado, pipeline |
| MiApp.Services | `IContextoDocumentalRadicadoService` | `ResolveAsync` | `ContextoDocumentalRequest`, CT | `Task<ContextoDocumentalServiceResult>` | resolvers |
| MiApp.Services | `RadicacionContextResolver` | `ResolveAsync` | `ContextoDocumentalRequest`, CT | `Task<ContextoDocumentalQueryResult>` | contexto repository |
| MiApp.Services | `WorkflowContextResolver` | `ResolveAsync` | `ContextoDocumentalRequest`, CT | `Task<ContextoDocumentalQueryResult>` | contexto repository |
| MiApp.Services | `ListaDocumentosRadicadoService` | `MapRows` | filas, viewMode, gabinete, source, capacidades opcionales | `List<UiRowDto>` | DTOs existentes |
| MiApp.Services | `ListaDocumentosRadicadoService` | `BuildTable` | request, filas, total, flags delete/add | `DynamicUiTableDto` | constructores Dynamic UI |
| MiApp.Repository | `IContextoDocumentalRepository` | `ResolveRadicacionAsync` | radicado, tipo, usuarioRadicadorId, alias, CT | `Task<ContextoDocumentalQueryResult>` | Dapper/QueryOptions |
| MiApp.Repository | `IContextoDocumentalRepository` | `ResolveWorkflowTaskAsync` | `string radicado`, `int idRutaWorkflow`, `int idTareaWorkflow`, `string workflowAlias`, `CancellationToken` | `Task<WorkflowTaskContextQueryResult>` | Dapper/QueryOptions; tarea y estados canónicos |
| MiApp.Repository | `IContextoDocumentalRepository` | `ResolveWorkflowCabinetAsync` | `WorkflowTaskContext task`, `string workflowAlias`, `string documentAlias`, `CancellationToken` | `Task<ContextoDocumentalQueryResult>` | gabinete y campo `ENLASE` |
| MiApp.Repository | `IContextoDocumentalRepository` | `HasDocumentRelationFieldAsync` | gabinete, alias, CT | `Task<bool>` | `detalle_gabienete` |

La cancelación se propaga como `OperationCanceledException`. Los fallos de persistencia preservan la causa interna y publican solo diagnóstico controlado y sanitizado; no se serializan excepción cruda, SQL o secretos. Se conserva `meta.RequestId` para correlación.

## Controller y composición

`ListaDocumentosRadicadosOperacionalController.Query` obtiene `usuarioid`, `defaulalias`, `defaulaliaswf`, `login` e `IdUsuarioRadicador` desde claims, usa `HttpContext.TraceIdentifier` como correlación y delega sin contener reglas de persistencia. `GestorDocumentalServiceCollectionExtensions` registra controller dependencies, servicio operacional, servicio de contexto, resolvers y repositories con el lifetime definido por el módulo; no se agregan registros ad hoc en `Program.cs`.

## Servicio operacional

`QueryAsync` normaliza paginación, fuente, módulo y scope; valida la combinación RADICACION/WORKFLOW; construye `ContextoDocumentalRequest`; compara cualquier gabinete/campo legacy con la resolución canónica; solicita filas al repository compartido; evalúa `IStorageDeleteRestrictionPipeline.EvaluateAsync` para cada ID real y pasa el diccionario de capacidades a `MapRows`. Finalmente selecciona tabla completa o rows-only según `IncludeConfig` y devuelve `OperationalDocumentListExecutionResult(HttpStatus, Response)`.

La evaluación de una fila no transfiere autorización entre filas. Una restricción negativa, metadata insuficiente o evaluación no concluyente conserva `CanDelete=false`. El mapper conserva ID/gabinete/origen aunque esa capacidad sea falsa; en v2 agrega `Meta.DocumentContext` sin convertirlo en autorización. Los nuevos resolutores y la construcción del menú se describen en el inventario vigente enlazado.

## Resolución y persistencia

`ResolveRadicacionAsync` busca candidatos por radicado y propietario, aplica tipo opcional y distingue recurso inexistente de recurso existente sin acceso. `ResolveWorkflowTaskAsync` valida la ruta y su identificador dinámico, consulta `estados_tarea_workflow` unida a `DAT_ADIC_TAR{ruta}`, preserva cardinalidad y contrasta el radicado. `WorkflowContextResolver` valida identidad, estados y asignación según el modo. `ResolveWorkflowCabinetAsync` y `HasDocumentRelationFieldAsync` resuelven el gabinete y confirman la metadata `ENLASE`.

`SolicitaDocumentosRelacionadosAsync` reutiliza el query del listado: valida gabinete/campo/scope, aplica whitelist de filtros y orden, pagina filas y calcula el total. Un resultado vacío conserva éxito y `TotalRecords=0`.

## Dependencias transversales

- `IClaimValidationService`: lectura tipada de identidad y aliases.
- `IDapperCrudEngine` + `QueryOptions`: acceso parametrizado y controlado.
- `IStorageDeleteRestrictionPipeline`: preautorización por fila con las mismas políticas del DELETE.
- `ILogger`: eventos estructurados sin secretos ni contenido documental.
- `CancellationToken`: propagación HTTP → servicio → contexto/repository.
