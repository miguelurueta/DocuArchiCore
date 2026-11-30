# Contratos públicos y modelos internos

Los nodos son tipos exactos inventariados. Las flechas expresan pertenencia al límite de mapeo; no afirman que cada tipo se convierta directamente en todos los otros. Entradas/salidas por endpoint en05; modelos de consulta/comandos no se serializan como entidades persistidas. No hay mapper registrado.

```mermaid
flowchart LR
  code_Contrato0["ResumeStorageProcessingOperationRequestDto [code]"]
  code_Contrato1["RetryStorageProcessingIntentRequestDto [code]"]
  code_Contrato2["StartStorageProcessingBackfillRequestDto [code]"]
  code_Contrato3["StorageProcessingIntentPageDto [code]"]
  code_Contrato4["StorageProcessingIntentQueryDto [code]"]
  code_Contrato5["StorageProcessingIntentSummaryDto [code]"]
  code_Contrato6["StorageProcessingOperationAcceptedDto [code]"]
  code_Contrato7["StorageProcessingOperationStatusDto [code]"]
  code_Contrato8["StorageProcessingPauseDto [code]"]
  code_Contrato9["StorageProcessingPolicyDto [code]"]
  code_Contrato10["StorageProcessingPolicyQueryDto [code]"]
  code_Contrato11["UpdateStorageProcessingPauseRequestDto [code]"]
  code_Contrato12["UpdateStorageProcessingPolicyRequestDto [code]"]
  code_Contrato13["StorageProcessingDocumentTextDto [code]"]
  code_Contrato14["StorageProcessingSearchItemDto [code]"]
  code_Contrato15["StorageProcessingSearchPageDto [code]"]
  code_Contrato16["StorageProcessingSearchQueryDto [code]"]
  code_Contrato17["StorageProcessingTextDiagnosticDto [code]"]
  code_Contrato18["StorageProcessingTextFragmentDto [code]"]
  code_Contrato19["StorageProcessingTextQueryDto [code]"]
  code_Contrato20["StorageProcessingAdministrativeOperation [code]"]
  code_Contrato21["StorageProcessingIntentPage [code]"]
  code_Contrato22["StorageProcessingQueryCandidate [code]"]
  code_Contrato23["StorageProcessingQueryChunk [code]"]
  code_Contrato24["StorageProcessingQueryOptions [code]"]
  code_Contrato25["StorageProcessingDocumentResult [code]"]
  code_Contrato26["StorageProcessingFileResult [code]"]
  code_Contrato27["StorageProcessingFragment [code]"]
  code_Contrato28["StorageProcessingFragmentPage [code]"]
  concept_Mapeo["Proyeccion explicita en servicios y controller [concept]"]
  concept_Mapeo --> code_Contrato0
  concept_Mapeo --> code_Contrato1
  concept_Mapeo --> code_Contrato2
  concept_Mapeo --> code_Contrato3
  concept_Mapeo --> code_Contrato4
  concept_Mapeo --> code_Contrato5
  concept_Mapeo --> code_Contrato6
  concept_Mapeo --> code_Contrato7
  concept_Mapeo --> code_Contrato8
  concept_Mapeo --> code_Contrato9
  concept_Mapeo --> code_Contrato10
  concept_Mapeo --> code_Contrato11
  concept_Mapeo --> code_Contrato12
  concept_Mapeo --> code_Contrato13
  concept_Mapeo --> code_Contrato14
  concept_Mapeo --> code_Contrato15
  concept_Mapeo --> code_Contrato16
  concept_Mapeo --> code_Contrato17
  concept_Mapeo --> code_Contrato18
  concept_Mapeo --> code_Contrato19
  code_Contrato20 --> concept_Mapeo
  code_Contrato21 --> concept_Mapeo
  code_Contrato22 --> concept_Mapeo
  code_Contrato23 --> concept_Mapeo
  code_Contrato24 --> concept_Mapeo
  code_Contrato25 --> concept_Mapeo
  code_Contrato26 --> concept_Mapeo
  code_Contrato27 --> concept_Mapeo
  code_Contrato28 --> concept_Mapeo
```
