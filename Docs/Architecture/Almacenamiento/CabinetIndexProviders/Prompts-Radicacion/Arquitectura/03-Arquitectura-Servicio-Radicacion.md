# Arquitectura del servicio RADICACION Cabinet Index Providers

## Vision general

El servicio RADICACION prepara los indices de gabinete antes de invocar el almacenamiento documental existente. La arquitectura separa responsabilidades:

- el servicio RADICACION arma el `StorageContext`;
- los resolvers seleccionan politica y provider;
- el provider RADICACION resuelve fuentes TRD;
- el merge aplica ownership de campos;
- el validation service valida campos efectivos;
- el flujo de almacenamiento existente consume el contexto enriquecido.

## Diagrama de componentes

```mermaid
flowchart LR
    Front[Frontend RADICACION] --> Api[Controller existente]
    Api --> RadSvc[Radicacion Application Service]
    RadSvc --> Seed[RequestIndexSeed Builder]
    RadSvc --> Policy[StorageCabinetIndexPolicyResolver]
    RadSvc --> Resolver[StorageCabinetIndexProviderResolver]
    Resolver --> Provider[RadicacionCabinetIndexProvider]
    Provider --> ExpRepo[IRadicacionExpedienteGabineteIndexRepository]
    Provider --> DocRepo[IRadicacionDocumentoOrigenIndexRepository]
    Provider --> Meta[IStorageGabineteMetadataProvider]
    Provider --> Resolution[StorageCabinetIndexResolution]
    RadSvc --> Merge[CabinetIndexMergeService]
    Seed --> Merge
    Resolution --> Merge
    Merge --> Effective[StorageContext.EffectiveCamposIndexacion]
    Effective --> Validator[ICabinetIndexValidationService]
    Validator --> Storage[Existing Storage Flow]
```

## Capas

| Capa | Responsabilidad | No debe hacer |
| --- | --- | --- |
| Controller existente | Recibir request y delegar. | Resolver indices, consultar repositorios de fuentes. |
| Radicacion Application Service | Construir `StorageContext`, resolver provider, merge, validar e invocar almacenamiento. | Persistir indices o abrir transaccion. |
| Provider | Construir `StorageCabinetIndexResolution` desde fuentes autorizadas. | Ejecutar SQL directo o llamar controller. |
| Repositories | Leer datos de expediente, documento origen, plantilla y metadata. | Aplicar merge o reglas de ownership. |
| Merge service | Consolidar seed + provider por politica de ownership. | Consultar bases de datos. |
| Validation service | Validar campos efectivos contra metadata de gabinete. | Cambiar valores o resolver fuentes. |
| Storage flow existente | Almacenar usando contexto enriquecido. | Resolver provider o recalcular indices. |

## Flujo arquitectonico

```mermaid
flowchart TD
    A[Request RADICACION] --> B[Build StorageContext]
    B --> C[Build RequestIndexSeed]
    C --> D[Resolve Cabinet Index Policy]
    D --> E[Resolve unique Provider]
    E --> F[RadicacionCabinetIndexProvider.BuildAsync]
    F --> G[StorageCabinetIndexResolution]
    G --> H[CabinetIndexMergeService]
    C --> H
    H --> I[EffectiveCamposIndexacion]
    I --> J[ICabinetIndexValidationService]
    J -->|Valid| K[Call existing storage flow]
    J -->|Invalid| L[Fail-fast no storage call]
```

## Decision de ubicacion

La resolucion debe estar en el servicio RADICACION, no en el `StorageTransactionCoordinator`.

Razon:

- RADICACION conoce el contexto funcional de expediente, respuesta, tarea y documento origen.
- El storage engine debe permanecer generico.
- La persistencia no debe depender de resolver fuentes externas.
- La validacion debe ocurrir antes de cualquier operacion irreversible.

## Source of truth

```text
StorageContext.CabinetIndexResolution
StorageContext.EffectiveCamposIndexacion
```

Reglas:

- `StorageContext.CabinetIndexResolution` conserva salida cruda del provider.
- `StorageContext.EffectiveCamposIndexacion` conserva campos finales despues de merge.
- Coordinadores posteriores solo consumen esos datos.
- Nadie ejecuta `BuildAsync` por segunda vez.

## Politica de ownership RADICACION

| Campo | Ownership | Fuente ganadora |
| --- | --- | --- |
| `ID_TIPODOCUMENTO` | `FrontendOwned` | Frontend |
| `TIPODOCUMENTO` | `FrontendOwned` | Frontend |
| `IdTipoDocumento` | `FrontendOwned` | Frontend |
| `NombreTipoDocumento` | `FrontendOwned` | Frontend |
| `ID_AREA` | `ProviderOwnedWhenSourceExists` | Expediente, documento origen, seed fallback |
| `ID_SERIE` | `ProviderOwnedWhenSourceExists` | Expediente, documento origen, seed fallback |
| `ID_SUB_SERIE` | `ProviderOwnedWhenSourceExists` | Expediente, documento origen, seed fallback |
| `NOMBREAREA` | `ProviderOwnedWhenSourceExists` | Expediente, documento origen, seed fallback |
| `NOMBRESERIE` | `ProviderOwnedWhenSourceExists` | Expediente, documento origen, seed fallback |
| `NOMBRESUBSERIE` | `ProviderOwnedWhenSourceExists` | Expediente, documento origen, seed fallback |

## Diagrama de despliegue logico

```mermaid
flowchart TB
    subgraph API[DocuArchi.Api]
        Controller[Controller RADICACION / Almacenamiento existente]
        DI[Program.cs DI]
    end

    subgraph Services[MiApp.Services]
        RadSvc[Radicacion Service]
        Provider[RadicacionCabinetIndexProvider]
        Merge[CabinetIndexMergeService]
        Validation[ICabinetIndexValidationService]
    end

    subgraph Repository[MiApp.Repository]
        ExpRepo[Expediente/Gabinete Repository]
        DocRepo[Documento Origen Repository]
        PlantillaRepo[Plantilla/Gabinete Repository]
        MetadataRepo[Gabinete Metadata Provider]
    end

    subgraph DB[(Base de datos)]
        ExpTables[Tablas expediente]
        GabTables[Tablas gabinete dinamico]
        RelTables[Tablas relacion legacy/modernas]
    end

    Controller --> RadSvc
    DI --> Services
    RadSvc --> Provider
    RadSvc --> Merge
    RadSvc --> Validation
    Provider --> ExpRepo
    Provider --> DocRepo
    Provider --> PlantillaRepo
    Provider --> MetadataRepo
    ExpRepo --> ExpTables
    DocRepo --> GabTables
    PlantillaRepo --> RelTables
    MetadataRepo --> GabTables
```

## Riesgos y mitigaciones

| Riesgo | Mitigacion |
| --- | --- |
| Replicar patrones VB legacy | Repos tipados, sin `DataSet` por ordinal, sin `ByRef`, sin `"YES"`. |
| Sobrescribir tipo documental del frontend | Ownership `FrontendOwned` y pruebas obligatorias. |
| Resolver indices dentro de transaccion | Servicio RADICACION resuelve antes de invocar almacenamiento. |
| SQL dinamico inseguro para gabinete | Validar nombre de gabinete contra metadata autorizada. |
| Falta de datos reales para E2E | `flow:dry`, fixtures controlados y estado `blocked_by_environment`. |

