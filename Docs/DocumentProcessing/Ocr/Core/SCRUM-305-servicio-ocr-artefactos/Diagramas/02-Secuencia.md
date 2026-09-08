# Secuencia

```mermaid
sequenceDiagram
  participant OCR as Servicio OCR interno
  participant Store as IOcrArtifactStore
  participant Repo as IOcrArtifactRepository
  participant DB as ra_ocr_artifact
  participant Policy as IOcrPdfDeliveryPolicy
  participant DP as Document Processing

  OCR->>Store: StoreAsync(request)
  Store->>Store: Validar tipo, archivo y hash
  Store->>Repo: CreateAsync(OcrArtifact)
  Repo->>DB: INSERT via DapperCrudEngine + QueryOptions
  Store-->>OCR: OcrArtifactStoreResult
  OCR->>Policy: Resolve(policyRequest, artifacts)
  Policy-->>OCR: OcrPdfDeliveryPolicyResult
  OCR-->>DP: Descriptor interno para reflejo seguro futuro
```
