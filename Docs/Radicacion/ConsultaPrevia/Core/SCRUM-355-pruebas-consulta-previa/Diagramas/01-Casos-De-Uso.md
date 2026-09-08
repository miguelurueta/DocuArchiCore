# Casos De Uso

```mermaid
flowchart LR
    QA[QA Backend] --> A[Validar contratos API]
    QA --> B[Validar seguridad y claims]
    QA --> C[Validar repositories]
    QA --> D[Validar deuda legacy]
    FE[Frontend React] --> A
    Arquitecto[Arquitecto] --> E[Revisar documentacion y riesgos]
    A --> F[Consulta Previa Radicado]
    B --> F
    C --> F
    D --> F
    E --> F
```
