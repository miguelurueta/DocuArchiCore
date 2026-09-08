# Funciones

## ObtenerMetadataFormularioAsync

- Ruta: `MiApp.Services/Service/Radicacion/PlantillaValidacion/TercerosPlantillaUbicacionService.cs`
- Firma: `Task<AppResponses<TerceroUbicacionMetadataDto>> ObtenerMetadataFormularioAsync(int idScript, IReadOnlyCollection<CAMPOS_PLANTILLA_VALIDACION_PQR> metadata, IDictionary<string, object?> valores, string defaultDbAlias, string requestId, int? usuarioId = null)`
- Responsabilidad: construir metadata de ubicacion para el formulario.
- Parametros: `idScript`, metadata de campos, valores actuales, alias DB, `requestId`, usuario.
- Retorno: `AppResponses<TerceroUbicacionMetadataDto>`.
- Errores: `TERCEROS_UBICACION_*`.
- Dependencias: `ITercerosPlantillaUbicacionRepository`, logger.
- Observabilidad: log de exito con `requestId`, `usuarioId`, `idScript`, cantidad de campos.
- Pruebas: `TercerosPlantillaUbicacionServiceTests`.

## ObtenerPaisesAsync

- Ruta: `TercerosPlantillaUbicacionService.cs`
- Firma: `Task<AppResponses<List<TerceroCampoOpcionDto>>> ObtenerPaisesAsync(int idScript, string defaultDbAlias, string requestId, int? usuarioId = null)`
- Responsabilidad: validar gate y retornar paises.
- Parametros: `idScript`, alias DB, `requestId`, usuario.
- Retorno: lista de opciones.
- Errores: validacion, claim requerido, disabled, repository.
- Dependencias: repository.
- Observabilidad: log de opciones.
- Pruebas: service/controller/repository.

## ObtenerDepartamentosPorPaisAsync

- Ruta: `TercerosPlantillaUbicacionService.cs`
- Firma: `Task<AppResponses<List<TerceroCampoOpcionDto>>> ObtenerDepartamentosPorPaisAsync(int idScript, int idPais, string defaultDbAlias, string requestId, int? usuarioId = null)`
- Responsabilidad: retornar departamentos filtrados.
- Parametros: `idScript`, `idPais`, alias DB, `requestId`, usuario.
- Retorno: lista de opciones.
- Errores: `idPais <= 0`, gate disabled, repository.
- Dependencias: repository.
- Observabilidad: log de opciones.
- Pruebas: service/repository.

## ObtenerMunicipiosPorDepartamentoAsync

- Ruta: `TercerosPlantillaUbicacionService.cs`
- Firma: `Task<AppResponses<List<TerceroCampoOpcionDto>>> ObtenerMunicipiosPorDepartamentoAsync(int idScript, int idDepartamento, string defaultDbAlias, string requestId, int? usuarioId = null)`
- Responsabilidad: retornar municipios filtrados.
- Parametros: `idScript`, `idDepartamento`, alias DB, `requestId`, usuario.
- Retorno: lista de opciones.
- Errores: `idDepartamento <= 0`, gate disabled, repository.
- Dependencias: repository.
- Observabilidad: log de opciones.
- Pruebas: service/repository.
