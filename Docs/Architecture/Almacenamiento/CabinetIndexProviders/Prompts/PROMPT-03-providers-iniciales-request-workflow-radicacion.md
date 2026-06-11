# PROMPT ARQUITECTONICO - TICKET BE

# SCRUMCORE-[ID] - PROVIDERS INICIALES DE INDICES DE GABINETE

# (ENTERPRISE FINAL - Request + Workflow + Radicacion Providers + Runtime Validation + Provider Governance)

━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━

## ROL ESPERADO

━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━

Actua como Arquitecto de Software Senior Backend .NET especialista en:

- StorageEngineV2
- Dynamic Cabinets
- Dynamic Indexes
- Cabinet Index Providers
- Workflow
- Radicacion
- Provider Pattern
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

Los providers deben recibir:

CabinetIndexProviderExecutionContext
  = CommonContext + SpecializedPayload

PROHIBIDO agregar parametros especificos de provider al contrato raiz de almacenamiento.
PROHIBIDO redefinir CabinetIndexSeed.
PROHIBIDO aplicar una regla global de "provider gana".
Los conflictos se resuelven exclusivamente con FieldOwnershipPolicy por campo.

Este ticket NO crea persistencia.

Este ticket NO crea repositories.

Este ticket NO usa DapperCrudEngine.

Este ticket NO usa QueryOptions.

Este ticket NO consulta APIs externas.

Este ticket NO integra aun con:
- DocumentStorageOrchestrator
- StorageTransactionCoordinator
```

━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━

## CONTEXTO

━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━

Ya existen los tickets previos:

```text
Prompt 01
  -> Contratos
  -> Modelos
  -> Provider Catalog
  -> Error Catalog
  -> Runtime Validation Base

Prompt 02
  -> Policy Resolution
  -> Provider Resolution
  -> Provider Options Validation
```

Este ticket implementa los primeros providers reales:

```text
RequestPayloadCabinetIndexProvider
WorkflowCabinetIndexProvider
RadicacionCabinetIndexProvider
```

Nota de compatibilidad con el flujo actual:

```text
El almacenamiento que hoy recibe indices desde el frontend por Command.CamposIndexacion
debe seguir funcionando.

Ese modo frontend/request no requiere obligatoriamente ejecutar un provider
si CabinetIndexing.Enabled = false o si la politica indica usar la entrada directa.
```

El provider `request.payload` existe para escenarios donde se quiera gobernar el payload del request bajo el mismo mecanismo de providers, pero no debe romper ni reemplazar de forma obligatoria el flujo actual.

Requisito adicional aprobado:

```text
Los providers Workflow y Radicacion pueden recibir campos enviados por frontend como RequestIndexSeed.
El seed puede incluir todos los campos de indexacion y bloques como Trd.
El provider debe usar el seed como insumo, no como fuente final automatica.
La fuente ganadora se decide por FieldOwnershipPolicy por campo.
Si hay conflicto en identificadores criticos, debe reportar error o warning segun politica.

RADICACION debe poder declarar como FrontendOwned:

IdTipoDocumento
NombreTipoDocumento
ID_TIPODOCUMENTO
TIPODOCUMENTO
```

Regla obligatoria:

```text
Cada operacion utiliza exactamente un provider.

