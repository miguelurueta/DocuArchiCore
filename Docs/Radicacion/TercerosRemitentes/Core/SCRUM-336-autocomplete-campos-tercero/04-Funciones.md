# Funciones

## TercerosPlantillaValidacionController.AutocompleteCampo

Repo: DocuArchi.Api
Ruta: `Controllers/Radicacion/PlantillaRadicado/TercerosPlantillaValidacionController.cs`
Firma: `Task<ActionResult<AppResponses<List<TerceroCampoAutocompleteOptionDto>>>> AutocompleteCampo(TerceroCampoAutocompleteRequestDto request)`
Responsabilidad: validar claim `defaulalias`, delegar al service y resolver status HTTP catalogado.
Parametros: `request.IdScript`, `request.NombreCampo`, `request.TextoBuscado`.
Retorno: `ActionResult<AppResponses<List<TerceroCampoAutocompleteOptionDto>>>`.
Errores: claim faltante, errores funcionales del service, error inesperado sanitizado.
Dependencias: `IClaimValidationService`, `ITercerosPlantillaValidacionService`, `ICurrentUserService`, logger.
Observabilidad: log de error inesperado con `requestId`.
Pruebas: `AutocompleteCampo_CuandoClaimFalta_RetornaBadRequest`, `AutocompleteCampo_CuandoServiceOk_RetornaContratoDominio`.

## ITercerosPlantillaValidacionService.AutocompleteCampoAsync

Repo: MiApp.Services
Ruta: `Service/Radicacion/PlantillaValidacion/TercerosPlantillaValidacionService.cs`
Firma: `Task<AppResponses<List<TerceroCampoAutocompleteOptionDto>>> AutocompleteCampoAsync(TerceroCampoAutocompleteRequestDto request, string defaultDbAlias, string requestId, int? usuarioId = null)`
Responsabilidad: validar request, resolver script, consultar metadata, validar campo permitido y pedir opciones al repository.
Parametros: request, `defaultDbAlias`, `requestId`, `usuarioId`.
Retorno: `AppResponses<List<TerceroCampoAutocompleteOptionDto>>`.
Errores: validation, claim required, field not allowed, not applicable, repository error, unexpected.
Dependencias: `ITercerosPlantillaValidacionRepository`, `ICamposPlantillaValidacionR`, logger.
Observabilidad: log `terceros_autocomplete_success` y `terceros_autocomplete_unexpected`.
Pruebas: `AutocompleteCampoAsync_CampoNoPertenecePlantilla_RetornaFieldNotAllowed`, `AutocompleteCampoAsync_CampoSinFuente_RetornaNotApplicable`, `AutocompleteCampoAsync_CampoAutocomplete_RetornaOpciones`.

## ITercerosPlantillaValidacionRepository.SolicitaOpcionesAutocompleteCampoAsync

Repo: MiApp.Repository
Ruta: `Repositorio/Radicador/PlantillaValidacion/TercerosPlantillaValidacionRepository.cs`
Firma: `Task<AppResponse<List<TerceroCampoAutocompleteOptionDto>>> SolicitaOpcionesAutocompleteCampoAsync(string nombrePlantillaValidacion, string nombreCampo, string textoBuscado, int limite, string defaultDbAlias)`
Responsabilidad: ejecutar consulta acotada con `DapperCrudEngine` y `QueryOptions`.
Validaciones: identificadores seguros para tabla/campo, limite entre 1 y 20.
Parametros: `nombrePlantillaValidacion`, `nombreCampo`, `textoBuscado`, `limite`, `defaultDbAlias`.
Retorno: `AppResponse<List<TerceroCampoAutocompleteOptionDto>>`.
Errores/excepciones: retorna `Success=false` con error controlado si falla DapperCrudEngine o identificador invalido.
Dependencias: `IDapperCrudEngine`.
Observabilidad: metadata generada por `AppMetaBuilder`.
Pruebas: `SolicitaOpcionesAutocompleteCampoAsync_UsaQueryOptionsConCampoPermitidoYPrefijo`.
