# PROMPT ARQUITECTONICO - TICKET BE

# SCRUMCORE-[ID] - POLITICAS, CONFIGURACION Y RESOLUCION UNICA DE PROVIDER

# (ENTERPRISE FINAL - Single Provider Resolution + Policy Engine + Runtime Validation + Provider Governance)

━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━

## ROL ESPERADO

━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━

Actua como Arquitecto de Software Senior Backend .NET especialista en:

- Clean Architecture
- StorageEngineV2
- Provider Pattern
- Policy Resolution
- Dependency Injection
- Runtime Validation
- Configuracion funcional
- Dynamic Cabinets
- Dynamic Indexes
- Observabilidad Enterprise
- Testing Enterprise
- Documentacion Tecnica

Nota importante:

```text
PRECONDICION OBLIGATORIA:

Antes de implementar este prompt debe estar implementado:

Docs/Architecture/Almacenamiento/Tiket/PROMPT-26.md

Este prompt debe resolver politicas usando el contexto base:

CabinetIndexProviderExecutionContext
  = CommonContext + SpecializedPayload

ProviderKey es solo un hint para PolicyResolver.
PROHIBIDO seleccionar provider directamente desde ProviderKey.
PROHIBIDO redefinir CabinetIndexSeed o crear otro envelope.

Este ticket NO ejecuta providers.

Este ticket NO integra con:
- DocumentStorageOrchestrator
- StorageTransactionCoordinator

Este ticket SOLO resuelve:
- politica
- provider
- validacion de parametros
```

━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━

## CONTEXTO

━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━

Ya existe la base creada en el Prompt 01:

```text
Contracts
Models
Provider Catalog
Provider Resolver base
Error Catalog
Validation Service estructural
```

La arquitectura aprobada para fuente provider es:

```text
N providers registrados
  -> Policy Resolver
  -> 1 politica ganadora
  -> Provider Resolver
  -> 1 provider unico
  -> Validacion parametros
  -> Resultado de resolucion
```

Regla obligatoria:

```text
Una operacion usa exactamente una fuente de indices.

Fuente frontend/request:
  -> usa Command.CamposIndexacion
  -> no ejecuta provider

Fuente provider:
  -> usa exactamente un provider
  -> no mezcla providers

0 fuentes/politicas aplicables -> FAIL
2 fuentes/politicas ganadoras -> FAIL
1 fuente -> OK
```

Regla especifica para provider:

```text
Si WinningRule.SourceKind = provider:
  0 providers -> FAIL
  2 providers ganadores -> FAIL
  1 provider -> OK

Si WinningRule.SourceKind = frontend.request:
  no resolver provider
  no ejecutar BuildAsync
  no exigir ProviderName
```

Regla adicional de request seed:

```text
Si WinningRule.SourceKind = provider:
  el request puede aportar RequestIndexSeed
  la politica debe indicar si se permite usar seed del frontend
  la politica debe indicar ownership por campo
  la politica debe indicar comportamiento ante conflictos criticos

Si WinningRule.SourceKind = frontend.request:
  Command.CamposIndexacion se normaliza directamente
  no aplicar merge de provider
```

━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━

## OBJETIVO

━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━

Implementar:

- resolucion de politicas
- resolucion de provider
- validacion de parametros
- configuracion inicial de politicas
- errores explicitos
- observabilidad
- documentacion

SIN ejecutar todavia:

```text
BuildAsync()
```

de ningun provider.

━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━

## RESTRICCIONES CRITICAS

━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━

PROHIBIDO:

- ejecutar providers
- llamar `BuildAsync()`
- integrar con `DocumentStorageOrchestrator`
- integrar con `StorageTransactionCoordinator`
- persistir
- crear repositories
- crear SQL
- usar DapperCrudEngine
- usar QueryOptions
- llamar APIs externas
- usar `switch(sourceModule)`
- seleccionar multiples providers
- soportar wildcard implicito no documentado

OBLIGATORIO:

- politica unica
- provider unico
- validacion explicita
- errores explicitos
- configuracion inicial por Options/IOptions
- validators por provider
- pruebas
- documentacion

━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━

## FUENTE DE CONFIGURACION

━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━

Primera implementacion:

```text
StorageCabinetIndexPolicyConfiguration se carga desde Options/IOptions.
```

