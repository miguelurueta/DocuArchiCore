# Funciones

Nombre: `Actualizar`
Ruta: `DocuArchi.Api/Controllers/Radicacion/PlantillaRadicado/TercerosPlantillaValidacionController.cs`
Firma: `Task<ActionResult<AppResponses<TerceroOperacionResponseDto>>> Actualizar(int idRegistro, TerceroActualizarRequestDto request)`
Responsabilidad: validar `defaulalias`, permiso `TerceroEditar` y delegar al service.
Errores: `TERCEROS_EDITAR_CLAIM_REQUIRED`, `TERCEROS_EDITAR_FORBIDDEN`, `TERCEROS_EDITAR_UNEXPECTED`.

Nombre: `ActualizarAsync`
Ruta: `MiApp.Services/Service/Radicacion/PlantillaValidacion/TercerosPlantillaValidacionService.cs`
Firma: `Task<AppResponses<TerceroOperacionResponseDto>> ActualizarAsync(int idRegistro, TerceroActualizarRequestDto request, string defaultDbAlias, string requestId, int? usuarioId = null)`
Responsabilidad: resolver plantilla/metadata, validar existencia, validar campos, ejecutar update y reconstruir `rowTom`.
Errores: validacion, not found, duplicated pk, field not allowed, primary key forbidden, duplicated field, repository error, unexpected.

Nombre: `ValidateCamposGuardar`
Ruta: `MiApp.Services/Service/Radicacion/PlantillaValidacion/TercerosPlantillaValidacionService.cs`
Responsabilidad: pipeline compartido por crear y editar para whitelist, obligatorios, `Tipo_Campo`, correo y normalizacion `JsonElement`.
Retorno: campos normalizados o error de validacion mapeable por operacion.

Nombre: `ActualizarRegistroAsync`
Ruta: `MiApp.Repository/Repositorio/Radicador/PlantillaValidacion/TercerosPlantillaValidacionRepository.cs`
Responsabilidad: construir `QueryOptions` con filtros por primary key, reglas dinamicas y ejecutar `UpdateDynamicWithValidationAsync`.
Retorno: `AppResponse<bool>`.
