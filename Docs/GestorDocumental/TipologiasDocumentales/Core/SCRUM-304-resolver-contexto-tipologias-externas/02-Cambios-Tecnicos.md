# Cambios Tecnicos

## Tabla General De Cambios

| Repo | Ubicacion | Pieza | Funcion/Responsabilidad | Entradas Principales | Salida | Alcance |
|---|---|---|---|---|---|---|
| `DocuArchi.Api` | `Controllers/GestorDocumental/TipologiasDocumentales/` | `SolicitaListaTipologiasDocumentalesController` | Boundary HTTP del endpoint de tipologias | Query string, claims `defaulalias`, `defaulaliaswf`, `usuarioid`, `TraceIdentifier` | `ActionResult<AppResponses<List<ResponseDropdownDto>>>` | Conserva ruta y contrato; agrega alias workflow opcional |
| `DocuArchi.Api` | `Infrastructure/DependencyInjection/` | `GestorDocumentalServiceCollectionExtensions` | Registro modular DI | `IServiceCollection` | Services/repositories scoped registrados | No registra dependencias en `Program.cs` |
| `MiApp.DTOs` | `DTOs/GestorDocumental/TipologiasDocumentales/` | `SolicitaListaTipologiasDocumentalesRequest` | Request publico ampliado | Contexto canonico e identificadores externos | DTO de entrada compatible | Campos aditivos, sin cambios de response |
| `MiApp.Services` | `Service/GestorDocumental/TipologiasDocumentales/` | `ContextoTipologiaResolverService` | Resolver contexto final antes del dispatch | Request, contexto normalizado, alias `DA`, alias `WF`, requestId, usuarioId | `ContextoTipologiaResuelto` | Workflow, radicado externo, SII/cache, TRD y errores funcionales |
| `MiApp.Services` | `Service/GestorDocumental/TipologiasDocumentales/` | `ServiceSolicitaListaTipologiasDocumentales` | Orquestar validacion, resolver y consulta final | Request, alias, requestId, usuarioId, alias workflow | `AppResponses<List<ResponseDropdownDto>>` | Mantiene compatibilidad SCRUM-303 |
| `MiApp.Services` | `Service/GestorDocumental/TipologiasDocumentales/` | `TipologiasDocumentalesErrorCatalog` | Catalogo de errores funcionales | Codigo funcional | Descriptor reutilizable | Agrega `TIPDOC-CTX-NOT-RESOLVED` |
| `MiApp.Repository` | `Repositorio/GestorDocumental/TipologiasDocumentales/` | `SolicitaListaTipologiasDocumentalesRepository` | Consultar tipologias y fuentes de resolucion | IDs positivos, alias, requestId | Listas dropdown o ids resueltos | Migra paths tocados a `DapperCrudEngine + QueryOptions` |
| `MiApp.Repository` | `Repositorio/GestorDocumental/TipologiasDocumentales/` | `DynamicTableQueryOptions` | Construir consulta de tabla workflow dinamica segura | Ruta workflow, alias, select validado, filtros | `QueryOptions` | Valida identificadores antes de consultar |
| `DocuArchiCore` | `tests/TramiteDiasVencimiento.Tests/` | Tests focales | Validar compatibilidad, resolver, DI, seguridad y controller | Mocks controlados y fixtures unitarios | 17 pruebas superadas | Sin E2E simulada |
| `DocuArchiCore` | `Tools/e2e-agent/test/` | `tipologiasContextoResolver.live.e2e.test.js` | E2E viva opt-in | Credenciales reales y fixtures reales | `summary.json`, pass/fail | Login real, API real, datos reales |

## API

Se mantiene el controller:

`DocuArchi.Api/Controllers/GestorDocumental/TipologiasDocumentales/SolicitaListaTipologiasDocumentalesController.cs`

Responsabilidades:

- Mantener `[Authorize]` y `[ApiController]`.
- Leer `defaulalias`, `defaulaliaswf`, `usuarioid` y `TraceIdentifier`.
- Delegar al service.
- No ejecutar SQL.
- Retornar `AppResponses<List<ResponseDropdownDto>>`.

No se debe crear un endpoint paralelo.

Implementado:

