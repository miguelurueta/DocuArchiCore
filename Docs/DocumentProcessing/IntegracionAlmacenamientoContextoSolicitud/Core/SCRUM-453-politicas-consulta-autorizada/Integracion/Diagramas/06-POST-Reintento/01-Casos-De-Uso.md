# Caso de uso — POST /api/document-processing/storage/intents/{intentId}/retry

Actor: Administrador con permiso vigente. Capacidad: Aceptar retry vigente sin ejecutar OCR en HTTP. Replay equivalente precede nueva comprobación física. Para comando nuevo se exige última intención fallida recuperable, versión actual y lease/revisión compatibles. Conserva jobIDs/snapshots; el worker consume retry_requested.

[Contrato de integración](../../06-POST-Reintento.md) · [Índice local](README.md).

```mermaid
flowchart LR
  external_Actor["Administrador con permiso vigente [external]"]
  concept_Capacidad["Aceptar retry vigente sin ejecutar OCR en HTTP [concept]"]
  code_Api["StorageProcessingController [code]"]
  concept_Resultado["202 operacion durable y Location [concept]"]
  concept_Limite["Permiso admin no concede texto [concept]"]
  external_Actor --> concept_Capacidad
  concept_Capacidad --> code_Api
  code_Api --> concept_Resultado
  concept_Capacidad --> concept_Limite
```

Precondiciones, alternativas, errores y postcondiciones se desarrollan en el contrato individual y UC-02. Este gráfico describe capacidad/actores; no sustituye autorización en código. Caso histórico asociado: E2E-06.