Los providers NO se mezclan.
Los providers NO se encadenan.
Los providers NO llaman otros providers.
```

━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━

## OBJETIVO

━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━

Implementar providers iniciales capaces de construir indices documentales utilizando:

- Request Payload
- Workflow Context
- Radicacion Context

respetando:

- salida estandar
- validacion estructural
- validacion de parametros
- observabilidad
- provider catalog
- request seed como insumo opcional
- ownership por campo para campos gobernados

SIN persistencia.

━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━

## RESTRICCIONES CRITICAS

━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━

PROHIBIDO:

- insertar en gabinete
- abrir transacciones
- usar repositories
- usar DapperCrudEngine
- usar QueryOptions
- usar SQL
- usar APIs externas
- usar HttpClient
- ejecutar mas de un provider
- confiar en columnas fisicas enviadas por cliente
- tratar RequestIndexSeed como fuente final cuando se ejecuta provider
- sobrescribir identificadores criticos sin error/politica
- modificar `DocumentStorageOrchestrator`
- modificar `StorageTransactionCoordinator`

OBLIGATORIO:

- Options propias
- Validator propio
- Runtime Validation
- Error Catalog
- Observabilidad
- Tests
- Documentacion

━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━

## ESTRUCTURA OBLIGATORIA

━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━

### Providers

```text
MiApp.Services\Service\GestorDocumental\AlmacenamientoDocumental\CabinetIndexing\Providers\
```

Crear:

```text
RequestPayloadCabinetIndexProvider.cs
WorkflowCabinetIndexProvider.cs
RadicacionCabinetIndexProvider.cs
```

### Validators

```text
MiApp.Services\Service\GestorDocumental\AlmacenamientoDocumental\CabinetIndexing\Providers\Validation\
```

Crear:

```text
RequestPayloadCabinetIndexProviderOptionsValidator.cs
WorkflowCabinetIndexProviderOptionsValidator.cs
RadicacionCabinetIndexProviderOptionsValidator.cs
```

### Options

```text
MiApp.Models\Models\GestorDocumental\AlmacenamientoDocumental\CabinetIndexing\Options\
```

Crear:

```text
RequestPayloadCabinetIndexProviderOptions.cs
WorkflowCabinetIndexProviderOptions.cs
RadicacionCabinetIndexProviderOptions.cs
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

## PROVIDER NAMES OFICIALES

━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━

Registrar en Provider Catalog:

```text
request.payload
workflow.context
radicacion.context
```

ProviderVersion inicial:

```text
1.0.0
```

PROHIBIDO:

```text
RequestProvider
WorkflowProvider
RadicacionProvider
```

como nombres alternos.

━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━

## SOURCE OF TRUTH

━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━

Todos los providers deben construir indices exclusivamente desde:

```text
Context.Metadata
+
Policy.Options
```

PROHIBIDO:

- BD
- APIs
- archivos
- repositorios
- HttpClient

Metadata debe tratarse como:

```text
key-value logico / JSON controlado
```

No debe asumirse un modelo fuerte universal para todas las fuentes.

### Reutilizacion de DTOs existentes

Cuando el provider produzca campos de indexacion listos para el StorageEngine, debe reutilizar el contrato existente si aplica:

```text
MiApp.DTOs.DTOs.GestorDocumental.AlmacenamientoDocumental.CampoIndexacionDto
```

Regla:

```text
Provider.BuildAsync puede devolver StorageCabinetIndexResolution como salida estandar,
pero la integracion futura debe poder mapear esa resolution a CampoIndexacionDto
sin crear un DTO paralelo innecesario.
```

PROHIBIDO:

```text
crear otro DTO de campo efectivo si CampoIndexacionDto cubre NombreCampo / Valor / EsObligatorio
duplicar EffectiveCamposIndexacion con una estructura incompatible
```

### Reutilizacion de metadata de gabinete existente

La validacion de nombres logicos, obligatorios, tipo, longitud y existencia fisica debe apoyarse en la metadata actual:

```text
IStorageGabineteMetadataProvider.GetFieldsAsync(nombreGabinete, defaultDbAlias)
GabineteFieldMetadata
StorageContext.GabineteFieldsMetadata
```

En este ticket los providers no consultan BD ni repositories. Si necesitan validar contra estructura de gabinete, deben recibir metadata ya disponible en el contexto o dejar la validacion final al `CabinetIndexValidationService`.

### Convergencia obligatoria con el flujo actual

Aunque este ticket no integra con `DocumentStorageOrchestrator`, los providers deben producir una salida que pueda converger con el contrato actual:

```text
Provider.BuildAsync()
  -> StorageCabinetIndexResolution
  -> mapper posterior
  -> CampoIndexacionDto
  -> StorageContext.EffectiveCamposIndexacion
```

El objetivo es que despues de la normalizacion no exista diferencia tecnica entre:

```text
indices enviados por frontend
indices capturados por provider
```

Ambos deben poder pasar por:

```text
CabinetIndexValidationService / validacion de gabinete
StorageDocumentMetadataAnalyzer
StorageTransactionCoordinator
```

PROHIBIDO:

```text
crear providers que dependan de un camino de persistencia distinto
crear una salida imposible de mapear a CampoIndexacionDto
saltarse MetadataAnalyzer para indices de provider
```

━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━

## REGLA DE PHYSICALCOLUMN

━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━

La salida estandar requiere `PhysicalColumn`.

Regla:

```text
PhysicalColumn solo puede venir desde Policy.Options.FieldMappings
o configuracion controlada del provider.
```

PROHIBIDO:

```text
PhysicalColumn desde Context.Metadata enviado por cliente.
```

En este ticket:

```text
FieldMappings representa mapeo controlado.
No equivale aun a validacion contra descriptor fisico real del gabinete.
```

La validacion contra descriptor real corresponde a un ticket posterior.

━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━

## REQUEST PAYLOAD PROVIDER

━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━

ProviderName:

```text
request.payload
```

ProviderVersion:

```text
1.0.0
```

Fuente:

```text
StorageCabinetIndexProviderContext.Metadata
```

Debe:

- mapear nombres logicos
- construir indices
- generar salida estandar
- validar payload
- generar warnings controlados

PROHIBIDO:

- columnas fisicas enviadas por cliente
- `PhysicalColumn` proveniente del request

━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━

## REQUEST PAYLOAD OPTIONS

━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━

Modelo:

```csharp
RejectUnknownFields
RequiredLogicalFields
FieldMappings
```

Regla de campos desconocidos:

```text
RejectUnknownFields = true
  -> falla si llega campo no permitido

RejectUnknownFields = false
  -> genera warning y omite campo desconocido
```

No usar:

```text
AllowUnknownFields
```

porque es redundante y puede generar configuraciones inconsistentes.

Validacion:

- `RequiredLogicalFields`
- `FieldMappings`
- coherencia opciones
- todo required debe tener mapping

━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━

## WORKFLOW PROVIDER

━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━

ProviderName:

```text
workflow.context
```

ProviderVersion:

```text
1.0.0
```

Fuente:

```text
Context.Metadata
```

Debe soportar:

- tarea
- proceso
- expediente
- radicado

Opciones:

```csharp
IncludeTask
IncludeProcess
IncludeExpediente
IncludeRadicado
FieldMappings
```

Regla:

```text
Fallback prohibido por defecto.
```

Fallas por datos incompletos:

```text
Si IncludeTask = true y falta tarea -> FAIL.
Si IncludeProcess = true y falta proceso -> FAIL.
Si IncludeExpediente = true y falta expediente -> FAIL.
Si IncludeRadicado = true y falta radicado -> FAIL.

Si IncludeX = false, la ausencia del dato no debe fallar.
```

━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━

## RADICACION PROVIDER

━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━

ProviderName:

```text
radicacion.context
```

ProviderVersion:

```text
1.0.0
```

Fuente:

```text
Context.Metadata
```

Debe soportar:

- numero radicado
- tercero
- asunto
- fecha radicacion

Opciones:

```csharp
IncludeRadicado
IncludeTercero
IncludeAsunto
IncludeFechaRadicacion
FieldMappings
```

Fallas por datos incompletos:

```text
Si IncludeRadicado = true y falta radicado -> FAIL.
Si IncludeTercero = true y falta tercero -> FAIL.
Si IncludeAsunto = true y falta asunto -> FAIL.
Si IncludeFechaRadicacion = true y falta fecha -> FAIL.

Si IncludeX = false, la ausencia del dato no debe fallar.
```

━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━

## VALIDACION RUNTIME OBLIGATORIA

━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━

Validar:

- Context null
- Metadata null
- Metadata vacia
- Policy null
- ProviderName null
- ProviderName vacio
- Options null
- Options invalidas
- FieldMappings null
- FieldMappings vacio cuando se requieren campos
- Payload parcial
- LogicalName vacio
- Value invalido
- PhysicalColumn desde Metadata
- Workflow incompleto segun IncludeX
- Radicacion incompleta segun IncludeX
- Resolution inconsistente
- Warning inconsistente
- Error inconsistente

