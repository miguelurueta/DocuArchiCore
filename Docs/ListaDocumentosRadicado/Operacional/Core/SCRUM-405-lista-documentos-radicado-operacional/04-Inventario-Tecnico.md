# Inventario técnico canónico

Inventario base de SCRUM-405/SCRUM-407. Tras SCRUM-503, el inventario completo vigente es [19-Inventario-Tecnico.md de la ampliación](../SCRUM-503-listado-documental-permisos-acciones/19-Inventario-Tecnico.md): incluye cinco resolutores, nuevas referencias de DTOs/Models, helpers de menú/diagnóstico y firmas actuales. Las tablas siguientes conservan el alcance base y no certifican por sí solas el conjunto ampliado. Diagramas y casos actuales permanecen en la carpeta propia SCRUM-503.

## Alcance verificado

La revisión cubre exclusivamente la consulta operacional de documentos relacionados implementada para SCRUM-405/SCRUM-407. Los repositorios inspeccionados son `DocuArchi.Api`, `MiApp.Services`, `MiApp.Repository`, `MiApp.DTOs`, `MiApp.Models` y el coordinador `DocuArchiCore`. Las rutas son relativas a la raíz del repositorio indicado.

Quedan fuera del alcance la mutación, descarga, visualización, asignación de tareas y el frontend ejecutable. Las acciones del contrato de tabla son metadatos para el cliente. No existe bifurcación por rol manager: la autorización depende de claims, propiedad del radicado o asignación vigente de la tarea.

## Convención

- `CODE:` es un símbolo compilado validado automáticamente.
- `EXT:` es un actor o sistema externo y se excluye de resolución.
- `CONCEPT:` es una regla, estado o resultado conceptual.
- `No aplica` indica que la columna no corresponde al elemento.

## Endpoint y composición

| Tipo | Ruta del archivo | Clase o interfaz | Nombre exacto | Parámetros y tipos | Retorno | Descripción | Relaciones o dependencias |
|---|---|---|---|---|---|---|---|
| Endpoint (`DocuArchi.Api`) | `Controllers/GestorDocumental/Documentos/ListaDocumentosRadicadosOperacionalController.cs` | `CODE: ListaDocumentosRadicadosOperacionalController` | `POST /api/GestorDocumental/Documentos/ListaDocumentosRadicadosOperacional/query` / `Query` | Body `ListaDocumentosRadicadosTreeQueryRequestDto`; `CancellationToken` | `Task<ActionResult<AppResponses<object>>>` | Requiere `[Authorize]`. Extrae `usuarioid`, `defaulalias`, `defaulaliaswf`, login e `IdUsuarioRadicador`; delega y conserva el HTTP del servicio. | `IListaDocumentosRadicadosOperacionalService.QueryAsync` |
| Registro DI (`DocuArchi.Api`) | `Infrastructure/DependencyInjection/GestorDocumentalServiceCollectionExtensions.cs` | `CODE: GestorDocumentalServiceCollectionExtensions` | `AddGestorDocumental` | `IServiceCollection services`, `IConfiguration configuration` | `IServiceCollection` | Registra servicio operacional, resolutores y repositorios. | Servicios y repositorios inventariados |
| OpenAPI (`DocuArchi.Api`) | `Infrastructure/Swagger/ListaDocumentosRadicadosOperacionalOperationFilter.cs` | `CODE: ListaDocumentosRadicadosOperacionalOperationFilter` | `Apply` | `OpenApiOperation operation`, `OperationFilterContext context` | `void` | Documenta los tres contextos, default de Gestión de Respuesta, ejemplos y estados HTTP reales. | Registrado por `Program.cs` en SwaggerGen |

## Servicios y funciones

