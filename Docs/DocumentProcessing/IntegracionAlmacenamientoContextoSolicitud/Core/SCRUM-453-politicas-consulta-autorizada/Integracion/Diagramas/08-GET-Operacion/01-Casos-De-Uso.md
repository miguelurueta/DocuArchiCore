# Caso de uso — GET /api/document-processing/storage/operations/{operationId}

Actor: Administrador con permiso vigente. Capacidad: Proyectar avance actual de operación pública. Es una proyección de lectura: retry usa estado de intención, backfill su estado persistido. Resume privado no es recurso público. Checkpoint opaco es informativo, no entrada de reanudación.

[Contrato de integración](../../08-GET-Operacion.md) · [Índice local](README.md).

```mermaid
flowchart LR
  external_Actor["Administrador con permiso vigente [external]"]
  concept_Capacidad["Proyectar avance actual de operación pública [concept]"]
  code_Api["StorageProcessingController [code]"]
  concept_Resultado["200 estado actual sin mutar recurso [concept]"]
  concept_Limite["Permiso admin no concede texto [concept]"]
  external_Actor --> concept_Capacidad
  concept_Capacidad --> code_Api
  code_Api --> concept_Resultado
  concept_Capacidad --> concept_Limite
```

Precondiciones, alternativas, errores y postcondiciones se desarrollan en el contrato individual y UC-02. Este gráfico describe capacidad/actores; no sustituye autorización en código. Caso histórico asociado: E2E-08.
