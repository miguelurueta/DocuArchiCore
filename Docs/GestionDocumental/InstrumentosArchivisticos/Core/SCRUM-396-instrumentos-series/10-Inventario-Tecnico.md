# Inventario técnico verificado

Rutas relativas a la raíz del repositorio indicado. `No aplica` se usa donde no existe entrada, retorno o dependencia adicional.

## API

| Tipo | Ruta del archivo | Clase o interfaz | Nombre exacto | Parámetros y tipos | Retorno | Descripción | Relaciones o dependencias |
|---|---|---|---|---|---|---|---|
| API GET `/api/instrumentos-archivisticos/{idInstrumento:int}/series`; `[Authorize]`; 200/400/401/403/404 | `DocuArchi.Api: Controllers/GestionDocumental/InstrumentosArchivisticos/InstrumentosArchivisticosController.cs` | `InstrumentosArchivisticosController` | `ListSeries` | Path `int idInstrumento`; DTO entrada: No aplica | `Task<ActionResult<AppResponses<IReadOnlyList<InstrumentoArchivisticoSerieDto>>>>` | Lista series autorizadas | `ICurrentUserService`, `IInstrumentoArchivisticoQueryService` |
| Constructor | misma ruta | `InstrumentosArchivisticosController` | `.ctor` | `IInstrumentoArchivisticoQueryService service, ICurrentUserService currentUser, ILogger<InstrumentosArchivisticosController> logger` | instancia | Inyección de dependencias | ASP.NET Core DI |
| Función privada estática | misma ruta | `InstrumentosArchivisticosController` | `ResolveHttpStatus<T>` | `AppResponses<T> response` | `int` | Convierte código de aplicación en estado HTTP | `InstrumentoArchivisticoErrorResponseFactory.ResolveHttpStatus` |

## Servicios, repositorio e infraestructura

