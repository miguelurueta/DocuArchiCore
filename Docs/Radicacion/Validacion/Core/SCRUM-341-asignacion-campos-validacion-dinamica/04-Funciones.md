# Funciones

## PlantillaRadicacionController.AsignarCamposValidacionDinamica

- Repo: `DocuArchi.Api`.
- Ruta: `Controllers/Radicacion/PlantillaRadicado/PlantillaRadicacionController.cs`.
- Clase: `PlantillaRadicacionController`.
- Firma: `Task<ActionResult<AppResponses<AsignacionCamposValidacionDinamicaResponseDto>>> AsignarCamposValidacionDinamica(AsignacionCamposValidacionDinamicaRequestDto request)`.
- Responsabilidad: validar claim `defaulalias`, capturar `requestId`, invocar el service y devolver `AppResponses<T>`.
- Parametros:
  - `request.IdScript`: script de validacion dinamica.
  - `request.CampoRadicacion`: campo origen de radicacion.
  - `request.IdPlantillaRadicacion`: plantilla destino.
  - `request.IdRegistroValidacion`: registro fuente seleccionado.
- Retorno: `200 OK`, `400 BadRequest` o `500 InternalServerError` con wrapper `AppResponses<T>`.
- Errores: request invalido, claim faltante, errores funcionales del service, error inesperado sanitizado.
- Dependencias: `IClaimValidationService`, `IAsignacionCamposValidacionDinamicaService`.
- Observabilidad: usa `HttpContext.TraceIdentifier`.
- Pruebas que la cubren: filtros `PlantillaRadicacionControllerToken*`.

## IAsignacionCamposValidacionDinamicaService.AsignarCamposAsync

- Repo: `MiApp.Services`.
- Ruta: `Service/Radicacion/PlantillaValidacion/AsignacionCamposValidacionDinamicaService.cs`.
- Clase/interfaz: `IAsignacionCamposValidacionDinamicaService`.
- Firma: `Task<AppResponses<AsignacionCamposValidacionDinamicaResponseDto>> AsignarCamposAsync(AsignacionCamposValidacionDinamicaRequestDto request, string defaultDbAlias, string requestId)`.
- Responsabilidad: contrato del caso de uso.
- Parametros: request, alias validado y requestId.
- Retorno: wrapper `AppResponses<T>`.
- Errores: codigos funcionales `VALIDACION_DINAMICA_*`.
- Dependencias: implementacion concreta del service.
- Observabilidad: requestId propagado.
- Pruebas que la cubren: `AsignacionCamposValidacionDinamicaServiceTests`.

## AsignacionCamposValidacionDinamicaService.AsignarCamposAsync

- Repo: `MiApp.Services`.
- Ruta: `Service/Radicacion/PlantillaValidacion/AsignacionCamposValidacionDinamicaService.cs`.
- Clase: `AsignacionCamposValidacionDinamicaService`.
- Responsabilidad: orquestar validacion, consultas y normalizacion de destinos.
- Parametros:
  - `request`: datos de script/campo/plantilla/registro.
  - `defaultDbAlias`: alias de base desde claim.
  - `requestId`: trazabilidad del request.
- Retorno: `AppResponses<AsignacionCamposValidacionDinamicaResponseDto>`.
- Validaciones:
  - `IdScript > 0`.
  - `CampoRadicacion` no vacio.
  - `IdPlantillaRadicacion > 0`.
  - `IdRegistroValidacion` no vacio y convertible.
  - Alias no vacio.
  - Script activo y campo permitido.
- Errores funcionales:
  - `VALIDACION_DINAMICA_REQUEST_INVALID`.
  - `VALIDACION_DINAMICA_CLAIM_REQUIRED`.
  - `VALIDACION_DINAMICA_SCRIPT_NOT_FOUND`.
  - `VALIDACION_DINAMICA_FIELD_NOT_ALLOWED`.
  - `VALIDACION_DINAMICA_DESTINATION_NOT_FOUND`.
  - `VALIDACION_DINAMICA_SOURCE_DATA_NOT_FOUND`.
  - `VALIDACION_DINAMICA_REPOSITORY_ERROR`.
  - `VALIDACION_DINAMICA_UNEXPECTED`.
- Dependencias: `IRaScriptActividadesR`, `IPlantillaValidacionR`, `ICamposPlantillaValidacionR`, `IDetallePlantillaRadicadoR`.
- Observabilidad: fases logicas de validacion, script, relacion, fuente y normalizacion.
- Pruebas que la cubren: service tests focales y E2E real.

## PlantillaRadicacionL.ConstruirMetadataDestinosValidacionDinamica

