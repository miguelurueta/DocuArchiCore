# PROMPT ARQUITECTONICO - TICKET BE

# SCRUMCORE-[ID] - CONTRATOS, MODELOS Y RESOLUCION BASE DE CABINET INDEX PROVIDERS

# (ENTERPRISE FINAL - StorageEngine + Cabinet Index Providers + Runtime Validation + Provider Catalog + Clean Architecture)

━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━

## ROL ESPERADO

━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━

Actua como Arquitecto de Software Senior Backend .NET especialista en:

- Clean Architecture
- StorageEngineV2
- Controller -> UseCase -> Orchestrator -> Repository
- Dependency Injection
- Provider Pattern
- Dynamic Cabinets
- Dynamic Indexes
- Runtime Validation
- SOLID
- Observabilidad Enterprise
- Testing Enterprise
- Documentacion Tecnica

Nota importante:

```text
PRECONDICION OBLIGATORIA:

Antes de implementar este prompt debe estar implementado:

Docs/Architecture/Almacenamiento/Tiket/PROMPT-26.md

PROMPT-26 define:
- CabinetIndexSeed como extension opcional del contrato de almacenamiento.
- CabinetIndexProviderExecutionContext = CommonContext + SpecializedPayload.
- StorageContext.EffectiveCamposIndexacion como fuente final interna.
- FieldOwnershipPolicy.
- Version Policy semver.

Este prompt NO debe redefinir CabinetIndexSeed.
Este prompt NO debe crear otro ProviderExecutionContext equivalente.
Este prompt debe reutilizar o extender los modelos base ya creados por PROMPT-26.

DapperCrudEngine y QueryOptions solo aplican cuando exista persistencia.
Este ticket NO debe crear consultas, repositories ni acceso a base de datos.
```

━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━

## CONTEXTO

━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━

El flujo actual de almacenamiento ya existe y NO debe modificarse:

```text
AlmacenamientoDocumentalController
  -> AlmacenarDocumentoUseCase
  -> DocumentStorageOrchestrator
  -> StorageValidationPipeline
  -> StorageDocumentMetadataAnalyzer
  -> StorageIdentityReservationCoordinator
  -> StorageTransactionCoordinator
  -> StoragePhysicalPhaseExecutor
```

Actualmente los indices documentales pueden provenir de multiples origenes:

```text
Request API
Radicacion
Workflow
Integraciones
Staging
Importaciones
Fuentes futuras
```

Se aprobo la arquitectura:

```text
N providers disponibles
  -> 1 provider seleccionado por operacion
  -> construccion de indices
  -> salida estandar
  -> validacion posterior
  -> persistencia posterior
```

Regla obligatoria:

```text
Una operacion usa un unico provider.
No se mezclan indices de multiples providers.
```

Este prompt corresponde solo a la base arquitectonica:

```text
contratos
modelos
catalogo de providers
runtime validation estructural
error catalog
DI
observabilidad base
documentacion
```

No corresponde aun a:

```text
resolucion real de politicas/configuracion
providers concretos
integracion con DocumentStorageOrchestrator
persistencia en StorageTransactionCoordinator
API externa
```

Decision arquitectonica vigente:

```text
El sistema tendra dos fuentes validas de indices:

1. Frontend/request actual:
   Command.CamposIndexacion

2. Provider seleccionado:
   StorageCabinetIndexResolution.Fields

Ambas fuentes deben converger en el mismo contrato interno:

StorageContext.EffectiveCamposIndexacion
  -> IReadOnlyList<CampoIndexacionDto>
```

Decision adicional aprobada:

```text
Cuando la fuente final sea provider, el frontend puede enviar todos los campos como valores semilla.
El provider recibe esos valores como insumo para resolver, completar o normalizar indices.
La fuente ganadora se decide por FieldOwnershipPolicy por campo.
Los conflictos criticos entre request seed y provider deben resolverse por politica explicita.
El resultado final vuelve siempre a StorageContext.EffectiveCamposIndexacion.
```

Este prompt crea los contratos de provider, pero debe dejar preparado el modelo para que la integracion posterior pueda mapear `StorageCabinetIndexResolution` hacia `CampoIndexacionDto` sin crear una ruta paralela.

━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━

## OBJETIVO

━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━

Implementar la base arquitectonica completa para:

```text
Cabinet Index Providers
```

Creando:

- contratos
- modelos
- catalogo de providers disponibles
- resolver base de providers registrados
- modelos para request seed y politica de conflicto
- contrato para merge con `FieldOwnershipPolicy`
- validadores estructurales
- catalogo de errores
- observabilidad
- documentacion

SIN integrar todavia con:

```text
DocumentStorageOrchestrator
StorageTransactionCoordinator
```

y SIN cambiar comportamiento actual del StorageEngine.

━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━

## RESTRICCIONES CRITICAS

━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━

PROHIBIDO:

- modificar `AlmacenamientoDocumentalController`
- modificar `DocumentStorageOrchestrator`
- modificar `StorageTransactionCoordinator`
- insertar en gabinetes
- ejecutar persistencia
- crear repository
- crear SQL
- usar DapperCrudEngine en este ticket
- usar QueryOptions en este ticket
- llamar APIs externas
- implementar providers concretos de negocio
- ejecutar mas de un provider por operacion
- implementar resolucion real de politicas desde BD/configuracion final

OBLIGATORIO:

- contratos reutilizables
- salida estandar
- runtime validation estructural
- provider catalog construido desde DI/providers registrados
- provider uniqueness
- error catalog
- observabilidad base
- pruebas
- documentacion

━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━

## ESTRUCTURA OBLIGATORIA

━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━

### Contracts

```text
MiApp.Services\Service\GestorDocumental\AlmacenamientoDocumental\CabinetIndexing\Contracts\
```

Crear:

```text
IStorageCabinetIndexProvider.cs
IStorageCabinetIndexProviderResolver.cs
IStorageCabinetIndexPolicyResolver.cs
IStorageCabinetIndexProviderOptionsValidator.cs
ICabinetIndexValidationService.cs
```

### Services

```text
MiApp.Services\Service\GestorDocumental\AlmacenamientoDocumental\CabinetIndexing\
```

Crear:

```text
StorageCabinetIndexProviderResolver.cs
StorageCabinetIndexPolicyResolver.cs
CabinetIndexValidationService.cs
StorageCabinetIndexProviderCatalog.cs
StorageCabinetIndexErrorCatalog.cs
```

Alcance de `StorageCabinetIndexPolicyResolver` en este ticket:

```text
Solo contrato/base/no-op/fake controlado para pruebas.
La resolucion real de politicas y configuracion corresponde al Prompt 02.
```

Alcance de `CabinetIndexValidationService` en este ticket:

```text
Solo validacion estructural de resolution/fields/warnings/errors.
La validacion contra descriptor real del gabinete corresponde a un ticket posterior.
```

### Models

```text
MiApp.Models\Models\GestorDocumental\AlmacenamientoDocumental\CabinetIndexing\
```

Crear:

```text
StorageCabinetIndexProviderPolicy.cs
StorageCabinetIndexProviderContext.cs
StorageCabinetIndexResolution.cs
StorageCabinetIndexField.cs
StorageCabinetIndexWarning.cs
StorageCabinetIndexValidationResult.cs
StorageCabinetIndexProviderError.cs
StorageCabinetIndexProviderDescriptor.cs
StorageCabinetIndexErrorDescriptor.cs
```

### Tests

```text
tests\TramiteDiasVencimiento.Tests\CabinetIndexProviders\
```

### Docs

Base documental existente:

```text
Docs/Architecture/Almacenamiento/CabinetIndexProviders/
```

Documentacion especifica del ticket:

```text
Docs/Architecture/Almacenamiento/CabinetIndexProviders/Tickets/SCRUMCORE-[ID]/
```

Regla:

```text
No duplicar ni reemplazar los documentos base.
Crear documentacion del ticket y actualizar los documentos base cuando aplique.
```

━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━

## CONTRATOS OBLIGATORIOS

━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━

### IStorageCabinetIndexProvider

```csharp
public interface IStorageCabinetIndexProvider
{
    string ProviderName { get; }

    string ProviderVersion { get; }

    Task<StorageCabinetIndexResolution> BuildAsync(
        StorageCabinetIndexProviderContext context,
        CancellationToken cancellationToken = default);
}
```

### IStorageCabinetIndexProviderResolver

```csharp
public interface IStorageCabinetIndexProviderResolver
{
    Task<IStorageCabinetIndexProvider> ResolveAsync(
        StorageCabinetIndexProviderPolicy policy,
        CancellationToken cancellationToken = default);
}
```