| Tipo | Ruta del archivo | Clase o interfaz | Nombre exacto | Parámetros y tipos | Retorno | Descripción | Relaciones o dependencias |
|---|---|---|---|---|---|---|---|
| Interfaz | `MiApp.Services: Service/GestorDocumental/InstrumentosArchivisticos/IInstrumentoArchivisticoQueryService.cs` | `IInstrumentoArchivisticoQueryService` | `ListSeriesAsync` | `int idInstrumento, string alias, string requestId` | `Task<AppResponses<IReadOnlyList<InstrumentoArchivisticoSerieDto>>>` | Contrato de aplicación | No aplica |
| Servicio | `MiApp.Services: Service/GestorDocumental/InstrumentosArchivisticos/InstrumentoArchivisticoQueryService.cs` | `InstrumentoArchivisticoQueryService` | `ListSeriesAsync` | igual a interfaz | igual a interfaz | Valida, autoriza, consulta, mapea y sanitiza | Policy, repository, DTO, error factory |
| Record | `MiApp.Services: Service/GestorDocumental/InstrumentosArchivisticos/IInstrumentoArchivisticoScopePolicy.cs` | `InstrumentoArchivisticoScope` | constructor | `bool EsGlobal, int? IdOrganigrama, string ScopeEfectivo, IReadOnlyList<int>? AuthorizedAreaIds=null` | instancia | Alcance calculado | No aplica |
| Interfaz | misma ruta | `IInstrumentoArchivisticoScopePolicy` | `ResolveAsync` | `string alias` | `Task<InstrumentoArchivisticoScope>` | Contrato de autorización | No aplica |
| Policy | misma ruta | `InstrumentoArchivisticoScopePolicy` | `ResolveAsync` | `string alias` | `Task<InstrumentoArchivisticoScope>` | Manager global o áreas del usuario | Current user, repository |
| Constructor | misma ruta | `InstrumentoArchivisticoScopePolicy` | `.ctor` | `ICurrentUserService currentUser, IInstrumentoArchivisticoRepository repository` | instancia | Inyección de autorización y persistencia | DI |
| Interfaz dependiente | `MiApp.Services: Service/Seguridad/Autorizacion/CurrentClaim/CurrentUserService.cs` | `ICurrentUserService` | `HasPermission` | `string v` | `bool` | Comprueba `GA_MANAGER_GESTION` | Claims autenticados |
| Interfaz dependiente | misma ruta | `ICurrentUserService` | `ResolveUsuarioIdOrThrow` | No aplica | `int` | Obtiene ID interno requerido | Claims autenticados |
| Interfaz dependiente | misma ruta | `ICurrentUserService` | `ResolveAliasOrThrow` | No aplica | `string` | Obtiene alias de conexión interno | Claims autenticados |
| Interfaz | `MiApp.Repository: Repositorio/GestorDocumental/InstrumentosArchivisticos/IInstrumentoArchivisticoRepository.cs` | `IInstrumentoArchivisticoRepository` | `GetByIdAsync` | `int idInstrumento, string defaultAlias` | `Task<InstrumentoArchivisticoRow?>` | Busca instrumento para existencia y visibilidad | No aplica |
| Interfaz | misma ruta | misma interfaz | `GetActiveOrganigramaAsync` | `string defaultAlias` | `Task<int?>` | Obtiene organigrama activo de menor ID | No aplica |
| Interfaz | `MiApp.Repository: Repositorio/GestorDocumental/InstrumentosArchivisticos/IInstrumentoArchivisticoRepository.cs` | `IInstrumentoArchivisticoRepository` | `GetAuthorizedAreaIdsAsync` | `int idUsuario, int idOrganigrama, string defaultAlias` | `Task<IReadOnlyList<int>>` | Une principal/adicional e intersecta organigrama | No aplica |
| Interfaz | misma ruta | misma interfaz | `ListSeriesAsync` | `int idInstrumento, IReadOnlyCollection<int>? authorizedAreaIds, string defaultAlias` | `Task<IReadOnlyList<InstrumentoArchivisticoSerieRow>>` | Contrato de consulta | No aplica |
| Repository | `MiApp.Repository: Repositorio/GestorDocumental/InstrumentosArchivisticos/InstrumentoArchivisticoRepository.cs` | `InstrumentoArchivisticoRepository` | `GetAuthorizedAreaIdsAsync` | igual a interfaz | igual a interfaz | Ejecuta tres consultas parametrizadas y calcula unión/intersección | `IDapperCrudEngine` |
| Repository | misma ruta | misma clase | `ListSeriesAsync` | igual a interfaz | igual a interfaz | Sin filtro de área si colección nula; `IN` parametrizado si existe | `IDapperCrudEngine`, `QueryOptions` |
| Repository | misma ruta | misma clase | `.ctor` | `IDapperCrudEngine engine` | instancia | Inyección del motor de datos | DI |
| Repository | misma ruta | misma clase | `GetByIdAsync` | igual a interfaz | igual a interfaz | Proyecta un instrumento por ID | `IDapperCrudEngine`, `QueryOptions` |
| Repository | misma ruta | misma clase | `GetActiveOrganigramaAsync` | igual a interfaz | igual a interfaz | Filtra `ESTADO_ORGANIGRAMA=1`, ordena y limita a uno | `IDapperCrudEngine`, `QueryOptions` |
| Infraestructura | `MiApp.Repository: Repositorio/DataAccess/DapperCrudEngine.cs` | `IDapperCrudEngine` / `DapperCrudEngine` | `GetAllAsync<T>` | `QueryOptions _Option`; `T : class` | `Task<QueryResult<T>>` | Ejecuta las consultas estructuradas usadas por el repositorio | Dapper y conexión por alias |
| Constante de error | `MiApp.Services: Service/GestorDocumental/InstrumentosArchivisticos/InstrumentoArchivisticoErrors.cs` | `InstrumentoArchivisticoErrorCatalog` | `ScopeUnresolved`, `IdInvalid`, `NotFound`, `SeriesListFailed` | No aplica | `string` | Códigos alcanzables por el caso de uso | `InstrumentoArchivisticoErrorDescriptor` |
| Función estática | misma ruta | `InstrumentoArchivisticoErrorCatalog` | `Resolve` | `string? code` | `InstrumentoArchivisticoErrorDescriptor` | Resuelve descriptor; desconocido cae en `ReadFailed` | Catálogo interno |
| Record | misma ruta | `InstrumentoArchivisticoErrorDescriptor` | `.ctor` | `string Code, string Type, string Field, string UserMessage, int HttpStatus, string MetaStatus` | instancia | Describe error público estable | No aplica |
| Factory estática | misma ruta | `InstrumentoArchivisticoErrorResponseFactory` | `Build<T>` | `string code, string? requestId, string? technicalDetail=null` | `AppResponses<T>` | Construye error sanitizado | `AppError`, `AppMeta` |
| Factory estática | misma ruta | misma clase | `ResolveHttpStatus` | `string? code` | `int` | Traduce código a HTTP | catálogo |
| Factory estática | misma ruta | misma clase | `Sanitize` | `string? value` | `string` | Redacta rutas, SQL y secretos; limita a 300 caracteres | `Regex` |
| DI | `DocuArchi.Api: Infrastructure/DependencyInjection/InstrumentosArchivisticosServiceCollectionExtensions.cs` | `InstrumentosArchivisticosServiceCollectionExtensions` | `AddInstrumentosArchivisticos` | `IServiceCollection services, IConfiguration configuration` | `IServiceCollection` | Registros scoped existentes cubren las extensiones | Interfaces/implementaciones |

