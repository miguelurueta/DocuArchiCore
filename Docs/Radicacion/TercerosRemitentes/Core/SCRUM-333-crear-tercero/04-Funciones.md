# Funciones

Nombre: Crear
Ruta: DocuArchi.Api/Controllers/Radicacion/PlantillaRadicado/TercerosPlantillaValidacionController.cs
Repo: DocuArchi.Api
Clase: TercerosPlantillaValidacionController
Firma: `Crear(TerceroGuardarRequestDto request)`
Parametros: `request.IdScript`, `request.Campos`
Retorno: `ActionResult<AppResponses<TerceroOperacionResponseDto>>`
Errores: claim faltante, permiso insuficiente, errores funcionales del service, inesperados sanitizados.
Dependencias: `IClaimValidationService`, `ICurrentUserService`, `ITercerosPlantillaValidacionService`.

Nombre: CrearAsync
Ruta: MiApp.Services/Service/Radicacion/PlantillaValidacion/TercerosPlantillaValidacionService.cs
Repo: MiApp.Services
Clase: TercerosPlantillaValidacionService
Firma: `CrearAsync(TerceroGuardarRequestDto, string, string, int?)`
Parametros: request, alias BD, requestId, usuarioId.
Retorno: `AppResponses<TerceroOperacionResponseDto>`
Errores: validation, field_not_allowed, required_field, duplicated_field, repository_error, unexpected.
Dependencias: `ITercerosPlantillaValidacionRepository`, `ICamposPlantillaValidacionR`.

Nombre: CrearRegistroAsync
Ruta: MiApp.Repository/Repositorio/Radicador/PlantillaValidacion/TercerosPlantillaValidacionRepository.cs
Repo: MiApp.Repository
Clase: TercerosPlantillaValidacionRepository
Firma: `CrearRegistroAsync(string, string, IReadOnlyDictionary<string, object?>, IReadOnlyCollection<CAMPOS_PLANTILLA_VALIDACION_PQR>, string, string)`
Retorno: `AppResponse<int>` con primary key generada.
Dependencias: `IDapperCrudEngine`.

