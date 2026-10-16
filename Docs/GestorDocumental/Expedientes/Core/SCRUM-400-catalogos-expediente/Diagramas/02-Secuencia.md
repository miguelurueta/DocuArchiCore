SCRUM-400 - FLUJO TÉCNICO AS-BUILT (TEXTO PLANO)

Vigencia SCRUM-424: Cliente -> create-model -> Controller -> Service(scope+área principal) -> Repository -> Service(nueve defaults compatibles) -> 200/403. Cambio de organigrama -> limpiar descendientes -> GET áreas.

Convención:
  [EXTERNAL] actor o infraestructura fuera del código revisado
  [CODE] clase/interfaz/método existente y compilado
  [CONCEPT] decisión o agrupación explicativa; no se resuelve como símbolo C#

┌─────────────────────────────────────────────────────────────────────────────┐
│ [EXTERNAL] Cliente autenticado                                              │
│ GET /api/gestion-expedientes/create-model                                  │
│ Header: Authorization: Bearer {JWT}                                         │
│ No envía alias, tabla, columna, área ni organigrama.                        │
└──────────────────────────────────┬──────────────────────────────────────────┘
                                   ▼
┌─────────────────────────────────────────────────────────────────────────────┐
│ [CODE] Middleware ASP.NET Core + [Authorize]                                │
│ ¿JWT ausente o rechazado? ── SÍ ──> 401 Unauthorized                       │
│ NO: entrega ClaimsPrincipal al controller.                                  │
└──────────────────────────────────┬──────────────────────────────────────────┘
                                   ▼
┌─────────────────────────────────────────────────────────────────────────────┐
│ [CODE] GestionExpedientesCreateModelController.GetCreateModel()             │
│ DocuArchi.Api/Controllers/GestorDocumental/Expedientes/                     │
│ GestionExpedientesCreateModelController.cs                                  │
│ Lee claim defaulalias y HttpContext.TraceIdentifier.                        │
│ Invoca IExpedienteCreateModelService.GetAsync(string alias,string requestId)│
└──────────────────────────────────┬──────────────────────────────────────────┘
                                   ▼
┌─────────────────────────────────────────────────────────────────────────────┐
│ [CODE] ExpedienteCreateModelService.GetAsync(alias, requestId)              │
│ MiApp.Services/Service/GestorDocumental/Expedientes/                        │
│ ExpedienteCreateModelService.cs                                             │
│ ICurrentUserService.HasPermission("gd.exp.registrar")                      │
└──────────────────────────────────┬──────────────────────────────────────────┘
                                   ▼
                     ┌──────────────────────────────┐
                     │ [CONCEPT] ¿Tiene permiso?   │
                     └──────────────┬───────────────┘
                           NO       │       SÍ
                 ┌─────────────────┘       └──────────────────┐
                 ▼                                            ▼
┌───────────────────────────────┐       ┌─────────────────────────────────────┐
│ AppResponses.success=false    │       │ IInstrumentoArchivisticoScopePolicy│
│ EXPEDIENTE_CREATE_FORBIDDEN   │       │ .ResolveAsync(string alias)        │
│ Controller -> 403 Forbidden   │       │ manager => GLOBAL                  │
└───────────────────────────────┘       │ restringido => organigrama activo  │
                                        │ + áreas autorizadas del usuario     │
                                        └──────────────────┬──────────────────┘
                                                           ▼
                              ┌──────────────────────────────────────────────┐
                              │ [CONCEPT] ¿Alcance resoluble?               │
                              └───────────────┬──────────────────────────────┘
                                      NO      │      SÍ
                         ┌────────────────────┘      └────────────────────┐
                         ▼                                                ▼
┌────────────────────────────────────┐  ┌────────────────────────────────────┐
│ EXPEDIENTE_SCOPE_FORBIDDEN         │  │ Consultas de catálogos             │
│ Controller -> 403 Forbidden        │  │ IExpedienteCatalogService:         │
└────────────────────────────────────┘  │ ListExpedienteTypesAsync(alias,id) │
                                        │ ListDocumentUnitTypesAsync(...)    │
                                        │ ListConservationUnitTypesAsync(...)│
                                        │ ListFondosAsync(...)               │
                                        │ ListCyclesAsync(...)               │
                                        │ ListOrganigramasAsync(...)         │
                                        │ ListAreasAsync(scope.IdOrg,...),   │
                                        │ solo cuando IdOrganigrama > 0      │
                                        │ IInstrumentoArchivisticoQueryService│
                                        │ .ListAsync(true,alias,requestId)   │
                                        └──────────────────┬─────────────────┘
                                                           ▼
