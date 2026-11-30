# Caso de uso — GET /api/document-processing/storage/policy

Actor: Administrador con permiso vigente. Capacidad: Consultar política base o efectiva y sus revisiones. Lectura sin cambios de configuración ni auditoría. Ausencia de fila permite revisión0. Perfil efectivo inválido produce QUERY_CONFIGURATION_INVALID, no una política habilitada ficticia.

[Contrato de integración](../../01-GET-Politica.md) · [Índice local](README.md).

```mermaid
flowchart LR
  external_Actor["Administrador con permiso vigente [external]"]
  concept_Capacidad["Consultar política base o efectiva y sus revisiones [concept]"]
  code_Api["StorageProcessingController [code]"]
  concept_Resultado["200 politica efectiva y revision [concept]"]
  concept_Limite["Permiso admin no concede texto [concept]"]
  external_Actor --> concept_Capacidad
  concept_Capacidad --> code_Api
  code_Api --> concept_Resultado
  concept_Capacidad --> concept_Limite
```

Precondiciones, alternativas, errores y postcondiciones se desarrollan en el contrato individual y UC-01. Este gráfico describe capacidad/actores; no sustituye autorización en código. Caso histórico asociado: E2E-01.
