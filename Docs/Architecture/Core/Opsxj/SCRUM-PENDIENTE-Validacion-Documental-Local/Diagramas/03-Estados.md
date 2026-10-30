# Estados de resultado del inspector

No representa una máquina de estados de negocio.

```mermaid
flowchart TD
  concept_Inicio["Entrada recibida [concept]"]
  code_Inspector["InspectorDocumentacion [code]"]
  concept_Inventory["status inventory [concept]"]
  concept_Failed["status failed [concept]"]
  concept_Inicio --> code_Inspector
  code_Inspector --> concept_Inventory
  code_Inspector --> concept_Failed
```
