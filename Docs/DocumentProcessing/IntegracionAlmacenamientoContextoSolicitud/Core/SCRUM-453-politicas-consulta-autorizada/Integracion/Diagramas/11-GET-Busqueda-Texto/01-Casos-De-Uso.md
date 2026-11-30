# Caso de uso — GET /api/document-processing/storage/search

Actor: Lector documental con IdUsuarioDa. Capacidad: Buscar literal antes de total y paginación. Autorizar y comprobar versión antes de total/página. %, _ y ! se escapan literalmente. Rechazar presupuesto completo sin total parcial. total cuenta fragmentos, no documentos; diagnostics puede coexistir con total0.

[Contrato de integración](../../11-GET-Busqueda-Texto.md) · [Índice local](README.md).

```mermaid
flowchart LR
  external_Actor["Lector documental con IdUsuarioDa [external]"]
  concept_Capacidad["Buscar literal antes de total y paginación [concept]"]
  code_Api["StorageProcessingController [code]"]
  concept_Resultado["200 coincidencias autorizadas y total de fragmentos [concept]"]
  concept_Limite["Permiso y version actuales antes de entrega [concept]"]
  external_Actor --> concept_Capacidad
  concept_Capacidad --> code_Api
  code_Api --> concept_Resultado
  concept_Capacidad --> concept_Limite
```

Precondiciones, alternativas, errores y postcondiciones se desarrollan en el contrato individual y UC-04. Este gráfico describe capacidad/actores; no sustituye autorización en código. Caso histórico asociado: E2E-11.
