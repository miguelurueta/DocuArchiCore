# Casos de uso

```mermaid
flowchart LR
    U[Usuario] --> API[API eliminacion documento]
    API --> TX[StorageDeleteTransactionCoordinator]
    TX --> D1{NUMPAG_CARP = 0 o menor a paginas?}
    D1 -->|Si| W[Registrar warning operativo]
    D1 -->|No| C[Continuar]
    W --> C
    C --> D2{NUMERO_IMAGENES > paginas?}
    D2 -->|Si| R[Restar paginas]
    D2 -->|No| P[Preservar NUMERO_IMAGENES y warning]
    R --> OK[Delete exitoso]
    P --> OK
```

