# Funciones

Nombre: `Actualizar`
Ruta: `DocuArchi.Api/Controllers/Radicacion/PlantillaRadicado/TercerosPlantillaValidacionController.cs`
Firma: `Task<ActionResult<AppResponses<TerceroOperacionResponseDto>>> Actualizar(int idRegistro, TerceroActualizarRequestDto request)`
Responsabilidad: validar `defaulalias`, permiso `TerceroEditar` y delegar al service.
Parametros: `idRegistro` en route, `request.IdScript`, `request.Campos`, identidad autenticada y `HttpContext.TraceIdentifier`.
Dependencias: `ITercerosPlantillaValidacionService`, claims de usuario y autorizacion ASP.NET.
Observabilidad: propaga `requestId`; registra errores inesperados como `terceros_editar_controller_unexpected`.
Pruebas: controller rechaza falta de permiso y retorna OK cuando el service responde success.
Errores: `TERCEROS_EDITAR_CLAIM_REQUIRED`, `TERCEROS_EDITAR_FORBIDDEN`, `TERCEROS_EDITAR_UNEXPECTED`.

Nombre: `ActualizarAsync`
Ruta: `MiApp.Services/Service/Radicacion/PlantillaValidacion/TercerosPlantillaValidacionService.cs`
Firma: `Task<AppResponses<TerceroOperacionResponseDto>> ActualizarAsync(int idRegistro, TerceroActualizarRequestDto request, string defaultDbAlias, string requestId, int? usuarioId = null)`
Responsabilidad: resolver plantilla/metadata, validar existencia, validar campos, ejecutar update y reconstruir `rowTom`.
Parametros: `idRegistro`, `request.IdScript`, `request.Campos`, `defaultDbAlias`, `requestId`, `usuarioId`.
Dependencias: repository de terceros, repository de campos, repository de reglas de duplicidad, servicio de duplicidad/homonimia y logger.
Observabilidad: registra `terceros_editar_success`, `terceros_editar_unexpected`, `terceros_homonimia_detected`, `terceros_homonimia_confirmed` y `terceros_homonimia_confirmation_invalid`.
Pruebas: cobertura focal de id invalido, primary key bloqueada, correo invalido, rowTom actualizado, edicion parcial, duplicidad y homonimia.
Errores: validacion, not found, duplicated pk, field not allowed, primary key forbidden, duplicated field, repository error, unexpected.
Notas de edicion parcial:
- Consulta el registro actual antes de validar obligatorios.
- Valida los campos enviados con `validateRequiredFields: false`.
- Construye valores efectivos con datos actuales mas payload.
- Calcula `camposModificados` y reduce persistencia a esos campos.
- Llama duplicidad/homonimia pasando `camposModificados` para evitar reglas no tocadas.

Nombre: `ValidateCamposGuardar`
Ruta: `MiApp.Services/Service/Radicacion/PlantillaValidacion/TercerosPlantillaValidacionService.cs`
Responsabilidad: pipeline compartido por crear y editar para whitelist, obligatorios, `Tipo_Campo`, correo y normalizacion `JsonElement`.
Parametros: `campos`, `metadata`, `campoPrimaryKey`, error de primary key y bandera `validateRequiredFields`.
Dependencias: metadata de `campos_plantilla_validacion` y normalizadores internos.
Observabilidad: no loguea directamente; sus errores se mapean en `ActualizarAsync`.
Pruebas: correo invalido, campo no permitido, primary key bloqueada y obligatorios efectivos.
Retorno: campos normalizados o error de validacion mapeable por operacion.

Nombre: `MergeCamposParaDuplicidad`
Ruta: `MiApp.Services/Service/Radicacion/PlantillaValidacion/TercerosPlantillaValidacionService.cs`
Responsabilidad: construir el diccionario efectivo de la edicion usando la fila actual como base y sobrescribiendo con campos enviados.
Parametros: `valoresActualesDictionary`, `fieldValidation.NormalizedFields`, `metadata`, `campoPrimaryKey`.
Dependencias: fila actual recargada desde repository y metadata de plantilla.
Observabilidad: no loguea directamente; el resultado queda reflejado en la evaluacion de duplicidad y en errores de obligatorios.
Pruebas: edicion parcial de correo/municipio conserva valores requeridos no enviados.
Uso: validar obligatorios y alimentar reglas de duplicidad/homonimia con el estado final esperado.

Nombre: `DetectarCamposModificados`
Ruta: `MiApp.Services/Service/Radicacion/PlantillaValidacion/TercerosPlantillaValidacionService.cs`
Responsabilidad: comparar valores actuales contra campos normalizados del request y devolver solo los nombres que cambiaron realmente.
Parametros: `valoresActualesDictionary`, `fieldValidation.NormalizedFields`, `metadata`, `campoPrimaryKey`.
Dependencias: comparacion normalizada por tipo de campo.
Observabilidad: no loguea directamente; afecta si se consulta duplicidad y si se ejecuta update.
Pruebas: payload completo sin cambios no persiste; campo no participante omite busqueda de candidatos.
Uso: filtrar reglas aplicables y evitar updates innecesarios.

Nombre: `EvaluarAsync`
Ruta: `MiApp.Services/Service/Radicacion/PlantillaValidacion/TercerosDuplicidadValidacionService.cs`
Firma relevante: `EvaluarAsync(..., int? excluirIdRegistro, IReadOnlyCollection<string>? camposModificados, string requestId)`
Responsabilidad: cargar reglas activas, descartar reglas sin interseccion con campos modificados en edicion, consultar candidatos y evaluar comparadores.
Parametros: plantilla, tabla, primary key, valores efectivos, metadata, alias, id excluido, `camposModificados`, `requestId`.
Dependencias: repository de reglas, repository de candidatos y comparadores/normalizadores de regla.
Observabilidad: sus resultados son logueados por `EvaluarDuplicidadAsync`; propaga `requestId`.
Pruebas: regla no intersectada no consulta candidatos; identificacion duplicada bloquea; homonimia requiere revision.
Nota: en creacion `camposModificados` viaja `null`, por lo que se evaluan todas las reglas aplicables.

Nombre: `ActualizarRegistroAsync`
Ruta: `MiApp.Repository/Repositorio/Radicador/PlantillaValidacion/TercerosPlantillaValidacionRepository.cs`
Responsabilidad: construir `QueryOptions` con filtros por primary key, reglas dinamicas y ejecutar `UpdateDynamicWithValidationAsync`.
Parametros: nombre de tabla, primary key, `idRegistro`, campos a persistir, metadata, alias y usuario.
Dependencias: `DapperCrudEngine`, conexion por alias y validacion dinamica de identificadores.
Observabilidad: devuelve errores funcionales/sanitizados al service; no debe registrar SQL sensible.
Pruebas: repository construye `QueryOptions` con filtro por primary key y reglas unicas.
Retorno: `AppResponse<bool>`.
