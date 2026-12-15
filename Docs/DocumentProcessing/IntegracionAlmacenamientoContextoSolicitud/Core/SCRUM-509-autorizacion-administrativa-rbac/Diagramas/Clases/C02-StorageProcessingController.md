# Atributos y operaciones — StorageProcessingController

Tipos abreviados suprimiendo espacios de nombres para facilitar la lectura. Propietarios, parámetros, retornos, atributos y dependencias completos están en [04-Funciones.md](../../04-Funciones.md). Los constructores largos tienen una vista individual; sus parámetros no se omiten. Las relaciones se contrastan con interfaces y dependencias obtenidas por Roslyn.

```mermaid
classDiagram
  class code_Clase["StorageProcessingController [code]"]
  code_Clase : + StorageProcessingController(administration IStorageProcessingAdministrationService, queries IStorageProcessingTextQueryService)
  code_Clase : + ActualizarPausaAsync(request UpdateStorageProcessingPauseRequestDto, token CancellationToken) Task~ActionResult~AppResponses~StorageProcessingPauseDto~~~
  code_Clase : + ActualizarPoliticaAsync(request UpdateStorageProcessingPolicyRequestDto, token CancellationToken) Task~ActionResult~AppResponses~StorageProcessingPolicyDto~~~
  code_Clase : + BuscarTextoGabineteAsync(request StorageProcessingSearchQueryDto, token CancellationToken) Task~ActionResult~AppResponses~StorageProcessingSearchPageDto~~~
  code_Clase : + ConsultarIntencionAsync(intentId long, token CancellationToken) Task~ActionResult~AppResponses~StorageProcessingIntentSummaryDto~~~
  code_Clase : + ConsultarIntencionesAsync(request StorageProcessingIntentQueryDto, token CancellationToken) Task~ActionResult~AppResponses~StorageProcessingIntentPageDto~~~
  code_Clase : + ConsultarOperacionAsync(operationId string, token CancellationToken) Task~ActionResult~AppResponses~StorageProcessingOperationStatusDto~~~
  code_Clase : + ConsultarPoliticaAsync(request StorageProcessingPolicyQueryDto, token CancellationToken) Task~ActionResult~AppResponses~StorageProcessingPolicyDto~~~
  code_Clase : + ConsultarTextoDocumentoAsync(documentId long, request StorageProcessingTextQueryDto, token CancellationToken) Task~ActionResult~AppResponses~StorageProcessingDocumentTextDto~~~
  code_Clase : + IniciarBackfillAsync(request StartStorageProcessingBackfillRequestDto, token CancellationToken) Task~ActionResult~AppResponses~StorageProcessingOperationAcceptedDto~~~
  code_Clase : - ProyectarRespuesta~T~(data T, message string) AppResponses~T~
  code_Clase : + ReanudarOperacionAsync(operationId string, request ResumeStorageProcessingOperationRequestDto, token CancellationToken) Task~ActionResult~AppResponses~StorageProcessingOperationAcceptedDto~~~
  code_Clase : + SolicitarReintentoIntencionAsync(intentId long, request RetryStorageProcessingIntentRequestDto, token CancellationToken) Task~ActionResult~AppResponses~StorageProcessingOperationAcceptedDto~~~
```
