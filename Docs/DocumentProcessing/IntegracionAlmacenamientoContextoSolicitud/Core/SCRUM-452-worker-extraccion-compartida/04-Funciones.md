# Funciones implementadas

| Contrato | Responsabilidad y comprobaci?n |
|---|---|
| IStorageProcessingDispatcher.RunPageAsync | P?gina acotada por base, pol?tica actual, claim, heartbeat esperado, procesamiento por archivo y publicaci?n completa/parcial. |
| IStorageProcessingDispatchRepository | Page/Claim/Renew/Release con fencing, FilePage/Get, creaci?n transaccional y conteo de fallos consecutivos. |
| IDocumentProcessingService.CreateStorageJobAsync | Entrada tipada as?ncrona; nunca espera extracci?n inline ni acepta metadata para activar sync. |
| IStorageProcessingFileSourceResolver | Verifica todo el conjunto antes/despu?s de preparar la fuente exacta y la copia compartida hash-verificada. |
| IStorageProcessingResultService | Inspecci?n por archivo, reparaci?n de proyecci?n, v?nculos bajo claim y lectura com?n de referencias/chunks actuales OCR/Office. |
| IStorageProcessingBackfillService | Start/Resume autorizados por gd.manager.configuracion; RunPage autom?tico sin filtrar documentos por usuario. |
| IStorageProcessingBackfillPreparation | Resuelve ubicaci?n, naming DIG y XML FXL; verifica hashes y omite una extracci?n vigente. No ejecuta OCR. |
| IStorageProcessingBackfillRepository | Operaci?n idempotente, upperDocumentId y checkpoint por clave; admission y avance de p?gina se confirman juntos. |

Cancelaci?n: heartbeat y procesamiento cooperan con el token del host; no se usa Task.Run ni tareas sin esperar. Una p?rdida del lease cancela el trabajo de coordinaci?n y el due?o vencido no confirma. El hijo ya encolado permanece durable.

Backpressure de cupo/proveedor/pol?tica espera sin agotar el presupuesto de errores. Errores transitorios conocidos usan backoff exponencial acotado; c?digos permanentes terminan la intenci?n. Un intento de polling exitoso no consume el presupuesto de fallos consecutivos. El backfill conserva el checkpoint al fallar y requiere Resume expl?cito despu?s de una pausa.

No hay API administrativa nueva: los contratos internos se preparan para fase 4. El resultado autoritativo contin?a en los jobs, artefactos y chunks existentes. PageNumber desconocido permanece null; no se calcula desde ChunkIndex.

## Detalle por contrato

Las rutas de servicios siguientes tienen el prefijo ../MiApp.Services/Service/DocumentProcessing/IntegracionAlmacenamientoContextoSolicitud; las de repositorios, ../MiApp.Repository/Repositorio/DocumentProcessing/IntegracionAlmacenamientoContextoSolicitud.

| Ruta | Firma / Parametros | Retorno | Responsabilidad y Dependencias | Errores | Observabilidad | Pruebas |
|---|---|---|---|---|---|---|
| StorageProcessingDispatcher.cs | RunPageAsync(serverAlias, afterId, token) | Task<long>, siguiente cursor o cero | P?gina, pol?tica, claim/heartbeat y factory/results | Cancelaci?n, lease perdido, clasificaci?n/backoff | RequestId, intentId, fase/c?digo y conteos | Pipeline real, pol?tica, concurrencia |
| StorageProcessingDispatchRepository.cs | ClaimAsync(identity,id,revision,policy,owner,leaseSeconds,maxConcurrentDocuments,token) | Task<StorageProcessingClaim?> | Bloqueo de perfil/motor e intenci?n en Store transaccional | Conflicto de revisi?n/pol?tica da null; causa DB preservada | DispatchAttempt con snapshot efectivo | Dos conexiones y due?o vencido |
| StorageProcessingDispatchRepository.cs | RetryFailedChildAsync(claim,fileId,maxAttempts,maxBackoffSeconds,token) | Task<StorageProcessingRetry> | Reutiliza hijo fallido; espera durable antes de retry_pending | Presupuesto agotado o permanente no reintenta; fencing obligatorio | Estado retry_waiting y pr?xima fecha UTC DB | Timeout durable con misma identidad, presupuesto y propietario |
| StorageProcessingJobFactory.cs | CreateAsync(claim,file,token) | Task<DocumentProcessingJobAccepted> | Fuente/resolvers y creaci?n at?mica de parent/child/reserva | Identidad o configuraci?n inv?lida; proveedor sin cupo | OperationId can?nico y snapshot por job | Replay OCR/Office y pipeline real |
| StorageProcessingFileSourceResolver.cs | ResolveAsync(claim,file,token); VerifySetAsync(claim,token) | Fuente exacta; Task de verificaci?n | Routing por firma, hashes/copia compartida y paths seguros | PHYSICAL_CHANGED, INPUT_CACHE_CHANGED y REPARSE_POINT | C?digo controlado por dispatcher | Archivos numerados, cambios y cach? corrupta |
| StorageProcessingResultService.cs | InspectDocumentAsync(identity,intentId,token); InspectFileAsync(claim,file,publishLinks,token) | Resultado agregado o de archivo | Jobs/artefactos existentes, reparaci?n y links bajo lease | Artefacto ausente da partial; identidad ajena se rechaza | Cantidades, calidad disponible y referencia | Agregado y proyecci?n concurrente con proveedores reales |
| StorageProcessingResultService.cs | ReadChunksAsync(identity,intentId,fileId,page,pageSize,token) | StorageProcessingFragmentPage | Lector OCR o repositorio Office; vigencia antes/despu?s | Obsoleto/partial sin texto; l?mites de p?gina inv?lidos | Identidad can?nica, archivo, secuencia, p?gina nullable | Referencias estables, artefacto perdido y bytes cambiados |
| StorageProcessingBackfillService.cs | StartAsync(cabinet,idempotencyKey,batchSize,requestId,token); ResumeAsync(cabinet,id,revision,requestId,token) | Operaci?n durable | CurrentUser y permiso existente; identidad del servidor | SecurityException antes de resolver ?mbito; revisi?n inv?lida | Actor y requestId persistidos | Permiso previo, replay y alcance |
| StorageProcessingBackfillRepository.cs | ApplyPageAsync(scope,claim,items,token) | Task<bool> | Misma conexi?n/transacci?n para admisiones y checkpoint | Interrupci?n revierte todo; due?o vencido no confirma | Contadores y checkpointVersion | Fallo antes de commit y recuperaci?n |
| StorageProcessingBackfillPreparation.cs | PrepareAsync(scope,operation,documentId,token) | Item admitido, omitido o error | Naming DIG/FXL, ruta/ubicaci?n, hashes y estado actual | Fuente incompleta o extracci?n existente no disponible | C?digo sin ruta ni contenido | XML FXL y omisi?n de extracci?n vigente |
