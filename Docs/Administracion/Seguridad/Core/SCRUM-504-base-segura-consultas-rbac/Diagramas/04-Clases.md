# Clases e interfaces del recorrido

Relaciones extraídas de interfaces y dependencias constructoras de los tipos documentados. Las dependencias de framework/proveedor siguen visibles en el inventario; no se convierten en conceptos para ocultarlas.

```mermaid
classDiagram
  class code_RbacAdministracionConsultasController["RbacAdministracionConsultasController [code]"]
  class code_IRbacAdministracionConsultasService["IRbacAdministracionConsultasService [code]"]
  class code_RbacAdministracionConsultasService["RbacAdministracionConsultasService [code]"]
  class code_IRbacAdministracionContextoResolver["IRbacAdministracionContextoResolver [code]"]
  class code_RbacAdministracionContextoResolver["RbacAdministracionContextoResolver [code]"]
  class code_IRbacAdministracionConsultasRepository["IRbacAdministracionConsultasRepository [code]"]
  class code_RbacAdministracionConsultasRepository["RbacAdministracionConsultasRepository [code]"]
  class code_IRbacUnidadTrabajo["IRbacUnidadTrabajo [code]"]
  class code_RbacUnidadTrabajo["RbacUnidadTrabajo [code]"]
  class code_IRbacErrorResponseFactory["IRbacErrorResponseFactory [code]"]
  class code_RbacErrorResponseFactory["RbacErrorResponseFactory [code]"]
  code_RbacAdministracionConsultasController --> code_IRbacAdministracionConsultasService
  code_RbacAdministracionConsultasService ..|> code_IRbacAdministracionConsultasService
  code_RbacAdministracionConsultasService --> code_IRbacAdministracionContextoResolver
  code_RbacAdministracionConsultasService --> code_IRbacAdministracionConsultasRepository
  code_RbacAdministracionConsultasService --> code_IRbacErrorResponseFactory
  code_RbacAdministracionContextoResolver ..|> code_IRbacAdministracionContextoResolver
  code_RbacAdministracionConsultasRepository ..|> code_IRbacAdministracionConsultasRepository
  code_RbacAdministracionConsultasRepository --> code_IRbacUnidadTrabajo
  code_RbacUnidadTrabajo ..|> code_IRbacUnidadTrabajo
  code_RbacErrorResponseFactory ..|> code_IRbacErrorResponseFactory
```

<details>
<summary>Firmas actuales de los miembros representados</summary>

```text

```

</details>
