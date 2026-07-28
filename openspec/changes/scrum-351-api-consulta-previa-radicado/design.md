## Context

- Jira issue key: SCRUM-351
- Jira summary: API-CONSULTA-PREVIA-RADICADO
- Jira URL: https://contasoftcompany.atlassian.net/browse/SCRUM-351
- Prompt fuente obligatorio: `Docs/Architecture/Radicacion/ConsultaPrevia/PROMPT-BE-02-QUERY-RADICADOS-CONSULTA-PREVIA-APPTABLE.md`
- Base previa: BE-01/SCRUM-350 estructura campos consulta previa.

## Problem Statement

El workbench de radicacion necesita consultar radicados previos con filtros dinamicos, paginacion server-side, ordenamiento seguro y resultado compatible con `AppTable`.

La implementacion debe sustituir el patron legacy de `Button_consulta_val_radicacion`, `GridView_val_radicacion`, `Sort$CONSECUTIVO_RADICADO` y `Page$2`, sin migrar WebForms ni SQL concatenado.

## Architecture

El flujo debe mantener separacion estricta:

```text
Controller -> Service facade -> Query service -> Repository -> DapperCrudEngine/QueryOptions
```

El controller no contiene SQL ni accede a repositories. El repository no depende de DTOs HTTP. La validacion y normalizacion de request vive en service.

## Endpoint

```text
POST /api/radicacion/consulta-previa/query
```

Firma esperada:

```csharp
Task<ActionResult<AppResponses<DynamicUiTableDto>>> QueryAsync(
    ConsultaPreviaRadicadoQueryRequestDto request,
    CancellationToken cancellationToken)
```

Reglas del controller:

- `[ApiController]`
- `[Authorize]`
- validar body no null
- validar claims `defaulalias` y `usuarioid`
- resolver `requestId` desde `HttpContext.TraceIdentifier`
- delegar al service
- retornar `AppResponses<DynamicUiTableDto>`
- exponer Swagger/OpenAPI

## Public Contract

Request principal:

```text
ConsultaPreviaRadicadoQueryRequestDto
- idPlantilla: number
- tipo: entrante|saliente
- filtros: ConsultaPreviaRadicadoFiltroDto[]
- search?: string
- searchType?: number
- page: number
- pageSize: number
- sortField?: string
- sortDir?: asc|desc|ASC|DESC
- sort?: ConsultaPreviaRadicadoSortDto
- includeConfig?: boolean
```

Response principal:

```text
AppResponses<DynamicUiTableDto>
```

`DynamicUiTableDto` debe incluir:

- `TableId = "consultaPreviaRadicados"`
- `Title = "Consulta previa de radicados"`
- `Columns`
- `Rows`
- `CellActions`
- `MenuActions`
- `UserClaims`
- `Pagination`
- `Sorting`

Prohibido retornar como contrato publico principal un DTO plano con `rows`, `total`, `page`, `pageSize`.

## General Search

`search` permite que el frontend envie un texto libre sin indicar campo. El backend debe construir un grupo `OR` parametrizado sobre la whitelist ya normalizada:

- Campos fijos con mapeo interno controlado, por ejemplo `radicado`, `codigoBarras`, `remitente`, `destinatario`, `asunto`, `identificacionRemitente`.
- Campos dinamicos provenientes de BE-01 solo si pertenecen a la plantilla/tipo, son visibles, consultables/filterable, tienen columna segura y son de tipo texto.

La busqueda general no debe aplicar `LIKE` sobre campos fecha, acciones, tablas completas, columnas no visibles ni nombres enviados por el frontend. `searchType` se conserva para compatibilidad del contrato, pero el comportamiento inicial soportado es busqueda textual `contains`.

## AppTable Actions

Debe existir columna de acciones:

```text
Key/DataIndex/Field/ColumnName = acciones
HeaderName/Title = Acciones
DataType = custom
RenderType = grid_actions
Visible = true
Sortable = false
Filterable = false
Pinned = right
LockPinned = true
IsActionColumn = true
```

`CellActions` debe incluir `acciones_consulta_previa` con `BehaviorConfig.menuItems` apuntando a:

- `detalle_radicado`
- `copiar_datos_radicado`
- `anexar_expediente`
- `relacionar_radicado`

Cada accion debe usar:

```text
Placement = row
Presentation = menu_item
Behavior = client_event
```

`PayloadFields` minimo:

- `idRadicado -> idRadicado`
- `radicado -> radicado`
- `idPlantilla -> idPlantilla`
- `tipo -> tipo`
- `codigoBarras -> codigoBarras`

## Canonical Paths

Controller:

```text
DocuArchi.Api/Controllers/Radicacion/ConsultaPrevia/ConsultaPreviaRadicadoController.cs
```

DTOs:

```text
MiApp.DTOs/DTOs/Radicacion/ConsultaPrevia/ConsultaPreviaRadicadoDtos.cs
```

Models:

```text
MiApp.Models/Models/Radicacion/ConsultaPrevia/ConsultaPreviaRadicadoModels.cs
```

Services:

```text
MiApp.Services/Service/Radicacion/ConsultaPrevia/Core/IConsultaPreviaRadicadoService.cs
MiApp.Services/Service/Radicacion/ConsultaPrevia/Core/ConsultaPreviaRadicadoService.cs
MiApp.Services/Service/Radicacion/ConsultaPrevia/Query/IConsultaPreviaRadicadoQueryService.cs
MiApp.Services/Service/Radicacion/ConsultaPrevia/Query/ConsultaPreviaRadicadoQueryService.cs
MiApp.Services/Service/Radicacion/ConsultaPrevia/Errors/ConsultaPreviaRadicadoErrorCatalog.cs
MiApp.Services/Service/Radicacion/ConsultaPrevia/Errors/ConsultaPreviaRadicadoErrorDescriptor.cs
MiApp.Services/Service/Radicacion/ConsultaPrevia/Errors/ConsultaPreviaRadicadoErrorResponseFactory.cs
```

Repository:

```text
MiApp.Repository/Repositorio/Radicador/ConsultaPrevia/IConsultaPreviaRadicadoRepository.cs
MiApp.Repository/Repositorio/Radicador/ConsultaPrevia/ConsultaPreviaRadicadoRepository.cs
```

DI:

```text
DocuArchi.Api/Infrastructure/DependencyInjection/ConsultaPreviaRadicadoServiceCollectionExtensions.cs
```

Tests:

```text
tests/TramiteDiasVencimiento.Tests/ConsultaPreviaRadicadoControllerTests.cs
tests/TramiteDiasVencimiento.Tests/ConsultaPreviaRadicadoServiceTests.cs
tests/TramiteDiasVencimiento.Tests/ConsultaPreviaRadicadoRepositoryTests.cs
tests/TramiteDiasVencimiento.Tests/ConsultaPreviaRadicadoQueryOptionsTests.cs
tests/TramiteDiasVencimiento.Tests/ConsultaPreviaRadicadoErrorCatalogTests.cs
tests/TramiteDiasVencimiento.Tests/ConsultaPreviaRadicadoDependencyInjectionTests.cs
```

E2E:

```text
Tools/e2e-agent/test/consultaPreviaRadicadoQuery.live.e2e.test.js
Tools/e2e-agent/reports/consulta-previa-radicado-query/
```

## Service Design

`ConsultaPreviaRadicadoService` es fachada y delega a `IConsultaPreviaRadicadoQueryService`.

`ConsultaPreviaRadicadoQueryService` contiene:

- `ValidateQueryRequest`
- `NormalizeTipo`
- `NormalizePagination`
- `ValidateFiltrosAgainstEstructura`
- `BuildGeneralSearchPlan`
- `NormalizeFiltro`
- `NormalizeSort`
- `BuildQueryModel`
- `BuildUiColumns`
- `BuildUiRows`
- `BuildDynamicFieldProjection`
- `BuildOperationalFields`
- `BuildCellActions`
- `BuildMenuActions`
- `BuildDynamicTable`
- `BuildEmptyTable`

Debe reutilizar/consultar la estructura BE-01 para obtener campos permitidos, visibles, consultables, orden, etiqueta, tipo y reglas de sort/filter.

La raiz `MiApp.Services/Service/Radicacion/ConsultaPrevia/` no debe contener archivos `.cs` directos; solo subcarpetas.

## Repository Design

El repository debe:

- usar `DapperCrudEngine + QueryOptions`
- construir filtros parametrizados
- mapear `nombreCanonico` a columnas permitidas por whitelist dinamica
- no aceptar tabla, columna, alias, where, SQL ni order by desde frontend
- proyectar columnas explicitas derivadas de metadata BE-01
- calcular `total` con consulta parametrizada equivalente
- documentar cualquier `RawSelect` requerido