## DTOs y filas

| Tipo | Ruta del archivo | Clase o interfaz | Nombre exacto | Parámetros y tipos | Retorno | Descripción | Relaciones o dependencias |
|---|---|---|---|---|---|---|---|
| DTO salida | `MiApp.DTOs: DTOs/GestorDocumental/InstrumentosArchivisticos/InstrumentoArchivisticoSerieDtos.cs` | `InstrumentoArchivisticoSerieDto` | propiedades | `IdSerie:int` requerido; `CodigoSerie:string` requerido; `NombreSerie:string` requerido; `IdInstrumento:int` requerido; `IdArea:int?` opcional; `Seleccionable:bool` requerido | JSON con nombres camelCase explícitos | Contrato público; sin validadores de entrada | `JsonPropertyName` |
| Fila interna | `MiApp.Repository: Repositorio/GestorDocumental/InstrumentosArchivisticos/IInstrumentoArchivisticoRepository.cs` | `InstrumentoArchivisticoSerieRow` | propiedades | `IdSerie:int`; `ConsecutivoSerie:int`; `NombreSerie:string?`; `IdInstrumento:int`; `IdArea:int?`; `EstadoPublicoSerie:int` | objeto interno | Proyección de `series_documentales` | Repository |
| Fila interna | `MiApp.Repository: Repositorio/GestorDocumental/InstrumentosArchivisticos/IInstrumentoArchivisticoRepository.cs` | `InstrumentoArchivisticoRow` | propiedades | `IdInstrumento:int`; `NombreInstrumento:string?`; `IdTipoInstrumento:int`; `IdOrganigrama:int?`; `EstadoInstrumento:int`; `Descripcion:string?` | objeto interno | Proyección usada para existencia/visibilidad | Repository |
| Fila interna | `MiApp.Repository: Repositorio/GestorDocumental/InstrumentosArchivisticos/InstrumentoArchivisticoRepository.cs` | `UserAreaRow` | propiedad `IdArea` | `int` | objeto interno | Proyección de área principal, adicional y válida | Repository |
| Fila interna | misma ruta | `ActiveOrganigramaRow` (internal) | propiedad `IdOrganigrama` | `int` | objeto interno | Proyección del organigrama activo | Repository |

## Delimitación y pendientes

El inventario es completo para el flujo implementado por `GET .../{idInstrumento}/series`, incluidas sus dependencias invocadas directamente. Se excluyen los métodos preexistentes `List`, `GetById`, `ListAsync` y los demás módulos de la solución porque no participan en este caso de uso. No se agregaron piezas en `MiApp.Models`.

La ejecución E2E verificó la existencia y correspondencia funcional de las tablas sobre la base local. Quedan sin certificar desde el repositorio las claves, índices, restricciones y uniformidad del esquema en otros ambientes, al no existir DDL versionado completo. La prueba documental valida metadatos .NET compilados, no el esquema MySQL.
