# PROMPT ARQUITECTONICO - TICKET BE

# SCRUMCORE-[ID] - INTEGRACION DE INDICES DE GABINETE EN DOCUMENTSTORAGEORCHESTRATOR

# (ENTERPRISE FINAL - Pre-Transaction Cabinet Index Resolution + Runtime Validation + Compatibility Rollout)

━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━

## ROL ESPERADO

━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━

Actua como Arquitecto de Software Senior Backend .NET especialista en:

- StorageEngineV2
- DocumentStorageOrchestrator
- StorageTransactionCoordinator
- Cabinet Index Providers
- Dynamic Cabinets
- Dynamic Indexes
- Runtime Validation
- Clean Architecture
- Dependency Injection
- Observabilidad Enterprise
- Testing Enterprise
- Documentacion Tecnica

Nota importante:

```text
PRECONDICION OBLIGATORIA:

Antes de implementar este prompt debe estar implementado:

Docs/Architecture/Almacenamiento/Tiket/PROMPT-26.md

Este prompt integra la resolucion usando:

CabinetIndexSeed
CabinetIndexProviderExecutionContext
StorageContext.CabinetIndexResolution
StorageContext.EffectiveCamposIndexacion
FieldOwnershipPolicy

PROHIBIDO redisenar el contrato de almacenamiento.
PROHIBIDO agregar parametros de providers al contrato raiz.
PROHIBIDO crear otro ProviderExecutionContext equivalente.

Este ticket integra los componentes creados en:

Prompt 26
  -> CabinetIndexSeed
  -> CommonContext + SpecializedPayload
  -> ProviderExecutionContext
  -> EffectiveCamposIndexacion
  -> FieldOwnershipPolicy

Prompt 01
  -> Contratos
  -> Modelos
  -> Provider Catalog
  -> Error Catalog

Prompt 02
  -> Policy Resolution
  -> Provider Resolution

Prompt 03
  -> Providers iniciales
```

NO crea:

```text
persistencia nueva
repositories
SQL
DapperCrudEngine
QueryOptions
APIs externas
```

━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━

## CONTEXTO

━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━

Ya existen:

```text
StorageCabinetIndexProviderCatalog
StorageCabinetIndexPolicyResolver
StorageCabinetIndexProviderResolver
StorageCabinetIndexProviderOptionsValidationService
ICabinetIndexValidationService
RequestPayloadCabinetIndexProvider
WorkflowCabinetIndexProvider
RadicacionCabinetIndexProvider
```

Actualmente el flujo es:

```text
DocumentStorageOrchestrator
  -> StorageValidationPipeline
  -> StorageDocumentMetadataAnalyzer
  -> StorageIdentityReservationCoordinator
  -> StorageTransactionCoordinator
  -> StoragePhysicalPhaseExecutor
```

Ahora se debe integrar:

```text
Cabinet Index Resolution
```

antes de abrir cualquier transaccion.

━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━

## OBJETIVO

━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━

Integrar:

```text
StorageCabinetIndexPolicyResolver
StorageCabinetIndexProviderResolver
IStorageCabinetIndexProvider.BuildAsync()
ICabinetIndexValidationService
```

dentro de:

```text
DocumentStorageOrchestrator.ExecuteAsync()
```

garantizando:

- ejecucion pre-transaccion
- provider unico
- validacion previa
- request seed disponible para providers
- merge con `FieldOwnershipPolicy`
- transporte de resolucion
- rollout compatible
- cero cambios en controller, endpoints y upload temporal

Nota:

```text
Este ticket si agrega una fase nueva al flujo interno cuando CabinetIndexing.Enabled = true.
Por tanto, no debe prometer "cero cambios funcionales" de forma absoluta.
La compatibilidad se garantiza con flag/configuracion.
```

━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━

## ROLLOUT Y COMPATIBILIDAD

━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━

Crear/usar configuracion:

```text
StorageCabinetIndexingOptions.Enabled
```

Reglas:

```text
Enabled = false
  -> NO ejecutar Cabinet Index Resolution
  -> flujo actual continua como hoy
  -> no exigir politicas

Enabled = true
  -> ejecutar fase gobernada de indices
  -> resolver fuente de indices
  -> si fuente = frontend/request, usar Command.CamposIndexacion
  -> si fuente = provider, construir RequestIndexSeed y ejecutar politica/provider/resolution obligatoria
  -> si fuente = provider, aplicar merge con FieldOwnershipPolicy antes de normalizar
  -> siempre producir StorageContext.EffectiveCamposIndexacion
```