Firmas esperadas:

```csharp
Task<ConsultaPreviaRadicadoQueryResult> QueryRadicadosAsync(
    ConsultaPreviaRadicadoQuery query,
    string defaultDbAlias,
    string requestId,
    CancellationToken cancellationToken)
```

## Functional Rules

- `idPlantilla > 0`.
- `tipo` solo acepta `entrante` o `saliente`.
- `page >= 1`.
- `pageSize` limitado por configuracion o maximo razonable.
- Filtros y sort se validan contra la estructura BE-01.
- `search` se aplica como busqueda general textual sobre campos fijos y dinamicos visibles/consultables.
- No aceptar campos no pertenecientes a la plantilla.
- No aceptar campos invisibles o no consultables.
- `operador` permitido: `contains`, `equals`, `range`.
- Fechas deben validarse para `range`.
- Sin resultados retorna `success=true`, `Rows=[]`, `Pagination.Total=0` y conserva columnas/acciones.
- Siempre retornar columna `acciones`, `CellActions` y las cuatro `MenuActions`.
- Ignorar `nombreCampo` enviado por frontend si contradice `nombreCanonico`.

## Dynamic Fields

La fuente de verdad para columnas de negocio es BE-01. No crear una lista hardcoded global de columnas frecuentes.

Campos operativos como `idRadicado`, `radicado`, `idPlantilla`, `tipo`, `codigoBarras` e `idExpedienteActual` deben viajar en `UiRowDto.Values` o `Meta` si existen, para acciones, sin forzar columnas visibles.

Los campos legacy estaticos y dinamicos se traducen a columnas solo si la metadata moderna los marca visibles/consultables para la plantilla/tipo.

## Error Pattern

Implementar:

- `ConsultaPreviaRadicadoErrorCatalog`
- `ConsultaPreviaRadicadoErrorDescriptor`
- `ConsultaPreviaRadicadoErrorResponseFactory`
- sanitizacion de errores publicos

Codigos minimos:

- `CONSULTA_PREVIA_QUERY_REQUEST_INVALIDO`
- `CONSULTA_PREVIA_QUERY_ID_PLANTILLA_INVALIDO`
- `CONSULTA_PREVIA_QUERY_TIPO_INVALIDO`
- `CONSULTA_PREVIA_QUERY_CAMPO_NO_PERMITIDO`
- `CONSULTA_PREVIA_QUERY_CAMPO_NO_VISIBLE`
- `CONSULTA_PREVIA_QUERY_OPERADOR_INVALIDO`
- `CONSULTA_PREVIA_QUERY_FECHA_INVALIDA`
- `CONSULTA_PREVIA_QUERY_PAGE_SIZE_INVALIDO`
- `CONSULTA_PREVIA_QUERY_SORT_INVALIDO`
- `CONSULTA_PREVIA_QUERY_CLAIM_REQUIRED`
- `CONSULTA_PREVIA_QUERY_REPOSITORY_ERROR`
- `CONSULTA_PREVIA_QUERY_UNEXPECTED`

## Observability

Logs estructurados:

- `requestId`
- `usuarioId`
- `defaultDbAlias`
- `idPlantilla`
- `tipo`
- `page`
- `pageSize`
- `cantidadFiltros`
- `sortField`
- `stage`
- `durationMs`
- `errorCode`
- `metaStatus`
- `total`
- `rowsCount`

No registrar tokens, passwords, connection strings, contenido documental, SQL sensible, rutas fisicas ni identificaciones completas.

## Documentation

Crear documentacion enterprise en:

```text
Docs/Radicacion/ConsultaPrevia/Core/SCRUM-351-query-radicados-consulta-previa-apptable/
```

Debe incluir contexto, alcance, componentes, reglas criticas, criterios, decisiones, resumen, cambios tecnicos, funciones, contratos, documento frontend, pruebas, observabilidad, riesgos y diagramas.

## PR Composition Strategy

Strategy: `multi_repo_compatible_sequence`

Final integration PR: `DocuArchiCore`

Full reconstruct policy: final_pr_only

PR Plan:

| Order | Repo | PR Type | Validation Mode | Depends On | Merge Gate |
|---|---|---|---|---|---|
| 1 | DocuArchiCore | final_integration | full_reconstruct | traceability-only satellite repos tracked in sync.md | OpenSpec validation, architecture review, documentation, focused tests, E2E real evidence and final reconstruct pass |
