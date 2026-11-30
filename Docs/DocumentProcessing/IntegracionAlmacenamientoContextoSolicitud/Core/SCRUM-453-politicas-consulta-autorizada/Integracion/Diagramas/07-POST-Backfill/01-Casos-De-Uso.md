# Caso de uso — POST /api/document-processing/storage/backfills

Actor: Administrador con permiso vigente. Capacidad: Registrar backfill durable del gabinete. Comando y backfill comparten sesión/commit. El checkpoint pertenece al backfill previo. HTTP no recorre documentos ni crea jobs; gates/política pueden conservar paused.

[Contrato de integración](../../07-POST-Backfill.md) · [Índice local](README.md).

```mermaid
flowchart LR
  external_Actor["Administrador con permiso vigente [external]"]
  concept_Capacidad["Registrar backfill durable del gabinete [concept]"]
  code_Api["StorageProcessingController [code]"]
  concept_Resultado["202 recorrido pending o paused con statusUrl [concept]"]
  concept_Limite["Permiso admin no concede texto [concept]"]
  external_Actor --> concept_Capacidad
  concept_Capacidad --> code_Api
  code_Api --> concept_Resultado
  concept_Capacidad --> concept_Limite
```

Precondiciones, alternativas, errores y postcondiciones se desarrollan en el contrato individual y UC-02. Este gráfico describe capacidad/actores; no sustituye autorización en código. Caso histórico asociado: E2E-07.