┌─────────────────────────────────────────────────────────────────────────────┐
│ [CODE] Repositorios / IDapperCrudEngine                                    │
│ MiApp.Repository/Repositorio/GestorDocumental/Expedientes/                  │
│ ExpedienteCreateCatalogRepositories.cs                                     │
│                                                                             │
│ ExpedienteTypeCatalogRepository.ListActiveAsync(defaultAlias)              │
│   tabla ra_tipo_expediente; ESTADO_TIPO=1; orden nombre ASC.                │
│ ArchivoCatalogRepository:                                                   │
│   tipos_unidad_documental; tipo_unidad_conservacion                         │
│   (ACTIVO_PARA_EXPEDIENTE=1); ra_de_fondo_documental y                     │
│   ra_de_tipos_ciclos_archivo (estado=1); orden alfabético.                  │
│ OrganizationalStructureCatalogRepository:                                  │
│   ListActiveOrganigramasAsync(alias): ESTADO_ORGANIGRAMA=1.                │
│   ListActiveAreasAsync(int organigramaId, IReadOnlyCollection<int>?         │
│     authorizedAreaIds,string alias): organigrama y, si aplica, IN de áreas.│
│ Instrumentos: repositorio existente, filtrado por alcance calculado.        │
│ Parámetros no se concatenan desde datos del cliente.                        │
└──────────────────────────────────┬──────────────────────────────────────────┘
                                   ▼
                    ┌────────────────────────────────┐
                    │ [CONCEPT] ¿Algún resultado    │
                    │ AppResponses tiene success=false?│
                    └──────────────┬─────────────────┘
                          SÍ       │       NO
             ┌─────────────────────┘       └────────────────────┐
             ▼                                                  ▼
┌───────────────────────────────────┐  ┌──────────────────────────────────────┐
│ EXPEDIENTE_CREATE_MODEL_FAILED    │  │ Construye ExpedienteCreateModelDto  │
│ Controller -> 500                 │  │ capabilities según permisos;        │
│ no expone ex.Message              │  │ catálogos; instrumentos; defaults:  │
└───────────────────────────────────┘  │ IdOrganigrama, primera área,         │
                                       │ ResolveUsuarioIdOrThrow(), fecha UTC.│
                                       │ No responsables/series/subseries.   │
                                       └──────────────────┬───────────────────┘
                                                          ▼
┌─────────────────────────────────────────────────────────────────────────────┐
│ [CODE] Respuesta 200 OK, AppResponses<ExpedienteCreateModelDto>             │
│ success=true; message="OK"; data={capabilities, tiposExpediente,            │
│ tiposUnidadDocumental, unidadesConservacion, fondos, ciclos, organigramas,  │
│ areasIniciales, instrumentosIniciales, defaults}; meta.requestId.           │
└─────────────────────────────────────────────────────────────────────────────┘

FLUJO DETALLADO DE ÁREAS

┌─────────────────────────────────────────────────────────────────────────────┐
│ [EXTERNAL] Cliente                                                         │
│ GET /api/estructura-organica/areas?organigramaId={int}                     │
│ Header Authorization: Bearer {JWT}. No envía alias ni áreas autorizadas.   │
└──────────────────────────────────┬──────────────────────────────────────────┘
                                   ▼
┌─────────────────────────────────────────────────────────────────────────────┐
│ [CODE] [Authorize] + EstructuraOrganicaController.Areas(                   │
│   [FromQuery] int organigramaId)                                           │
│ Lee defaulalias y TraceIdentifier; llama                                   │
│ IExpedienteCatalogService.ListAreasAsync(organigramaId,alias,requestId).   │
└──────────────────────────────────┬──────────────────────────────────────────┘
                                   ▼
                    ┌────────────────────────────────┐
                    │ [CONCEPT] ¿organigramaId <= 0?│
                    └───────────────┬────────────────┘
                           SÍ       │       NO
             ┌──────────────────────┘       └──────────────────────┐
             ▼                                                     ▼
┌────────────────────────────────┐       ┌────────────────────────────────────┐
│ AppResponses success=false     │       │ scopePolicy.ResolveAsync(alias)    │
│ ORGANIGRAMA_ID_INVALID         │       │ obtiene EsGlobal, IdOrganigrama y │
│ Controller.Map -> 400          │       │ AuthorizedAreaIds.                 │
└────────────────────────────────┘       └─────────────────┬──────────────────┘
                                                          ▼
              ┌─────────────────────────────────────────────────────────────┐
              │ [CONCEPT] ¿!EsGlobal y scope.IdOrganigrama != solicitado? │
              └──────────────────────────┬──────────────────────────────────┘
                                SÍ       │       NO
                 ┌───────────────────────┘       └────────────────────────┐
                 ▼                                                        ▼
