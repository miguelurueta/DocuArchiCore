# Clases Provider RADICACION

Este diagrama muestra la arquitectura interna del provider `RADICACION`. El objetivo es separar claramente:

- contrato generico Cabinet Index,
- provider concreto,
- source service RADICACION,
- estrategias de resolucion de expediente,
- repositorios legacy/read-only,
- modelos de resultado que viajan hacia almacenamiento.

```mermaid
classDiagram
    direction LR

    class IStorageCabinetIndexProvider {
        <<interface>>
        +ProviderName string
        +ProviderVersion string
        +SupportedProviderKey string
        +BuildAsync(CabinetIndexProviderExecutionContext) Task~StorageCabinetIndexResolution~
    }

    class RadicacionCabinetIndexProvider {
        -IRadicacionCabinetIndexSourceService _sourceService
        -ILogger~RadicacionCabinetIndexProvider~ _logger
        +ProviderName string
        +ProviderVersion string
        +SupportedProviderKey string
        +BuildAsync(CabinetIndexProviderExecutionContext) Task~StorageCabinetIndexResolution~
        -ValidateContext(context)
        -ValidateSourceResult(result)
        -AddTrdFields(fields,warnings,result,trd)
        -AddInheritedIndexFields(fields,result)
        -AddFrontendDocumentType(fields,trd)
        -BuildResolvedExpediente(result) StorageExpedienteInputModel?
    }

    class IRadicacionCabinetIndexSourceService {
        <<interface>>
        +ResolveAsync(CabinetIndexProviderExecutionContext,string) Task~RadicacionTrdHerenciaResult~
    }

    class RadicacionCabinetIndexSourceService {
        -IRadicacionExpedienteValueRepository _expedienteRepository
        -IRadicacionDocumentoOrigenIndexRepository _documentoOrigenRepository
        -IRadicacionLegacySourceRepository _legacySourceRepository
        -IReadOnlyList~IRadicacionExpedienteResolverStrategy~ _expedienteResolverStrategies
        -ILogger~RadicacionCabinetIndexSourceService~ _logger
        +ResolveAsync(context,defaultDbAlias) Task~RadicacionTrdHerenciaResult~
        -TryGetLegacyPlantillaFieldsAsync(context,radicado,db,warnings) Task~LegacyIndexFields~
        -MergeSourceResults(source,legacy,warnings) RadicacionTrdHerenciaResult
        -BuildLegacyIndexResult(fields) RadicacionTrdHerenciaResult
    }

    class IRadicacionExpedienteResolverStrategy {
        <<interface interno>>
        +Name string
        +Priority int
        +CanResolve(RadicacionExpedienteStrategyContext) bool
        +ResolveAsync(RadicacionExpedienteStrategyContext) Task~RadicacionTrdHerenciaResult?~
    }

    class RadicacionExpedienteResolverStrategyBase {
        <<abstract interno>>
        -IRadicacionExpedienteValueRepository _expedienteRepository
        +ResolveExpedienteAsync(context,idExpediente) Task~RadicacionTrdHerenciaResult~
    }

    class ExplicitExpedienteStrategy {
        +Name explicit_expediente
        +Priority 10
        +CanResolve(context) bool
        +ResolveAsync(context) Task~RadicacionTrdHerenciaResult?~
    }

    class InternalRadicadoPlantillaStrategy {
        -IRadicacionLegacySourceRepository _legacySourceRepository
        +Name internal_radicado_plantilla
        +Priority 20
        +CanResolve(context) bool
        +ResolveAsync(context) Task~RadicacionTrdHerenciaResult?~
    }

    class ProviderSpecificExternalStrategy {
        -IRadicacionLegacySourceRepository _legacySourceRepository
        +Name provider_specific_external
        +Priority 30
        +CanResolve(context) bool
        +ResolveAsync(context) Task~RadicacionTrdHerenciaResult?~
    }

    class WorkflowRelationStrategy {
        -IRadicacionLegacySourceRepository _legacySourceRepository
        +Name workflow_relation
        +Priority 40
        +CanResolve(context) bool
        +ResolveAsync(context) Task~RadicacionTrdHerenciaResult?~
    }

    class DocumentoOrigenGabineteStrategy {
        -IRadicacionDocumentoOrigenIndexRepository _documentoOrigenRepository
        -IRadicacionLegacySourceRepository _legacySourceRepository
        +Name documento_origen_gabinete
        +Priority 50
        +CanResolve(context) bool
        +ResolveAsync(context) Task~RadicacionTrdHerenciaResult?~
    }

    class IRadicacionLegacySourceRepository {
        <<interface>>
        +TryGetPlantillaGabineteIndexFieldsAsync(gabinete,radicado,db) Task~Dictionary~
        +TryResolveExpedienteFromInternalRadicadoAsync(radicado,db) Task~long?~
        +TryResolveExpedienteFromProviderExternalAsync(gabinete,proveedor,radicado,radicadoExterno,matricula,db) Task~long?~
        +TryResolveExpedienteFromWorkflowRelationAsync(idTarea,idRuta,db) Task~long?~
        +TryResolveDocumentoOrigenAsync(idRespuesta,idTarea,db) Task~RadicacionDocumentoOrigenResolution~
    }

    class IRadicacionExpedienteValueRepository {
        <<interface>>
        +TryGetTrdHeredableAsync(idExpediente,gabinete,db) Task~RadicacionTrdHerenciaResult~
    }

    class IRadicacionDocumentoOrigenIndexRepository {
        <<interface>>
        +TryGetTrdHeredableAsync(gabineteOrigen,idImagenOrigen,db) Task~RadicacionTrdHerenciaResult~
    }

    class CabinetIndexProviderExecutionContext {
        +RequestId string
        +SourceModule string
        +DefaultDbAlias string
        +CommonContext CabinetIndexCommonContext
        +SpecializedPayload JsonElement?
        +Policy StorageCabinetIndexProviderPolicy
    }

    class RadicacionTrdHerenciaResult {
        +Status RadicacionCabinetIndexSourceStatus
        +SourceName string
        +IdExpediente long?
        +IdTipoExpediente int?
        +Expediente string
        +IdTipoUnidadDocumental int?
        +IdArea int?
        +IdSerie int?
        +IdSubSerie int?
        +IndexFields Dictionary
        +IndexFieldSources Dictionary
        +Warnings List
    }

    class StorageCabinetIndexResolution {
        +ProviderName string
        +ProviderVersion string
        +CabinetName string
        +SourceModule string
        +Fields List~StorageCabinetIndexField~
        +ResolvedExpediente StorageExpedienteInputModel?
        +SourceTrace string
        +Warnings List
    }

    IStorageCabinetIndexProvider <|.. RadicacionCabinetIndexProvider
    RadicacionCabinetIndexProvider --> IRadicacionCabinetIndexSourceService
    RadicacionCabinetIndexProvider --> CabinetIndexProviderExecutionContext
    RadicacionCabinetIndexProvider --> StorageCabinetIndexResolution
    IRadicacionCabinetIndexSourceService <|.. RadicacionCabinetIndexSourceService
    RadicacionCabinetIndexSourceService --> IRadicacionLegacySourceRepository
    RadicacionCabinetIndexSourceService --> IRadicacionExpedienteValueRepository
    RadicacionCabinetIndexSourceService --> IRadicacionDocumentoOrigenIndexRepository
    RadicacionCabinetIndexSourceService o-- IRadicacionExpedienteResolverStrategy
    IRadicacionExpedienteResolverStrategy <|.. RadicacionExpedienteResolverStrategyBase
    RadicacionExpedienteResolverStrategyBase <|-- ExplicitExpedienteStrategy
    RadicacionExpedienteResolverStrategyBase <|-- InternalRadicadoPlantillaStrategy
    RadicacionExpedienteResolverStrategyBase <|-- ProviderSpecificExternalStrategy
    RadicacionExpedienteResolverStrategyBase <|-- WorkflowRelationStrategy
    RadicacionExpedienteResolverStrategyBase <|-- DocumentoOrigenGabineteStrategy
    InternalRadicadoPlantillaStrategy --> IRadicacionLegacySourceRepository
    ProviderSpecificExternalStrategy --> IRadicacionLegacySourceRepository
    WorkflowRelationStrategy --> IRadicacionLegacySourceRepository
    DocumentoOrigenGabineteStrategy --> IRadicacionLegacySourceRepository
    DocumentoOrigenGabineteStrategy --> IRadicacionDocumentoOrigenIndexRepository
    RadicacionExpedienteResolverStrategyBase --> IRadicacionExpedienteValueRepository
    RadicacionCabinetIndexSourceService --> RadicacionTrdHerenciaResult
```

## Decisiones Arquitectonicas

- `RadicacionCabinetIndexProvider` no consulta tablas directamente; delega lectura RADICACION a `IRadicacionCabinetIndexSourceService`.
- Las estrategias son internas al source service para mantener el punto de extension dentro del boundary del provider.
- Los repositorios RADICACION son read-only y usan el provider MySQL existente del proyecto.
- `ID_TIPODOCUMENTO` y `TIPODOCUMENTO` se agregan desde `Trd`, no desde fuentes legacy.
- El resultado estructurado `ResolvedExpediente` evita que expediente quede solo como campo dinamico del gabinete.
