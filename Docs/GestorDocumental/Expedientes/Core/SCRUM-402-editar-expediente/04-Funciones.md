# Funciones

Nombre: `GetEditModel`
Ruta: `DocuArchi.Api/Controllers/GestorDocumental/Expedientes/GestionExpedientesCreateModelController.cs`
Firma: `Task<ActionResult<AppResponses<ExpedienteEditModelDto>>> GetEditModel(int idExpediente, CancellationToken cancellationToken)`
Responsabilidad: retornar detalle editable, catalogos y capabilities.
Errores: 400, 403, 404, 409, 500 segun `AppResponses`.

Nombre: `Update`
Ruta: `DocuArchi.Api/Controllers/GestorDocumental/Expedientes/GestionExpedientesCreateModelController.cs`
Firma: `Task<ActionResult<AppResponses<EditarExpedienteResponseDto>>> Update(int idExpediente, EditarExpedienteRequestDto request, CancellationToken cancellationToken)`
Responsabilidad: delegar edicion al caso de uso y mapear status HTTP.
Errores: usa codigos funcionales `EXPEDIENTE_EDIT_*`.

Nombre: `ExpedienteEditModelService.GetAsync`
Repo: `MiApp.Services`
Responsabilidad: cargar expediente, evaluar bloqueos y catalogos.
Parametros: `idExpediente`, `alias`, `requestId`, `CancellationToken`.
Retorno: `AppResponses<ExpedienteEditModelDto>`.

Nombre: `EditarExpedienteUseCase.ExecuteAsync`
Repo: `MiApp.Services`
Responsabilidad: validar permiso, estado, propiedad, auto-registro, scope, retencion, referencias y ejecutar update.
Retorno: `AppResponses<EditarExpedienteResponseDto>`.

Nombre: `ExpedienteWriteRepository.GetForEditAsync`
Repo: `MiApp.Repository`
Responsabilidad: leer campos editables y estado legacy del expediente.
Retorno: `ExpedienteEditRecord?`.

Nombre: `ExpedienteWriteRepository.UpdateAsync`
Repo: `MiApp.Repository`
Responsabilidad: actualizar `expediente_archivo` y registrar `ra_log_expediente` dentro de una transaccion.
Retorno: `ExpedienteEditResult`.
