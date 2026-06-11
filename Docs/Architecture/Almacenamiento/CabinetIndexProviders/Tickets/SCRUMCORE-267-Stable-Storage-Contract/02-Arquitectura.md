# SCRUM-267 - Arquitectura

```mermaid
flowchart TD
    A[Storage Request] --> B[Common Contract]
    A --> C[CabinetIndexSeed opcional]
    B --> D[CabinetIndexCommonContext]
    C --> E[SpecializedPayload]
    D --> F[CabinetIndexProviderExecutionContext]
    E --> F
    F --> G[PolicyResolver]
    G --> H[ProviderResolver]
    H --> I[Provider BuildAsync]
    I --> J[CabinetIndexResolution]
    J --> K[FieldOwnershipPolicy]
    B --> K
    K --> L[EffectiveCamposIndexacion]
    L --> M[StorageValidationPipeline]
    M --> N[Metadata Identity Transaction Physical]
```

La resolucion ocurre antes de metadata, identidad y transaccion. Cuando no llega
`CabinetIndexSeed`, `EffectiveCamposIndexacion` se construye desde
`CamposIndexacion` y el flujo actual continua sin provider.

Los `ProviderKey` permitidos, propiedades de payload y reglas de ownership se
leen desde el catalogo configurable `StorageCabinetIndexProviders:Providers`.
`StorageCabinetIndexPolicyResolver` no debe hardcodear providers concretos.
