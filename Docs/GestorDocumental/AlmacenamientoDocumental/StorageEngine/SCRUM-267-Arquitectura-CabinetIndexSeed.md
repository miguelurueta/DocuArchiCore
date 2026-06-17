# SCRUM-267 Arquitectura CabinetIndexSeed

## Resumen

SCRUM-267 extiende el contrato de almacenamiento documental con un envelope
opcional llamado `CabinetIndexSeed`. El objetivo es permitir que cada provider
de indices de gabinete reciba parametros especializados sin crecer el contrato
raiz por cada modulo funcional.

La arquitectura separa:

| Capa | Responsabilidad |
|---|---|
| Contrato raiz | Datos comunes de almacenamiento: gabinete, documentos, inventario, TRD, expediente, workflow, anexo, full text y campos enviados por frontend. |
| `CabinetIndexSeed` | Parametros especializados del provider. |
| `CabinetIndexCommonContext` | Snapshot tipado del contrato comun para providers. |
| `CabinetIndexProviderExecutionContext` | Contexto final: common context + specialized payload + policy. |
| `StorageCabinetIndexProviderPolicyCatalog` | Catalogo configurable de providers permitidos, payload y ownership. |
| `StorageContext.EffectiveCamposIndexacion` | Fuente interna final para validacion y persistencia de indices. |
| `StorageContext.CabinetIndexResolution` | Fuente de auditoria de campos resueltos por provider. |

## Principio central

```text
Contrato raiz = almacenamiento + contexto documental comun
CabinetIndexSeed.Payload = parametros especializados del provider
```

No se agregan propiedades raiz por cada servicio funcional. RADICACION,
WORKFLOW, PQRS u otros providers deben usar `CabinetIndexSeed.Payload` solo
para datos que no existan en el contrato comun.

## Flujo arquitectonico

```mermaid
flowchart TD
    A[AlmacenarDocumentoRequest] --> B[Contrato comun]
    A --> C{CabinetIndexSeed?}
    B --> D[CabinetIndexCommonContext]
    C -->|No| E[EffectiveCamposIndexacion desde CamposIndexacion]
    C -->|Si| F[Seed Envelope Validation]
    F --> G[PolicyResolver]
    G --> H[CabinetIndexProviderExecutionContext]
    H --> I[ProviderResolver]
    I --> J[IStorageCabinetIndexProvider.BuildAsync]
    J --> K[CabinetIndexValidationService]
    K --> L[FieldOwnershipPolicy]
    B --> L
    L --> M[EffectiveCamposIndexacion]
    E --> N[StorageValidationPipeline]
    M --> N
    N --> O[MetadataAnalyzer]
    O --> P[IdentityReservation]
    P --> Q[StorageTransactionCoordinator]
    Q --> R[PhysicalPhaseExecutor]
```

## Catalogo de providers

Los nombres permitidos no deben vivir hardcodeados en el resolver. Se registran
en configuracion:

```text
DocuArchi.Api/appsettings.json
  StorageCabinetIndexProviders:Providers
```

`StorageCabinetIndexPolicyResolver` solo consume el catalogo y resuelve una
policy para el `ProviderKey` recibido.

```mermaid
flowchart LR
    A[CabinetIndexSeed.ProviderKey + Version] --> B[StorageCabinetIndexPolicyResolver]
    B --> C[StorageCabinetIndexProviderPolicyCatalog]
    C --> D[(StorageCabinetIndexProviders:Providers)]
    C --> E[StorageCabinetIndexProviderPolicy]
    E --> F[StorageCabinetIndexProviderResolver]
    F --> G[IEnumerable<IStorageCabinetIndexProvider>]
    G --> H[Provider unico]
```

El catalogo valida que el `ProviderKey` enviado por frontend exista como
configuracion permitida. El provider real debe estar registrado aparte en DI.

## Reglas de integracion

- `CabinetIndexSeed` es opcional y backward-compatible.
- Si `CabinetIndexSeed` no viene, no se resuelve policy, provider ni
  `BuildAsync`.
- Si `CabinetIndexSeed` viene, se valida antes de resolver provider.
- `ProviderKey` es un hint para policy, no selecciona provider directamente.
- El backend valida `ProviderKey` contra el catalogo configurado.
- `BuildAsync` se ejecuta una sola vez por operacion.
- La resolucion ocurre antes de metadata, identidad y transaccion.
- `StorageTransactionCoordinator` no recalcula indices.
- La persistencia debe consumir `StorageContext.EffectiveCamposIndexacion`.
- Ningun provider concreto debe quedar hardcodeado en
  `StorageCabinetIndexPolicyResolver`.

## Secuencia oficial

```mermaid
sequenceDiagram
    participant Front as Frontend
    participant Api as AlmacenamientoDocumentalController
    participant UseCase as AlmacenarDocumentoUseCase
    participant Orch as DocumentStorageOrchestrator
    participant RP as CabinetIndexResolutionPoint
    participant Policy as PolicyResolver
    participant Provider as ProviderResolver/Provider
    participant Validation as StorageValidationPipeline
    participant Tx as StorageTransactionCoordinator

    Front->>Api: POST /almacenamiento
    Api->>UseCase: AlmacenarDocumentoRequest
    UseCase->>UseCase: BuildStorageContext
    UseCase->>RP: ResolveAsync(context)
    alt Sin CabinetIndexSeed
        RP-->>UseCase: EffectiveCamposIndexacion desde request
    else Con CabinetIndexSeed
        RP->>RP: Validate envelope
        RP->>Policy: Resolve policy
        Policy-->>RP: StorageCabinetIndexProviderPolicy
        RP->>Provider: Resolve provider unico
        Provider-->>RP: IStorageCabinetIndexProvider
        RP->>Provider: BuildAsync(context)
        Provider-->>RP: StorageCabinetIndexResolution
        RP->>RP: Validate resolution + ownership merge
        RP-->>UseCase: CabinetIndexResolution + EffectiveCamposIndexacion
    end
    UseCase->>Orch: StorageContext enriquecido
    Orch->>Validation: ValidateAsync(context)
    Orch->>Tx: ExecuteAsync(context)
```

## Compatibilidad con RADICACION

RADICACION puede enviar en contrato comun:

- `Inventario.Radicado`
- `Trd.IdTipoDocumento`
- `Trd.NombreTipoDocumento`
- `Expediente.IdExpediente`
- `Workflow.IdTareaWorkflow`
- `AnexoRespuesta.IdRespuestaRadicado`

RADICACION solo debe usar `CabinetIndexSeed.Payload` para parametros
especializados que no existan en el contrato comun, por ejemplo:

```json
{
  "ModoResolucion": "RespuestaRadicado",
  "IdDocumentoOrigen": 456
}
```

Queda prohibido duplicar en payload campos comunes como `IdRespuestaRadicado`,
`IdTipoDocumento`, `NombreTipoDocumento`, `IdExpediente`, `IdTareaWorkflow` o
`IdRutaWorkflow`.

La integracion concreta de RADICACION quedo formalizada en SCRUM-282. Ver:
`Docs/GestorDocumental/AlmacenamientoDocumental/Core/ProviderRadicacion/SCRUM-282-integracion-provider-radicacion/Integracion-Frontend/README.md`.
