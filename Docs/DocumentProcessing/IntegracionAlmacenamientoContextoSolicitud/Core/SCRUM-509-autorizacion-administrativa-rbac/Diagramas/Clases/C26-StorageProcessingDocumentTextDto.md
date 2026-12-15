# Atributos y operaciones — StorageProcessingDocumentTextDto

Tipos abreviados suprimiendo espacios de nombres para facilitar la lectura. Propietarios, parámetros, retornos, atributos y dependencias completos están en [04-Funciones.md](../../04-Funciones.md). Los constructores largos tienen una vista individual; sus parámetros no se omiten. Las relaciones se contrastan con interfaces y dependencias obtenidas por Roslyn.

```mermaid
classDiagram
  class code_Clase["StorageProcessingDocumentTextDto [code]"]
  code_Clase : + string Availability
  code_Clase : + string? ContentVersion
  code_Clase : + IReadOnlyList~StorageProcessingTextDiagnosticDto~ Diagnostics
  code_Clase : + long DocumentId
  code_Clase : + string? ExtractorVersion
  code_Clase : + IReadOnlyList~StorageProcessingTextFragmentDto~ Fragments
  code_Clase : + string Gabinete
  code_Clase : + int Page
  code_Clase : + int PageSize
  code_Clase : + string? ProfileVersion
```
