# Inventario técnico verificado

## Alcance revisado

Repositorios incluidos: `DocuArchi.Api`, `MiApp.Services`, `MiApp.Repository`, `MiApp.DTOs` y `DocuArchiCore` (pruebas/documentación). `MiApp.Models`, UI y esquema físico de base de datos no tienen implementación nueva y quedan fuera. `IDapperCrudEngine`, identidad y permisos se inventarían solo como dependencias usadas.

## Endpoints

| Tipo | Ruta del archivo | Clase o interfaz | Nombre exacto | Parámetros y tipos | Retorno | Descripción | Relaciones o dependencias |
|---|---|---|---|---|---|---|---|
| API GET `/api/instrumentos-archivisticos` `[Authorize]` | `DocuArchi.Api: Controllers/GestionDocumental/InstrumentosArchivisticos/InstrumentosArchivisticosController.cs` | `InstrumentosArchivisticosController` | `List` | Query `bool soloActivos=true`; DTO entrada: No aplica | `Task<ActionResult<AppResponses<IReadOnlyList<InstrumentoArchivisticoDto>>>>` | Lista por scope efectivo | Query service, current user |
| API GET `/api/instrumentos-archivisticos/{idInstrumento:int}` `[Authorize]` | misma ruta | misma clase | `GetById` | Path `int idInstrumento`; DTO entrada: No aplica | `Task<ActionResult<AppResponses<InstrumentoArchivisticoDetalleDto>>>` | Detalle autorizado | Query service, current user |

## Servicios, repositorios y funciones

| Tipo | Ruta del archivo | Clase o interfaz | Nombre exacto | Parámetros y tipos | Retorno | Descripción | Relaciones o dependencias |
|---|---|---|---|---|---|---|---|
| Interfaz | `MiApp.Services: Service/GestorDocumental/InstrumentosArchivisticos/IInstrumentoArchivisticoQueryService.cs` | `IInstrumentoArchivisticoQueryService` | `ListAsync` | `bool soloActivos, string alias, string requestId` | `Task<AppResponses<IReadOnlyList<InstrumentoArchivisticoDto>>>` | Contrato listado | No aplica |
| Interfaz | misma ruta | misma interfaz | `GetByIdAsync` | `int idInstrumento, string alias, string requestId` | `Task<AppResponses<InstrumentoArchivisticoDetalleDto>>` | Contrato detalle | No aplica |
| Servicio | `MiApp.Services: Service/GestorDocumental/InstrumentosArchivisticos/InstrumentoArchivisticoQueryService.cs` | `InstrumentoArchivisticoQueryService` | constructor | `IInstrumentoArchivisticoRepository repository, IInstrumentoArchivisticoScopePolicy scopePolicy` | instancia | Inyección | Repository, policy |
| Servicio | misma ruta | misma clase | `ListAsync` | igual a interfaz | igual a interfaz | Scope, consulta, mapeo y errores | Policy, repository, factory |
| Servicio | misma ruta | misma clase | `GetByIdAsync` | igual a interfaz | igual a interfaz | Valida ID/pertenencia | Policy, repository, factory |
| Función privada | misma ruta | misma clase | `Map` | `InstrumentoArchivisticoRow row, string scope` | `InstrumentoArchivisticoDto` | Normaliza tipo/estado/scope | DTO, row |
| Función privada | misma ruta | misma clase | `Ok<T>` | `T data, string id` | `AppResponses<T>` | Construye éxito | `AppMeta` |
| Record | `MiApp.Services: Service/GestorDocumental/InstrumentosArchivisticos/IInstrumentoArchivisticoScopePolicy.cs` | `InstrumentoArchivisticoScope` | constructor | `bool EsGlobal, int? IdOrganigrama, string ScopeEfectivo` | instancia | Scope efectivo | No aplica |
| Interfaz | misma ruta | `IInstrumentoArchivisticoScopePolicy` | `ResolveAsync` | `string alias` | `Task<InstrumentoArchivisticoScope>` | Contrato de scope | No aplica |
| Policy | misma ruta | `InstrumentoArchivisticoScopePolicy` | `ResolveAsync` | `string alias` | `Task<InstrumentoArchivisticoScope>` | Manager u organigrama activo | Current user, repository |
| Interfaz | `MiApp.Repository: Repositorio/GestorDocumental/InstrumentosArchivisticos/IInstrumentoArchivisticoRepository.cs` | `IInstrumentoArchivisticoRepository` | `ListAsync` | `int? idOrganigrama, bool soloActivos, string defaultAlias` | `Task<IReadOnlyList<InstrumentoArchivisticoRow>>` | Contrato listado | No aplica |
| Interfaz | misma ruta | misma interfaz | `GetByIdAsync` | `int idInstrumento, string defaultAlias` | `Task<InstrumentoArchivisticoRow?>` | Contrato detalle | No aplica |
| Interfaz | misma ruta | misma interfaz | `GetActiveOrganigramaAsync` | `string defaultAlias` | `Task<int?>` | Contrato organigrama | No aplica |
| Repository | `MiApp.Repository: Repositorio/GestorDocumental/InstrumentosArchivisticos/InstrumentoArchivisticoRepository.cs` | `InstrumentoArchivisticoRepository` | constructor | `IDapperCrudEngine engine` | instancia | Inyección | Dapper engine |
| Repository | misma ruta | misma clase | `ListAsync` | igual a interfaz | igual a interfaz | Filtros/orden con `QueryOptions` | Dapper engine |
| Repository | misma ruta | misma clase | `GetByIdAsync` | igual a interfaz | igual a interfaz | ID, límite 1 | Dapper engine |
| Repository | misma ruta | misma clase | `GetActiveOrganigramaAsync` | igual a interfaz | igual a interfaz | Primer activo ordenado | Dapper engine |
| Catálogo | `MiApp.Services: Service/GestorDocumental/InstrumentosArchivisticos/InstrumentoArchivisticoErrors.cs` | `InstrumentoArchivisticoErrorCatalog` | `Resolve` | `string? code` | `InstrumentoArchivisticoErrorDescriptor` | Descriptor o `ReadFailed` | Diccionario interno |
| Factory | misma ruta | `InstrumentoArchivisticoErrorResponseFactory` | `Build<T>` | `string code, string? requestId, string? technicalDetail=null` | `AppResponses<T>` | Error sanitizado | Catalog, DTO errors |
| Factory | misma ruta | misma clase | `ResolveHttpStatus` | `string? code` | `int` | Código a HTTP | Catalog |
| Factory | misma ruta | misma clase | `Sanitize` | `string? value` | `string` | Redacción sensible | Regex |
| DI | `DocuArchi.Api: Infrastructure/DependencyInjection/InstrumentosArchivisticosServiceCollectionExtensions.cs` | `InstrumentosArchivisticosServiceCollectionExtensions` | `AddInstrumentosArchivisticos` | `IServiceCollection services, IConfiguration configuration` | `IServiceCollection` | Registra repository, policy y service scoped | Interfaces/implementaciones |

