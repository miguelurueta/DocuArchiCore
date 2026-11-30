# Caso de uso — PUT /api/document-processing/storage/pause

Actor: Administrador con permiso vigente. Capacidad: Cambiar pausa sin perder modo/perfil/límites. No valida motor/perfil para permitir detener nuevas ejecuciones. Pausa base prevalece. Despausar no inicia backfill ni interrumpe por fuerza un proveedor en curso.

[Contrato de integración](../../03-PUT-Pausa.md) · [Índice local](README.md).

```mermaid
flowchart LR
  external_Actor["Administrador con permiso vigente [external]"]
  concept_Capacidad["Cambiar pausa sin perder modo/perfil/límites [concept]"]
  code_Api["StorageProcessingController [code]"]
  concept_Resultado["200 paused effectivePaused y revision [concept]"]
  concept_Limite["Permiso admin no concede texto [concept]"]
  external_Actor --> concept_Capacidad
  concept_Capacidad --> code_Api
  code_Api --> concept_Resultado
  concept_Capacidad --> concept_Limite
```

Precondiciones, alternativas, errores y postcondiciones se desarrollan en el contrato individual y UC-01. Este gráfico describe capacidad/actores; no sustituye autorización en código. Caso histórico asociado: E2E-03.
