# Atributos y operaciones — StorageProcessingPolicyDto

Tipos abreviados suprimiendo espacios de nombres para facilitar la lectura. Propietarios, parámetros, retornos, atributos y dependencias completos están en [04-Funciones.md](../../04-Funciones.md). Los constructores largos tienen una vista individual; sus parámetros no se omiten. Las relaciones se contrastan con interfaces y dependencias obtenidas por Roslyn.

```mermaid
classDiagram
  class code_Clase["StorageProcessingPolicyDto [code]"]
  code_Clase : + long BaseRevision
  code_Clase : + long CabinetRevision
  code_Clase : + bool EffectiveEnabled
  code_Clase : + bool EffectivePaused
  code_Clase : + string? Gabinete
  code_Clase : + ulong? MaxBytes
  code_Clase : + int? MaxPages
  code_Clase : + string Mode
  code_Clase : + string? ProfileKey
  code_Clase : + long Revision
```
