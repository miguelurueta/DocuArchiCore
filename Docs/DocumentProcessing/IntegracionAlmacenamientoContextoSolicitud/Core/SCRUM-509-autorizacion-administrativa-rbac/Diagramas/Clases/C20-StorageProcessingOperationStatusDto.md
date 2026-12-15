# Atributos y operaciones — StorageProcessingOperationStatusDto

Tipos abreviados suprimiendo espacios de nombres para facilitar la lectura. Propietarios, parámetros, retornos, atributos y dependencias completos están en [04-Funciones.md](../../04-Funciones.md). Los constructores largos tienen una vista individual; sus parámetros no se omiten. Las relaciones se contrastan con interfaces y dependencias obtenidas por Roslyn.

```mermaid
classDiagram
  class code_Clase["StorageProcessingOperationStatusDto [code]"]
  code_Clase : + string? Checkpoint
  code_Clase : + DateTime CreatedAt
  code_Clase : + long FailedCount
  code_Clase : + DateTime? FinishedAt
  code_Clase : + string Gabinete
  code_Clase : + string Kind
  code_Clase : + string OperationId
  code_Clase : + long ProcessedCount
  code_Clase : + long Revision
  code_Clase : + long SkippedCount
  code_Clase : + string Status
  code_Clase : + DateTime? UpdatedAt
```