- El controller HTTP conserva ruta, metodo, autorizacion y contrato publico.
- El controller lee `defaulaliaswf` como claim opcional para consultar tablas workflow en alias `WF`; si no existe, el service conserva fallback al alias principal.
- El contrato Swagger existente conserva `AppResponses<List<ResponseDropdownDto>>`.
- La composicion se actualizo en `DocuArchi.Api/Infrastructure/DependencyInjection/GestorDocumentalServiceCollectionExtensions.cs`.

Detalle de funcion publica modificada:

| Campo | Detalle |
|---|---|
| Nombre | `Get` |
| Ruta | `DocuArchi.Api/Controllers/GestorDocumental/TipologiasDocumentales/SolicitaListaTipologiasDocumentalesController.cs` |
| Firma | `Task<ActionResult<AppResponses<List<ResponseDropdownDto>>>> Get(SolicitaListaTipologiasDocumentalesRequest? request)` |
| Responsabilidad | Recibir parametros de consulta, validar claim obligatorio `defaulalias`, leer `usuarioid` y `defaulaliaswf`, delegar al service y mapear `success=false` a HTTP 400 |
| Parametros | `request` desde query string; puede ser `null` y se normaliza a request vacio |
| Claims | `defaulalias` obligatorio; `usuarioid` opcional para logs; `defaulaliaswf` opcional para tablas workflow |
| Retorno OK | HTTP 200 con `AppResponses<List<ResponseDropdownDto>>` |
| Retorno error | HTTP 400 con `AppResponses<List<ResponseDropdownDto>>` de validacion o error funcional |
| Observabilidad | `TipologiasDocumentales API request received`, `api.claims`, `api.result` |
| Restricciones | No SQL, no acceso a repository, no reglas de negocio, no endpoint paralelo |
| Pruebas | `SolicitaListaTipologiasDocumentalesControllerTests` |

## DTO

Archivo esperado:

`MiApp.DTOs/DTOs/GestorDocumental/TipologiasDocumentales/SolicitaListaTipologiasDocumentalesRequest.cs`

Campos existentes que se conservan:

| Campo | Uso |
|---|---|
| `Contexto` | Contexto canonico solicitado |
| `IdExpediente` | Consulta directa por expediente |
| `IdTipoTramite` | Consulta directa por tramite |
| `TipoPlantillaTramite` | Determina entrante/saliente |
| `IdSerie` | Consulta directa por serie |
| `IdSubSerie` | Consulta directa por subserie |

Campos nuevos esperados:

| Campo | Uso |
|---|---|
| `IdTareaWf` | Identificador de tarea workflow |
| `IdRutaWf` | Ruta workflow para buscar campo tramite |
| `NombreRutaWorkflow` | Compatibilidad opcional; si no llega, backend lo resuelve desde `rutas_workflow.Nombre_Ruta` |
| `Radicado` | Radicado interno disponible para trazabilidad o fuentes existentes |
| `RadicadoExterno` | Relacion externa hacia expediente |
| `Matricula` | Llave SII/cache |
| `NombreGabinete` | Gabinete SII/cache |

Implementado:

- Se agregaron los campos de resolucion externa al request existente.
- No se agrego DTO publico de respuesta.
- No se agregaron campos legacy de lista de chequeo.

Detalle de contrato modificado:

| Campo | Tipo C# | Query parameter | Obligatorio | Regla |
|---|---|---|---|---|
| `IdTareaWf` | `long?` | `idTareaWf` | Condicional | Dato minimo para resolver `WORKFLOW` sin `IdTipoTramite` |
| `IdRutaWf` | `int?` | `idRutaWf` | No | Hint opcional. Si llega `null` o `0`, backend resuelve la ruta desde `INICIO_TAREAS_WORKFLOW`; si llega positivo, valida coincidencia |
| `NombreRutaWorkflow` | `string?` | `nombreRutaWorkflow` | No | Compatibilidad legacy. Frontend no lo envia; backend lo resuelve por `IdRutaWf` |
| `Radicado` | `string?` | `radicado` | No | Reservado para trazabilidad y compatibilidad con fuentes existentes |
| `RadicadoExterno` | `string?` | `radicadoExterno` | Condicional | Resuelve expediente en `ra_relacion_radicado_externo_expediente` |
| `Matricula` | `string?` | `matricula` | Condicional | Requerida con `NombreGabinete` para cache SII |
| `NombreGabinete` | `string?` | `nombreGabinete` | Condicional | Requerido con `Matricula` para cache SII |

