# Clases y artefactos

```mermaid
classDiagram
  class ValidationPlan {
    +string baseSha
    +string headSha
    +string functionalSha
    +string validationUnitId
    +string[] profiles
    +string[] requiredChecks
  }
  class ValidationAttestation {
    +string origin
    +string runId
    +string conclusion
    +string snapshotHeadSha
  }
  ValidationPlan --> ValidationAttestation : valida/publica
```