┌────────────────────────────────┐   ┌────────────────────────────────────────┐
│ EXPEDIENTE_SCOPE_FORBIDDEN     │   │ [CODE] IOrganizationalStructure-      │
│ Controller.Map -> 403          │   │ CatalogRepository.ListActiveAreasAsync│
└────────────────────────────────┘   │ (int organigramaId,                   │
                                     │  IReadOnlyCollection<int>? ids,       │
                                     │  string alias)                        │
                                     │ ids=null si alcance global.           │
                                     └──────────────────┬─────────────────────┘
                                                        ▼
                    ┌────────────────────────────────────────────────────────┐
                    │ [CONCEPT] ¿ids autorizados es colección vacía?        │
                    └──────────────────────┬─────────────────────────────────┘
                                  SÍ       │       NO
                 ┌─────────────────────────┘       └──────────────────────┐
                 ▼                                                        ▼
┌───────────────────────────────┐  ┌──────────────────────────────────────────┐
│ Repository retorna [] sin SQL │  │ IDapperCrudEngine.GetAllAsync           │
│ Service -> 200 + data=[]      │  │ <OrganizationalAreaRow>(QueryOptions)   │
└───────────────────────────────┘  │ tabla areas_depart_radicacion; filtros:  │
                                    │ Registro_Organigrama...=organigramaId,   │
                                    │ Estado_Area=1, Estado_Publico_Area=1;    │
                                    │ si ids != null: Codigo_Area IN           │
                                    │ @AuthorizedAreaIds; orden Nombre_Area.   │
                                    └──────────────────┬───────────────────────┘
                                                       ▼
                          ┌──────────────────────────────────────────────┐
                          │ [CONCEPT] ¿QueryResult.Success?             │
                          └──────────────────┬───────────────────────────┘
                                  NO         │          SÍ
                    ┌────────────────────────┘          └───────────────┐
                    ▼                                                   ▼
┌──────────────────────────────────┐   ┌───────────────────────────────────────┐
│ excepción -> AREA_CATALOG_FAILED │   │ Mapea AreaOrganicaDto: idArea,       │
│ Controller.Map -> 500            │   │ idOrganigrama,codigo,nombre,activo   │
└──────────────────────────────────┘   │ -> 200 AppResponses<IReadOnlyList<...>>│
                                       └───────────────────────────────────────┘

FLUJO DETALLADO DE AUTOCOMPLETE TEXTUAL

┌─────────────────────────────────────────────────────────────────────────────┐
│ [EXTERNAL] Cliente                                                         │
│ POST /api/gestion-expedientes/campos/autocomplete                         │
│ Body {campo,texto,limite}; JWT; limite omitido toma 10.                    │
└──────────────────────────────────┬──────────────────────────────────────────┘
                                   ▼
┌─────────────────────────────────────────────────────────────────────────────┐
│ [CODE] [Authorize] + GestionExpedientesCreateModelController.Autocomplete │
│   ([FromBody] ExpedienteAutocompleteRequestDto request)                    │
│ Llama IExpedienteService.AutocompleteAsync(request,Alias(),RequestId).      │
└──────────────────────────────────┬──────────────────────────────────────────┘
                                   ▼
┌─────────────────────────────────────────────────────────────────────────────┐
│ [CODE] ExpedienteService.AutocompleteAsync(...)                            │
│ valida allowlist; normalized=request.Texto.Trim(); scope desde JWT         │
└──────────────────────────────────┬──────────────────────────────────────────┘
                                   ▼
                     ┌──────────────────────────────┐
                     │ ¿normalized.Length < 2?     │
                     └──────────────┬───────────────┘
                           SÍ       │       NO
               ┌───────────────────┘       └─────────────────────────────┐
               ▼                                                         ▼
┌──────────────────────────────────┐  ┌───────────────────────────────────────┐
│ EXPEDIENTE_AUTOCOMPLETE_TEXT_   │  │ safeLimit=Math.Clamp(limit,1,20)     │
│ INVALID -> 400                  │  │ IExpedienteRepository.Autocomplete  │
└──────────────────────────────────┘  │ Async(campo,prefijo,scope,alias)      │
                                      └──────────────────┬────────────────────┘
                                                         ▼