Valor recomendado inicial:

```text
Enabled = false
```

Objetivo:

```text
Evitar romper escenarios existentes que aun no tienen politicas configuradas.
```

━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━

## RESTRICCIONES CRITICAS

━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━

PROHIBIDO:

- modificar controller
- modificar endpoints
- modificar upload temporal
- abrir transaccion durante resolucion
- ejecutar mas de un provider
- ejecutar `BuildAsync()` dos veces
- persistir RequestIndexSeed como si fuera indice final
- permitir conflicto critico sin politica explicita
- reintentos automaticos
- persistir durante resolucion
- llamar APIs externas
- usar repositories nuevos
- fallar por falta de politica cuando `Enabled = false`

OBLIGATORIO:

- provider unico
- validacion previa
- merge seed/provider antes de `EffectiveCamposIndexacion`
- politica de conflicto para identificadores criticos
- fail-fast cuando `Enabled = true`
- observabilidad
- pruebas
- documentacion
- compatibilidad con flujo actual cuando `Enabled = false`

━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━

## ESTRUCTURA AFECTADA

━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━

### Services

```text
MiApp.Services\Service\GestorDocumental\AlmacenamientoDocumental\
```

Modificar:

```text
DocumentStorageOrchestrator.cs
```

### Models

Modificar:

```text
StorageContext.cs
```

o modelo equivalente.

Agregar opciones:

```text
StorageCabinetIndexingOptions
```

### Tests

```text
tests\TramiteDiasVencimiento.Tests\StorageEngine\
tests\TramiteDiasVencimiento.Tests\CabinetIndexProviders\
```

### Docs

Base:

```text
Docs/Architecture/Almacenamiento/CabinetIndexProviders/
```

Ticket:

```text
Docs/Architecture/Almacenamiento/CabinetIndexProviders/Tickets/SCRUMCORE-[ID]/
```

━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━

## FLUJO OFICIAL

━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━

Nuevo flujo cuando `Enabled = true`:

```text
StorageValidationPipeline / validacion base
  -> Resolver fuente de indices
      -> Frontend/request: Command.CamposIndexacion
      -> Provider: StorageCabinetIndexPolicyResolver
                   StorageCabinetIndexProviderResolver
                   Provider.BuildAsync()
  -> Normalizar indices efectivos
      -> StorageContext.EffectiveCamposIndexacion
  -> ICabinetIndexValidationService sobre campos efectivos
  -> StorageDocumentMetadataAnalyzer
  -> StorageIdentityReservationCoordinator
  -> StorageTransactionCoordinator
  -> StoragePhysicalPhaseExecutor
```

Flujo cuando `Enabled = false`:

```text
StorageValidationPipeline
  -> Command.CamposIndexacion como fuente actual
  -> StorageContext.EffectiveCamposIndexacion si aplica normalizacion existente
  -> StorageDocumentMetadataAnalyzer
  -> StorageIdentityReservationCoordinator
  -> StorageTransactionCoordinator
  -> StoragePhysicalPhaseExecutor
```

Regla:

```text
Enabled = true no significa siempre ejecutar provider.
Enabled = true significa que existe una fase gobernada para resolver fuente de indices.

Si la politica/fuente indica frontend/request, se usa Command.CamposIndexacion.
Si la politica/fuente indica provider, se ejecuta exactamente un provider.
```

━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━

## REGLA GLOBAL CRITICA

━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━

La construccion de indices ocurre:

```text
ANTES del begin transaction
FUERA de StorageTransactionCoordinator
```

La persistencia ocurre:

```text
DENTRO de StorageTransactionCoordinator
```

utilizando:

```text
StorageContext.EffectiveCamposIndexacion
```

como fuente de verdad.

`StorageContext.CabinetIndexResolution` queda como trazabilidad tecnica del provider cuando la fuente sea provider.

━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━

## STORAGE CONTEXT

━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━

Agregar explicitamente:

```csharp
public StorageCabinetIndexResolution? CabinetIndexResolution { get; set; }
```

Reutilizar propiedades existentes:

```text
StorageContext.EffectiveCamposIndexacion
StorageContext.GabineteFieldsMetadata
```

Regla:

```text
CabinetIndexResolution es la salida estandar del provider.
EffectiveCamposIndexacion sigue siendo el contrato efectivo que ya consume StorageTransactionCoordinator.
GabineteFieldsMetadata sigue siendo la estructura real del gabinete.
```

La integracion debe mapear:

```text
StorageCabinetIndexResolution.Fields
  -> CampoIndexacionDto
  -> StorageContext.EffectiveCamposIndexacion
```

siempre que `CampoIndexacionDto` cubra el contrato requerido.

PROHIBIDO:

```text
crear una segunda lista efectiva incompatible con EffectiveCamposIndexacion
duplicar DTOs existentes sin necesidad
ignorar GabineteFieldsMetadata si ya fue cargado por StorageValidationPipeline
```

Regla:

```text
StorageTransactionCoordinator NO reconstruye indices.

SOLO consume:
StorageContext.CabinetIndexResolution como trazabilidad
y StorageContext.EffectiveCamposIndexacion como campos efectivos si ese es el contrato vigente
```

━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━

## SOURCE OF TRUTH

━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━

Fuente efectiva unica para validacion, metadata, XML, inventario, workflow log e insercion dinamica:

```text
StorageContext.EffectiveCamposIndexacion
```

Fuente tecnica adicional solo cuando la fuente sea provider:

```text
StorageContext.CabinetIndexResolution
```

Regla:

```text
Frontend/request:
  Command.CamposIndexacion
    -> EffectiveCamposIndexacion

Provider:
  CabinetIndexResolution.Fields
    -> CampoIndexacionDto
    -> EffectiveCamposIndexacion
```

PROHIBIDO:

```text
recalcular indices
resolver provider nuevamente
ejecutar BuildAsync nuevamente
crear una segunda fuente efectiva de campos
hacer que MetadataAnalyzer dependa directamente de CabinetIndexResolution
```

━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━

## RESOLUCION DE PROVIDER

━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━

Usar:

```text
StorageCabinetIndexPolicyResolver
StorageCabinetIndexProviderResolver
```

ya implementados.

Reutilizar:

```text
CABIDX_POLICY_NOT_FOUND
CABIDX_POLICY_AMBIGUOUS
CABIDX_PROVIDER_NOT_FOUND
CABIDX_PROVIDER_DUPLICATED
CABIDX_PARAMETERS_INVALID
```

PROHIBIDO:

```text
crear codigos nuevos equivalentes.
```

━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━

## CONTRATO DE ERRORES COMPATIBLE CON ALMACENAMIENTO

━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━

La integracion en `DocumentStorageOrchestrator` debe propagar errores `CABIDX_*` usando el contrato actual de almacenamiento.

Regla obligatoria:

```text
No cambiar el shape de respuesta del endpoint.
No crear un mecanismo paralelo de errores para CabinetIndex.
```

Flujo esperado:

```text
CabinetIndex Resolution falla
  -> error controlado CABIDX_*
  -> AlmacenarDocumentoUseCase captura
  -> StorageErrorResponseFactory construye AppResponses<AlmacenarDocumentoResponse>
  -> Controller usa ToErrorActionResult existente
```

Contrato que debe preservarse:

```text
AppResponses<AlmacenarDocumentoResponse>
AppError
AppMeta
StorageErrorResponseFactory
ToErrorActionResult
```

PROHIBIDO:

```text
devolver excepciones crudas
devolver status/JSON ad hoc desde Orchestrator
modificar Controller para casos CABIDX_*
crear responses paralelos
```

Campo sugerido para errores:

```text
field = cabinetIndexing
```

Pruebas obligatorias adicionales:

```text
CABIDX_POLICY_NOT_FOUND se traduce a AppResponses actual.
CABIDX_POLICY_AMBIGUOUS se traduce a AppResponses actual.
CABIDX_PROVIDER_NOT_FOUND se traduce a AppResponses actual.
CABIDX_PARAMETERS_INVALID se traduce a AppResponses actual.
ValidationResult invalido se traduce a AppResponses actual.
Controller no requiere ramas especiales para CABIDX_*.
```

━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━

## BUILDASYNC

━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━

Reglas obligatorias:

```text
BuildAsync()
```

se ejecuta:

- exactamente una vez
- por operacion
- antes de MetadataAnalyzer
- solo cuando `Enabled = true`

PROHIBIDO:

- dos ejecuciones
- ejecucion concurrente
- reintentos automaticos
- multiples providers

━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━

## VALIDACION DE RESOLUTION

━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━

Ejecutar:

```text
ICabinetIndexValidationService
```

despues de:

```text
BuildAsync()
```

El servicio debe reutilizar la metadata actual del gabinete:

```text
StorageContext.GabineteFieldsMetadata
IStorageGabineteMetadataProvider.GetFieldsAsync(...)
GabineteFieldMetadata
```

Regla:

```text
Si StorageContext.GabineteFieldsMetadata ya fue cargado por GabineteRequiredFieldsValidator,
usar esa metadata.

Si no esta cargado y CabinetIndexing.Enabled = true,
consultar IStorageGabineteMetadataProvider antes de validar la resolution.
```

PROHIBIDO:

```text
crear otro descriptor paralelo de gabinete
validar contra una lista hardcodeada de columnas
confiar solo en FieldMappings si existe GabineteFieldMetadata disponible
```

Si:

```text
ValidationResult.IsValid = false
```

Resultado:

```text
FAIL
NO MetadataAnalyzer
NO IdentityReservation
NO TransactionCoordinator
```

Si:

```text
ValidationResult.IsValid = true
```

Resultado:

```text
continua flujo
```

Campos vacios:

```text
Resolution.Fields vacio es invalido cuando la policy/provider requiere indices.

Si existe un caso sin indices, debe estar explicitamente permitido por policy.
```

━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━

## METADATA ANALYZER

━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━

Regla:

```text
StorageDocumentMetadataAnalyzer se ejecuta despues de resolver y normalizar los indices efectivos.
```

Pero:

```text
No debe modificarse MetadataAnalyzer para depender de CabinetIndexResolution salvo necesidad explicita y documentada.
```

Prueba requerida:

```text
MetadataAnalyzer mantiene su responsabilidad actual de analizar metadata fisica del documento.
```

━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━

## TRANSACTION COORDINATOR

━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━

Regla:

```text
StorageTransactionCoordinator no construye indices.
Solo consume campos ya resueltos y validados.
```

Contrato vigente a respetar:

```text
StorageContext.EffectiveCamposIndexacion
BuildCamposDinamicosGabinete(context)
GabineteInsertModel.CamposDinamicos
```

Regla de compatibilidad:

```text
Si el flujo actual inserta campos dinamicos desde EffectiveCamposIndexacion,
la integracion de CabinetIndexProviders debe alimentar EffectiveCamposIndexacion
en lugar de crear un camino paralelo de insercion.
```

Alcance permitido:

```text
No crear tablas nuevas.
No crear repositories nuevos.
No crear mecanismo de persistencia paralelo.

Se permite adaptar el consumo del insert existente de gabinete si ya existe punto de insercion de indices.
```

━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━

## MANEJO DE WARNINGS

━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━

Si Resolution contiene:

```text
Warnings
```

Resultado:

- log Warning
- observabilidad
- continuar

NO bloquear.

━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━

## RUNTIME VALIDATION OBLIGATORIA

━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━

Validar:

- Policy null
- Provider null
- Resolution null
- Resolution.Fields null
- Resolution.Fields vacio no permitido por policy
- ProviderName vacio
- ProviderVersion vacio
- ValidationResult null
- ValidationResult inconsistente
- Warnings inconsistentes
- CabinetName vacio
- SourceModule vacio
- StorageContext null
- StorageContext inconsistente
- BuildAsync devuelve null
- Source-of-truth inconsistente

Si falla:

- Error Catalog
- fail-fast
- error controlado

━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━

## OBSERVABILIDAD OBLIGATORIA

━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━

Logs Information:

- cabinet indexing disabled
- policy resolved
- provider resolved
- build executed
- validation passed

Logs Warning:

- warnings generated
- optional fields missing

Logs Error:

- policy fail
- provider fail
- validation fail

Campos minimos:

```text
requestId
providerName
providerVersion
cabinetName
sourceModule
fieldsResolved
warningsCount
durationMs
enabled
```

━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━

## PRUEBAS OBLIGATORIAS

━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━

### Compatibility

1. `Enabled = false` no ejecuta resolucion.
2. `Enabled = false` no exige politica.
3. `Enabled = false` conserva flujo actual.

### Orchestrator

4. Ejecuta resolucion despues de ValidationPipeline cuando `Enabled = true`.
5. Ejecuta resolucion antes de MetadataAnalyzer.
6. Ejecuta `BuildAsync` una sola vez.
7. Ejecuta ValidationService despues de BuildAsync.

