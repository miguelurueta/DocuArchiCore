# Inventario técnico

| Tipo | Repositorio / ruta | Clase o interfaz | Nombre exacto | Parámetros y tipos | Retorno | Descripción / dependencias |
|---|---|---|---|---|---|---|
| Endpoint | DocuArchi.Api / Controllers/GestorDocumental/Expedientes/GestionExpedientesCreateModelController.cs | GestionExpedientesCreateModelController | GetCreateModel | No aplica | Task<ActionResult<AppResponses<ExpedienteCreateModelDto>>> | GET `/api/gestion-expedientes/create-model`; `[Authorize]`; usa IExpedienteCreateModelService |
| Endpoint | DocuArchi.Api / mismo archivo | GestionExpedientesCreateModelController | GetTypes | No aplica | Task<ActionResult<AppResponses<IReadOnlyList<TipoExpedienteDto>>>> | GET `/api/gestion-expedientes/tipos-expediente` |
| Endpoint | DocuArchi.Api / Controllers/GestorDocumental/Archivo/ArchivoCatalogosController.cs | ArchivoCatalogosController | Fondos / Ciclos / Unidades / TiposUnidad | No aplica | Task<ActionResult<AppResponses<IReadOnlyList<T>>>> | GET bajo `/api/archivo`; delega a IExpedienteCatalogService |
| Endpoint | DocuArchi.Api / Controllers/GestorDocumental/EstructuraOrganica/EstructuraOrganicaController.cs | EstructuraOrganicaController | Organigramas | No aplica | Task<ActionResult<AppResponses<IReadOnlyList<OrganigramaDto>>>> | GET `/api/estructura-organica/organigramas` |
| Endpoint | DocuArchi.Api / mismo archivo | EstructuraOrganicaController | Areas | int organigramaId | Task<ActionResult<AppResponses<IReadOnlyList<AreaOrganicaDto>>>> | valida id y alcance en servicio |
| Endpoint | DocuArchi.Api / Controllers/Usuarios/ResponsablesGestionController.cs | ResponsablesGestionController | Search | string texto, int limit=20 | Task<ActionResult<AppResponses<IReadOnlyList<ResponsableGestionDto>>>> | búsqueda diferida |
| Servicio | MiApp.Services / Service/GestorDocumental/Expedientes/ExpedienteCreateModelService.cs | IExpedienteCreateModelService / ExpedienteCreateModelService | GetAsync | string alias, string requestId | Task<AppResponses<ExpedienteCreateModelDto>> | permiso, alcance, catálogos, instrumentos y defaults |
| Servicio | MiApp.Services / mismo archivo | IExpedienteCatalogService / ExpedienteCatalogService | ListExpedienteTypesAsync, ListDocumentUnitTypesAsync, ListConservationUnitTypesAsync, ListFondosAsync, ListCyclesAsync, ListOrganigramasAsync | string alias, string requestId | Task<AppResponses<IReadOnlyList<T>>> | mapea filas de catálogo |
| Servicio | MiApp.Services / mismo archivo | IExpedienteCatalogService / ExpedienteCatalogService | ListAreasAsync | int organigramaId, string alias, string requestId | Task<AppResponses<IReadOnlyList<AreaOrganicaDto>>> | valida id y alcance |
| Servicio | MiApp.Services / mismo archivo | IExpedienteCatalogService / ExpedienteCatalogService | SearchResponsablesAsync | string texto, int limit, string alias, string requestId | Task<AppResponses<IReadOnlyList<ResponsableGestionDto>>> | mínimo 3 caracteres; límite 1..20 |
| Repositorio | MiApp.Repository / Repositorio/GestorDocumental/Expedientes/ExpedienteCreateCatalogRepositories.cs | IExpedienteTypeCatalogRepository / ExpedienteTypeCatalogRepository | ListActiveAsync | string defaultAlias | Task<IReadOnlyList<ExpedienteTypeRow>> | ra_tipo_expediente, estado=1 |
| Repositorio | MiApp.Repository / mismo archivo | IArchivoCatalogRepository / ArchivoCatalogRepository | ListDocumentUnitTypesAsync, ListConservationUnitTypesAsync, ListFondosAsync, ListCyclesAsync | string alias | Task<IReadOnlyList<...Row>> | catálogos archivísticos activos |
| Repositorio | MiApp.Repository / mismo archivo | IOrganizationalStructureCatalogRepository / OrganizationalStructureCatalogRepository | ListActiveOrganigramasAsync | string alias | Task<IReadOnlyList<OrganigramaRow>> | organigramas activos |
| Repositorio | MiApp.Repository / mismo archivo | IOrganizationalStructureCatalogRepository / OrganizationalStructureCatalogRepository | ListActiveAreasAsync | int organigramaId, IReadOnlyCollection<int>? authorizedAreaIds, string alias | Task<IReadOnlyList<OrganizationalAreaRow>> | organigrama + áreas autorizadas |
| Repositorio | MiApp.Repository / mismo archivo | IResponsableGestionRepository / ResponsableGestionRepository | SearchAsync | string text, int limit, string defaultAlias | Task<IReadOnlyList<ResponsableGestionRow>> | consulta parametrizada |
| Función interna | MiApp.Services / Service/GestorDocumental/Expedientes/ExpedienteCreateModelService.cs | Responses | Ok<T> | T data, string id | AppResponses<T> | crea respuesta exitosa y `meta.requestId` |
| Función interna | MiApp.Services / mismo archivo | Responses | Fail<T> | string code, string message, string id | AppResponses<T> | crea error sanitizado con Code, UserMessage y RequestId |
| Composición DI | DocuArchi.Api / Infrastructure/DependencyInjection/GestionExpedientesServiceCollectionExtensions.cs | GestionExpedientesServiceCollectionExtensions | AddGestionExpedientes | IServiceCollection services, IConfiguration configuration | IServiceCollection | registra interfaces e implementaciones `Scoped`; `configuration` no se usa directamente |
| DTO | MiApp.DTOs / DTOs/GestorDocumental/Expedientes/ExpedienteCreateDtos.cs | ExpedienteCreateModelDto | propiedades | capabilities y colecciones tipadas | No aplica | contrato agregado |
| DTO | MiApp.DTOs / mismo archivo | TipoExpedienteDto, TipoUnidadDocumentalDto, UnidadConservacionDto, FondoDto, OrganigramaDto, AreaOrganicaDto, ResponsableGestionDto, ExpedienteCreateDefaultsDto | propiedades JSON declaradas | tipos C# del archivo | No aplica | contratos de catálogo/defaults |

