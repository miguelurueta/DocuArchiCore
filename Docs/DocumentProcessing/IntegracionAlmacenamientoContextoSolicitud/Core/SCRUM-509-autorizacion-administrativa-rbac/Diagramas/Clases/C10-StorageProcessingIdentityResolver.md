# Atributos y operaciones — StorageProcessingIdentityResolver

Tipos abreviados suprimiendo espacios de nombres para facilitar la lectura. Propietarios, parámetros, retornos, atributos y dependencias completos están en [04-Funciones.md](../../04-Funciones.md). Los constructores largos tienen una vista individual; sus parámetros no se omiten. Las relaciones se contrastan con interfaces y dependencias obtenidas por Roslyn.

```mermaid
classDiagram
  class code_Clase["StorageProcessingIdentityResolver [code]"]
  code_Clase : + StorageProcessingIdentityResolver(connections IDbConnectionFactory, routes IStorageRouteRepository, options IOptions~StorageProcessingOptions~)
  code_Clase : + ResolveAsync(serverAlias string, cabinet string, documentId long, cancellationToken CancellationToken = default) Task~StorageProcessingIdentity~
```
