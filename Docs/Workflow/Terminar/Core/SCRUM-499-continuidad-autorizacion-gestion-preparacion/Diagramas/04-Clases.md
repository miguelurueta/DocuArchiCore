# Clases del alcance

```mermaid
classDiagram
  class code_repository["PreparacionRespuestaRepository [code]"]
  class code_repository_contract["IPreparacionRespuestaRepository [code]"]
  class code_controller["PreparacionRespuestaController [code]"]
  class code_service["PreparacionRespuestaService [code]"]
  class code_interface["IPreparacionRespuestaService [code]"]
  class code_actor["ActorPreparacion [code]"]
  class code_dto["PreparacionRespuestaDto [code]"]
  code_controller --> code_interface
  code_service ..|> code_interface
  code_repository ..|> code_repository_contract
  code_service --> code_repository_contract
```
