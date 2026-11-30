# Caso de uso — GET /api/document-processing/storage/intents/{intentId}

Actor: Administrador con permiso vigente. Capacidad: Consultar intención administrativa sin snapshot privado. La lectura no cambia el estado durable y no concede acceso al texto. Ausencia o scope ajeno produce404. Un failed no garantiza recuperabilidad.

[Contrato de integración](../../05-GET-Intencion.md) · [Índice local](README.md).

```mermaid
flowchart LR
  external_Actor["Administrador con permiso vigente [external]"]
  concept_Capacidad["Consultar intención administrativa sin snapshot privado [concept]"]
  code_Api["StorageProcessingController [code]"]
  concept_Resultado["200 resumen estado y revision de intencion [concept]"]
  concept_Limite["Permiso admin no concede texto [concept]"]
  external_Actor --> concept_Capacidad
  concept_Capacidad --> code_Api
  code_Api --> concept_Resultado
  concept_Capacidad --> concept_Limite
```

Precondiciones, alternativas, errores y postcondiciones se desarrollan en el contrato individual y UC-02. Este gráfico describe capacidad/actores; no sustituye autorización en código. Caso histórico asociado: E2E-05.
