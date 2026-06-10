# Diagramas de secuencia del servicio RADICACION

## Secuencia principal con expediente

```mermaid
sequenceDiagram
    autonumber
    actor Frontend
    participant Api as Controller existente
    participant RadSvc as Servicio RADICACION
    participant Policy as PolicyResolver
    participant Resolver as ProviderResolver
    participant Provider as RadicacionCabinetIndexProvider
    participant ExpRepo as ExpedienteGabineteRepository
    participant Merge as CabinetIndexMergeService
    participant Validator as CabinetIndexValidationService
    participant Storage as Flujo almacenamiento existente

    Frontend->>Api: Request con seed TRD y tipo documental
    Api->>RadSvc: Procesar radicacion/almacenamiento
    RadSvc->>RadSvc: Construir StorageContext
    RadSvc->>Policy: Resolve(RADICACION, gabinete)
    Policy-->>RadSvc: Policy valida
    RadSvc->>Resolver: Resolve(policy)
    Resolver-->>RadSvc: Provider unico
    RadSvc->>Provider: BuildAsync(context, seed)
    Provider->>ExpRepo: TryGetValoresExpediente(...)
    ExpRepo-->>Provider: TRD expediente
    Provider-->>RadSvc: StorageCabinetIndexResolution
    RadSvc->>Merge: Merge(seed, resolution, ownership)
    Merge-->>RadSvc: EffectiveCamposIndexacion
    RadSvc->>Validator: Validate(effective fields, metadata)
    Validator-->>RadSvc: Valid
    RadSvc->>Storage: Execute(context enriquecido)
    Storage-->>RadSvc: Resultado almacenamiento
    RadSvc-->>Api: Resultado
    Api-->>Frontend: Response
```

## Secuencia sin expediente con documento origen

```mermaid
sequenceDiagram
    autonumber
    participant RadSvc as Servicio RADICACION
    participant Provider as RadicacionCabinetIndexProvider
    participant ExpRepo as ExpedienteGabineteRepository
    participant DocRepo as DocumentoOrigenIndexRepository
    participant Merge as CabinetIndexMergeService
    participant Validator as CabinetIndexValidationService
    participant Storage as Flujo almacenamiento existente

    RadSvc->>Provider: BuildAsync(context, seed)
    Provider->>ExpRepo: TryGetValoresExpediente(...)
    ExpRepo-->>Provider: NotFound
    Provider->>DocRepo: TryGetTrdHeredable(nombreGabineteOrigen, idImagenOrigen)
    DocRepo-->>Provider: TRD documento origen + tipo documental origen
    Provider->>Provider: Ignorar tipo documental origen si difiere
    Provider-->>RadSvc: Resolution con warning opcional
    RadSvc->>Merge: Merge seed + resolution
    Merge-->>RadSvc: EffectiveCamposIndexacion
    RadSvc->>Validator: Validate(effective fields)
    Validator-->>RadSvc: Valid
    RadSvc->>Storage: Execute(context enriquecido)
```

## Secuencia fail-fast por tipo documental faltante

```mermaid
sequenceDiagram
    autonumber
    actor Frontend
    participant Api as Controller existente
    participant RadSvc as Servicio RADICACION
    participant Provider as RadicacionCabinetIndexProvider
    participant Storage as Flujo almacenamiento existente

    Frontend->>Api: Request sin IdTipoDocumento o NombreTipoDocumento
    Api->>RadSvc: Procesar
    RadSvc->>Provider: BuildAsync(context, seed)
    Provider-->>RadSvc: Error CABIDX_PARAMETERS_INVALID
    RadSvc-->>Api: Fail-fast controlado
    Api-->>Frontend: Response validation/business
    Note over RadSvc,Storage: Storage no se invoca
```

## Secuencia E2E con Tools/e2e-agent

```mermaid
sequenceDiagram
    autonumber
    actor Tester
    participant Agent as Tools/e2e-agent
    participant Auth as Auth API
    participant Swagger as Swagger JSON
    participant Upload as Upload temporal
    participant Api as Almacenamiento API
    participant Reports as Reports

    Tester->>Agent: npm run list:apis -- --target almacenamiento
    Agent->>Auth: Login
    Auth-->>Agent: JWT
    Agent->>Swagger: GET swagger.json
    Swagger-->>Agent: OpenAPI paths
    Agent-->>Tester: Endpoints descubiertos
    Tester->>Agent: npm run flow:dry
    Agent-->>Tester: Plan sin mutaciones
    Tester->>Agent: npm run flow:auto -- --allow-mutations
    Agent->>Upload: init/upload/status/complete
    Upload-->>Agent: Archivo temporal completo
    Agent->>Api: POST almacenamiento con fixture
    Api-->>Agent: Resultado
    Agent->>Reports: summary.json + report.html
```