## Propiedades de DTO

Todas las propiedades son de salida; no existe body de entrada en SCRUM-400. Las propiedades con inicializador vacío no requieren valor del consumidor. `string?` e `int?` admiten nulo; las demás no.

| DTO | Propiedad JSON / C# | Tipo | Obligatoria | Validación o regla |
|---|---|---|---|---|
| ExpedienteCreateModelDto | capabilities / Capabilities | ExpedienteCapabilitiesDto | Sí | calculada desde permisos y alcance |
| ExpedienteCreateModelDto | tiposExpediente / TiposExpediente | IReadOnlyList<TipoExpedienteDto> | Sí | lista, puede estar vacía |
| ExpedienteCreateModelDto | tiposUnidadDocumental / TiposUnidadDocumental | IReadOnlyList<TipoUnidadDocumentalDto> | Sí | lista, puede estar vacía |
| ExpedienteCreateModelDto | unidadesConservacion / UnidadesConservacion | IReadOnlyList<UnidadConservacionDto> | Sí | solo `ACTIVO_PARA_EXPEDIENTE=1` |
| ExpedienteCreateModelDto | fondos / Fondos | IReadOnlyList<FondoDto> | Sí | solo estado activo |
| ExpedienteCreateModelDto | ciclos / Ciclos | IReadOnlyList<CicloArchivoDto> | Sí | reutiliza DTO existente |
| ExpedienteCreateModelDto | organigramas / Organigramas | IReadOnlyList<OrganigramaDto> | Sí | limitada por alcance |
| ExpedienteCreateModelDto | areasIniciales / AreasIniciales | IReadOnlyList<AreaOrganicaDto> | Sí | vacía para alcance global sin organigrama efectivo |
| ExpedienteCreateModelDto | instrumentosIniciales / InstrumentosIniciales | IReadOnlyList<InstrumentoArchivisticoDto> | Sí | activos y según alcance |
| ExpedienteCreateModelDto | defaults / Defaults | ExpedienteCreateDefaultsDto | Sí | calculados por backend |
| TipoExpedienteDto | idTipoExpediente / IdTipoExpediente | int | Sí | identificador persistido |
| TipoExpedienteDto | nombre / Nombre | string | Sí | vacío solo si origen fuese nulo |
| TipoExpedienteDto | requiereUnidadConservacion / RequiereUnidadConservacion | bool | Sí | columna igual a 1 |
| TipoExpedienteDto | activo / Activo | bool | Sí | columna igual a 1 |
| TipoUnidadDocumentalDto | idTipoUnidadDocumental / IdTipoUnidadDocumental | int | Sí | identificador persistido |
| TipoUnidadDocumentalDto | nombre / Nombre | string | Sí | No aplica validación adicional |
| UnidadConservacionDto | idTipoUnidadConservacion / IdTipoUnidadConservacion | int | Sí | identificador persistido |
| UnidadConservacionDto | nombre / Nombre | string | Sí | No aplica validación adicional |
| UnidadConservacionDto | descripcion / Descripcion | string? | No | admite nulo |
| UnidadConservacionDto | activoParaExpediente / ActivoParaExpediente | bool | Sí | siempre true por filtro actual |
| FondoDto | idFondo / IdFondo | int | Sí | identificador persistido |
| FondoDto | nombre / Nombre | string | Sí | No aplica validación adicional |
| FondoDto | activo / Activo | bool | Sí | siempre true por filtro actual |
| OrganigramaDto | idOrganigrama / IdOrganigrama | int | Sí | identificador persistido |
| OrganigramaDto | nombre / Nombre | string | Sí | No aplica validación adicional |
| OrganigramaDto | activo / Activo | bool | Sí | siempre true por filtro actual |
| AreaOrganicaDto | idArea / IdArea | int | Sí | identificador persistido |
| AreaOrganicaDto | idOrganigrama / IdOrganigrama | int | Sí | coincide con filtro autorizado |
| AreaOrganicaDto | codigo / Codigo | string? | No | admite nulo |
| AreaOrganicaDto | nombre / Nombre | string | Sí | No aplica validación adicional |
| AreaOrganicaDto | activo / Activo | bool | Sí | estado activo y público |
| ResponsableGestionDto | idResponsable / IdResponsable | int | Sí | identificador persistido |
| ResponsableGestionDto | nombreCompleto / NombreCompleto | string | Sí | coincidencia de búsqueda |
| ResponsableGestionDto | identificacion / Identificacion | string? | No | admite nulo; no se persiste en evidencia E2E |
| ResponsableGestionDto | cargo / Cargo | string? | No | admite nulo |
| ResponsableGestionDto | area / Area | string? | No | admite nulo |
| ExpedienteCreateDefaultsDto | idOrganigrama / IdOrganigrama | int? | No | nulo para manager/global |
| ExpedienteCreateDefaultsDto | idArea / IdArea | int? | No | primera área autorizada o nulo |
| ExpedienteCreateDefaultsDto | idResponsable / IdResponsable | int? | No | claim `usuarioid`; falla composición si es inválido |
| ExpedienteCreateDefaultsDto | fechaExtremaInicial / FechaExtremaInicial | DateTime | Sí | `DateTime.UtcNow.Date` |

## Elementos implementados sin participación en el flujo

`CatalogoItemDto` existe en `MiApp.DTOs/DTOs/GestorDocumental/Expedientes/ExpedienteCreateDtos.cs`, pero ningún endpoint o servicio de SCRUM-400 lo retorna actualmente. Se inventaría como código existente, no como contrato operativo. No se identificaron Models persistentes nuevos ni cambios de esquema.