PROHIBIDO en este ticket:

```text
base de datos
repositories
DapperCrudEngine
QueryOptions
```

Decision:

```text
La persistencia de politicas, si se requiere, sera un ticket posterior.
```

━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━

## MATCHING Y WILDCARDS

━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━

Para este ticket:

```text
No soportar wildcard.
No soportar match parcial implicito.
```

Campos obligatorios para match:

```text
CabinetName
SourceModule
OperationType
```

Campo opcional:

```text
IntegrationCode
```

Regla:

```text
IntegrationCode solo participa si viene informado en contexto o politica.
Si se requiere wildcard en el futuro, debe ser un ticket separado y documentado.
```

━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━

## ESTRUCTURA OBLIGATORIA

━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━

### Policy

```text
MiApp.Services\Service\GestorDocumental\AlmacenamientoDocumental\CabinetIndexing\Policy\
```

Crear:

```text
StorageCabinetIndexPolicyResolver.cs
StorageCabinetIndexProviderOptionsValidationService.cs
```

### Resolution

```text
MiApp.Services\Service\GestorDocumental\AlmacenamientoDocumental\CabinetIndexing\Resolution\
```

Crear:

```text
StorageCabinetIndexProviderResolver.cs
```

### Models

```text
MiApp.Models\Models\GestorDocumental\AlmacenamientoDocumental\CabinetIndexing\
```

Crear:

```text
StorageCabinetIndexPolicyRule.cs
StorageCabinetIndexPolicyConfiguration.cs
StorageCabinetIndexPolicyMatchResult.cs
StorageCabinetIndexProviderResolutionResult.cs
```

### Tests

```text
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

## MODELOS OBLIGATORIOS

━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━

### Reutilizacion de modelos existentes

Este ticket crea modelos de politica/resolucion de politica, pero debe reutilizar modelos existentes para datos ya representados en el StorageEngine.

Modelos existentes relevantes:

```text
StorageContext
CampoIndexacionDto
GabineteFieldMetadata
```

Regla:

```text
StorageCabinetIndexPolicyRule y StorageCabinetIndexPolicyConfiguration son nuevos.
No crear DTOs paralelos para campos de indexacion si CampoIndexacionDto es suficiente.
No crear descriptor paralelo de gabinete; la estructura real se obtiene desde IStorageGabineteMetadataProvider.
```

### StorageCabinetIndexPolicyRule

Debe soportar:

```csharp
SourceKind
ProviderName
CabinetName
SourceModule
OperationType
IntegrationCode
Priority
Enabled
Parameters
```

`SourceKind` debe soportar como minimo:

```text
frontend.request
provider
```

Regla:

```text
ProviderName es obligatorio solo cuando SourceKind = provider.
ProviderName debe estar vacio o null cuando SourceKind = frontend.request.
```

### StorageCabinetIndexPolicyConfiguration

Debe soportar:

```csharp
Rules
```

### StorageCabinetIndexPolicyMatchResult

Debe soportar:

```csharp
MatchedRules
WinningRule
IsAmbiguous
Errors
```

### StorageCabinetIndexProviderResolutionResult

Debe soportar:

```csharp
ProviderName
ProviderVersion
ProviderResolved
ValidationResult
Errors
```

━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━

## RESOLUCION DE POLITICAS

━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━

Responsabilidad:

```text
Determinar exactamente una politica ganadora.
```

Entradas:

```text
CabinetName
SourceModule
OperationType
IntegrationCode
```

Salida:

```text
StorageCabinetIndexPolicyMatchResult
```

La seleccion debe ser por reglas declarativas.

La resolucion de politica puede usar datos ya presentes en:

```text
StorageContext.NombreGabinete
StorageContext.Command / SourceModule equivalente
StorageContext.DefaultDbAlias
```

No debe inventar un contexto paralelo si `StorageContext` ya contiene la informacion necesaria.

PROHIBIDO:

```text
switch(sourceModule)
if hardcodeado por gabinete
if hardcodeado por integrationCode
```

━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━

## REGLAS DE MATCH

━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━

Evaluar:

1. `Enabled = true`
2. `CabinetName`
3. `SourceModule`
4. `OperationType`
5. `IntegrationCode` si aplica

Politicas candidatas:

```text
0 -> FAIL
```

Codigo:

```text
CABIDX_POLICY_NOT_FOUND
```

Politicas candidatas:

```text
1 -> OK
```

Politicas candidatas:

```text
>1 -> resolver por Priority
```

━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━

## PRIORIDAD

━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━

Decision:

```text
Mayor Priority gana.
```

Ejemplo:

```text
100 gana a 50
```

Si existen:

```text
2 politicas con misma prioridad ganadora
```

Resultado:

```text
FAIL
```

Codigo:

```text
CABIDX_POLICY_AMBIGUOUS
```

Regla:

```text
No usar orden inverso.
No depender del orden en la lista de configuracion.
```

━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━

## RESOLUCION DE PROVIDER

━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━

Usar:

```text
StorageCabinetIndexProviderCatalog
```

Fuente de verdad:

```text
IEnumerable<IStorageCabinetIndexProvider>
```

PROHIBIDO:

```text
catalogo manual paralelo
```

Reglas:

```text
Provider inexistente -> CABIDX_PROVIDER_NOT_FOUND
Provider duplicado -> CABIDX_PROVIDER_DUPLICATED
Provider unico -> OK
```

━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━

## VALIDACION DE PARAMETROS

━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━

Crear:

```text
StorageCabinetIndexProviderOptionsValidationService
```

Responsabilidad:

```text
Validar Policy.Parameters sin ejecutar provider.
```

Regla de parametros:

```text
Parameters null debe normalizarse a empty object.
La validacion especifica corresponde al validator del provider.
```

Validators:

```text
IEnumerable<IStorageCabinetIndexProviderOptionsValidator>
  -> filtrar por ProviderName
  -> ejecutar validator correspondiente