## Services

Ruta esperada:

`MiApp.Services/Service/GestorDocumental/TipologiasDocumentales/`

Piezas esperadas:

- `IContextoTipologiaResolverService`
- `ContextoTipologiaResolverService`
- `ContextoTipologiaResuelto`
- Extension de `TipologiasDocumentalesErrorCatalog`
- Construccion de `AppResponses<List<ResponseDropdownDto>>` mediante el service existente del modulo

El service existente `ServiceSolicitaListaTipologiasDocumentales` debe invocar el resolver antes del dispatch.

Implementado:

- `ContextoTipologiaResolverService.cs` contiene `IContextoTipologiaResolverService`, `ContextoTipologiaResolverService` y `ContextoTipologiaResuelto`.
- `ServiceSolicitaListaTipologiasDocumentales.cs` invoca el resolver antes de consultar tipologias.
- `TipologiasDocumentalesErrorCatalog.cs` incluye `TIPDOC-CTX-NOT-RESOLVED`.

Detalle de funciones de services:

| Nombre | Ruta | Firma | Responsabilidad | Parametros | Retorno | Errores | Logs | Pruebas |
|---|---|---|---|---|---|---|---|---|
| `IContextoTipologiaResolverService.ResolverAsync` | `MiApp.Services/Service/GestorDocumental/TipologiasDocumentales/ContextoTipologiaResolverService.cs` | `Task<ContextoTipologiaResuelto> ResolverAsync(SolicitaListaTipologiasDocumentalesRequest request, string contextoNormalizado, string defaultDbAlias, string defaultWorkflowDbAlias, string requestId, int? usuarioId = null)` | Resolver contexto final antes de consultar tipologias | Request, contexto canonico, alias documental, alias workflow, requestId, usuarioId | `ContextoTipologiaResuelto` con ids resueltos y `FuenteResolucion` | Retorna `NoResuelto` para que el service responda `TIPDOC-CTX-NOT-RESOLVED` | `tipologias.context.resolve.start`, `not_found`, fuentes especificas | `ContextoTipologiaResolverServiceTests` |
| `ContextoTipologiaResolverService.TryResolveWorkflowAsync` | Mismo archivo | Metodo privado asincrono | Resolver ruta efectiva desde tarea, validar hint `IdRutaWf`, resolver tramite desde `configuracion_listado_ruta`, `rutas_workflow` y `dat_adic_tar{ruta}` | `IdTareaWf`, `IdRutaWf` opcional, alias `WF`, alias `DA` | `ContextoTipologiaResuelto` con `IdRutaWf` efectivo e `IdTipoTramite` | `TIPDOC-WF-ROUTE-NOT-RESOLVED`, `TIPDOC-WF-ROUTE-MISMATCH` o `TIPDOC-CTX-NOT-RESOLVED` | `workflow.route_from_task`, `workflow.field`, `workflow.route`, `workflow.value`, `external.tramite` | `ResolverAsync_WorkflowSinIdRuta_ResuelveRutaDesdeTarea`, `ResolverAsync_WorkflowRutaEnviadaNoCoincide_RetornaMismatch` |
| `ServiceSolicitaListaTipologiasDocumentales.SolicitaListaTipologiasDocumentalesAsync` | `MiApp.Services/Service/GestorDocumental/TipologiasDocumentales/ServiceSolicitaListaTipologiasDocumentales.cs` | `Task<AppResponses<List<ResponseDropdownDto>>> SolicitaListaTipologiasDocumentalesAsync(SolicitaListaTipologiasDocumentalesRequest request, string defaultDbAlias, string requestId, int? usuarioId = null, string? defaultWorkflowDbAlias = null)` | Validar contexto, invocar resolver, despachar consulta final y construir response | Request publico, alias, requestId, usuarioId, alias workflow opcional | `AppResponses<List<ResponseDropdownDto>>` | `TIPDOC-CTX-NOT-RESOLVED`, contexto invalido, parametros invalidos, error sanitizado de repository | `tipologias.query.dispatch`, `tipologias.query.result` | `ServiceSolicitaListaTipologiasDocumentalesTests` |
| `ContextoTipologiaResuelto.NoResuelto` | `ContextoTipologiaResolverService.cs` | `static ContextoTipologiaResuelto NoResuelto(string contextoSolicitado)` | Representar fallo funcional de resolucion sin lanzar excepcion | Contexto solicitado | Modelo interno con `Resuelto=false` y `FuenteResolucion=not-resolved` | No aplica | Se registra en service llamador | Tests de contexto no resuelto |