### IStorageCabinetIndexPolicyResolver

```csharp
public interface IStorageCabinetIndexPolicyResolver
{
    Task<StorageCabinetIndexProviderPolicy> ResolvePolicyAsync(
        StorageCabinetIndexProviderContext context,
        CancellationToken cancellationToken = default);
}
```

Nota:

```text
En este ticket se crea el contrato y una implementacion base controlada.
La resolucion real de politicas corresponde al Prompt 02.
```

### IStorageCabinetIndexProviderOptionsValidator

```csharp
public interface IStorageCabinetIndexProviderOptionsValidator
{
    string ProviderName { get; }

    Task<StorageCabinetIndexValidationResult> ValidateAsync(
        StorageCabinetIndexProviderPolicy policy,
        CancellationToken cancellationToken = default);
}
```

### ICabinetIndexValidationService

```csharp
public interface ICabinetIndexValidationService
{
    Task<StorageCabinetIndexValidationResult> ValidateResolutionAsync(
        StorageCabinetIndexResolution resolution,
        CancellationToken cancellationToken = default);
}
```

Nota:

```text
En este ticket valida estructura.
No valida aun contra metadata real del gabinete.
```

━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━

## PROVIDER CATALOG OBLIGATORIO

━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━

Crear:

```text
StorageCabinetIndexProviderCatalog
```

Responsabilidad:

```text
Exponer providers disponibles registrados en DI.
Validar unicidad por ProviderName.
Construir descriptores sin mantener una lista paralela hardcodeada.
```

Modelo:

```csharp
public sealed class StorageCabinetIndexProviderDescriptor
{
    public string ProviderName { get; init; } = string.Empty;

    public string ProviderVersion { get; init; } = string.Empty;

    public string Description { get; init; } = string.Empty;

    public IReadOnlyCollection<string> SupportedScenarios { get; init; } = Array.Empty<string>();
}
```

Regla:

```text
El catalogo debe derivarse de providers registrados.
No debe convertirse en una segunda fuente de verdad manual.
```

━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━

## REGLA DE UNICIDAD

━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━

PROHIBIDO:

```text
2 providers con mismo ProviderName
```

Debe existir validacion explicita.

Error:

```text
CABIDX_PROVIDER_DUPLICATED
```

━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━

## MODELOS OBLIGATORIOS

━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━

### Reutilizacion de modelos existentes

Antes de crear modelos nuevos, validar si existe un DTO/modelo actual reutilizable.

Modelos existentes relevantes:

```text
MiApp.DTOs.DTOs.GestorDocumental.AlmacenamientoDocumental.CampoIndexacionDto
MiApp.Models.Models.GestorDocumental.AlmacenamientoDocumental.GabineteFieldMetadata
MiApp.Models.Models.GestorDocumental.AlmacenamientoDocumental.StorageContext
```

Regla:

```text
No duplicar DTOs/modelos existentes si cumplen el contrato.
Crear modelos nuevos solo para conceptos que no existan hoy:
- policy
- provider descriptor
- resolution
- warning
- provider error
```

La estructura real del gabinete debe apoyarse en:

```text
IStorageGabineteMetadataProvider.GetFieldsAsync(nombreGabinete, defaultDbAlias)
GabineteFieldMetadata
```

PROHIBIDO:

```text
crear un descriptor paralelo de gabinete que duplique GabineteFieldMetadata
crear otro servicio de metadata de gabinete sin justificarlo
duplicar CampoIndexacionDto para representar campos efectivos
```

### Contrato unico de indices efectivos

El contrato efectivo del StorageEngine debe permanecer unificado:

```text
StorageContext.EffectiveCamposIndexacion
```

Reglas:

```text
Command.CamposIndexacion
  -> fuente frontend/request actual
  -> normalizar a EffectiveCamposIndexacion

StorageCabinetIndexResolution.Fields
  -> fuente provider
  -> mapear a CampoIndexacionDto
  -> normalizar a EffectiveCamposIndexacion
```

`StorageCabinetIndexResolution` no reemplaza a `EffectiveCamposIndexacion`; lo complementa como salida tecnica del provider, trazabilidad, version, warnings y errores especializados.

### Request seed y ownership policy

Agregar modelos o extensiones equivalentes para soportar:

```text
RequestIndexSeed
  -> Fields enviados por frontend
  -> Trd parcial o completo
  -> Source = request.seed

CabinetIndexConflictPolicy
  -> providerPrecedence
  -> allowedSeedFields
  -> criticalConflictPolicy

FieldOwnershipPolicy
  -> FrontendOwned
  -> ProviderOwned
  -> ProviderOwnedWhenSourceExists
  -> SeedFallback

CabinetIndexFieldOrigin
  -> RequestSeed
  -> Provider
  -> Default
  -> Workflow
  -> Radicacion
  -> Staging
  -> Integration
```

Reglas:

```text
Request seed no es una fuente final cuando se ejecuta provider.
ProviderOwned gana para campos gobernados por provider.
FrontendOwned gana para campos declarados como propiedad del frontend.
Identificadores criticos no deben sobrescribirse silenciosamente.
```

PROHIBIDO:

```text
crear un segundo contrato efectivo de campos para provider
hacer que StorageTransactionCoordinator tenga dos caminos de insercion
obligar a MetadataAnalyzer a conocer si la fuente fue frontend o provider
tratar RequestIndexSeed como segunda fuente final
sobrescribir identificadores criticos sin politica explicita
```

### StorageCabinetIndexField

Debe soportar:

```csharp
LogicalName
PhysicalColumn
Value
Source
IsRequired
```

### StorageCabinetIndexResolution

Debe soportar:

```csharp
ProviderName
ProviderVersion
Fields
Warnings
ValidationResult
DurationMs
```

### StorageCabinetIndexProviderPolicy

Debe soportar:

```csharp
ProviderName
Options
```

Regla:

```text
Los parametros propios del provider viven en Policy.Options.
```

### StorageCabinetIndexProviderContext

Debe soportar:

```csharp
RequestId
CabinetName
SourceModule
Metadata
```

Regla:

```text
Context contiene datos de la operacion.
Policy.Options contiene parametros del provider.
No duplicar ProviderParameters en Context si ya existen en Policy.Options.
```

━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━

## RUNTIME VALIDATION OBLIGATORIA

━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━

Validar:

- ProviderName null
- ProviderName vacio
- ProviderName duplicado
- Policy null
- Context null
- Resolution null
- Field null
- LogicalName vacio
- PhysicalColumn vacio
- Source vacio
- Metadata inconsistente
- ValidationResult inconsistente
- Warnings inconsistentes
- ProviderError inconsistente
- Source-of-truth inconsistente
- duplicacion de modelos existentes sin justificacion
- descriptor paralelo inconsistente con GabineteFieldMetadata

Si falla:

- error controlado
- sin excepcion no controlada
- error catalog

━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━

## ERROR CATALOG OBLIGATORIO

━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━

Crear:

```text
StorageCabinetIndexErrorCatalog
StorageCabinetIndexErrorDescriptor
```

Codigos minimos:

```text
CABIDX_PROVIDER_NOT_FOUND
CABIDX_PROVIDER_DUPLICATED
CABIDX_PROVIDER_INVALID
CABIDX_POLICY_INVALID
CABIDX_CONTEXT_INVALID
CABIDX_FIELD_INVALID
CABIDX_REQUIRED_FIELD_MISSING
CABIDX_RESOLUTION_INVALID
```

━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━

## CONTRATO DE ERRORES COMPATIBLE CON ALMACENAMIENTO

━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━

Los errores `CABIDX_*` son catalogo especializado de Cabinet Index Providers, pero NO deben crear un contrato de respuesta paralelo.

Regla obligatoria:

```text
Todo error CABIDX_* debe integrarse con el contrato actual de errores de almacenamiento.
```

Contrato actual que debe respetarse:

```text
AppResponses<T>
AppError
AppMeta
StorageErrorResponseFactory
StorageErrorCatalog / catalogos especializados compatibles
```

PROHIBIDO:

```text
devolver excepciones crudas
crear shape JSON diferente
crear Response DTO paralelo para errores CabinetIndex
romper ToErrorActionResult
romper AppResponses<AlmacenarDocumentoResponse>
```

Flujo esperado futuro:

```text
CabinetIndexing
  -> StorageCabinetIndexErrorCatalog
  -> StorageError/AppError compatible
  -> StorageErrorResponseFactory
  -> AppResponses<AlmacenarDocumentoResponse>
```

Ejemplo esperado:

