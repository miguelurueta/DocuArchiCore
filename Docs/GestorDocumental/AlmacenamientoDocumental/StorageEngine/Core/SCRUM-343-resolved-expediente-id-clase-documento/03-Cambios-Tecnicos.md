# Cambios Tecnicos

| Repo | Ubicacion | Pieza | Funcion/Responsabilidad | Entradas Principales | Salida | Alcance |
|---|---|---|---|---|---|---|
| MiApp.Services | Service/GestorDocumental/AlmacenamientoDocumental/AlmacenarDocumentoUseCase.cs | Service | Completar expediente resuelto por CabinetIndex con clase documental efectiva | StorageContext, ResolvedExpediente, StorageTrd | Command efectivo con IdClaseDocumento | Cambio funcional |
| MiApp.Services | Service/GestorDocumental/AlmacenamientoDocumental/Expediente/ExpedienteUnidadLegacyService.cs | Service | Evitar exigir unidad conserva cuando no hay unidad de conservacion | StorageContext, plan expediente/unidad | Actualizacion expediente-only sin excepcion | Cambio funcional |
| DocuArchi.Api | Controllers/GestorDocumental/AlmacenamientoDocumental | Controller | Sin cambios | Request existente | AppResponses existente | No aplica |
| MiApp.DTOs | DTOs/GestorDocumental/AlmacenamientoDocumental | DTO | Sin cambios | Contrato vigente | Contrato vigente | No aplica |
| MiApp.Repository | Repositorio/GestorDocumental/AlmacenamientoDocumental | Repository | Sin cambios | Consultas legacy vigentes | Datos vigentes | No aplica |
| DocuArchi.Api | Infrastructure/DependencyInjection/StorageServiceCollectionExtensions.cs | DI | Sin cambios | Registros existentes | Composicion vigente | No aplica |

## AlmacenarDocumentoUseCase

Nombre: `ApplyResolvedExpedienteFromCabinetIndex`

Repo: `MiApp.Services`

Ubicacion dentro del repo: `Service/GestorDocumental/AlmacenamientoDocumental/AlmacenarDocumentoUseCase.cs`

Namespace: `MiApp.Services.Service.GestorDocumental.AlmacenamientoDocumental`

Clase/interfaz: `AlmacenarDocumentoUseCase`

Funcion o metodo principal: `ApplyResolvedExpedienteFromCabinetIndex`

Firma: `private void ApplyResolvedExpedienteFromCabinetIndex(StorageContext context)`

Responsabilidad: aplicar al command el expediente resuelto por CabinetIndex antes de validadores y orquestador.

Parametros: `StorageContext context`.

Retorno: `void`; modifica `context.Command` con un command clonado.

Errores/excepciones: no agrega errores publicos nuevos; conserva validaciones existentes.

Validaciones: solo aplica fallback si existe `ResolvedExpediente.IdExpediente > 0`, falta `IdClaseDocumento` y `StorageTrd.IdTipoDocumento > 0`.

Dependencias: `StorageCabinetIndexResolution`, `StorageTrdInputModel`, `StorageExpedienteInputModel`, logger.

Observabilidad: log informativo `CabinetIndex IdClaseDocumento fallback aplicado`.

Alcance: backend comun de almacenamiento.

Fuera de alcance: controller, DTO, frontend, repositorio.

Pruebas que lo cubren: E2E real `gestionRespuestaAnexoCorrespo.live.e2e.test.js`.

## ExpedienteUnidadLegacyService

Nombre: `ExecuteAsync`

Repo: `MiApp.Services`

Ubicacion dentro del repo: `Service/GestorDocumental/AlmacenamientoDocumental/Expediente/ExpedienteUnidadLegacyService.cs`

Namespace: `MiApp.Services.Service.GestorDocumental.AlmacenamientoDocumental.Expediente`

Clase/interfaz: `ExpedienteUnidadLegacyService`

Funcion o metodo principal: `ExecuteAsync`

Firma: `public async Task<ExpedienteUnidadResult> ExecuteAsync(StorageContext context, IDbConnection connection, IDbTransaction transaction)`

Responsabilidad: actualizar expediente/unidad legacy dentro de la transaccion documental.

Parametros: `StorageContext context`, `IDbConnection connection`, `IDbTransaction transaction`.

Retorno: `ExpedienteUnidadResult`.

Errores/excepciones: mantiene `Tipo de unidad de conservación no determinado` solo cuando existe unidad de conservacion y no resuelve tipo.

Validaciones: requiere `UNIDAD_CONSERVA` unicamente para planes con `IdUnidadConservacion`.

Dependencias: repositorios legacy de expediente, unidad y clase documento.

Observabilidad: logs existentes `transaction.expedienteUnidad` y actualizacion de expediente.

Pruebas que lo cubren: E2E real con caso expediente-only.