Si falla:

- Error Catalog
- error controlado
- sin excepcion no controlada

━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━

## ERROR CATALOG OBLIGATORIO

━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━

Agregar:

```text
CABIDX_REQUEST_PAYLOAD_INVALID
CABIDX_WORKFLOW_CONTEXT_MISSING
CABIDX_RADICACION_CONTEXT_MISSING
CABIDX_PROVIDER_OPTIONS_INVALID
CABIDX_REQUIRED_FIELD_MISSING
CABIDX_FIELD_MAPPING_INVALID
CABIDX_PHYSICAL_COLUMN_FROM_METADATA
```

Integrar con:

```text
StorageCabinetIndexErrorCatalog
```

━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━

## CONTRATO DE ERRORES COMPATIBLE CON ALMACENAMIENTO

━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━

Los providers iniciales pueden producir errores `CABIDX_*`, pero esos errores deben ser compatibles con el contrato actual del endpoint de almacenamiento.

Regla obligatoria:

```text
Provider.BuildAsync no debe filtrar excepciones crudas hacia el controller.
Los errores deben representarse como errores controlados y mapeables a AppError.
```

Contrato que debe respetarse:

```text
AppResponses<T>
AppError
AppMeta
StorageErrorResponseFactory
StorageCabinetIndexErrorCatalog compatible con StorageErrorCatalog
```

PROHIBIDO:

```text
crear response paralelo para providers
devolver errores con shape diferente
romper AppResponses<AlmacenarDocumentoResponse>
exponer metadata sensible del provider en details
```

Mapeo esperado:

```text
CABIDX_REQUEST_PAYLOAD_INVALID     -> AppError
CABIDX_WORKFLOW_CONTEXT_MISSING    -> AppError
CABIDX_RADICACION_CONTEXT_MISSING  -> AppError
CABIDX_PROVIDER_OPTIONS_INVALID    -> AppError
CABIDX_REQUIRED_FIELD_MISSING      -> AppError
CABIDX_FIELD_MAPPING_INVALID       -> AppError
CABIDX_PHYSICAL_COLUMN_FROM_METADATA -> AppError
```

Campo sugerido:

```text
field = cabinetIndexing
```

Los mensajes para usuario deben ser seguros; el detalle tecnico debe quedar en logs/observabilidad.

━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━

## VALIDACION CONTRA DESCRIPTOR

━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━

IMPORTANTE:

```text
En el codigo actual SI existe metadata de estructura de gabinete.
```

Fuente existente:

```text
IStorageGabineteMetadataProvider
GabineteFieldMetadata
StorageContext.GabineteFieldsMetadata
```

Regla para este ticket:

```text
Provider no consulta metadata directamente.
Provider construye resolution desde Context.Metadata + Policy.Options + RequestIndexSeed cuando la politica lo permita.
CabinetIndexValidationService valida contra GabineteFieldMetadata cuando este disponible.
```

Por tanto, validar:

- campos permitidos desde `FieldMappings`
- estructura
- opciones
- required fields logicos
- compatibilidad futura con `GabineteFieldMetadata`

NO validar aun:

- columnas reales BD
- descriptor fisico si `StorageMetadataOptions.ValidatePhysicalSchema` no esta habilitado

Si `GabineteFieldMetadata.IsPhysicalColumnPresent` viene informado, debe respetarse en la validacion posterior.

━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━

## OBSERVABILIDAD OBLIGATORIA

━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━

Logs Information:

- provider executed
- resolution created
- validation passed

Logs Warning:

- unknown field
- missing optional field

Logs Error:

- invalid payload
- invalid workflow context
- invalid radicacion context

Campos minimos:

```text
requestId
providerName
providerVersion
cabinetName
fieldsResolved
warningsCount
missingRequiredFields
durationMs
```

━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━

## DI OBLIGATORIA

━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━

Registrar:

```csharp
RequestPayloadCabinetIndexProvider
WorkflowCabinetIndexProvider
RadicacionCabinetIndexProvider
```

Validar:

- Provider Catalog detecta providers
- nombres unicos
- resolubles por DI
- ProviderVersion = `1.0.0`

━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━

## PRUEBAS OBLIGATORIAS

━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━

### Request Provider

1. Construye indices desde payload.
2. Rechaza campos no permitidos si `RejectUnknownFields = true`.
3. Omite con warning campos desconocidos si `RejectUnknownFields = false`.
4. Rechaza `PhysicalColumn` externa.
5. Usa `FieldMappings` para resolver `PhysicalColumn`.
6. Options validas.
7. Options invalidas.

### Workflow Provider

8. Construye indices desde workflow.
9. `IncludeTask`.
10. `IncludeProcess`.
11. `IncludeExpediente`.
12. `IncludeRadicado`.
13. Falla contexto incompleto solo si `IncludeX = true`.
14. No falla por dato ausente si `IncludeX = false`.

### Radicacion Provider

15. Construye indices.
16. `IncludeRadicado`.
17. `IncludeTercero`.
18. `IncludeAsunto`.
19. `IncludeFechaRadicacion`.
20. Falla contexto incompleto solo si `IncludeX = true`.
21. No falla por dato ausente si `IncludeX = false`.

### Generales

22. Ningun provider usa repository.
23. Ningun provider usa BD.
24. Ningun provider usa API externa.
25. Ningun provider usa HttpClient.
26. `BuildAsync` produce Resolution valida.
27. Provider Catalog registra los tres providers.
28. Provider Names unicos.
29. ProviderVersion inicial `1.0.0`.
30. Metadata se trata como key-value logico.
31. Resolution puede mapearse a `CampoIndexacionDto`.
32. No se crean DTOs paralelos innecesarios para campos de indexacion.
33. `request.payload` no rompe el flujo frontend actual basado en `Command.CamposIndexacion`.
34. Todos los providers producen salida convertible al contrato efectivo comun.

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
03-Diagrama-Providers.md
04-Diagrama-Clases.md
05-ADR-InitialProviders.md
06-Pruebas.md
07-Metadata.md
08-Changelog.md
```

Actualizar:

```text
Docs/Architecture/Almacenamiento/CabinetIndexProviders/Architecture/03-Diagrama-Casos-Uso.md
Docs/Architecture/Almacenamiento/CabinetIndexProviders/Architecture/04-Diagrama-Clases.md
Docs/Architecture/Almacenamiento/CabinetIndexProviders/Architecture/05-Diagramas-Secuencia.md
```

━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━

## DIAGRAMAS OBLIGATORIOS

━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━

Mermaid.

### Request Provider

```text
Context.Metadata
  -> RequestPayloadProvider
  -> FieldMappings
  -> Resolution
```

### Workflow Provider

```text
Workflow Metadata
  -> Workflow Provider
  -> FieldMappings
  -> Resolution
```

### Radicacion Provider

```text
Radicacion Metadata
  -> Radicacion Provider
  -> FieldMappings
  -> Resolution
```

━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━

## CRITERIOS DE ACEPTACION

━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━

- Providers implementados.
- Provider Names oficiales.
- ProviderVersion `1.0.0`.
- Options propias.
- Validators propios.
- `RejectUnknownFields` definido sin `AllowUnknownFields`.
- `FieldMappings` obligatorio para resolver `PhysicalColumn`.
- `PhysicalColumn` nunca viene desde Metadata.
- Metadata tratada como key-value logico.
- Runtime Validation.
- Error Catalog.
- Observabilidad.
- Sin BD.
- Sin Repository.
- Sin DapperCrudEngine.
- Sin QueryOptions.
- Sin APIs externas.
- Sin HttpClient.
- Tests verdes.
- Documentacion completa.

━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━

## INSTRUCCION FINAL

━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━

Implementar los providers iniciales de Cabinet Index Providers para Request Payload, Workflow y Radicacion utilizando `Context.Metadata + Policy.Options + RequestIndexSeed permitido por politica` como insumos de resolucion, garantizando `FieldMappings` controlados, ownership por campo, `PhysicalColumn` no proveniente del cliente, validacion estructural, provider governance, observabilidad enterprise y cero persistencia dentro del provider.
