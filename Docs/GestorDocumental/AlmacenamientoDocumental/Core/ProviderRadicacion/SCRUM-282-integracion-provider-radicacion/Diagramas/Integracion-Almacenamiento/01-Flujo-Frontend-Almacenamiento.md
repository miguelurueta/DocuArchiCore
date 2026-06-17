# Flujo Frontend A Almacenamiento

```mermaid
sequenceDiagram
    participant Front as Frontend
    participant Upload as Upload temporal
    participant Api as API almacenamiento
    participant UseCase as AlmacenarDocumentoUseCase
    participant Cabinet as CabinetIndexResolutionPoint
    participant Provider as Provider RADICACION
    participant Storage as Orquestador almacenamiento
    participant Db as MySQL

    Front->>Upload: init
    Upload-->>Front: rutaTemporalId
    Front->>Upload: upload chunk(s)
    Front->>Upload: complete
    Upload-->>Front: archivoTemporalId

    Front->>Api: POST almacenamiento con CabinetIndexSeed RADICACION
    Api->>UseCase: AlmacenarDocumentoRequest
    UseCase->>UseCase: BuildStorageContext
    UseCase->>Cabinet: ResolveAsync(context)
    Cabinet->>Provider: BuildAsync(providerContext)
    Provider->>Db: Consultas RADICACION/expediente/metadata
    Db-->>Provider: Campos heredables
    Provider-->>Cabinet: StorageCabinetIndexResolution
    Cabinet-->>UseCase: StorageEffectiveCamposIndexacion
    UseCase->>Storage: ExecuteAsync(context enriquecido)
    Storage->>Db: Inserta tabla gabinete
    Storage->>Db: Inserta registro_producion_documental
    opt AnexoRespuesta.IdRespuestaRadicado presente
        Storage->>Db: Inserta ra_anexos_respuesta
    end
```
