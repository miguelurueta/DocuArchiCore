# Atributos y operaciones — StorageProcessingPolicyResolver

Tipos abreviados suprimiendo espacios de nombres para facilitar la lectura. Propietarios, parámetros, retornos, atributos y dependencias completos están en [04-Funciones.md](../../04-Funciones.md). Los constructores largos tienen una vista individual; sus parámetros no se omiten. Las relaciones se contrastan con interfaces y dependencias obtenidas por Roslyn.

```mermaid
classDiagram
  class code_Clase["StorageProcessingPolicyResolver [code]"]
  code_Clase : - Min~T~(a T?, b T?) T?
  code_Clase : + Resolve(basePolicy StorageProcessingPolicy?, cabinetPolicy StorageProcessingPolicy?, profile OcrProfileConfig?, engine OcrEngineConfig?) StorageProcessingEffectivePolicy
  code_Clase : + ShouldPausePending(state string, policy StorageProcessingEffectivePolicy) bool
```
