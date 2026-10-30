# Casos implementados del inspector

```mermaid
flowchart TD
  external_Cli["Invocador local [external]"]
  code_Inspector["InspectorDocumentacion [code]"]
  concept_Inventariar["Inventariar fuentes [concept]"]
  concept_Rechazar["Rechazar entrada inválida [concept]"]
  external_Cli --> code_Inspector
  code_Inspector --> concept_Inventariar
  code_Inspector --> concept_Rechazar
```
