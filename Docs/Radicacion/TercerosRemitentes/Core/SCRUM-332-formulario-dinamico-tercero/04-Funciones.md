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
Reglas de campos: `Campos[]` contiene solo campos visibles (`Visible_Campo = 1`) de la plantilla resuelta por `IdScript`.
Reglas SCRUM-356: `MapCampo` retorna `MaxLength` desde `Tipo_Campo` para `VARCHAR(n)`, `CHAR(n)` y `NVARCHAR(n)`, y retorna `ValidaCapitalText` desde `valida_capital_text == 1`.
Regla de primary key: `CampoPrimaryKey` se resuelve como metadata tecnica; si no viene en la metadata visible, se obtiene con `RetornaCampoPrimarykeyPlantillaValidacion(idPlantillaValidacion, defaultDbAlias)`.
Observabilidad: logs `terceros_formulario_success` y `terceros_formulario_unexpected` con `durationMs`.
Pruebas: `TercerosPlantillaValidacionServiceTests`.

## TercerosPlantillaValidacionService.ResolveMaxLength

Ruta: `MiApp.Services/Service/Radicacion/PlantillaValidacion/TercerosPlantillaValidacionService.cs`
Firma: `int? ResolveMaxLength(string? tipoCampo)`
Responsabilidad: calcular longitud maxima declarada para campos textuales de formulario.
Parametros: `tipoCampo`, valor de `campos_plantilla_validacion.Tipo_Campo`.
Retorno: longitud configurada cuando el tipo es `VARCHAR(n)`, `CHAR(n)` o `NVARCHAR(n)`; `null` si el tipo es vacio, no textual o no declara longitud confiable.
Errores: no lanza errores funcionales; retorna `null` para tipos no soportados.
Dependencias: `System.Text.RegularExpressions`.
Pruebas: `ObtenerFormularioAsync_MetadataReglas_RetornaMaxLengthYValidaCapitalText`.

## CamposPlantillaValidacionR.SolicitaCamposPlantillaValidacionPqr

Ruta: `MiApp.Repository/Repositorio/Radicador/PlantillaValidacion/CamposPlantillaValidacionR.cs`
Firma: `Task<AppResponse<List<CAMPOS_PLANTILLA_VALIDACION_PQR>>> SolicitaCamposPlantillaValidacionPqr(int idScript, string defaultDbAlias)`
Responsabilidad: obtener metadata completa de campos desde la plantilla asociada al `IdScript`.
Parametros: `idScript`, `defaultDbAlias`.
Retorno: `AppResponse<List<CAMPOS_PLANTILLA_VALIDACION_PQR>>`.
Tablas: `relacion_script_plantilla`, `campos_plantilla_validacion`.
Filtro funcional: `rsp.script_actividades_id_script = idScript`.
Proyeccion de visibilidad: `cpv.Visible_Campo AS Visible_Campo`.
No aplica: no filtrar `cpv.Visible_Campo = 1` en este repository compartido; el filtro pertenece al service del endpoint de formulario.
Razon: la plantilla de radicacion y TomSelect necesitan recibir la primary key aunque sea un campo oculto.
Dependencias: `IDapperCrudEngine`.
Pruebas: `CamposPlantillaValidacionRTests`.

## CamposPlantillaValidacionR.RetornaCampoPrimarykeyPlantillaValidacion

Ruta: `MiApp.Repository/Repositorio/Radicador/PlantillaValidacion/CamposPlantillaValidacionR.cs`
Firma: `Task<AppResponse<string>> RetornaCampoPrimarykeyPlantillaValidacion(int idPlantillaValidacion, string defaultDbAlias)`
Responsabilidad: obtener el `Nombre_Campo` marcado con `Campo_Primari_key = 1` para la plantilla resuelta.
Parametros: `idPlantillaValidacion`, `defaultDbAlias`.
Retorno: nombre de la primary key o respuesta sin dato cuando no existe configuracion.
Uso en formulario: permite retornar `CampoPrimaryKey` aunque la PK no este visible ni incluida en `Campos[]`.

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
