# Funciones

## TramiteController.ApListaRadicadosPendientes GET

- Repo: DocuArchi.Api
- Ruta: `Controllers/Radicacion/Tramite/TramiteController.cs`
- Firma: `Task<ActionResult<AppResponses<DynamicUiTableDto>>> ApListaRadicadosPendientes()`
- Responsabilidad: exponer listado compatible sin body.
- Parametros: claims `usuarioid`, `defaulalias`.
- Retorno: `AppResponses<DynamicUiTableDto>`.
- Errores: claim faltante, usuario invalido, error controlado del service.
- Pruebas: `TramiteControllerContractTests`.

## TramiteController.ApListaRadicadosPendientes POST

- Repo: DocuArchi.Api
- Ruta: `Controllers/Radicacion/Tramite/TramiteController.cs`
- Firma: `Task<ActionResult<AppResponses<DynamicUiTableDto>>> ApListaRadicadosPendientes(DynamicUiTableQueryRequestDto? request)`
- Responsabilidad: exponer listado AppTable con server-side paging/search/sort.
- Parametros: claims y body `DynamicUiTableQueryRequestDto`.
- Retorno: `AppResponses<DynamicUiTableDto>`.
- Errores: error sanitizado `RADICACION_PENDIENTES_ERROR`.
- Pruebas: `TramiteControllerContractTests`, E2E live SCRUM-318.

## ListaRadicadosPendientesService.SolicitaListaRadicadosPendientes GET

- Repo: MiApp.Services
- Ruta: `Service/Radicacion/Tramite/ListaRadicadosPendientesService.cs`
- Firma: `Task<AppResponses<DynamicUiTableDto>> SolicitaListaRadicadosPendientes(int idUsuarioGestion, string defaultDbAlias)`
- Responsabilidad: compatibilidad GET con tabla completa.
- Parametros: `idUsuarioGestion`, `defaultDbAlias`.
- Retorno: `AppResponses<DynamicUiTableDto>`.
- Compatibilidad: usa `PageSize = 0` para comportamiento no paginado.

## ListaRadicadosPendientesService.SolicitaListaRadicadosPendientes POST

- Repo: MiApp.Services
- Firma: `Task<AppResponses<DynamicUiTableDto>> SolicitaListaRadicadosPendientes(int idUsuarioGestion, string defaultDbAlias, DynamicUiTableQueryRequestDto request)`
- Responsabilidad: flujo AppTable server-side.
- Parametros: usuario, alias y request.
- Validaciones: usuario positivo, alias requerido, sort allowlist, page normalizado, pageSize maximo 100.
- Retorno: tabla dinamica con columnas, filas, acciones, sorting y pagination.
- Pruebas: `ListaRadicadosPendientesServiceTests`.

## ListaRadicadosPendientesRepository.SolicitaListaRadicadosPendientes

- Repo: MiApp.Repository
- Firma: `Task<AppResponses<List<ListaRadicadosPendientesRow>>> SolicitaListaRadicadosPendientes(int idPlantilla, int idUsuarioRadicacion, string defaultDbAlias, int? limit, int? offset, string search, string sortField, string sortDir)`
- Responsabilidad: obtener filas pendientes.
- Parametros: plantilla, usuario radicador, alias, paginacion, busqueda y orden.
- Retorno: lista de `ListaRadicadosPendientesRow`.
- Pruebas: `ListaRadicadosPendientesRepositoryTests`.

## ListaRadicadosPendientesRepository.CuentaListaRadicadosPendientes

- Repo: MiApp.Repository
- Firma: `Task<AppResponses<int>> CuentaListaRadicadosPendientes(int idPlantilla, int idUsuarioRadicacion, string defaultDbAlias, string search)`
- Responsabilidad: total filtrado para paginacion.
- Retorno: entero total.
- Pruebas: `ListaRadicadosPendientesRepositoryTests`.

## ListaRadicadosPendientesMapping.Register

- Repo: MiApp.Services
- Ruta: `Service/Mapping/Radicacion/Tramite/ListaRadicadosPendientesMapping.cs`
- Responsabilidad: mapear `ListaRadicadosPendientesRow` a `ListaRadicadosPendientesDto`.
- Retorno: mapping AutoMapper.