| Tipo | Ruta del archivo | Clase o interfaz | Nombre exacto | Parámetros y tipos | Retorno | Descripción | Relaciones o dependencias |
|---|---|---|---|---|---|---|---|
| Interfaz (`MiApp.Services`) | `Service/GestorDocumental/Documentos/ListaDocumentosRadicados/ListaDocumentosRadicadosOperacionalService.cs` | `CODE: IListaDocumentosRadicadosOperacionalService` | `QueryAsync` | `ListaDocumentosRadicadosTreeQueryRequestDto request`, `int usuarioId`, `string defaultDbAlias`, `string? defaultWorkflowDbAlias`, `string usuarioLogin`, `int? usuarioRadicadorId`, `string requestId`, `string ipAddress`, `CancellationToken cancellationToken` | `Task<OperationalDocumentListExecutionResult>` | Contrato de aplicación de la consulta operacional. | `ListaDocumentosRadicadosOperacionalService` |
| Servicio (`MiApp.Services`) | misma ruta anterior | `CODE: ListaDocumentosRadicadosOperacionalService` | `QueryAsync` | Igual a la interfaz | `Task<OperationalDocumentListExecutionResult>` | Valida y normaliza, resuelve contexto canónico, rechaza manipulación, consulta documentos, calcula `CanDelete` por fila y construye la respuesta. | Context service, repository, restriction pipeline, logger |
| Catálogo (`MiApp.Services`) | misma ruta anterior | `CODE: OperationalDocumentListErrorCatalog` | `Resolve` | `string code` | `OperationalDocumentListErrorDescriptor` | Mapea códigos estables a HTTP, tipo, campo y mensaje. | Fábrica de errores |
| Fábrica (`MiApp.Services`) | misma ruta anterior | `CODE: OperationalDocumentListErrorResponseFactory` | `Create` | `string code`, `string requestId`, `string? field`, `string? userMessage` | `OperationalDocumentListExecutionResult` | Construye el sobre `AppResponses<object>` de error. | Catálogo de errores |
| Interfaz (`MiApp.Services`) | `Service/GestorDocumental/ContextoDocumental/ContextoDocumentalService.cs` | `CODE: IContextoDocumentalRadicadoService` | `ResolveAsync` | `ContextoDocumentalRequest request`, `CancellationToken cancellationToken` | `Task<ContextoDocumentalServiceResult>` | Frontera de resolución segura de contexto. | `ContextoDocumentalRadicadoService` |
| Servicio (`MiApp.Services`) | misma ruta anterior | `CODE: ContextoDocumentalRadicadoService` | `ResolveAsync` | `ContextoDocumentalRequest request`, `CancellationToken cancellationToken` | `Task<ContextoDocumentalServiceResult>` | Selecciona resolutor por `ResolutionSource`; no existe fallback. | Resolutores RADICACION y WORKFLOW |
| Resolutor (`MiApp.Services`) | misma ruta anterior | `CODE: RadicacionContextResolver` | `ResolveAsync` | `ContextoDocumentalRequest request`, `CancellationToken cancellationToken` | `Task<ContextoDocumentalServiceResult>` | Resuelve por radicado y propietario autenticado. | `IContextoDocumentalRepository` |
| Resolutor (`MiApp.Services`) | misma ruta anterior | `CODE: WorkflowContextResolver` | `ResolveAsync` | `ContextoDocumentalRequest request`, `CancellationToken cancellationToken` | `Task<ContextoDocumentalServiceResult>` | Valida identidad, ruta/tarea/radicado, actividad, estados, modo y asignación directa vigente. El historial no concede acceso. | `IContextoDocumentalRepository` |
| Mapper (`MiApp.Services`) | `Service/GestorDocumental/Documentos/ListaDocumentosRadicados/ListaDocumentosRadicadoService.cs` | `CODE: ListaDocumentosRadicadoService` | `MapRows` | `IEnumerable<ListaDocumentosRadicadosLegacyRowDto>? data`, `string viewMode`, `string? nombreGabinete`, `string? sourceModule`, `IReadOnlyDictionary<long,bool>? deleteCapabilities`, `bool includeSourceModuleWhenDenied` | `List<UiRowDto>` | Proyecta filas heredadas, metadatos y capacidades. | DTO UI |
| Builder (`MiApp.Services`) | misma ruta anterior | `CODE: ListaDocumentosRadicadoService` | `BuildTable` | `ListaDocumentosRadicadosTreeQueryRequestDto req`, `List<UiRowDto> rows`, `int totalRecords`, `bool deleteActionsAvailable`, `bool addActionsAvailable` | `DynamicUiTableDto` | Construye configuración y filas para vista plana o jerárquica. | Mapper y DTO UI |

## Repositorios y SQL

