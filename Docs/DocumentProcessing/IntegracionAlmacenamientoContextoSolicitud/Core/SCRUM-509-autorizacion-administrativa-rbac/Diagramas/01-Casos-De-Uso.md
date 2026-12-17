# Casos de uso y fronteras

```mermaid
flowchart LR
  external_Administrador["Administrador con capacidad especifica [external]"]
  external_Lector["Lector documental [external]"]
  code_Api["StorageProcessingController [code]"]
  code_Admin["StorageProcessingAdministrationService [code]"]
  code_Query["StorageProcessingTextQueryService [code]"]
  concept_Rbac["CONSULTAR CONFIGURAR OPERAR [concept]"]
  external_Administrador --> code_Api
  external_Lector --> code_Api
  code_Api --> code_Admin
  code_Api --> code_Query
  concept_Rbac --> code_Admin
```

Las once especificaciones con actores, precondiciones, alternativas y errores estan en 02-Modelo-De-Requerimientos.md.
