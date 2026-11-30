# Caso de uso — GET /api/document-processing/storage/documents/{documentId}/text

Actor: Lector documental con IdUsuarioDa. Capacidad: Leer texto vigente con permiso actual. GET no crea jobs/copias/enlaces ni marca obsolete. Revalida permiso y versión antes de entrega. availability describe extracción, no éxito del almacenamiento; failed puede ser respuesta200.

[Contrato de integración](../../10-GET-Texto-Documento.md) · [Índice local](README.md).

```mermaid
flowchart LR
  external_Actor["Lector documental con IdUsuarioDa [external]"]
  concept_Capacidad["Leer texto vigente con permiso actual [concept]"]
  code_Api["StorageProcessingController [code]"]
  concept_Resultado["200 availability fragmentos y diagnosticos [concept]"]
  concept_Limite["Permiso y version actuales antes de entrega [concept]"]
  external_Actor --> concept_Capacidad
  concept_Capacidad --> code_Api
  code_Api --> concept_Resultado
  concept_Capacidad --> concept_Limite
```

Precondiciones, alternativas, errores y postcondiciones se desarrollan en el contrato individual y UC-03. Este gráfico describe capacidad/actores; no sustituye autorización en código. Caso histórico asociado: E2E-10.
