# Funciones

## ConsultaPreviaRadicadoController.QueryAsync

| Campo | Detalle |
|---|---|
| Ruta | `DocuArchi.Api/Controllers/Radicacion/ConsultaPrevia/ConsultaPreviaRadicadoController.cs` |
| Firma | `Task<ActionResult<AppResponses<DynamicUiTableDto>>> QueryAsync(ConsultaPreviaRadicadoQueryRequestDto request, CancellationToken cancellationToken)` |
| Parametros | `request`, `cancellationToken` |
| Retorno | `200`, `400` o `500` con `AppResponses<DynamicUiTableDto>` |
| Dependencias | `IClaimValidationService`, `IConsultaPreviaRadicadoService`, `ConsultaPreviaRadicadoErrorResponseFactory` |
| Errores funcionales | `CONSULTA_PREVIA_QUERY_CLAIM_REQUIRED`, errores propagados del service |
| Errores tecnicos | `CONSULTA_PREVIA_QUERY_UNEXPECTED` |
| Pruebas | Build; pendiente controller tests dedicados para null/claims/service OK |

Responsabilidad: validar claims, resolver `requestId`, delegar al service y mapear status HTTP. No contiene SQL ni accede a repositories.

## IConsultaPreviaRadicadoService.QueryAsync

| Campo | Detalle |
|---|---|
| Ruta | `MiApp.Services/Service/Radicacion/ConsultaPrevia/Core/` |
| Firma | `Task<AppResponses<DynamicUiTableDto>> QueryAsync(ConsultaPreviaRadicadoQueryRequestDto request, string defaultDbAlias, long usuarioId, string requestId, CancellationToken cancellationToken)` |
| Retorno | `AppResponses<DynamicUiTableDto>` |
| Dependencias | `IConsultaPreviaRadicadoQueryService` |
| Pruebas | Build, DI test |

Responsabilidad: fachada de dominio. Coordina el caso de uso especifico sin duplicar validaciones.

## ConsultaPreviaRadicadoQueryService.QueryAsync

| Campo | Detalle |
|---|---|
| Ruta | `MiApp.Services/Service/Radicacion/ConsultaPrevia/Query/ConsultaPreviaRadicadoQueryService.cs` |
| Parametros | request, alias DB, usuarioId, requestId, cancellationToken |
| Retorno | `AppResponses<DynamicUiTableDto>` |
| Dependencias | `IConsultaPreviaRadicadoEstructuraService`, `IConsultaPreviaRadicadoRepository`, `ConsultaPreviaRadicadoErrorResponseFactory` |
| Tablas indirectas | Metadata por BE-01; radicados por repository |
| Pruebas | `QueryAsync_CuandoRequestValido_RetornaDynamicUiTableConAcciones`, `QueryAsync_CuandoCampoNoPermitido_RetornaErrorCatalogado` |

Funciones internas relevantes:

| Funcion | Responsabilidad | Errores |
|---|---|---|
| `ValidateQueryRequest` | Valida null, plantilla, tipo, page, pageSize y claims. | `REQUEST_INVALIDO`, `ID_PLANTILLA_INVALIDO`, `TIPO_INVALIDO`, `PAGE_SIZE_INVALIDO`, `CLAIM_REQUIRED` |
| `NormalizeFiltros` | Valida campo, visibilidad, operador y valor/rango. | `CAMPO_NO_PERMITIDO`, `CAMPO_NO_VISIBLE`, `OPERADOR_INVALIDO`, `FECHA_INVALIDA` |
| `NormalizeSort` | Valida campo y direccion de ordenamiento. | `SORT_INVALIDO` |
| `BuildAllowedFields` | Construye whitelist desde BE-01. | Excluye nombres fisicos inseguros |
| `BuildDynamicTable` | Arma `DynamicUiTableDto` con columnas, rows, acciones y paginacion. | N/A |
| `BuildUiColumns` | Traduce campos permitidos a `UiColumnDto`. | N/A |
| `BuildCellActions` | Declara `acciones_consulta_previa`. | N/A |
| `BuildMenuActions` | Declara las cuatro acciones de fila. | N/A |

## ConsultaPreviaRadicadoRepository.QueryRadicadosAsync

| Campo | Detalle |
|---|---|
| Ruta | `MiApp.Repository/Repositorio/Radicador/ConsultaPrevia/Query/ConsultaPreviaRadicadoRepository.cs` |
| Firma | `Task<ConsultaPreviaRadicadoQueryResult> QueryRadicadosAsync(ConsultaPreviaRadicadoQuery query, string defaultDbAlias, string requestId, CancellationToken cancellationToken)` |
| Retorno | `ConsultaPreviaRadicadoQueryResult` |
| Dependencias | `IDapperCrudEngine` |
| Tabla | `rad_gestion AS r` |
| Pruebas | Build; pendiente tests repository con captura de `QueryOptions` |

Funciones internas:

| Funcion | Responsabilidad |
|---|---|
| `BuildProjection` | Construye select con campos operativos y columnas permitidas. |
| `BuildWhere` | Construye condiciones controladas por backend y parametros. |
| `NormalizeRows` | Convierte filas dinamicas en `ConsultaPreviaRadicadoRowModel`. |
| `NormalizeRow` | Agrega campos operativos y meta por fila. |

## ConsultaPreviaRadicadoErrorResponseFactory

| Campo | Detalle |
|---|---|
| Ruta | `MiApp.Services/Service/Radicacion/ConsultaPrevia/Errors/ConsultaPreviaRadicadoErrorResponseFactory.cs` |
| Retorno | `AppResponses<T>` |
| Seguridad | Sanitiza SQL, rutas Windows, secretos y stack traces |
| Pruebas | `ErrorResponseFactory_SanitizaSqlPathsYSecretos` |
