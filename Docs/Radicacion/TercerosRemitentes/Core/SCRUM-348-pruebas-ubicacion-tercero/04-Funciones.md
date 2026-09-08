# Funciones Bajo Prueba

## ObtenerMetadataFormularioAsync

- Repo: `MiApp.Services`
- Ruta: `Service/Radicacion/PlantillaValidacion/TercerosPlantillaUbicacionService.cs`
- Firma: `Task<AppResponses<TerceroUbicacionMetadataDto>> ObtenerMetadataFormularioAsync(int idScript, IReadOnlyCollection<CAMPOS_PLANTILLA_VALIDACION_PQR> metadata, IDictionary<string, object?> valores, string defaultDbAlias, string requestId, int? usuarioId = null)`
- Responsabilidad: construir metadata condicional de pais/departamento/municipio para el formulario de terceros.
- Parametros: `idScript`, metadata dinamica, valores actuales, alias de base de datos, `requestId`, `usuarioId`.
- Retorno: `AppResponses<TerceroUbicacionMetadataDto>`.
- Errores: `TERCEROS_UBICACION_VALIDATION`, `TERCEROS_UBICACION_CAMPO_NO_CONFIGURADO`, `TERCEROS_UBICACION_REPOSITORY_ERROR`.
- Dependencias: `ITercerosPlantillaUbicacionRepository`, `TercerosPlantillaValidacionErrorResponseFactory`, logger.
- Observabilidad: conserva `requestId`, `usuarioId`, `idScript` y cantidad de campos en logs existentes.
- Cobertura SCRUM-348: ubicacion deshabilitada, ubicacion habilitada, metadata incompleta, valores historicos que no existen en catalogo.
- Pruebas: `TercerosPlantillaUbicacionServiceTests`.

## ObtenerPaisesAsync

- Repo: `MiApp.Services`
- Firma: `Task<AppResponses<List<TerceroCampoOpcionDto>>> ObtenerPaisesAsync(int idScript, string defaultDbAlias, string requestId, int? usuarioId = null)`
- Responsabilidad: validar gate de ubicacion y devolver paises activos.
- Parametros: `idScript`, alias, `requestId`, `usuarioId`.
- Retorno: `AppResponses<List<TerceroCampoOpcionDto>>`.
- Errores: validacion, claim faltante, ubicacion deshabilitada, error repository.
- Dependencias: repository de ubicacion y factory de errores.
- Observabilidad: log de resultados por campo `pais`.
- Cobertura SCRUM-348: `idScript <= 0`, gate deshabilitado y contrato `AppResponses`.
- Pruebas: `TercerosPlantillaUbicacionServiceTests`, `TercerosPlantillaUbicacionContractTests`.

## ObtenerDepartamentosPorPaisAsync

- Repo: `MiApp.Services`
- Firma: `Task<AppResponses<List<TerceroCampoOpcionDto>>> ObtenerDepartamentosPorPaisAsync(int idScript, int idPais, string defaultDbAlias, string requestId, int? usuarioId = null)`
- Responsabilidad: validar gate y cargar departamentos filtrados por pais.
- Parametros: `idScript`, `idPais`, alias, `requestId`, `usuarioId`.
- Retorno: `AppResponses<List<TerceroCampoOpcionDto>>`.
- Errores: `idPais <= 0`, claim faltante, ubicacion deshabilitada, error repository.
- Dependencias: repository de ubicacion y factory de errores.
- Observabilidad: log de resultados por campo `departamento`.
- Cobertura SCRUM-348: `idPais <= 0` no consulta repository y responde error funcional.
- Pruebas: `TercerosPlantillaUbicacionServiceTests`, `TercerosPlantillaValidacionRepositoryTests`.

## ObtenerMunicipiosPorDepartamentoAsync

- Repo: `MiApp.Services`
- Firma: `Task<AppResponses<List<TerceroCampoOpcionDto>>> ObtenerMunicipiosPorDepartamentoAsync(int idScript, int idDepartamento, string defaultDbAlias, string requestId, int? usuarioId = null)`
- Responsabilidad: validar gate y cargar municipios filtrados por departamento.
- Parametros: `idScript`, `idDepartamento`, alias, `requestId`, `usuarioId`.
- Retorno: `AppResponses<List<TerceroCampoOpcionDto>>`.
- Errores: `idDepartamento <= 0`, claim faltante, ubicacion deshabilitada, error repository.
- Dependencias: repository de ubicacion y factory de errores.
- Observabilidad: log de resultados por campo `municipio`.
- Cobertura SCRUM-348: `idDepartamento <= 0` no consulta repository y responde error funcional.
- Pruebas: `TercerosPlantillaUbicacionServiceTests`, `TercerosPlantillaValidacionRepositoryTests`.

## Endpoints De Ubicacion

- Repo: `DocuArchi.Api`
- Controller: `TercerosPlantillaValidacionController`
- Rutas:
  - `GET api/PlantillaRadicado/terceros/ubicacion/paises`
  - `GET api/PlantillaRadicado/terceros/ubicacion/departamentos`
  - `GET api/PlantillaRadicado/terceros/ubicacion/municipios`
- Cobertura SCRUM-348: `[ApiController]`, `[Authorize]`, `[HttpGet]`, `ProducesResponseType` 200/400/500 con `AppResponses<List<TerceroCampoOpcionDto>>`.
- Responsabilidad: exponer cascadas de ubicacion y delegar toda la logica al service.
- Parametros: `idScript`, `idPais`, `idDepartamento` segun endpoint.
- Retorno: `ActionResult<AppResponses<List<TerceroCampoOpcionDto>>>`.
- Errores: claim faltante, permiso insuficiente, service no registrado, error tecnico sanitizado.
- Dependencias: `IClaimValidationService`, `ITercerosPlantillaUbicacionService`, permission service, current user.
- Observabilidad: usa `HttpContext.TraceIdentifier` como `requestId`.
- Pruebas: `TercerosPlantillaValidacionControllerTests`, `TercerosPlantillaUbicacionContractTests`.
