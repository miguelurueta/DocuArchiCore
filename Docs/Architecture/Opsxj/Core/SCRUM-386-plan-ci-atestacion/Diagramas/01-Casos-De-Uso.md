# Casos de uso

```mermaid
flowchart LR
  Maintainer[Revisor] --> Gate[Immutable validation gate]
  Event[PR o push] --> Plan[Validation plan]
  Plan --> Heavy[Validación pesada]
  Heavy --> Attestation[Atestación remota]
  Attestation --> Prompt15[Gate Prompt 15]
```
