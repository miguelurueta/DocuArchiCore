# Constructor y dependencias — StorageProcessingTextQueryService

Tipos abreviados suprimiendo espacios de nombres para facilitar la lectura. Propietarios, parámetros, retornos, atributos y dependencias completos están en [04-Funciones.md](../../04-Funciones.md). Los constructores largos tienen una vista individual; sus parámetros no se omiten. Las relaciones se contrastan con interfaces y dependencias obtenidas por Roslyn.

```mermaid
classDiagram
  class code_Clase["StorageProcessingTextQueryService [code]"]
  code_Clase : + StorageProcessingTextQueryService(currentUser ICurrentUserService, authorization IStorageProcessingReadAuthorizationRepository, identities IStorageProcessingIdentityResolver, queries IStorageProcessingTextQueryRepository, intents IStorageProcessingIntentRepository, policies IStorageProcessingPolicyRepository, dispatches IStorageProcessingDispatchRepository, results IStorageProcessingResultService, versions IStorageProcessingTextVersionService, limits IOptions~StorageProcessingQueryOptions~)
```