## Repository

Ruta esperada:

`MiApp.Repository/Repositorio/GestorDocumental/TipologiasDocumentales/`

Piezas esperadas:

- `IContextoTipologiaResolverRepository`
- Implementacion concreta basada en `IDapperCrudEngine`
- Helper `DynamicTableQueryOptions` o equivalente

Todo acceso nuevo o tocado debe usar `DapperCrudEngine + QueryOptions`. El repository actual de tipologias usa Dapper directo; si se modifica para este ticket, debe migrar sus consultas tocadas al estandar.

Implementado:

- `SolicitaListaTipologiasDocumentalesRepository.cs` fue migrado a `IDapperCrudEngine.GetAllAsync`.
- La misma implementacion atiende `ISolicitaListaTipologiasDocumentalesRepository` e `IContextoTipologiaResolverRepository`.
- `DynamicTableQueryOptions` centraliza `dat_adic_tar{NombreRutaWorkflow}` y validacion de identificadores.

Detalle de funciones de repository:

| Funcion | Tabla(s) | Parametros | QueryOptions | Retorno | Regla de seguridad | Pruebas |
|---|---|---|---|---|---|---|
| `SolicitaPorProduccionExpedienteAsync` | `expediente_archivo`, `tipo_doc_series` | `idExpediente`, `defaultDbAlias`, `requestId` | Filtro `ID_EXPEDIENTE`; luego serie/subserie | `List<ResponseDropdownDto>` | `idExpediente` llega validado positivo desde service | Service tests de produccion por expediente externo/SII |
| `SolicitaPorRadicacionTramiteAsync` | `ra_dig_tipos_docum_lista_chequeo`, `tipo_doc_series` | `idTipoTramite`, `esEntrante`, alias, requestId | Filtro por `tipo_doc_entrante_id_Tipo_Doc_Entrante` o saliente | `List<ResponseDropdownDto>` | Sin SQL directo; filtro parametrizado | Compatibilidad directa radicacion |
| `SolicitaPorWorkflowTramiteAsync` | `ra_dig_tipos_docum_lista_chequeo`, `tipo_doc_series` | `idTipoTramite`, `esEntrante`, alias, requestId | Mismo path de tramite | `List<ResponseDropdownDto>` | Reutiliza query parametrizada | Workflow directo y dinamico |
| `SolicitaPorSerieAsync` | `tipo_doc_series` | `idSerie`, alias, requestId | Filtro `Series_Documentales_Id_Series`; condiciones raw sin valores de usuario | `List<ResponseDropdownDto>` | `RawConditions` no contiene input externo | Tests TRD/MIGRACION |
| `SolicitaPorSubSerieAsync` | `tipo_doc_series` | `idSubSerie`, alias, requestId | Filtro `sub_serie_id_serie`; condiciones raw sin valores de usuario | `List<ResponseDropdownDto>` | `RawConditions` no contiene input externo | Tests TRD_SUBSERIE |
| `SolicitaNombreCampoTramiteRutaAsync` | `configuracion_listado_ruta` | `idRutaWf`, alias `WF`, requestId | Filtros `Rutas_Workflow_id_Ruta` y `campo_tramite=1`, `Limit=1` | `string? Nombre_Campo` | Valida columna con `DynamicTableQueryOptions.ValidateIdentifier` | Workflow dinamico |
| `SolicitaNombreRutaWorkflowAsync` | `rutas_workflow` | `idRutaWf`, alias `WF`, requestId | Filtro `id_Ruta`, `Limit=1` | `string? Nombre_Ruta` | Valida ruta con `DynamicTableQueryOptions.ValidateIdentifier` | Workflow sin nombre de ruta enviado por frontend |
| `SolicitaIdRutaWorkflowPorTareaAsync` | `INICIO_TAREAS_WORKFLOW` | `idTareaWf`, alias `WF`, requestId | Filtro `ID_TAREA`, `Limit=1` | `int? Rutas_Workflow_id_Ruta` | Valor parametrizado por `Filters`; retorna solo positivos | Workflow con `idRutaWf` omitido, cero o validacion de mismatch |
| `SolicitaNombreTramiteWorkflowAsync` | `dat_adic_tar{NombreRutaWorkflow}` | `idTareaWf`, `nombreRutaWorkflow`, `nombreCampoTramite`, alias `WF`, requestId | `DynamicTableQueryOptions.ForWorkflowRoute` con filtro `INICIO_TAREAS_WORKFLOW_ID_TAREA` | `string? NombreTramite` | Ruta y columna validadas con regex estricta | Tests de identificadores dinamicos |
| `SolicitaIdTipoTramitePorDescripcionAsync` | `tipo_doc_entrante` | `nombreTramite`, alias `DA`, requestId | Filtro `Descripcion_Doc` | `long?` positivo | Valor parametrizado por `Filters` | Workflow primario |
| `SolicitaIdTipoTramiteExternoPorNombreAsync` | `tipo_doc_entrante` | `nombreTramite`, alias `DA`, requestId | Filtros `nombre_tramite` y `tipo_tramite=2` | `long?` positivo | Valor parametrizado por `Filters` | Fallback externo |
| `SolicitaIdExpedientePorRadicadoExternoAsync` | `ra_relacion_radicado_externo_expediente` | `radicadoExterno`, alias `DA`, requestId | Filtro `RadicadoExterno`, `Limit=1` | `long? IdExpediente` | Valor parametrizado por `Filters` | Radicado externo E2E y unitario |
| `SolicitaIdExpedienteSiiAsync` | `ra_sii_cache_exepediente` | `matricula`, `nombreGabinete`, alias `DA`, requestId | Filtros `Matricula`, `NombreGabinete`, `Limit=1` | `long? IdExpediente` | Valores parametrizados por `Filters` | SII/cache E2E y unitario |

