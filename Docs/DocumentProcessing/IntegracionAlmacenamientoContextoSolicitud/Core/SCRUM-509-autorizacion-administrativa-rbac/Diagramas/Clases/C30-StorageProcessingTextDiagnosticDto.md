# Atributos y operaciones — StorageProcessingTextDiagnosticDto

Tipos abreviados suprimiendo espacios de nombres para facilitar la lectura. Propietarios, parámetros, retornos, atributos y dependencias completos están en [04-Funciones.md](../../04-Funciones.md). Los constructores largos tienen una vista individual; sus parámetros no se omiten. Las relaciones se contrastan con interfaces y dependencias obtenidas por Roslyn.

```mermaid
classDiagram
  class code_Clase["StorageProcessingTextDiagnosticDto [code]"]
  code_Clase : + string Code
  code_Clase : + long DocumentId
  code_Clase : + string LogicalFileId
  code_Clase : + string? TechnicalCode
  code_Clase : + string? TechnicalDetail
  code_Clase : + string UserMessage
```
