# Clases

```mermaid
classDiagram
  class IOcrArtifactStore {
    +StoreAsync(request, cancellationToken)
    +BuildManifestAsync(ocrJobId, operationId, stableSourceId, defaultDbAlias, cancellationToken)
  }
  class OcrArtifactStore
  class IOcrPdfDeliveryPolicy {
    +Resolve(request, artifacts)
  }
  class OcrPdfDeliveryPolicy
  class IOcrPdfaValidator {
    +ValidateAsync(request, cancellationToken)
  }
  class OcrPdfaValidator
  class IOcrRetentionPolicyResolver {
    +Resolve(retentionPolicy, jobSucceeded)
  }
  class OcrRetentionPolicyResolver
  class IOcrArtifactRepository {
    +CreateAsync(artifact, defaultDbAlias)
    +ListByJobAsync(ocrJobId, defaultDbAlias)
  }

  IOcrArtifactStore <|.. OcrArtifactStore
  IOcrPdfDeliveryPolicy <|.. OcrPdfDeliveryPolicy
  IOcrPdfaValidator <|.. OcrPdfaValidator
  IOcrRetentionPolicyResolver <|.. OcrRetentionPolicyResolver
  OcrArtifactStore --> IOcrArtifactRepository
```
