# Estados

```mermaid
stateDiagram-v2
  [*] --> SinExpedienteFront
  SinExpedienteFront --> ExpedienteResueltoProvider
  ExpedienteResueltoProvider --> ClaseResueltaProvider: IdClaseDocumento > 0
  ExpedienteResueltoProvider --> ClaseFallbackTrd: falta IdClaseDocumento y Trd valido
  ClaseResueltaProvider --> CommandValido
  ClaseFallbackTrd --> CommandValido
  ExpedienteResueltoProvider --> ValidacionExistente: falta TRD valido
  CommandValido --> [*]
```
