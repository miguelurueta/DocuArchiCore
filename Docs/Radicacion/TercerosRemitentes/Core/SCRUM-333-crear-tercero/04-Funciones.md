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
Errores: validation, field_not_allowed, required_field, type_invalid, duplicated_field, duplicidad_detectada, homonimia_requiere_revision, homonimia_confirmacion_invalida, repository_error, unexpected.
Dependencias: `ITercerosPlantillaValidacionRepository`, `ICamposPlantillaValidacionR`, `ITercerosDuplicidadValidacionService`.
Observabilidad: registra `terceros_crear_success`, `terceros_crear_unexpected`, eventos de homonimia y error por servicio de duplicidad no disponible.
Pruebas: request invalido, campo no permitido, obligatorios, tipos, correo, JsonElement, duplicidad, homonimia y rowTom.

Nombre: EvaluarDuplicidadAsync
Ruta: MiApp.Services/Service/Radicacion/PlantillaValidacion/TercerosPlantillaValidacionService.cs
Repo: MiApp.Services
Clase: TercerosPlantillaValidacionService
Firma: `EvaluarDuplicidadAsync(..., int? excluirIdRegistro, IReadOnlyCollection<string>? camposModificados, string requestId, bool confirmarHomonimia, string? codigoConfirmacionHomonimia, TerceroHomonimiaConfirmacionDto? homonimia, int? usuarioId, Stopwatch timer)`
Parametros: id de script, id de plantilla, tabla dinamica, primary key, campos normalizados, metadata, alias, id excluido, campos modificados, requestId y datos de confirmacion.
Retorno: `DuplicidadEvaluationOutcome`
Errores: `TERCEROS_DUPLICIDAD_DETECTADA`, `TERCEROS_HOMONIMIA_REQUIERE_REVISION`, `TERCEROS_HOMONIMIA_CONFIRMACION_INVALIDA`, `TERCEROS_DUPLICIDAD_EVALUACION_ERROR`.
Dependencias: `ITercerosDuplicidadValidacionService`, `TercerosPlantillaValidacionErrorResponseFactory`, logger.
Observabilidad: `terceros_homonimia_detected`, `terceros_homonimia_confirmed`, `terceros_homonimia_confirmation_invalid`, `terceros_duplicidad_service_missing`.
Pruebas: homonimia confirmada sin candidatos, candidato no correspondiente, candidato valido, duplicidad fuerte y omision de servicio de duplicidad.

Nombre: TercerosDuplicidadValidacionService.EvaluarAsync
Ruta: MiApp.Services/Service/Radicacion/PlantillaValidacion/TercerosDuplicidadValidacionService.cs
Repo: MiApp.Services
Clase: TercerosDuplicidadValidacionService
Firma: `EvaluarAsync(long idPlantillaValidacion, string nombrePlantillaValidacion, string campoPrimaryKey, IReadOnlyDictionary<string, object?> campos, IReadOnlyCollection<CAMPOS_PLANTILLA_VALIDACION_PQR> metadata, string defaultDbAlias, int? excluirIdRegistro, IReadOnlyCollection<string>? camposModificados, string requestId)`
Parametros: plantilla, tabla dinamica, primary key, campos a evaluar, metadata, alias, registro excluido, campos modificados y requestId.
Retorno: `TercerosDuplicidadEvaluacionResult`
Errores: configuracion invalida de regla, error de repository, duplicidad detectada, homonimia revisable.
Dependencias: `ITercerosDuplicidadReglasRepository`.
Observabilidad: propaga requestId al repository; el service llamador registra el resultado funcional.
Pruebas: reglas sin campos, campos fuera de metadata, reglas sin valores completos, reglas no intersectadas en edicion y coincidencias por comparador.

Nombre: CrearRegistroAsync
Ruta: MiApp.Repository/Repositorio/Radicador/PlantillaValidacion/TercerosPlantillaValidacionRepository.cs
Repo: MiApp.Repository
Clase: TercerosPlantillaValidacionRepository
Firma: `CrearRegistroAsync(string, string, IReadOnlyDictionary<string, object?>, IReadOnlyCollection<CAMPOS_PLANTILLA_VALIDACION_PQR>, string, string)`
Responsabilidad: construir opciones dinamicas seguras, validar identificadores contra metadata y ejecutar insert en la tabla de plantilla.
Parametros: nombre de tabla dinamica, campo primary key, campos normalizados, metadata, alias de base de datos y usuario.
Retorno: `AppResponse<int>` con primary key generada.
Dependencias: `IDapperCrudEngine`.
Observabilidad: retorna errores de repository al service; no debe exponer SQL sensible ni parametros crudos.
Pruebas: reglas de unicidad dinamica por identificacion/nombre y persistencia con `QueryOptions`.

