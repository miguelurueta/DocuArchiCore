# Caso de uso — POST /api/document-processing/storage/operations/{operationId}/resume

Actor: Administrador con permiso vigente. Capacidad: Reanudar sin cambiar identidad ni checkpoint. Replay conserva identidad original. Resume nuevo acredita revisión/lease/estado; retry además versión física. Se registra comando privado junto a transición; puede seguir paused por gates/política.

[Contrato de integración](../../09-POST-Reanudar-Operacion.md) · [Índice local](README.md).

```mermaid
flowchart LR
  external_Actor["Administrador con permiso vigente [external]"]
  concept_Capacidad["Reanudar sin cambiar identidad ni checkpoint [concept]"]
  code_Api["StorageProcessingController [code]"]
  concept_Resultado["202 con operationId publico original [concept]"]
  concept_Limite["Permiso admin no concede texto [concept]"]
  external_Actor --> concept_Capacidad
  concept_Capacidad --> code_Api
  code_Api --> concept_Resultado
  concept_Capacidad --> concept_Limite
```

Precondiciones, alternativas, errores y postcondiciones se desarrollan en el contrato individual y UC-02. Este gráfico describe capacidad/actores; no sustituye autorización en código. Caso histórico asociado: E2E-09.