| Tipo | Ruta del archivo | Clase o interfaz | Nombre exacto | Parámetros y tipos | Retorno | Descripción | Relaciones o dependencias |
|---|---|---|---|---|---|---|---|
| Interfaz (`MiApp.Repository`) | `Repositorio/GestorDocumental/ContextoDocumental/IContextoDocumentalRepository.cs` | `CODE: IContextoDocumentalRepository` | `ResolveRadicacionAsync` | `string radicado`, `string? tipo`, `string defaultDbAlias`, `CancellationToken cancellationToken`, `int? usuarioRadicadorId` | `Task<ContextoDocumentalQueryResult>` | Resuelve gabinete/campo por radicado y propietario cuando se informa. | `ContextoDocumentalRepository` |
| Interfaz (`MiApp.Repository`) | misma ruta anterior | misma interfaz | `ResolveWorkflowTaskAsync` | `string radicado`, `int idRutaWorkflow`, `int idTareaWorkflow`, `string workflowDbAlias`, `CancellationToken cancellationToken` | `Task<WorkflowTaskContextQueryResult>` | Lee tarea canónica de `estados_tarea_workflow` y `DAT_ADIC_TAR{ruta}`. | `ContextoDocumentalRepository` |
| Interfaz (`MiApp.Repository`) | misma ruta anterior | misma interfaz | `ResolveWorkflowCabinetAsync` | `WorkflowTaskContext workflowTask`, `string workflowDbAlias`, `string documentDbAlias`, `CancellationToken cancellationToken` | `Task<ContextoDocumentalQueryResult>` | Resuelve gabinete y confirma campo `ENLASE`. | `ContextoDocumentalRepository` |
| Implementación (`MiApp.Repository`) | misma ruta anterior | `CODE: ContextoDocumentalRepository` | métodos anteriores | Firmas iguales a la interfaz | Retornos iguales a la interfaz | Ejecuta SQL parametrizado; solo interpola el sufijo de tabla derivado de una ruta numérica validada. | `IDapperCrudEngine` |
| Interfaz (`MiApp.Repository`) | `Repositorio/GestorDocumental/Documentos/ListaDocumentosRadicados/IListaDocumentosRadicadosRepository.cs` | `CODE: IListaDocumentosRadicadosRepository` | `SolicitaDocumentosRelacionadosAsync` | `ListaDocumentosRadicadosTreeQueryRequestDto req`, `string defaultDbAlias` | `Task<AppResponses<ListaDocumentosRadicadosQueryResultDto>>` | Consulta documentos con `ENLASE` igual al radicado canónico; aplica `documentsOnly`, filtros/orden permitidos y paginación. | `ListaDocumentosRadicadosRepository` |
| Implementación (`MiApp.Repository`) | misma ruta anterior | `CODE: ListaDocumentosRadicadosRepository` | `SolicitaDocumentosRelacionadosAsync` | Igual a la interfaz | Igual a la interfaz | Materializa filas y total con el contexto ya canonizado por el servicio. | `IDapperCrudEngine`, DTOs |

## Modelos de política

| Tipo | Ruta del archivo | Clase o interfaz | Nombre exacto | Parámetros y tipos | Retorno | Descripción | Relaciones o dependencias |
|---|---|---|---|---|---|---|---|
| Modelo (`MiApp.Models`) | `Models/GestorDocumental/ContextoDocumental/ContextoDocumentalModels.cs` | `CODE: ContextoDocumentalCandidate` | propiedades de contexto | Identificadores, `NombreGabinete`, `CampoRadicado`, `Radicado`, origen | No aplica | Resultado canónico interno que evita usar autoridad aportada por el body. | Context service y repository |
| Catálogo (`MiApp.Models`) | misma ruta anterior | `CODE: ContextoDocumentalPolicyCatalog` | constantes y validadores | `string?` según función | `bool` o valor de catálogo | Define fuentes, campo `ENLASE` y alcance `documentsOnly` soportados. | Servicio operacional y resolutores |
| Modelo (`MiApp.Models`) | `Models/GestorDocumental/EliminarDocumento/StorageDeleteRestrictionContext.cs` | `CODE: StorageDeleteRestrictionContext` | propiedades de evaluación | documento, gabinete, fuente efectiva, identidad, aliases, request e IP | No aplica | Entrada por fila al pipeline que calcula la capacidad, sin ejecutar borrado. | `IStorageDeleteRestrictionPipeline` |

## DTOs y contratos

