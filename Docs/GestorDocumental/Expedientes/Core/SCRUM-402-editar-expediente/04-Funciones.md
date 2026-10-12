# Funciones

Nombre: `GetEditModel`
Ruta: `DocuArchi.Api/Controllers/GestorDocumental/Expedientes/GestionExpedientesCreateModelController.cs`
Firma: `Task<ActionResult<AppResponses<ExpedienteEditModelDto>>> GetEditModel(int idExpediente, CancellationToken cancellationToken)`
Responsabilidad: retornar detalle editable, catalogos y capabilities.
Errores: 400, 403, 404, 409, 422 y 500 segun `AppResponses`; 422 incluye contexto organizacional inválido.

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

Nombre: `ExpedienteWriteRepository.ResolveResponsibleAsync`
Ruta: `MiApp.Repository/Repositorio/GestorDocumental/Expedientes/ExpedienteWriteRepository.cs`
Firma: `Task<ExpedienteResponsibleLookup?> ResolveResponsibleAsync(int idResponsable, string alias, CancellationToken cancellationToken)`
Responsabilidad: resolver un responsable positivo activo y único con nombre e identificación confiables.
Validaciones: ID positivo, registro activo, máximo una identidad utilizable; cero o ambigüedad retornan `null`.
Dependencias: `IDapperCrudEngine`, `QueryOptions`, alias validado por capas superiores.
Errores: el caso de uso transforma `null` en `EXPEDIENTE_EDIT_RESPONSIBLE_INVALID` (422).
Observabilidad: el caso de uso registra `stage=lookup` y el código funcional, sin SQL ni datos sensibles.
Pruebas: responsable inexistente/inactivo/ambiguo, reemplazo por datos backend y regresión de creación.

Detalle SCRUM-423 de `UpdateAsync`: recibe `CodigoUnico` previamente cargado y validado, ejecuta el UPDATE condicional y el log en una transacción, confirma y construye `ExpedienteEditResult(IdExpediente, CodigoUnico, Updated)` sin `GetForEditAsync` posterior al commit. Cero filas devuelve conflicto y no inserta log; una excepción revierte ambas escrituras.