## DTOs y modelos internos

| Tipo | Ruta del archivo | Clase o interfaz | Nombre exacto | Parámetros y tipos | Retorno | Descripción | Relaciones o dependencias |
|---|---|---|---|---|---|---|---|
| DTO salida | `MiApp.DTOs: DTOs/GestorDocumental/InstrumentosArchivisticos/InstrumentoArchivisticoDtos.cs` | `InstrumentoArchivisticoDto` | propiedades | `IdInstrumento:int requerido; NombreInstrumento:string requerido; IdTipoInstrumento:int requerido; TipoInstrumento:string requerido; IdOrganigrama:int? opcional; Activo:bool requerido; ScopeEfectivo:string requerido` | JSON | Resumen; `JsonPropertyName`; sin validadores adicionales | No aplica |
| DTO salida | misma ruta | `InstrumentoArchivisticoDetalleDto` | `Descripcion` más heredadas | `Descripcion:string? opcional` | JSON | Detalle | Hereda resumen |
| Fila interna | `MiApp.Repository: Repositorio/GestorDocumental/InstrumentosArchivisticos/IInstrumentoArchivisticoRepository.cs` | `InstrumentoArchivisticoRow` | propiedades | `IdInstrumento:int; NombreInstrumento:string?; IdTipoInstrumento:int; IdOrganigrama:int?; EstadoInstrumento:int; Descripcion:string?` | Objeto | Proyección persistente | Repository |
| Descriptor | `MiApp.Services: Service/GestorDocumental/InstrumentosArchivisticos/InstrumentoArchivisticoErrors.cs` | `InstrumentoArchivisticoErrorDescriptor` | constructor | `string Code, string Type, string Field, string UserMessage, int HttpStatus, string MetaStatus` | Record | Error funcional | Catalog |

## No verificable en este alcance

- La semántica de tablas/columnas legacy se infiere de nombres y E2E; no existe esquema versionado revisado aquí.
- `IConfiguration configuration` está en la firma de DI pero no se usa.
- Solo el 200 está declarado con `ProducesResponseType`; 400/403/404/500 se generan en ejecución.
