# 03-Estados

```mermaid
flowchart LR
  code_Admin["StorageProcessingAdministrationService [code]"]
  concept_Aceptada["accepted [concept]"]
  concept_Pausada["paused [concept]"]
  concept_Ejecutando["running [concept]"]
  concept_Terminada["completed [concept]"]
  concept_Fallida["failed [concept]"]
  concept_Cancelada["cancelled [concept]"]
  code_Admin --> concept_Aceptada
  code_Admin --> concept_Pausada
  concept_Pausada -->|resume y gate vigente| concept_Aceptada
  concept_Aceptada -->|worker existente SCRUM-452| concept_Ejecutando
  concept_Ejecutando --> concept_Terminada
  concept_Ejecutando --> concept_Fallida
  concept_Ejecutando --> concept_Pausada
  concept_Ejecutando --> concept_Cancelada
```
