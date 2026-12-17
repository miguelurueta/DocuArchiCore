# Constructor y dependencias — StorageProcessingBackfillService

Tipos abreviados suprimiendo espacios de nombres para facilitar la lectura. Propietarios, parámetros, retornos, atributos y dependencias completos están en [04-Funciones.md](../../04-Funciones.md). Los constructores largos tienen una vista individual; sus parámetros no se omiten. Las relaciones se contrastan con interfaces y dependencias obtenidas por Roslyn.

```mermaid
classDiagram
  class code_Clase["StorageProcessingBackfillService [code]"]
  code_Clase : + StorageProcessingBackfillService(currentUser ICurrentUserService, identities IStorageProcessingIdentityResolver, integration IOptions~StorageProcessingOptions~, options IOptions~StorageProcessingDispatchOptions~, policies IStorageProcessingPolicyRepository, repository IStorageProcessingBackfillRepository, preparation IStorageProcessingBackfillPreparation, logger ILogger~StorageProcessingBackfillService~)
```