| Tipo | Ruta del archivo | Clase o interfaz | Nombre exacto | Parámetros y tipos | Retorno | Descripción | Relaciones o dependencias |
|---|---|---|---|---|---|---|---|
| DTO entrada (`MiApp.DTOs`) | `DTOs/GestorDocumental/Documentos/ListaDocumentosRadicados/ListaDocumentosRadicadosDtos.cs` | `CODE: ListaDocumentosRadicadosTreeQueryRequestDto` | `Radicado` | `string` | No aplica | Obligatorio operacional y no vacío; se contrasta con contexto canónico. | Controller/servicio |
| DTO entrada (`MiApp.DTOs`) | misma ruta anterior | misma clase | `ResolutionSource` | `string` | No aplica | Obligatorio: `RADICACION` o `WORKFLOW`. | Selección de resolutor |
| DTO entrada (`MiApp.DTOs`) | misma ruta anterior | misma clase | `Tipo` | `string?` | No aplica | Requerido por RADICACION según política; incompatible con WORKFLOW. | Resolutor RADICACION |
| DTO entrada (`MiApp.DTOs`) | misma ruta anterior | misma clase | `IdRutaWorkflow`, `IdTareaWorkflow` | `int?`, `int?` | No aplica | Obligatorios y positivos para WORKFLOW; incompatibles con RADICACION. | Resolutor WORKFLOW |
| DTO entrada (`MiApp.DTOs`) | misma ruta anterior | misma clase | `WorkflowAccessMode` | `string?` | No aplica | En WORKFLOW acepta `GESTION_RESPUESTA` o `WORKFLOW_INBOX`. | Política Workflow |
| DTO entrada (`MiApp.DTOs`) | misma ruta anterior | misma clase | `SourceModule` | `string` | No aplica | WORKFLOW exige `WORKFLOW`; RADICACION acepta `RADICACION` y compatibilidad `PRODUCCION`, normalizada públicamente a `RADICACION`. | `DeleteSourceModuleCatalog` |
| DTO entrada (`MiApp.DTOs`) | misma ruta anterior | misma clase | `NombreGabinete`, `CampoRadicado` | `string?`, `string?` | No aplica | Opcionales solo para contraste; contradicción produce 409 y el backend impone valores canónicos. | Context service |
| DTO entrada (`MiApp.DTOs`) | misma ruta anterior | misma clase | `DocumentRelationScope` | `string` | No aplica | Solo `documentsOnly`; otro valor produce 422. | Servicio/repository |
| DTO entrada (`MiApp.DTOs`) | misma ruta anterior | misma clase | `Page`, `PageSize`, `IncludeConfig`, `StructuredFilters` | `int`, `int`, `bool`, `List<WorkflowStructuredFilterDto>` | No aplica | Página positiva, tamaño dentro del límite; controla tabla/filas y filtros permitidos. | Repository/builder |
| DTO repository (`MiApp.DTOs`) | misma ruta anterior | `CODE: ListaDocumentosRadicadosQueryResultDto` | `Rows`, `TotalRecords` | `IReadOnlyList<ListaDocumentosRadicadosLegacyRowDto>`, `int` | No aplica | Resultado tipado del repository. | Servicio operacional |
| DTO fila (`MiApp.DTOs`) | misma ruta anterior | `CODE: ListaDocumentosRadicadosLegacyRowDto` | `ID`, `DBT`, `PAG`, `TIPODOCUMENTO`, `ESTADO_FIRMA_DIGITAL`, `ENLASE` | `long`, `int`, `int`, `string`, `string`, `string?` | No aplica | Proyección de almacenamiento transformada a `UiRowDto`. | `MapRows` |
| Resultado (`MiApp.Services`) | `Service/GestorDocumental/Documentos/ListaDocumentosRadicados/ListaDocumentosRadicadosOperacionalService.cs` | `CODE: OperationalDocumentListExecutionResult` | `HttpStatus`, `Response` | `int`, `AppResponses<object>` | No aplica | Acopla estado HTTP y sobre uniforme. | Controller |
| Sobre salida (`MiApp.DTOs`) | `DTOs/Utilidades/AppResponses.cs` | `CODE: AppResponses<object>` | `success`, `message`, `data`, `meta`, `errors` | `bool`, `string`, `object`, `AppMeta`, colección de errores | No aplica | En éxito `data` es tabla dinámica o filas; en error incluye código, campo y `RequestId`. | Controller/frontend |

## Matriz de resultados

| HTTP | Código | Condición |
|---:|---|---|
| 200 | No aplica | Contexto autorizado; puede devolver filas o `Rows: []`. |
| 400 | `GD_OPERATIONAL_DOCUMENT_LIST_INVALID_REQUEST` | Forma, claims o combinación inválida. |
| 401 | No aplica (middleware) | JWT ausente o inválido. |
| 403 | `GD_OPERATIONAL_DOCUMENT_LIST_FORBIDDEN` | Radicado no propio o tarea sin asignación/actividad/estado autorizado. |
| 404 | `GD_OPERATIONAL_DOCUMENT_CONTEXT_NOT_FOUND` | Contexto inexistente. |
| 409 | `GD_OPERATIONAL_DOCUMENT_CONTEXT_CONFLICT` | Body contradice contexto canónico o ambigüedad. |
| 422 | `GD_OPERATIONAL_DOCUMENT_SCOPE_UNSUPPORTED` | Alcance no soportado. |
| 500 | `GD_OPERATIONAL_DOCUMENT_LIST_UNEXPECTED` | Fallo inesperado o de repository. |

La prueba automática garantiza existencia y correspondencia estructural de documentos, tipos, propietarios, métodos, sobrecargas, parámetros, retornos y propiedades declaradas. No demuestra por sí sola fidelidad conductual completa ni cobertura exhaustiva; esa evidencia corresponde a pruebas unitarias, integración y E2E live de `07-Pruebas.md`.