- Repo: `MiApp.Services`.
- Ruta: `Service/Radicacion/PlantillaRadicado/PlantillaRadicacionL.cs`.
- Responsabilidad: construir diccionario de campos destino dinamicos para `listaPlantilla`.
- Parametros:
  - `List<validacion_plantilla>? scriptsValidacion`.
  - `string defaultDbAlias`.
- Retorno: `Dictionary<string, (string CampoOrigen, int IdScript)>`.
- Validaciones: ignora scripts sin `ID_SCRIPT` o inactivos; ignora relaciones sin destino.
- Regla SCRUM-341: solo marca relaciones cuyo `Campo_Destino_Plan_Radic` coincide con `script.Campo_Plantilla`.
- Dependencias: `IPlantillaValidacionR.SolicitaRelacionCamposValidacionDinamica`.
- Pruebas que la cubren: E2E real valida `dynamicDestinationNames=["CODIGOCLIENTE"]`.

## PlantillaRadicacionL.AplicarMetadataDestinosValidacionDinamica

- Repo: `MiApp.Services`.
- Ruta: `Service/Radicacion/PlantillaRadicado/PlantillaRadicacionL.cs`.
- Responsabilidad: aplicar metadata aditiva sobre los campos de plantilla.
- Parametros:
  - `List<Class_config_general_service> campos`.
  - `Dictionary<string, (string CampoOrigen, int IdScript)> destinos`.
- Retorno: `void`.
- Efectos:
  - `disable_campo = 1`.
  - `validacionDinamicaDestino = true`.
  - `validacionDinamicaOrigen = CampoOrigen`.
  - `idScriptOrigen = IdScript`.
- Compatibilidad: no elimina ni renombra campos existentes.
- Pruebas que la cubren: E2E real sobre `listaPlantilla`.

## IPlantillaValidacionR.SolicitaRelacionCamposValidacionDinamica

- Repo: `MiApp.Repository`.
- Ruta: `Repositorio/Radicador/PlantillaValidacion/IPlantillaValidacionR.cs`.
- Responsabilidad: leer la matriz fuente/destino configurada para un script.
- Parametros:
  - `int idScript`.
  - `string defaultDbAlias`.
- Retorno: `AppResponse<List<RelCamposValRadic>>`.
- Tabla: `rel_campos_val_radic`.
- Filtro: `Script_actividades_Id_Script = idScript`.
- Mecanismo: `DapperCrudEngine` + `QueryOptions`.
- Errores: error de consulta encapsulado sin SQL sensible.

## DetallePlantillaRadicadoR.RetornaDetalleCampoPlantillaRadicacion

- Repo: `MiApp.Repository`.
- Ruta: `Repositorio/Radicador/PlantillaRadicado/DetallePlantillaRadicadoR.cs`.
- Responsabilidad: resolver tipo y longitud del destino.
- Parametros:
  - `int IdPlantillaRadicado`.
  - `string nombreCampo`.
  - `string defaultDbAlias`.
- Retorno: `AppResponse<DetallePlantillaRadicado>`.
- Tabla: `detalle_plantilla_radicado`.
- Filtros:
  - `System_Plantilla_Radicado_id_Plantilla = IdPlantillaRadicado`.
  - `Campo_Plantilla = nombreCampo`.
- Columnas relevantes: `Tipo_Campo`, `tam_campo`.
- Mecanismo: `DapperCrudEngine` + `QueryOptions`.
- Errores: destino no encontrado o error repository sanitizado.

## DTOs Publicos

### AsignacionCamposValidacionDinamicaRequestDto

- Repo: `MiApp.DTOs`.
- Ruta: `DTOs/Radicacion/PlantillaValidacion/PlantillaValidacionDtos.cs`.
- Campos: `IdScript`, `CampoRadicacion`, `IdPlantillaRadicacion`, `IdRegistroValidacion`.
- Uso: request body del POST.

### AsignacionCamposValidacionDinamicaResponseDto

- Repo: `MiApp.DTOs`.
- Ruta: `DTOs/Radicacion/PlantillaValidacion/PlantillaValidacionDtos.cs`.
- Campos: `IdScript`, `CampoRadicacion`, `Campos`, `CantidadCampos`.
- Uso: `data` del response.

### CampoAsignadoValidacionDinamicaDto

- Repo: `MiApp.DTOs`.
- Ruta: `DTOs/Radicacion/PlantillaValidacion/PlantillaValidacionDtos.cs`.
- Campos: `NombreCampo`, `TipoCampo`, `Valor`, `SoloLectura`, `Origen`.
- Reglas: `SoloLectura=true`, `Origen=VALIDACION_DINAMICA`.

### Class_config_general_service

- Repo: `MiApp.DTOs`.
- Ruta: `DTOs/General/GeneralDtos.cs`.
- Campos agregados: `validacionDinamicaDestino`, `validacionDinamicaOrigen`, `idScriptOrigen`.
- Uso: metadata aditiva de `listaPlantilla`.
