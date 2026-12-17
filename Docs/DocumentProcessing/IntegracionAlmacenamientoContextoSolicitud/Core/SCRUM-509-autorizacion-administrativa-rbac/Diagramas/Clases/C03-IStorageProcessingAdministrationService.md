# Atributos y operaciones — IStorageProcessingAdministrationService

Tipos abreviados suprimiendo espacios de nombres para facilitar la lectura. Propietarios, parámetros, retornos, atributos y dependencias completos están en [04-Funciones.md](../../04-Funciones.md). Los constructores largos tienen una vista individual; sus parámetros no se omiten. Las relaciones se contrastan con interfaces y dependencias obtenidas por Roslyn.

```mermaid
classDiagram
  class code_Clase["IStorageProcessingAdministrationService [code]"]
  code_Clase : + ActualizarPausaAsync(request UpdateStorageProcessingPauseRequestDto, requestId string, token CancellationToken = default) Task~StorageProcessingPauseDto~
  code_Clase : + ActualizarPoliticaAsync(request UpdateStorageProcessingPolicyRequestDto, requestId string, token CancellationToken = default) Task~StorageProcessingPolicyDto~
  code_Clase : + ConsultarIntencionAsync(intentId long, token CancellationToken = default) Task~StorageProcessingIntentSummaryDto~
  code_Clase : + ConsultarIntencionesAsync(request StorageProcessingIntentQueryDto, token CancellationToken = default) Task~StorageProcessingIntentPageDto~
  code_Clase : + ConsultarOperacionAsync(operationId string, token CancellationToken = default) Task~StorageProcessingOperationStatusDto~
  code_Clase : + ConsultarPoliticaAsync(request StorageProcessingPolicyQueryDto, token CancellationToken = default) Task~StorageProcessingPolicyDto~
  code_Clase : + IniciarBackfillAsync(request StartStorageProcessingBackfillRequestDto, requestId string, token CancellationToken = default) Task~StorageProcessingOperationAcceptedDto~
  code_Clase : + ReanudarOperacionAsync(operationId string, request ResumeStorageProcessingOperationRequestDto, requestId string, token CancellationToken = default) Task~StorageProcessingOperationAcceptedDto~
  code_Clase : + SolicitarReintentoIntencionAsync(intentId long, request RetryStorageProcessingIntentRequestDto, requestId string, token CancellationToken = default) Task~StorageProcessingOperationAcceptedDto~
```
