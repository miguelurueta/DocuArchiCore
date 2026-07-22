# Cambios Tecnicos

| Repo | Ubicacion | Pieza | Funcion/Responsabilidad | Entradas Principales | Salida | Alcance |
|---|---|---|---|---|---|---|
| DocuArchi.Api | Controllers/Radicacion/PlantillaRadicado | Controller | `Crear` expone POST y valida claims/permisos | `TerceroGuardarRequestDto` | `AppResponses<TerceroOperacionResponseDto>` | API |
| DocuArchi.Api | Infrastructure/DependencyInjection | DI | `AddTercerosPlantillaValidacion` registra service/repository | `IServiceCollection` | `IServiceCollection` | Composicion |
| MiApp.DTOs | DTOs/Radicacion/PlantillaValidacion | DTOs | Contratos request/response/rowTom | JSON API | DTOs publicos | Contrato |
| MiApp.Services | Service/Radicacion/PlantillaValidacion | Service | `CrearAsync` orquesta metadata, validaciones y persistencia | request, alias, requestId | AppResponses | Caso de uso |
| MiApp.Repository | Repositorio/Radicador/PlantillaValidacion | Repository | `CrearRegistroAsync` persiste por QueryOptions | tabla, pk, campos, metadata | id generado | Persistencia |
| DocuArchiCore | tests/TramiteDiasVencimiento.Tests | Tests | pruebas focales controller/service/DI | mocks | xUnit | Validacion |

Nombre: TercerosPlantillaValidacionController.Crear
Repo: DocuArchi.Api
Firma: `Task<ActionResult<AppResponses<TerceroOperacionResponseDto>>> Crear(TerceroGuardarRequestDto request)`
Responsabilidad: frontera HTTP, claims, permisos, status code.
Errores: `TERCEROS_CREAR_CLAIM_REQUIRED`, `TERCEROS_CREAR_FORBIDDEN`, `TERCEROS_CREAR_UNEXPECTED`.

Nombre: TercerosPlantillaValidacionService.CrearAsync
Repo: MiApp.Services
Firma: `Task<AppResponses<TerceroOperacionResponseDto>> CrearAsync(TerceroGuardarRequestDto request, string defaultDbAlias, string requestId, int? usuarioId = null)`
Responsabilidad: validar request y metadata, invocar repository, construir `rowTom`.

Nombre: TercerosPlantillaValidacionRepository.CrearRegistroAsync
Repo: MiApp.Repository
Firma: `Task<AppResponse<int>> CrearRegistroAsync(string nombrePlantillaValidacion, string campoPrimaryKey, IReadOnlyDictionary<string, object?> campos, IReadOnlyCollection<CAMPOS_PLANTILLA_VALIDACION_PQR> metadata, string defaultDbAlias, string usuario)`
Responsabilidad: construir `QueryOptions` con campos whitelist y ejecutar `InsertDynamicWithValidationAsync`.