### Fail Fast

8. `CABIDX_POLICY_NOT_FOUND` detiene flujo cuando `Enabled = true`.
9. `CABIDX_POLICY_AMBIGUOUS` detiene flujo.
10. `CABIDX_PROVIDER_NOT_FOUND` detiene flujo.
11. `CABIDX_PROVIDER_DUPLICATED` detiene flujo.
12. `CABIDX_PARAMETERS_INVALID` detiene flujo.
13. ValidationResult invalido detiene flujo.

### Success

14. TransactionCoordinator recibe Resolution.
15. StorageContext transporta Resolution.
16. MetadataAnalyzer se ejecuta despues de Resolution.
17. MetadataAnalyzer no depende de Resolution sin necesidad explicita.
18. Resolution se mapea a EffectiveCamposIndexacion usando CampoIndexacionDto.
19. CabinetIndexValidationService reutiliza GabineteFieldsMetadata o IStorageGabineteMetadataProvider.

### Regression

20. Controller no cambia.
21. Endpoint no cambia.
22. Upload temporal no cambia.
23. Flujo existente sigue funcionando con `Enabled = false`.

### Warnings

24. Warning no bloquea.
25. Warning queda registrado.

━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━

## DOCUMENTACION TECNICA OBLIGATORIA

━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━

Crear documentacion del ticket:

```text
Docs/Architecture/Almacenamiento/CabinetIndexProviders/Tickets/SCRUMCORE-[ID]/
```

Crear:

```text
01-Arquitectura.md
02-Diagrama-Secuencia.md
03-Diagrama-Punto-Resolucion.md
04-Diagrama-Clases.md
05-ADR-Integration.md
06-Pruebas.md
07-Metadata.md
08-Changelog.md
```

Actualizar:

```text
Docs/Architecture/Almacenamiento/CabinetIndexProviders/Architecture/02-Arquitectura.md
Docs/Architecture/Almacenamiento/CabinetIndexProviders/Architecture/04-Diagrama-Clases.md
Docs/Architecture/Almacenamiento/CabinetIndexProviders/Architecture/05-Diagramas-Secuencia.md
```

━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━

## DIAGRAMAS OBLIGATORIOS

━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━

Mermaid.

### Cabinet Index Resolution

```text
ValidationPipeline
  -> ResolveIndexSource
  -> Frontend/request: Command.CamposIndexacion
  -> Provider: PolicyResolver -> ProviderResolver -> Provider.BuildAsync()
  -> EffectiveCamposIndexacion
  -> ValidationService
```

### Storage Flow Enabled

```text
Orchestrator
  -> ResolveIndexSource
  -> EffectiveCamposIndexacion
  -> MetadataAnalyzer
  -> IdentityReservation
  -> TransactionCoordinator
```

### Storage Flow Disabled

```text
Orchestrator
  -> MetadataAnalyzer
  -> IdentityReservation
  -> TransactionCoordinator
```

━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━

## CRITERIOS DE ACEPTACION

━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━

- resolucion integrada
- feature/config `StorageCabinetIndexingOptions.Enabled`
- `Enabled = false` conserva compatibilidad
- `Enabled = true` resuelve fuente de indices de forma gobernada
- frontend/request sigue soportado con `Command.CamposIndexacion`
- cuando fuente = provider, exige politica/provider/resolution
- provider unico cuando fuente = provider
- `BuildAsync` una vez cuando fuente = provider
- Resolution transportada en StorageContext cuando fuente = provider
- `EffectiveCamposIndexacion` poblado como contrato efectivo comun
- MetadataAnalyzer ejecuta despues de tener campos efectivos
- validacion previa
- fail-fast
- warnings soportados
- persistencia sigue en TransactionCoordinator
- no tablas nuevas
- no repositories nuevos
- controller intacto
- endpoints intactos
- upload temporal intacto
- tests verdes
- documentacion completa

━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━

## INSTRUCCION FINAL

━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━

Integrar la fase gobernada de indices dentro de `DocumentStorageOrchestrator`, resolviendo si la fuente es frontend/request o provider, normalizando siempre a `StorageContext.EffectiveCamposIndexacion`, ejecutando validacion y `StorageDocumentMetadataAnalyzer` antes de cualquier transaccion, almacenando `StorageContext.CabinetIndexResolution` solo como trazabilidad cuando la fuente sea provider y garantizando compatibilidad total del flujo actual cuando `Enabled = false`.
