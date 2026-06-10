# Estado del servicio RADICACION Cabinet Index Providers

## Estado funcional del flujo

```mermaid
stateDiagram-v2
    [*] --> RequestReceived
    RequestReceived --> ContextBuilt: build StorageContext
    ContextBuilt --> SeedBuilt: build RequestIndexSeed
    SeedBuilt --> PolicyResolved: policy ok
    SeedBuilt --> Failed: seed invalido
    PolicyResolved --> ProviderResolved: provider unico
    PolicyResolved --> Failed: policy not found/ambiguous
    ProviderResolved --> ProviderBuilt: BuildAsync ok
    ProviderResolved --> Failed: provider not found/duplicated
    ProviderBuilt --> MergeCompleted: merge ok
    ProviderBuilt --> Failed: resolution invalida
    MergeCompleted --> Validated: effective fields validos
    MergeCompleted --> Failed: conflicto merge
    Validated --> StorageInvoked: call existing storage flow
    Validated --> Failed: validation invalid
    StorageInvoked --> Completed: storage result ok
    StorageInvoked --> Failed: storage business/error
    Failed --> [*]
    Completed --> [*]
```

## Estado de seleccion de fuente TRD

```mermaid
stateDiagram-v2
    [*] --> CheckExpediente
    CheckExpediente --> UseExpediente: expediente encontrado
    CheckExpediente --> CheckDocumentoOrigen: expediente no encontrado
    CheckDocumentoOrigen --> UseDocumentoOrigen: documento origen encontrado
    CheckDocumentoOrigen --> UseSeedFallback: documento origen no encontrado
    UseExpediente --> ProtectDocumentType
    UseDocumentoOrigen --> ProtectDocumentType
    UseSeedFallback --> ProtectDocumentType
    ProtectDocumentType --> ResolutionReady
    ResolutionReady --> [*]
```

## Estado de warnings

```mermaid
stateDiagram-v2
    [*] --> NoWarnings
    NoWarnings --> WarningAdded: expediente opcional no encontrado
    NoWarnings --> WarningAdded: documento origen opcional no encontrado
    NoWarnings --> WarningAdded: tipo documental origen ignorado
    WarningAdded --> ContinueFlow: warning no bloqueante
    ContinueFlow --> Validated
    Validated --> [*]
```

## Estados y acciones

| Estado | Accion | Salida |
| --- | --- | --- |
| `RequestReceived` | Recibir comando del servicio RADICACION. | Request validable. |
| `ContextBuilt` | Crear `StorageContext`. | Context con requestId, gabinete, source module. |
| `SeedBuilt` | Construir `RequestIndexSeed`. | TRD seed y campos frontend normalizados. |
| `PolicyResolved` | Resolver politica. | Policy unica o fail-fast. |
| `ProviderResolved` | Resolver provider. | Provider unico o fail-fast. |
| `ProviderBuilt` | Ejecutar `BuildAsync`. | `StorageCabinetIndexResolution`. |
| `MergeCompleted` | Aplicar ownership. | `EffectiveCamposIndexacion`. |
| `Validated` | Validar campos efectivos. | Valid o invalid. |
| `StorageInvoked` | Llamar almacenamiento existente. | Resultado storage. |
| `Failed` | Cortar flujo. | Error controlado. |
| `Completed` | Finalizar. | Response exitoso. |

## Transiciones prohibidas

```mermaid
flowchart TD
    A[ProviderBuilt] -. prohibido .-> B[StorageTransactionCoordinator resuelve provider]
    C[StorageInvoked] -. prohibido .-> D[Recalcular indices]
    E[UseDocumentoOrigen] -. prohibido .-> F[Sobrescribir tipo documental frontend]
    G[Failed] -. prohibido .-> H[Continuar almacenamiento]
```

## Politica de errores

| Error | Estado destino | Regla |
| --- | --- | --- |
| Policy inexistente | `Failed` | `CABIDX_POLICY_NOT_FOUND`. |
| Policy ambigua | `Failed` | `CABIDX_POLICY_AMBIGUOUS`. |
| Provider inexistente | `Failed` | `CABIDX_PROVIDER_NOT_FOUND`. |
| Provider duplicado | `Failed` | `CABIDX_PROVIDER_DUPLICATED`. |
| Parametros invalidos | `Failed` | `CABIDX_PARAMETERS_INVALID`. |
| Tipo documental frontend faltante | `Failed` | No invocar almacenamiento. |
| Campo obligatorio final vacio | `Failed` | Validation fail. |
| Warning opcional | Continuar | Log warning y diagnostics. |

