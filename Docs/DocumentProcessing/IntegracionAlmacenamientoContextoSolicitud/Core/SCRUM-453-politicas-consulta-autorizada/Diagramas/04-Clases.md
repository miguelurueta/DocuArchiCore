# Clases: coordinación y persistencia

Relaciones reales de constructor/implementación, contrastadas con inventario. DTOs/modelos y su uso se amplían en el [mapa de contratos](05-Contratos-Y-Modelos.md); mapeo explícito en Proyectar* de servicios/controller, sin mapper registrado. Dependencias previas fuera de los26 archivos se describen en03, sin presentarlas como código inventariado.

```mermaid
classDiagram
  class code_Pieza0["StorageProcessingController [code]"]
  class code_Pieza1["IStorageProcessingAdministrationService [code]"]
  class code_Pieza2["StorageProcessingAdministrationService [code]"]
  class code_Pieza3["IStorageProcessingTextQueryService [code]"]
  class code_Pieza4["StorageProcessingTextQueryService [code]"]
  class code_Pieza5["IStorageProcessingAdministrativeReadRepository [code]"]
  class code_Pieza6["StorageProcessingAdministrativeReadRepository [code]"]
  class code_Pieza7["IStorageProcessingAdministrativeOperationRepository [code]"]
  class code_Pieza8["StorageProcessingAdministrativeOperationRepository [code]"]
  class code_Pieza9["IStorageProcessingReadAuthorizationRepository [code]"]
  class code_Pieza10["StorageProcessingReadAuthorizationRepository [code]"]
  class code_Pieza11["IStorageProcessingTextQueryRepository [code]"]
  class code_Pieza12["StorageProcessingTextQueryRepository [code]"]
  class code_Pieza13["IStorageProcessingTextVersionService [code]"]
  class code_Pieza14["StorageProcessingTextVersionService [code]"]
  class code_Pieza15["StorageProcessingStore [code]"]
  code_Pieza0 --> code_Pieza1
  code_Pieza0 --> code_Pieza3
  code_Pieza2 ..|> code_Pieza1
  code_Pieza2 --> code_Pieza7
  code_Pieza2 --> code_Pieza5
  code_Pieza2 --> code_Pieza13
  code_Pieza4 ..|> code_Pieza3
  code_Pieza4 --> code_Pieza9
  code_Pieza4 --> code_Pieza11
  code_Pieza4 --> code_Pieza13
  code_Pieza6 ..|> code_Pieza5
  code_Pieza6 --> code_Pieza15
  code_Pieza8 ..|> code_Pieza7
  code_Pieza8 --> code_Pieza15
  code_Pieza10 ..|> code_Pieza9
  code_Pieza12 ..|> code_Pieza11
  code_Pieza12 --> code_Pieza15
  code_Pieza14 ..|> code_Pieza13
```
