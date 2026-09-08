# Cambios Tecnicos

| Repo | Ubicacion | Pieza | Funcion/Responsabilidad | Entradas Principales | Salida | Alcance |
|---|---|---|---|---|---|---|
| DocuArchi.Api | Controllers/Radicacion/PlantillaRadicado | Controller | `Crear` expone POST y valida claims/permisos | `TerceroGuardarRequestDto` | `AppResponses<TerceroOperacionResponseDto>` | API |
| DocuArchi.Api | Infrastructure/DependencyInjection | DI | `AddTercerosPlantillaValidacion` registra service/repository | `IServiceCollection` | `IServiceCollection` | Composicion |
| MiApp.DTOs | DTOs/Radicacion/PlantillaValidacion | DTOs | Contratos request/response/rowTom | JSON API | DTOs publicos | Contrato |
| MiApp.Services | Service/Radicacion/PlantillaValidacion | Service | `CrearAsync` orquesta metadata, validaciones y persistencia | request, alias, requestId | AppResponses | Caso de uso |
| MiApp.Services | Service/Radicacion/PlantillaValidacion | Duplicidad | `EvaluarDuplicidadAsync` aplica reglas antes de insertar | campos normalizados, metadata, regla | OK, bloqueo o confirmacion | Reglas |
| MiApp.Services | Service/Radicacion/PlantillaValidacion | Motor reglas | `TercerosDuplicidadValidacionService.EvaluarAsync` carga reglas y candidatos | plantilla, tabla, campos, alias | resultado duplicidad/homonimia | Reglas |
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
Responsabilidad: validar request, resolver metadata, validar campos, evaluar duplicidad/homonimia, invocar repository y construir `rowTom`.
Detalle:
1. Valida request base con `ValidateCrear`.
2. Resuelve script/plantilla y metadata.
3. Resuelve primary key.
4. Ejecuta `ValidateCamposGuardar` con obligatorios activos.
5. Normaliza campos.
6. Ejecuta `EvaluarDuplicidadAsync` con `excluirIdRegistro: null` y `camposModificados: null`.
7. Inserta solo si duplicidad/homonimia no bloquea o si homonimia fue confirmada validamente.
8. Recarga registro y construye `rowTom`.

Nombre: TercerosDuplicidadValidacionService.EvaluarAsync
Repo: MiApp.Services
Firma: `EvaluarAsync(..., int? excluirIdRegistro, IReadOnlyCollection<string>? camposModificados, string requestId)`
Responsabilidad: evaluar reglas configurables activas de duplicidad/homonimia.
Detalle creacion:
- `excluirIdRegistro` viaja `null`, porque aun no hay registro persistido que excluir.
- `camposModificados` viaja `null`, por lo que no se omite ninguna regla por diff.
- Solo se evaluan reglas con todos sus campos requeridos presentes y con valor.
- Consulta candidatos por los campos de reglas aplicables.
- Devuelve duplicidad bloqueante, homonimia revisable o OK.

Nombre: TercerosPlantillaValidacionRepository.CrearRegistroAsync
Repo: MiApp.Repository
Firma: `Task<AppResponse<int>> CrearRegistroAsync(string nombrePlantillaValidacion, string campoPrimaryKey, IReadOnlyDictionary<string, object?> campos, IReadOnlyCollection<CAMPOS_PLANTILLA_VALIDACION_PQR> metadata, string defaultDbAlias, string usuario)`
Responsabilidad: construir `QueryOptions` con campos whitelist y ejecutar `InsertDynamicWithValidationAsync`.