┌─────────────────────────────────────────────────────────────────────────────┐
│ [CODE] ExpedienteRepository.AutocompleteAsync(...)                         │
│ IDapperCrudEngine.GetAllAsync<ExpedienteAutocompleteRow>:                  │
│ tabla/columna internas por enum fijo; tenant+áreas; LIMIT parametrizado;   │
│ prefijo escapado; deduplicación y orden determinista.                      │
└──────────────────────────────────┬──────────────────────────────────────────┘
                                   ▼
                       ┌─────────────────────────────┐
                       │ ¿consulta principal falla? │
                       └─────────────┬───────────────┘
                              SÍ     │      NO
             ┌───────────────────────┘      └────────────────────────────┐
             ▼                                                           ▼
┌──────────────────────────────────┐  ┌───────────────────────────────────────┐
│ EXPEDIENTE_AUTOCOMPLETE_FAILED   │  │ Usa AuthorizedAreaIds del scope.     │
│ Service captura                  │  │ ¿Existe al menos un AreaId?          │
│ Controller -> 500                │  └──────────────────┬────────────────────┘
└──────────────────────────────────┘              NO     │     SÍ
                                         ┌───────────────┴───────────────┐
                                         ▼                               ▼
                              ┌──────────────────────┐  ┌──────────────────────┐
                              │ names queda vacío   │  │ Segunda consulta     │
                              │ y continúa mapeo    │  │ areas_depart_        │
                              └──────────┬───────────┘  │ radicacion con       │
                                         │              │ MultiValueFilters   │
                                         │              │ Codigo_Area=areaIds │
                                         │              └──────────┬───────────┘
                                         │                         ▼
                                         │              ┌──────────────────────┐
                                         │              │ ¿consulta falla?     │
                                         │              └──────────┬───────────┘
                                         │                    SÍ   │   NO
                                         │      ┌──────────────────┘   │
                                         │      ▼                      │
                                         │  RESP_AREA_CATALOG_FAILED   │
                                         │  capturado como             │
                                         │  AUTOCOMPLETE_FAILED        │
                                         │  -> 500                     │
                                         ──────────────┬─────────────────
                                                       ▼
┌─────────────────────────────────────────────────────────────────────────────┐
│ Mapea autocomplete textual: valor, etiqueta y pareja responsable          │
│ cargo,area. Éxito incluso con lista vacía -> 200 AppResponses<List<Dto>>. │
└─────────────────────────────────────────────────────────────────────────────┘

FLUJOS DETALLADOS DE CATÁLOGOS SIMPLES

┌─────────────────────────────────────────────────────────────────────────────┐
│ [EXTERNAL] Cliente + JWT                                                   │
│ A) GET /api/gestion-expedientes/tipos-expediente                           │
│ B) GET /api/archivo/tipos-unidad-documental                                │
│ C) GET /api/archivo/unidades-conservacion                                  │
│ D) GET /api/archivo/fondos                                                 │
│ E) GET /api/archivo/ciclos                                                 │
│ F) GET /api/estructura-organica/organigramas                               │
└──────────────────────────────────┬──────────────────────────────────────────┘
                                   ▼
┌─────────────────────────────────────────────────────────────────────────────┐
│ [CODE] [Authorize]                                                         │
│ JWT inválido/ausente -> 401. Controllers leen defaulalias y requestId.     │
└──────────────────────────────────┬──────────────────────────────────────────┘
                                   ▼
┌─────────────────────────────────────────────────────────────────────────────┐
│ [CODE] IExpedienteCatalogService                                           │
│ A ListExpedienteTypesAsync(string alias,string requestId)                  │
│ B ListDocumentUnitTypesAsync(string alias,string requestId)                │
│ C ListConservationUnitTypesAsync(string alias,string requestId)            │
│ D ListFondosAsync(string alias,string requestId)                           │
│ E ListCyclesAsync(string alias,string requestId)                           │
│ F ListOrganigramasAsync(string alias,string requestId)                     │
└──────────────────────────────────┬──────────────────────────────────────────┘
                                   ▼