```

Si no existe validator para el provider:

```text
usar NoOp validator solo si esta permitido por configuracion
o fallar con CABIDX_PARAMETERS_INVALID
```

Decision inicial recomendada:

```text
NoOp validator permitido solo para providers marcados explicitamente como no parametrizados.
```

━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━

## VALIDACION RUNTIME OBLIGATORIA

━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━

Validar:

- Policy null
- Rule null
- ProviderName null
- ProviderName vacio
- ProviderName duplicado
- SourceKind null
- SourceKind invalido
- ProviderName informado cuando SourceKind = frontend.request
- ProviderName faltante cuando SourceKind = provider
- CabinetName vacio
- SourceModule vacio
- OperationType vacio
- Priority invalido
- Parameters null sin normalizar
- Configuration null
- MatchResult inconsistente
- ResolutionResult inconsistente
- Source-of-truth inconsistente

Si falla:

- error controlado
- ErrorCatalog

━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━

## ERROR CATALOG OBLIGATORIO

━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━

Agregar:

```text
CABIDX_POLICY_NOT_FOUND
CABIDX_POLICY_AMBIGUOUS
CABIDX_PROVIDER_NOT_FOUND
CABIDX_PROVIDER_DUPLICATED
CABIDX_PARAMETERS_INVALID
```

Integrar con:

```text
StorageCabinetIndexErrorCatalog
```

del Prompt 01.

━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━

## CONTRATO DE ERRORES COMPATIBLE CON ALMACENAMIENTO

━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━

Los errores de policy/provider resolution deben usar codigos `CABIDX_*`, pero deben mantenerse compatibles con el contrato actual de almacenamiento.

Contrato obligatorio:

```text
AppResponses<T>
AppError
AppMeta
StorageErrorResponseFactory
StorageErrorCatalog / StorageCabinetIndexErrorCatalog compatible
```

PROHIBIDO:

```text
crear respuesta JSON paralela
devolver excepciones crudas al controller
crear DTO de error exclusivo para CabinetIndex que no pueda mapearse a AppError
modificar el contrato publico del endpoint de almacenamiento
```

Mapeo esperado:

```text
CABIDX_POLICY_NOT_FOUND      -> AppError.Code = CABIDX_POLICY_NOT_FOUND
CABIDX_POLICY_AMBIGUOUS      -> AppError.Code = CABIDX_POLICY_AMBIGUOUS
CABIDX_PROVIDER_NOT_FOUND    -> AppError.Code = CABIDX_PROVIDER_NOT_FOUND
CABIDX_PROVIDER_DUPLICATED   -> AppError.Code = CABIDX_PROVIDER_DUPLICATED
CABIDX_PARAMETERS_INVALID    -> AppError.Code = CABIDX_PARAMETERS_INVALID
```

Campo sugerido:

```text
field = cabinetIndexing
```

La traduccion final a `AppResponses<AlmacenarDocumentoResponse>` debe seguir el mismo patron actual del StorageEngine.

━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━

## OBSERVABILIDAD OBLIGATORIA

━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━

Logs Information:

- policy resolved
- provider resolved
- validation passed

Logs Warning:

- multiple candidates
- parameter warnings

Logs Error:

- policy not found
- provider not found
- ambiguity

Campos minimos:

```text
requestId
providerName
providerVersion
cabinetName
sourceModule
operationType
candidatePolicies
winningPriority
durationMs
```

━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━

## DI OBLIGATORIA

━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━

Registrar:

```csharp
StorageCabinetIndexPolicyResolver
StorageCabinetIndexProviderResolver
StorageCabinetIndexProviderOptionsValidationService
```

Validar:

- resolubles
- compilan
- sin dependencias circulares

━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━

## PRUEBAS OBLIGATORIAS

━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━

### Unit Tests

1. Sin politica aplicable -> `CABIDX_POLICY_NOT_FOUND`.
2. Politica unica -> OK.
3. Dos politicas misma prioridad -> `CABIDX_POLICY_AMBIGUOUS`.
4. Politica deshabilitada ignorada.
5. Provider inexistente -> `CABIDX_PROVIDER_NOT_FOUND`.
6. Provider duplicado -> `CABIDX_PROVIDER_DUPLICATED`.
7. Parametros invalidos -> `CABIDX_PARAMETERS_INVALID`.
8. Parametros null se normalizan a empty object.
9. Parametros validos -> OK.
10. Priority mayor resuelve correctamente.
11. Orden de lista no afecta la resolucion.
12. MatchResult consistente.
13. ResolutionResult consistente.
14. ProviderCatalog integrado.
15. Resolver usa catalogo derivado de DI.
16. No ejecuta `BuildAsync()`.
17. No soporta wildcard implicito.
18. Validator se selecciona por ProviderName.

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
03-Diagrama-Resolucion.md
04-Diagrama-Clases.md
05-ADR-PolicyResolution.md
06-Pruebas.md
07-Metadata.md
08-Changelog.md
```

