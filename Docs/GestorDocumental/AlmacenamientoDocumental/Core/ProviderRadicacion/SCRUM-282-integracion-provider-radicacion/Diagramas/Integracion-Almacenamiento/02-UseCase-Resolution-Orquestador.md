# UseCase Resolution Orquestador

```mermaid
flowchart TD
    A[AlmacenarDocumentoRequest] --> B[Validacion request/upload]
    B --> C[BuildStorageContext]
    C --> D{Tiene CabinetIndexSeed o CamposIndexacion?}
    D -->|No| E[Context legacy sin provider]
    D -->|Si| F[CabinetIndexResolutionPoint.ResolveAsync]
    F --> G[Validar seed y policy]
    G --> H[Resolver provider unico]
    H --> I[Provider RADICACION BuildAsync]
    I --> J[Validar resolution]
    J --> K[Merge ownership + metadata indexable]
    K --> L[StorageContext enriquecido]
    E --> M[DocumentStorageOrchestrator.ExecuteAsync]
    L --> M
    M --> N[StorageValidationPipeline]
    N --> O[IdentityReservation]
    O --> P[StorageTransactionCoordinator]
    P --> Q[Tabla gabinete + inventario + anexo]
```
