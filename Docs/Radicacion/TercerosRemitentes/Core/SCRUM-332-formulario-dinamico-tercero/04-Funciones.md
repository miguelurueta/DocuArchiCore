# Funciones

## TercerosPlantillaValidacionController.ObtenerFormulario

Ruta: `DocuArchi.Api/Controllers/Radicacion/PlantillaRadicado/TercerosPlantillaValidacionController.cs`
Firma: `Task<ActionResult<AppResponses<TerceroFormularioResponseDto>>> ObtenerFormulario(TerceroFormularioRequestDto request)`
Responsabilidad: validar claim `defaulalias`, delegar al service y resolver status HTTP desde catalogo.
Parametros: `request` con `IdScript`, `Modo`, `IdRegistro` opcional.
Retorno: `ActionResult<AppResponses<TerceroFormularioResponseDto>>`.
Errores: `TERCEROS_FORMULARIO_CLAIM_REQUIRED`, `TERCEROS_FORMULARIO_UNEXPECTED`.
Dependencias: `IClaimValidationService`, `ITercerosPlantillaValidacionService`, `ILogger`.
Observabilidad: usa `HttpContext.TraceIdentifier` como `requestId` y registra excepciones inesperadas.
Pruebas: `TercerosPlantillaValidacionControllerTests`.

## TercerosPlantillaValidacionService.ObtenerFormularioAsync

Ruta: `MiApp.Services/Service/Radicacion/PlantillaValidacion/TercerosPlantillaValidacionService.cs`
Firma: `Task<AppResponses<TerceroFormularioResponseDto>> ObtenerFormularioAsync(TerceroFormularioRequestDto request, string defaultDbAlias, string requestId, int? usuarioId = null)`
Responsabilidad: validar request, resolver script/plantilla, cargar campos, cargar valores en modo editar y mapear DTO.
Parametros: `request`, `defaultDbAlias`, `requestId`, `usuarioId` opcional.
Retorno: `AppResponses<TerceroFormularioResponseDto>`.
Errores: validation, claim required, not found, duplicated pk, repository error, unexpected.
Dependencias: `ITercerosPlantillaValidacionRepository`, `ICamposPlantillaValidacionR`, `ILogger`.
Observabilidad: logs `terceros_formulario_success` y `terceros_formulario_unexpected` con `durationMs`.
Pruebas: `TercerosPlantillaValidacionServiceTests`.

## TercerosPlantillaValidacionRepository.SolicitaScriptFormularioAsync

Ruta: `MiApp.Repository/Repositorio/Radicador/PlantillaValidacion/TercerosPlantillaValidacionRepository.cs`
Firma: `Task<AppResponse<TerceroScriptFormularioDataDto>> SolicitaScriptFormularioAsync(int idScript, string defaultDbAlias)`
Responsabilidad: obtener script activo, id/nombre de plantilla de validacion y estado.
Parametros: `idScript`, `defaultDbAlias`.
Retorno: `AppResponse<TerceroScriptFormularioDataDto>`.
Tablas: `ra_script_actividades`, `relacion_script_plantilla`, `plantilla_validacion`.
Dependencias: `IDapperCrudEngine`.
Observabilidad: `AppMetaBuilder` en respuestas de persistencia.
Pruebas: cubierto indirectamente por E2E real.

## TercerosPlantillaValidacionRepository.SolicitaValoresRegistroAsync

Firma: `Task<AppResponse<List<object>>> SolicitaValoresRegistroAsync(string nombrePlantillaValidacion, string campoPrimaryKey, int idRegistro, IReadOnlyCollection<string> columnas, string defaultDbAlias)`
Responsabilidad: obtener valores actuales para modo editar por primary key.
Entrada sensible: nombre de tabla y columnas vienen de metadata de base, no del usuario.
Parametros: `nombrePlantillaValidacion`, `campoPrimaryKey`, `idRegistro`, `columnas`, `defaultDbAlias`.
Retorno: `AppResponse<List<object>>`.
Dependencias: `IDapperCrudEngine`.
Observabilidad: `AppMetaBuilder` en respuestas de persistencia.
Pruebas: cubierto indirectamente por E2E real.

## TercerosPlantillaValidacionErrorResponseFactory.Build

Responsabilidad: construir `AppResponses<T>` de error con `Code`, `UserMessage`, `meta.Status`, `meta.RequestId` y mensaje tecnico sanitizado.
Parametros: `code`, `requestId`, `field`, `technicalDetail`.
Retorno: `AppResponses<T>`.
Dependencias: `TercerosPlantillaValidacionErrorCatalog`.
Observabilidad: preserva `requestId` y `meta.Status`.
Pruebas: `TercerosPlantillaValidacionServiceTests.ErrorFactory_SanitizaSqlYRutas`.
