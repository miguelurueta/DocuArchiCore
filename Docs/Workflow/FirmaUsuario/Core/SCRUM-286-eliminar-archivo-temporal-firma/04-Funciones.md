# Funciones modificadas

## SolicitaFirmaTemporalAsync
Nombre: `SolicitaFirmaTemporalAsync`
Ruta: `MiApp.Services/Service/Workflow/Usuario/ServiceFirmaTemporalUsuarioWorkflow.cs`
Repo: `MiApp.Services`
Clase: `ServiceFirmaTemporalUsuarioWorkflow`
Firma: `Task<AppResponses<FirmaTemporalUsuarioWorkflowDto?>> SolicitaFirmaTemporalAsync(int idUsuarioWorkflow, string defaultDbAliasWorkflow)`
Responsabilidad: generar firma temporal, token y metadata de descarga.
Parametros:
- `idUsuarioWorkflow`: usuario workflow del claim.
- `defaultDbAliasWorkflow`: alias de conexión workflow.
Retorno: `AppResponses<FirmaTemporalUsuarioWorkflowDto?>`.
Errores/excepciones: retorna `validation` o `error` según validación/infraestructura.
Validaciones: id positivo, alias no vacío, firma existente, tamaño máximo, formato soportado.
Dependencias: `IUsuarioWorkflowR`, `IStorageUploadPathResolver`, `IMemoryCache`.
Observabilidad: sin logging nuevo para evitar registrar token o paths sensibles.
Pruebas que la cubren:
- `SolicitaFirmaTemporalAsync_CuandoFirmaPngValida_GeneraTemporalYTokenResoluble`
- `SolicitaFirmaTemporalAsync_CuandoTokenSaleDelCache_EliminaArchivoTemporal`
- `SolicitaFirmaTemporalAsync_CuandoTokenSaleDelCache_NoEliminaArchivosFueraDelTemporal`

## TryDeleteSignatureFile
Nombre: `TryDeleteSignatureFile`
Ruta: `MiApp.Services/Service/Workflow/Usuario/ServiceFirmaTemporalUsuarioWorkflow.cs`
Repo: `MiApp.Services`
Clase: `ServiceFirmaTemporalUsuarioWorkflow`
Firma: `bool TryDeleteSignatureFile(string fullPath, string tempRoot)`
Responsabilidad: borrar de forma defensiva el archivo físico asociado al token.
Parametros:
- `fullPath`: path absoluto del archivo de firma.
- `tempRoot`: root temporal configurado.
Retorno: `true` si eliminó archivo; `false` si no aplica o falla de forma controlada.
Errores/excepciones: captura excepciones de IO/path y retorna `false`.
Validaciones: path bajo `signatures`, nombre `firma_workflow_*.png`, extensión `.png`.
Dependencias: filesystem.
Observabilidad: sin logging para no exponer rutas; el cleanup global sí registra warning operativo.
Pruebas que la cubren: comportamiento por eviction en tests de service.

## CleanupExpiredAsync
Nombre: `CleanupExpiredAsync`
Ruta: `MiApp.Services/Service/GestorDocumental/AlmacenamientoDocumental/TemporaryUpload/StorageUploadCleanupService.cs`
Repo: `MiApp.Services`
Clase: `StorageUploadCleanupService`
Firma: `Task<int> CleanupExpiredAsync()`
Responsabilidad: limpiar temporales vencidos del storage temporal.
Parametros: ninguno.
Retorno: cantidad de entradas eliminadas.
Errores/excepciones: captura errores por entrada y continúa.
Validaciones: TTL configurado, existencia de root.
Dependencias: `IStorageUploadPathResolver`, `StorageUploadOptions`, `ILogger`.
Observabilidad: warnings si no puede eliminar entradas.
Pruebas que la cubren:
- `CleanupExpiredAsync_ShouldRemoveOnlyUploadSessionsPreparedPdfsAndExpiredSignatures`

## CleanupExpiredSignatureFiles
Nombre: `CleanupExpiredSignatureFiles`
Ruta: `MiApp.Services/Service/GestorDocumental/AlmacenamientoDocumental/TemporaryUpload/StorageUploadCleanupService.cs`
Repo: `MiApp.Services`
Clase: `StorageUploadCleanupService`
Firma: `int CleanupExpiredSignatureFiles(string root, TimeSpan ttl, DateTime now)`
Responsabilidad: eliminar firmas temporales vencidas bajo `signatures`.
Parametros:
- `root`: root temporal.
- `ttl`: antigüedad máxima permitida.
- `now`: fecha UTC de evaluación.
Retorno: cantidad de archivos eliminados.
Errores/excepciones: captura errores de eliminación por archivo.
Validaciones: patrón `firma_workflow_*.png`, `LastWriteTimeUtc > ttl`.
Dependencias: filesystem.
Observabilidad: warning por archivo que no pudo eliminarse.
Pruebas que la cubren:
- `CleanupExpiredAsync_ShouldRemoveOnlyUploadSessionsPreparedPdfsAndExpiredSignatures`
