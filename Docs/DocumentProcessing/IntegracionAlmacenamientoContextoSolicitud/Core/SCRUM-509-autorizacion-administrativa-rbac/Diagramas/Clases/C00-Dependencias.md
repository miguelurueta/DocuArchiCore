# Relaciones de constructor e implementación — StorageProcessingController / IStorageProcessingAdministrationService / StorageProcessingAdministrationService / CurrentUserService / ICurrentUserService / StorageProcessingBackfillService / IStorageProcessingBackfillService

Tipos abreviados suprimiendo espacios de nombres para facilitar la lectura. Propietarios, parámetros, retornos, atributos y dependencias completos están en [04-Funciones.md](../../04-Funciones.md). Los constructores largos tienen una vista individual; sus parámetros no se omiten. Las relaciones se contrastan con interfaces y dependencias obtenidas por Roslyn.

```mermaid
classDiagram
  class code_Controller["StorageProcessingController [code]"]
  class code_IAdmin["IStorageProcessingAdministrationService [code]"]
  class code_Admin["StorageProcessingAdministrationService [code]"]
  class code_Usuario["CurrentUserService [code]"]
  class code_IUsuario["ICurrentUserService [code]"]
  class code_Backfill["StorageProcessingBackfillService [code]"]
  class code_IBackfill["IStorageProcessingBackfillService [code]"]
  code_Controller --> code_IAdmin
  code_Admin ..|> code_IAdmin
  code_Admin --> code_IUsuario
  code_Usuario ..|> code_IUsuario
  code_Backfill ..|> code_IBackfill
  code_Backfill --> code_IUsuario
```