Detalle de helper dinamico:

| Nombre | Ruta | Firma | Responsabilidad | Entrada | Salida | Rechaza |
|---|---|---|---|---|---|---|
| `DynamicTableQueryOptions.ForWorkflowRoute` | `MiApp.Repository/Repositorio/GestorDocumental/TipologiasDocumentales/SolicitaListaTipologiasDocumentalesRepository.cs` | `QueryOptions ForWorkflowRoute(string nombreRutaWorkflow, string defaultDbAlias, string rawSelect, Dictionary<string, object> filters)` | Construir `QueryOptions` para `dat_adic_tar{NombreRutaWorkflow}` | Ruta workflow, alias, select previamente validado, filtros parametrizados | `QueryOptions` con `TableName`, `RawSelect`, `Filters`, `Limit=1` | Ruta invalida |
| `DynamicTableQueryOptions.ValidateIdentifier` | Mismo archivo | `string ValidateIdentifier(string value, string parameterName)` | Validar identificador SQL dinamico antes de usarlo como tabla o columna | Nombre de ruta o columna | Identificador normalizado | Espacio, punto y coma, comillas, guion, slash, punto y comentarios SQL |

## Tablas consultadas

| Tabla | Uso |
|---|---|
| `configuracion_listado_ruta` | Resolver `Nombre_Campo` de tramite en workflow |
| `INICIO_TAREAS_WORKFLOW` | Resolver `Rutas_Workflow_id_Ruta` desde `ID_TAREA` cuando frontend no conoce la ruta |
| `rutas_workflow` | Resolver `Nombre_Ruta` por `IdRutaWf` cuando frontend no envia nombre de ruta |
| `dat_adic_tar{NombreRutaWorkflow}` | Leer nombre/descripcion de tramite desde tarea workflow |
| `tipo_doc_entrante` | Resolver `id_Tipo_Doc_Entrante` por descripcion o externo |
| `ra_relacion_radicado_externo_expediente` | Resolver expediente por radicado externo |
| `ra_sii_cache_exepediente` | Resolver expediente por matricula y gabinete |
| `ra_dig_tipos_docum_lista_chequeo` | Tipologias por tramite |
| `tipo_doc_series` | ID canonico publico de tipologia |
| `expediente_archivo` | TRD de expediente para `PRODUCCION` |

## Restricciones de seguridad

- No concatenar valores de usuario en SQL.
- `NombreRutaWorkflow` solo puede contener `^[A-Za-z0-9_]+$`.
- `Nombre_Campo` debe validarse como identificador antes de usarse.
- No loguear SQL completo ni datos sensibles.
- No usar `IdTipoTramite = 0`.
