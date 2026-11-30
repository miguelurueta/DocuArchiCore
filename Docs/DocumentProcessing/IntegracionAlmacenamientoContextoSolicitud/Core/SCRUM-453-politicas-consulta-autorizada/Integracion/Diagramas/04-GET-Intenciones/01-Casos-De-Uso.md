# Caso de uso — GET /api/document-processing/storage/intents

Actor: Administrador con permiso vigente. Capacidad: Listar intenciones filtradas del gabinete. Total/página comparten scope y filtros. Orden ID descendente. Es estado de intención, no disponibilidad de texto ni permiso documental.

[Contrato de integración](../../04-GET-Intenciones.md) · [Índice local](README.md).

```mermaid
flowchart LR
  external_Actor["Administrador con permiso vigente [external]"]
  concept_Capacidad["Listar intenciones filtradas del gabinete [concept]"]
  code_Api["StorageProcessingController [code]"]
  concept_Resultado["200 items total y pagina administrativa [concept]"]
  concept_Limite["Permiso admin no concede texto [concept]"]
  external_Actor --> concept_Capacidad
  concept_Capacidad --> code_Api
  code_Api --> concept_Resultado
  concept_Capacidad --> concept_Limite
```

Precondiciones, alternativas, errores y postcondiciones se desarrollan en el contrato individual y UC-02. Este gráfico describe capacidad/actores; no sustituye autorización en código. Caso histórico asociado: E2E-04.
