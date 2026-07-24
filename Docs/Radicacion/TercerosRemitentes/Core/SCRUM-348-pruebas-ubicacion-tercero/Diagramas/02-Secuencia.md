# Secuencia

```mermaid
sequenceDiagram
    participant T as xUnit
    participant C as Controller/DTO Contract
    participant S as Ubicacion Service
    participant R as Repository Mock
    participant G as Debt Guard

    T->>C: Validar atributos, rutas y AppResponses
    T->>S: Ejecutar casos de metadata y cascadas
    S->>R: Consultar gate/catalogos mockeados
    R-->>S: Respuestas success/error
    S-->>T: AppResponses con requestId y metaStatus
    T->>G: Escanear codigo productivo moderno
    G-->>T: Sin deuda WebForms/drowlist
```
