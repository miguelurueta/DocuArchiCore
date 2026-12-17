# Constructor y dependencias — StorageProcessingAdministrationService

Tipos abreviados suprimiendo espacios de nombres para facilitar la lectura. Propietarios, parámetros, retornos, atributos y dependencias completos están en [04-Funciones.md](../../04-Funciones.md). Los constructores largos tienen una vista individual; sus parámetros no se omiten. Las relaciones se contrastan con interfaces y dependencias obtenidas por Roslyn.

```mermaid
classDiagram
  class code_Clase["StorageProcessingAdministrationService [code]"]
  code_Clase : + StorageProcessingAdministrationService(currentUser ICurrentUserService, connections IDbConnectionFactory, settings IOptions~StorageProcessingOptions~, dispatchSettings IOptions~StorageProcessingDispatchOptions~, identities IStorageProcessingIdentityResolver, policies IStorageProcessingPolicyRepository, policyResolver IStorageProcessingPolicyResolver, reads IStorageProcessingAdministrativeReadRepository, operations IStorageProcessingAdministrativeOperationRepository, backfills IStorageProcessingBackfillRepository, versions IStorageProcessingTextVersionService)
```
