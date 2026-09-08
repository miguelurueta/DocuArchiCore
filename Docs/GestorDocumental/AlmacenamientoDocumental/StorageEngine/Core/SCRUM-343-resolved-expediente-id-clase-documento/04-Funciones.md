# Funciones

## CompleteResolvedExpedienteClaseDocumentoFromTrd

Nombre: `CompleteResolvedExpedienteClaseDocumentoFromTrd`

Ruta: `MiApp.Services/Service/GestorDocumental/AlmacenamientoDocumental/AlmacenarDocumentoUseCase.cs`

Repo: `MiApp.Services`

Namespace: `MiApp.Services.Service.GestorDocumental.AlmacenamientoDocumental`

Clase: `AlmacenarDocumentoUseCase`

Firma: `private StorageExpedienteInputModel CompleteResolvedExpedienteClaseDocumentoFromTrd(StorageContext context, StorageExpedienteInputModel resolved)`

Responsabilidad: completar `IdClaseDocumento` desde `StorageTrd.IdTipoDocumento` cuando el provider resolvio expediente sin clase documental.

Parametros: `context` y `resolved`.

Retorno: `StorageExpedienteInputModel` original o clon con `IdClaseDocumento` completado.

Errores: no lanza errores nuevos.

Dependencias: `StorageContext`, `StorageTrdInputModel`, `StorageExpedienteInputModel`, logger.

Observabilidad: log con `requestId`, `usuarioId`, `stage`, provider, gabinete, expediente, clase y source.

Pruebas: E2E real de Gestion Respuesta anexo CORRESPO.

## ExpedienteUnidadLegacyService.ExecuteAsync

Nombre: `ExecuteAsync`

Ruta: `MiApp.Services/Service/GestorDocumental/AlmacenamientoDocumental/Expediente/ExpedienteUnidadLegacyService.cs`

Repo: `MiApp.Services`

Namespace: `MiApp.Services.Service.GestorDocumental.AlmacenamientoDocumental.Expediente`

Clase: `ExpedienteUnidadLegacyService`

Firma: `public async Task<ExpedienteUnidadResult> ExecuteAsync(StorageContext context, IDbConnection connection, IDbTransaction transaction)`

Responsabilidad: ejecutar la actualizacion legacy de expediente/unidad dentro de la transaccion.

Parametros: `context`, `connection`, `transaction`.

Retorno: `ExpedienteUnidadResult`.

Errores: `Tipo de unidad de conservación no determinado` sigue vigente para unidad de conservacion con clase sin tipo.

Dependencias: repositorios legacy de expediente, unidad y clase documental.

Observabilidad: logs de lock/update de expediente y etapa `transaction.expedienteUnidad`.

Pruebas: E2E real demuestra actualizacion expediente-only sin unidad conserva.
