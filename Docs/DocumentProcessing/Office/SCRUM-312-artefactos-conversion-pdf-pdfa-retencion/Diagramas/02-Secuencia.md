# Secuencia

```mermaid
sequenceDiagram
  participant DP as Document Processing
  participant Conv as IOfficeDocumentConversionService
  participant Ret as IOfficeRetentionPolicyResolver
  participant FS as FileSystem
  DP->>Conv: ConvertAsync(request)
  Conv->>FS: escribir stdout/stderr/manifest
  Conv-->>DP: OfficeConversionResult
  DP->>Ret: Resolve(policy)
  Ret-->>DP: OfficeRetentionDecision
```
