# Atributos y operaciones — StorageProcessingAdministrationService

Tipos abreviados suprimiendo espacios de nombres para facilitar la lectura. Propietarios, parámetros, retornos, atributos y dependencias completos están en [04-Funciones.md](../../04-Funciones.md). Los constructores largos tienen una vista individual; sus parámetros no se omiten. Las relaciones se contrastan con interfaces y dependencias obtenidas por Roslyn.

```mermaid
classDiagram
  class code_Clase["StorageProcessingAdministrationService [code]"]
  code_Clase : - string Prefix
  code_Clase : - AcreditarAdministrador(permisoRequerido string) int
  code_Clase : + ActualizarPausaAsync(request UpdateStorageProcessingPauseRequestDto, requestId string, token CancellationToken = default) Task~StorageProcessingPauseDto~
  code_Clase : + ActualizarPoliticaAsync(request UpdateStorageProcessingPolicyRequestDto, requestId string, token CancellationToken = default) Task~StorageProcessingPolicyDto~
  code_Clase : + ConsultarIntencionAsync(intentId long, token CancellationToken = default) Task~StorageProcessingIntentSummaryDto~
  code_Clase : + ConsultarIntencionesAsync(request StorageProcessingIntentQueryDto, token CancellationToken = default) Task~StorageProcessingIntentPageDto~
  code_Clase : + ConsultarOperacionAsync(operationId string, token CancellationToken = default) Task~StorageProcessingOperationStatusDto~
  code_Clase : + ConsultarPoliticaAsync(request StorageProcessingPolicyQueryDto, token CancellationToken = default) Task~StorageProcessingPolicyDto~
  code_Clase : + IniciarBackfillAsync(request StartStorageProcessingBackfillRequestDto, requestId string, token CancellationToken = default) Task~StorageProcessingOperationAcceptedDto~
  code_Clase : - NormalizarFechaUtc(value DateTime) DateTime
  code_Clase : - NormalizarFechaUtcOpcional(value DateTime?) DateTime?
  code_Clase : - ProyectarAceptacion(id string, status string) StorageProcessingOperationAcceptedDto
  code_Clase : - ProyectarIntencion(row StorageProcessingIntent) StorageProcessingIntentSummaryDto
  code_Clase : - ProyectarPolitica(cabinet string, basis StorageProcessingPolicy?, cabinetPolicy StorageProcessingPolicy?, effective StorageProcessingEffectivePolicy) StorageProcessingPolicyDto
  code_Clase : + ReanudarOperacionAsync(operationId string, request ResumeStorageProcessingOperationRequestDto, requestId string, token CancellationToken = default) Task~StorageProcessingOperationAcceptedDto~
  code_Clase : - ResolverAmbito() StorageProcessingScope
  code_Clase : - ResolverGabineteAsync(scope StorageProcessingScope, cabinet string?, token CancellationToken) Task~string~
  code_Clase : - ResolverPoliticaAsync(scope StorageProcessingScope, basis StorageProcessingPolicy?, cabinet StorageProcessingPolicy?, token CancellationToken) Task~StorageProcessingEffectivePolicy~
  code_Clase : + SolicitarReintentoIntencionAsync(intentId long, request RetryStorageProcessingIntentRequestDto, requestId string, token CancellationToken = default) Task~StorageProcessingOperationAcceptedDto~
  code_Clase : - ValidarSolicitud(request object, code string) void
  code_Clase : - bool DespachoHabilitado
```