┌─────────────────────────────────────────────────────────────────────────────┐
│ [CODE] Repositorio -> IDapperCrudEngine.GetAllAsync<T>(QueryOptions)       │
│ A ra_tipo_expediente: ESTADO_TIPO=1; orden nombre.                        │
│ B tipos_unidad_documental: sin filtro de estado; orden nombre.             │
│ C tipo_unidad_conservacion: ACTIVO_PARA_EXPEDIENTE=1; orden nombre.        │
│ D ra_de_fondo_documental: estado_ciclo_archivo=1; orden nombre.            │
│ E ra_de_tipos_ciclos_archivo: estado_ciclo_archivo=1; orden nombre.        │
│ F registro_organigrama: ESTADO_ORGANIGRAMA=1; orden ID.                   │
│ Tabla, columnas y filtros son constantes backend; alias procede del JWT.   │
└──────────────────────────────────┬──────────────────────────────────────────┘
                                   ▼
                   ┌────────────────────────────────┐
                   │ [CONCEPT] ¿Es F organigramas? │
                   └───────────────┬────────────────┘
                          NO       │       SÍ
             ┌─────────────────────┘       └─────────────────────────┐
             ▼                                                       ▼
┌────────────────────────────────┐  ┌────────────────────────────────────────┐
│ Mapea filas al DTO específico. │  │ scopePolicy.ResolveAsync(alias)       │
└────────────────┬───────────────┘  │ ¿scope.EsGlobal?                      │
                 │                  │ SÍ: conserva todos.                    │
                 │                  │ NO: Where(Id == scope.IdOrganigrama). │
                 │                  │ UnauthorizedAccessException -> 403    │
                 │                  │ EXPEDIENTE_SCOPE_FORBIDDEN.            │
                 │                  └──────────────────┬─────────────────────┘
                 ───────────────────────────────────────
                                   ▼
                     ┌──────────────────────────────┐
                     │ ¿Consulta/mapeo exitoso?    │
                     └──────────────┬───────────────┘
                           SÍ       │       NO
             ┌──────────────────────┘       └────────────────────────────┐
             ▼                                                           ▼
┌───────────────────────────────────┐  ┌─────────────────────────────────────┐
│ 200 AppResponses<IReadOnlyList>   │  │ 500 y código según operación:      │
│ success=true; [] también es éxito │  │ EXPEDIENTE_TYPE_CATALOG_FAILED,    │
│ meta.requestId                    │  │ DOCUMENT_UNIT_TYPE_CATALOG_FAILED, │
└───────────────────────────────────┘  │ CONSERVATION_UNIT_TYPE_CATALOG_FAILED,│
                                       │ FONDO_CATALOG_FAILED,                │
                                       │ ARCHIVE_CYCLE_CATALOG_FAILED u       │
                                       │ ORGANIGRAMA_CATALOG_FAILED.          │
                                       └─────────────────────────────────────┘

Regla central:

  dato del cliente ──> filtro solicitado ──> backend calcula alcance
                                               │
                            ┌──────────────────┴───────────────────┐
                            ▼                                      ▼
                       autorizado                           no autorizado
                            │                                      │
                            ▼                                      ▼
                    consulta parametrizada                    403 Forbidden

REFERENCIAS ESTRUCTURALES VERIFICABLES

CODE-REF: DocuArchi.Api.Controllers.GestorDocumental.Expedientes.GestionExpedientesCreateModelController.GetCreateModel() : System.Threading.Tasks.Task<Microsoft.AspNetCore.Mvc.ActionResult<MiApp.DTOs.DTOs.Utilidades.AppResponses<MiApp.DTOs.DTOs.GestorDocumental.Expedientes.ExpedienteCreateModelDto>>>
CODE-REF: MiApp.Services.Service.GestorDocumental.Expedientes.IExpedienteCreateModelService.GetAsync(System.String,System.String) : System.Threading.Tasks.Task<MiApp.DTOs.DTOs.Utilidades.AppResponses<MiApp.DTOs.DTOs.GestorDocumental.Expedientes.ExpedienteCreateModelDto>>
CODE-REF: MiApp.Services.Service.GestorDocumental.Expedientes.IExpedienteCatalogService.ListAreasAsync(System.Int32,System.String,System.String) : System.Threading.Tasks.Task<MiApp.DTOs.DTOs.Utilidades.AppResponses<System.Collections.Generic.IReadOnlyList<MiApp.DTOs.DTOs.GestorDocumental.Expedientes.AreaOrganicaDto>>>
CODE-REF: MiApp.Services.Service.GestorDocumental.Expedientes.IExpedienteService.AutocompleteAsync(MiApp.DTOs.DTOs.GestorDocumental.Expedientes.ExpedienteAutocompleteRequestDto,System.String,System.String) : System.Threading.Tasks.Task<MiApp.DTOs.DTOs.Utilidades.AppResponses<MiApp.DTOs.DTOs.GestorDocumental.Expedientes.ExpedienteAutocompleteResponseDto>>
