# Componentes

```mermaid
classDiagram
  class CiValidationPlan
  class ValidationGate
  class ValidationAttestation
  class BuildManifest
  CiValidationPlan --> BuildManifest
  ValidationGate --> CiValidationPlan
  ValidationGate --> ValidationAttestation
```