Actualizar:

```text
Docs/Architecture/Almacenamiento/CabinetIndexProviders/Architecture/02-Arquitectura.md
Docs/Architecture/Almacenamiento/CabinetIndexProviders/Architecture/05-Diagramas-Secuencia.md
Docs/Architecture/Almacenamiento/CabinetIndexProviders/Architecture/04-Diagrama-Clases.md
```

━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━

## DIAGRAMAS OBLIGATORIOS

━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━

Mermaid.

### Policy Resolution

```text
Context
  -> PolicyResolver
  -> Winning Policy
```

### Provider Resolution

```text
Winning Policy
  -> ProviderResolver
  -> Provider
  -> Validation
```

### Future Integration

```text
Orchestrator
  -> PolicyResolver
  -> ProviderResolver
  -> Provider
  -> BuildAsync()
```

Nota:

```text
BuildAsync NO se implementa en este ticket.
```

━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━

## CRITERIOS DE ACEPTACION

━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━

- politicas configurables via Options/IOptions
- provider unico
- prioridad soportada
- decision explicita: mayor Priority gana
- ambiguedad detectada
- provider inexistente detectado
- parametros validados
- Parameters null normalizado a empty object
- validators por provider
- catalogo derivado de DI
- sin wildcard implicito
- sin persistencia
- sin repositories
- sin DapperCrudEngine
- sin QueryOptions
- sin integracion con Orchestrator
- sin ejecucion de providers
- tests verdes
- documentacion completa

━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━

## INSTRUCCION FINAL

━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━

Implementar el motor de resolucion de politicas y provider unico para Cabinet Index Providers garantizando seleccion deterministica, validacion de parametros por provider, configuracion inicial por Options/IOptions, catalogo derivado de DI, errores explicitos, observabilidad enterprise y cero cambios funcionales sobre el flujo actual de almacenamiento.
