# Clases

```mermaid
classDiagram
  class IOfficeDocumentConversionService {
    +ConvertAsync(request, cancellationToken)
  }
  class OfficeDocumentConversionService
  class OfficeConversionRequest
  class OfficeConversionResult
  class IOfficeRetentionPolicyResolver {
    +Resolve(request)
  }
  class OfficeRetentionPolicyResolver
  class OfficeRetentionPolicyRequest
  class OfficeRetentionDecision
  IOfficeDocumentConversionService <|.. OfficeDocumentConversionService
  IOfficeRetentionPolicyResolver <|.. OfficeRetentionPolicyResolver
  OfficeDocumentConversionService --> OfficeConversionRequest
  OfficeDocumentConversionService --> OfficeConversionResult
  OfficeRetentionPolicyResolver --> OfficeRetentionPolicyRequest
  OfficeRetentionPolicyResolver --> OfficeRetentionDecision
```