```json
{
  "success": false,
  "message": "Error de validacion de indices de gabinete",
  "data": null,
  "errors": [
    {
      "code": "CABIDX_PROVIDER_NOT_FOUND",
      "field": "cabinetIndexing",
      "message": "No se encontro provider de indices de gabinete."
    }
  ],
  "meta": {
    "status": "error",
    "requestId": "..."
  }
}
```

Este ticket debe dejar los descriptores de error listos para esa traduccion, aunque la integracion final con `AlmacenarDocumentoUseCase` ocurra en el ticket de integracion.

━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━

## OBSERVABILIDAD OBLIGATORIA

━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━

Logs Information:

- provider resolved
- resolution created
- validation passed

Logs Warning:

- required field missing
- warnings generated

Logs Error:

- provider not found
- duplicated provider
- invalid resolution

Campos minimos:

```text
requestId
providerName
providerVersion
cabinetName
fieldsResolved
warningsCount
durationMs
```

━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━

## DI OBLIGATORIA

━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━

Registrar:

```csharp
IStorageCabinetIndexProviderResolver
IStorageCabinetIndexPolicyResolver
ICabinetIndexValidationService
IStorageCabinetIndexProviderOptionsValidator
StorageCabinetIndexProviderCatalog
```

Validar:

- compilan
- resolubles por DI
- catalogo detecta providers duplicados

━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━

## PRUEBAS OBLIGATORIAS

━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━

### Unit Tests

1. Resolution soporta campos.
2. Field conserva:
   - LogicalName
   - PhysicalColumn
   - Value
   - Source
3. Policy soporta ProviderName.
4. Policy soporta Options.
5. Resolution soporta warnings.
6. Resolution soporta errores.
7. ProviderResolver resuelve provider.
8. ProviderResolver detecta duplicados.
9. ProviderResolver detecta inexistente.
10. ValidationService valida resolution estructural.
11. DI registra contratos.
12. ProviderCatalog mantiene unicidad.
13. Context invalido genera error.
14. Resolution invalida genera error.
15. Policy.Options contiene parametros del provider.
16. Context no duplica ProviderParameters.

━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━

## DOCUMENTACION TECNICA OBLIGATORIA

━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━

Crear documentacion del ticket en:

```text
Docs/Architecture/Almacenamiento/CabinetIndexProviders/Tickets/SCRUMCORE-[ID]/
```

Crear:

```text
01-Arquitectura.md
02-Diagrama-Secuencia.md
03-Diagrama-Providers.md
04-Diagrama-Clases.md
05-ADR-CabinetIndexProviders.md
06-Pruebas.md
07-Metadata.md
08-Changelog.md
```

Actualizar documentos base cuando aplique:

```text
Docs/Architecture/Almacenamiento/CabinetIndexProviders/Architecture/02-Arquitectura.md
Docs/Architecture/Almacenamiento/CabinetIndexProviders/Architecture/04-Diagrama-Clases.md
Docs/Architecture/Almacenamiento/CabinetIndexProviders/Architecture/05-Diagramas-Secuencia.md
```

━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━

## DIAGRAMAS OBLIGATORIOS

━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━

Mermaid:

### Provider Resolution

```text
Policy
  -> ProviderResolver
  -> Provider
  -> Resolution
```

### Storage Future Integration

```text
UseCase
  -> Orchestrator
  -> ProviderResolver
  -> Provider
  -> Resolution
  -> StorageTransactionCoordinator
```

Nota:

```text
Este diagrama representa integracion futura.
Este ticket no debe implementar esa integracion.
```

━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━

## CRITERIOS DE ACEPTACION

━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━

- Contratos creados.
- Modelos creados.
- Provider Catalog creado.
- Runtime Validation estructural implementada.
- Error Catalog implementado.
- DI registrada.
- Sin cambios funcionales.
- Sin persistencia.
- Sin repositories.
- Sin DapperCrudEngine/QueryOptions en este ticket.
- Sin integracion todavia con Orchestrator/TransactionCoordinator.
- Tests verdes.
- Documentacion completa.

━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━

## INSTRUCCION FINAL

━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━

Implementar la base arquitectonica completa de Cabinet Index Providers, incluyendo contratos, modelos, provider catalog derivado de DI, runtime validation estructural, error catalog, DI, observabilidad y documentacion enterprise, sin integrar aun con el flujo de almacenamiento existente, sin persistencia y sin modificar el comportamiento actual del StorageEngine.
