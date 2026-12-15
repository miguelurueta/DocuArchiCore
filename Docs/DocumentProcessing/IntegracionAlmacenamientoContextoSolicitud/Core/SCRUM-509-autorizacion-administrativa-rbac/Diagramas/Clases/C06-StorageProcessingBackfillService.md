# Atributos y operaciones — StorageProcessingBackfillService

Tipos abreviados suprimiendo espacios de nombres para facilitar la lectura. Propietarios, parámetros, retornos, atributos y dependencias completos están en [04-Funciones.md](../../04-Funciones.md). Los constructores largos tienen una vista individual; sus parámetros no se omiten. Las relaciones se contrastan con interfaces y dependencias obtenidas por Roslyn.

```mermaid
classDiagram
  class code_Clase["StorageProcessingBackfillService [code]"]
  code_Clase : - AcreditarOperador(requestId string) int
  code_Clase : - Allowed(identity StorageProcessingIdentity, token CancellationToken) Task~bool~
  code_Clase : - Heartbeat(scope StorageProcessingScope, claim StorageProcessingBackfill, stop CancellationToken, work CancellationTokenSource) Task
  code_Clase : + ResumeAsync(cabinet string, id long, revision long, requestId string, token CancellationToken = default) Task~StorageProcessingBackfill~
  code_Clase : + RunPageAsync(serverAlias string, afterOperationId long = 0, token CancellationToken = default) Task~long~
  code_Clase : + StartAsync(cabinet string, idempotencyKey string, batchSize int, requestId string, token CancellationToken = default) Task~StorageProcessingBackfill~
```
