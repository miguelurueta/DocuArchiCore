# Ownership Campos

```mermaid
flowchart TD
    A[CamposIndexacion del request] --> E[Merge effective fields]
    B[Campos provider RADICACION] --> C[Filtrar por metadata indexable destino]
    C --> E
    D[Trd del contrato comun] --> E
    F[Expediente estructurado] --> E

    E --> G{Campo con ownership frontend?}
    G -->|Si| H[Preservar valor frontend/TRD]
    G -->|No| I[Usar provider si existe fuente]

    H --> J[StorageEffectiveCamposIndexacion]
    I --> J

    K[Metadata visible UI VISIBLE=1] -.solo UI.-> L[Formulario usuario]
    M[Metadata indexable completa] --> C
```
