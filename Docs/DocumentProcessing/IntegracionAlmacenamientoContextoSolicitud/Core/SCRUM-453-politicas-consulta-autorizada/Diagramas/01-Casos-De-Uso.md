# 01-Casos-De-Uso

```mermaid
flowchart LR
  external_Administrador["Administrador autenticado [external]"]
  external_Lector["Lector documental [external]"]
  code_Api["StorageProcessingController [code]"]
  code_Admin["StorageProcessingAdministrationService [code]"]
  code_Query["StorageProcessingTextQueryService [code]"]
  concept_Politica["UC-01 Politica y pausa [concept]"]
  concept_Operaciones["UC-02 Recuperacion durable [concept]"]
  concept_Texto["UC-03 Texto vigente [concept]"]
  concept_Busqueda["UC-04 Busqueda literal [concept]"]
  external_Administrador --> code_Api
  external_Lector --> code_Api
  code_Api --> code_Admin
  code_Api --> code_Query
  code_Admin --> concept_Politica
  code_Admin --> concept_Operaciones
  code_Query --> concept_Texto
  code_Query --> concept_Busqueda
```
