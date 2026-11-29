# 04-Clases

```mermaid
classDiagram
  class code_Api["StorageProcessingController [code]"]
  class code_IAdmin["IStorageProcessingAdministrationService [code]"]
  class code_Admin["StorageProcessingAdministrationService [code]"]
  class code_IQuery["IStorageProcessingTextQueryService [code]"]
  class code_Query["StorageProcessingTextQueryService [code]"]
  class code_IOps["IStorageProcessingAdministrativeOperationRepository [code]"]
  class code_Ops["StorageProcessingAdministrativeOperationRepository [code]"]
  class code_Auth["IStorageProcessingReadAuthorizationRepository [code]"]
  class code_Version["IStorageProcessingTextVersionService [code]"]
  code_Api --> code_IAdmin
  code_Api --> code_IQuery
  code_Admin ..|> code_IAdmin
  code_Query ..|> code_IQuery
  code_Admin --> code_IOps
  code_Ops ..|> code_IOps
  code_Query --> code_Auth
  code_Query --> code_Version
```
