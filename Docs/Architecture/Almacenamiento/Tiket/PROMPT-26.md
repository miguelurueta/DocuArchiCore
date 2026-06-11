# PROMPT ARQUITECTONICO - TICKET BE

# SCRUMCORE-[ID] - EXTENSION ESTABLE DEL CONTRATO DE ALMACENAMIENTO PARA CABINET INDEX PROVIDERS

# ENTERPRISE FINAL - Stable Storage Contract + CommonContext + SpecializedPayload + FieldOwnershipPolicy

━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━

## ROL ESPERADO

━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━

Actua como Arquitecto de Software Senior Backend .NET especialista en:

- StorageEngineV2
- API de almacenamiento documental
- DocumentStorageOrchestrator
- StorageContext
- Cabinet Index Providers
- Dynamic Cabinets
- Contratos API backward-compatible
- Clean Architecture
- Dependency Injection
- Runtime Validation
- Observabilidad Enterprise
- Testing Enterprise
- E2E automatizado
- Documentacion tecnica

Nota importante:

```text
Este ticket NO implementa un provider funcional especifico.

Este ticket habilita el contrato y el flujo base para que cualquier provider
pueda recibir:

CommonContext + SpecializedPayload

sin cambiar el contrato de almacenamiento por cada nuevo servicio.
```

━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━

## CONTEXTO

━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━

La API de almacenamiento ya recibe un contrato con datos comunes como:

```text
NombreGabinete
RutaTemporalId
NombreDocumento
RequestId
Documentos
CamposIndexacion
Inventario
Trd
Expediente
Workflow
AnexoRespuesta
FullText
NumeroPaginasDeclaradas
```

Algunos de estos datos son comunes y pueden ser usados por multiples servicios o providers.

Ejemplos:

```text
Inventario
Trd
Expediente
Workflow
AnexoRespuesta
CamposIndexacion
```

Pero cada provider tambien puede necesitar parametros especializados para consultar sus fuentes de indices.

Ejemplos:

```text
RADICACION:
  ModoResolucion
  IdDocumentoOrigen
  CodigoFuenteRadicado

WORKFLOW:
  IdInstanciaWorkflow
  IdActividad
  IdTransicion

PQRS:
  IdSolicitud
  IdCiudadano
  CanalEntrada
```

Problema:

```text
Si se agregan estos parametros al contrato raiz cada vez que aparece un provider,
el contrato de almacenamiento crecera indefinidamente y quedara acoplado a cada modulo.
```

Decision arquitectonica:

```text
Contrato raiz = almacenamiento + contexto documental comun.

CabinetIndexSeed.Payload = parametros especializados y privados del provider.

ProviderExecutionContext = CommonContext + SpecializedPayload.
```

━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━

## OBJETIVO

━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━

Implementar una extension estable y opcional del contrato de almacenamiento para soportar Cabinet Index Providers sin cambiar el contrato raiz por cada nuevo servicio.

Agregar:

```text
CabinetIndexSeed
```

como envelope opcional del request.

Construir internamente:

```text
CabinetIndexProviderExecutionContext
```

que combine:

```text
CommonContext desde el request actual
+
SpecializedPayload desde CabinetIndexSeed.Payload
```

El flujo de almacenamiento debe producir:

```text
StorageContext.EffectiveCamposIndexacion
```

como unica fuente interna de indices finales para validacion, metadata, XML, inventario, workflow log e insercion dinamica.

━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━

## PRINCIPIO ARQUITECTONICO CENTRAL

━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━

```text
No duplicar datos comunes en Payload.
No subir datos especializados al contrato comun.
ProviderContext = CommonContext + SpecializedPayload.
```

Ejemplo:

```text
Si IdRespuestaRadicado ya existe en AnexoRespuesta:
  usar AnexoRespuesta.IdRespuestaRadicado.

Si IdDocumentoOrigen solo lo requiere RADICACION para fallback:
  usar CabinetIndexSeed.Payload.IdDocumentoOrigen.
```

━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━

## RESTRICCIONES CRITICAS

━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━

PROHIBIDO:

- eliminar o renombrar propiedades existentes del contrato de almacenamiento;
- obligar a consumidores actuales a enviar `CabinetIndexSeed`;
- usar `CabinetIndexSeed.Payload` para redefinir datos que ya existen en el contrato comun;
- agregar propiedades raiz por cada provider nuevo;
- meter reglas especificas de RADICACION, WORKFLOW, PQRS u otro modulo en almacenamiento;
- resolver indices dentro de `StorageTransactionCoordinator`;
- abrir transaccion durante resolucion de provider;
- persistir durante resolucion de provider;
- ejecutar mas de un provider por operacion;
- ejecutar `BuildAsync` dos veces;
- usar nombres fisicos de columnas enviados por frontend;
- permitir SQL dinamico con nombres no validados desde payload;
- crear repositorios solo para evitar usar los servicios/repositorios ya existentes;
- llamar APIs externas desde almacenamiento base;
- romper `CamposIndexacion` actual;
- cambiar endpoints existentes salvo agregar propiedad opcional backward-compatible.

OBLIGATORIO:

- `CabinetIndexSeed` debe ser opcional;
- si no llega `CabinetIndexSeed`, el flujo actual debe seguir funcionando;
- si llega `CabinetIndexSeed`, resolver provider unico;
- construir `CabinetIndexProviderExecutionContext`;
- validar envelope antes de invocar provider;
- validar payload contra el modelo tipado del provider;
- aplicar `FieldOwnershipPolicy`;
- llenar `StorageContext.CabinetIndexResolution`;
- llenar `StorageContext.EffectiveCamposIndexacion`;
- usar `EffectiveCamposIndexacion` como fuente interna final;
- fail-fast con errores controlados;
- observabilidad con `RequestId`, provider y duracion;
- pruebas unitarias, integracion y E2E.

━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━

## CONTRATO API ESPERADO

━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━

Agregar al DTO actual de almacenamiento una propiedad opcional:

```csharp
public CabinetIndexSeedEnvelope? CabinetIndexSeed { get; set; }
```

Modelo esperado:

```csharp
public sealed class CabinetIndexSeedEnvelope
{
    public string? SourceModule { get; init; }
    public string? ProviderKey { get; init; }
    public string? Version { get; init; }
    public JsonElement? Payload { get; init; }
}
```

Reglas:

```text
SourceModule = modulo funcional que origina la solicitud.
ProviderKey = provider solicitado o sugerido por politica.
Version = version del payload especializado.
Payload = parametros privados del provider.
```

Compatibilidad obligatoria con el contrato actual:

| Bloque actual | Estado en este ticket | Regla |
| --- | --- | --- |
| `NombreGabinete` | Se conserva | No renombrar, no mover a Payload. |
| `RutaTemporalId` | Se conserva | No renombrar, no mover a Payload. |
| `NombreDocumento` | Se conserva | No renombrar, no mover a Payload. |
| `RequestId` | Se conserva | No renombrar, no mover a Payload. |
| `Documentos[]` | Se conserva con todos sus campos | No reemplazar por Payload. |
| `CamposIndexacion[]` | Se conserva con todos sus campos | Se usa como request seed y compatibilidad actual. |
| `Inventario` | Se conserva con todos sus campos | CommonContext. |
| `Trd` | Se conserva con todos sus campos | CommonContext; tipo documental puede ser `FrontendOwned`. |
| `Expediente` | Se conserva con todos sus campos | CommonContext. |
| `Workflow` | Se conserva con todos sus campos | CommonContext. |
| `AnexoRespuesta` | Se conserva con todos sus campos | CommonContext. |
| `FullText` | Se conserva | No renombrar, no mover a Payload. |
| `NumeroPaginasDeclaradas` | Se conserva | No renombrar, no mover a Payload. |
| `CabinetIndexSeed` | Se agrega | Nueva propiedad opcional y backward-compatible. |

Regla:

```text
El contrato actual no se reduce ni se reorganiza.
Solo se agrega CabinetIndexSeed como extension opcional.
```

Ejemplo RADICACION conservando la forma actual del contrato:

```json
{
  "NombreGabinete": "RADICACION",
  "RutaTemporalId": "usr_136_6f3430dda20a457e87bfa0674e63f08c",
  "NombreDocumento": "respuesta.pdf",
  "RequestId": "REQ-001",
  "Documentos": [
    {
      "IdDocumento": "doc-temp-001",
      "ArchivoTemporalId": "af_987c649310324c71818e8d68bf39d43d.pdf",
      "NombreOriginal": "respuesta.pdf",
      "Extension": ".pdf",
      "NumeroPaginas": 3
    }
  ],
  "CamposIndexacion": [
    {
      "NombreCampo": "ID_TIPODOCUMENTO",
      "Valor": "15",
      "EsObligatorio": true
    },
    {
      "NombreCampo": "TIPODOCUMENTO",
      "Valor": "Respuesta a radicado",
      "EsObligatorio": true
    }
  ],
  "Inventario": {
    "IdUsuarioGestion": 136,
    "IdEmpresa": 1,
    "Radicado": "2026-000123",
    "FechaElaboracion": "2026-06-10",
    "SegundoNombreDocumento": "Respuesta firmada"
  },
  "Trd": {
    "IdArea": 0,
    "IdSerie": 0,
    "IdSubSerie": 0,
    "IdTipoDocumento": 15,
    "NombreArea": "",
    "NombreSerie": "",
    "NombreSubSerie": "",
    "NombreTipoDocumento": "Respuesta a radicado"
  },
  "Expediente": {
    "IdExpediente": 12345,
    "IdTipoExpediente": 2,
    "IdTipoUnidadConservacion": 1,
    "IdUnidadConservacion": 88,
    "IdTipoUnidadDocumental": 4,
    "IdClaseDocumento": 10,
    "NombreExpediente": "Expediente contractual 2026",
    "ClaseDocumento": "Respuesta",
    "NombreUnidadConservacion": "Carpeta digital"
  },
  "Workflow": {
    "IdTareaWorkflow": 991,
    "IdRutaWorkflow": 33
  },
  "AnexoRespuesta": {
    "IdRespuestaRadicado": 7788,
    "NombreArchivo": "respuesta.pdf",
    "TipoAdjunto": "RESPUESTA",
    "Observacion": "Documento de respuesta"
  },
  "CabinetIndexSeed": {
    "SourceModule": "RADICACION",
    "ProviderKey": "RADICACION",
    "Version": "1.0.0",
    "Payload": {
      "ModoResolucion": "RespuestaRadicado",
      "IdDocumentoOrigen": 456
    }
  },
  "FullText": "texto OCR o contenido indexable",
  "NumeroPaginasDeclaradas": 3
}
```

Nota:

```text
Este ejemplo NO redefine el contrato raiz.
El cambio permitido es agregar CabinetIndexSeed como propiedad opcional.
Los atributos comunes actuales se conservan con su forma original.
No reemplazar Documentos, Inventario, Trd, Expediente, Workflow ni AnexoRespuesta por Payload.
IdRespuestaRadicado NO se duplica en Payload porque ya existe en AnexoRespuesta.
IdDocumentoOrigen puede ir en Payload si no existe en el contrato comun y solo lo requiere RADICACION.
```

━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━

## VERSION POLICY

━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━

Regla obligatoria:

```text
Version utiliza semver estricto.
```

Ejemplos validos:

```text
1.0.0
1.1.0
2.0.0
```

PROHIBIDO:

```text
1
1.0
v1
latest
```

Validar:

```text
Version invalida
  -> CABIDX_SEED_VERSION_UNSUPPORTED
```

Si existen documentos o fixtures anteriores con `Version = "1"`, deben actualizarse a `Version = "1.0.0"` en este mismo cambio o dejar migracion explicita con warning temporal.

━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━

## ESTRUCTURA AFECTADA

━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━

### API / DTOs

Revisar y modificar solo donde exista el request real de almacenamiento:

```text
DocuArchi.Api/
MiApp.Services/
MiApp.Domain/
```

Buscar con:

```text
NombreGabinete
RutaTemporalId
CamposIndexacion
AnexoRespuesta
NumeroPaginasDeclaradas
```

Modificar:

```text
Request DTO de almacenamiento documental
DTOs relacionados a almacenamiento multiple/documentos
Swagger/OpenAPI automatico si aplica
```

### Models / Context

Modificar:

```text
StorageContext.cs
```

Agregar:

```csharp
public CabinetIndexSeedEnvelope? CabinetIndexSeed { get; set; }

public CabinetIndexProviderExecutionContext?
    CabinetIndexProviderContext { get; set; }

public StorageCabinetIndexResolution?
    CabinetIndexResolution { get; set; }

public IReadOnlyList<CampoIndexacionDto>?
    EffectiveCamposIndexacion { get; set; }
```

### Cabinet Index Providers

Base esperada:

```text
MiApp.Services/Service/GestorDocumental/AlmacenamientoDocumental/CabinetIndexProviders/
```

O la carpeta equivalente ya existente.

### Orchestration / Pipeline

Modificar el punto existente que arma `StorageContext` y ejecuta el flujo:

```text
DocumentStorageOrchestrator.cs
```

o el servicio equivalente si el flujo real usa otro punto de entrada.

### DI

Modificar:

```text
DocuArchi.Api/Program.cs
```

solo para registrar servicios nuevos de resolucion/contexto si no existen.

### Tests

Usar:

```text
tests/TramiteDiasVencimiento.Tests/
```

Crear o extender:

```text
tests/TramiteDiasVencimiento.Tests/StorageEngine/CabinetIndexProviders/
tests/TramiteDiasVencimiento.Tests/StorageEngine/Contract/
```

### E2E

Usar herramienta existente:

```text
Tools/e2e-agent/
```

━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━

## RUTA ESPERADA DE NUEVOS SERVICIOS

━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━

Crear solo si no existen equivalentes:

```text
MiApp.Services/Service/GestorDocumental/AlmacenamientoDocumental/CabinetIndexProviders/Context/
```

Servicios sugeridos:

```text
CabinetIndexProviderExecutionContextBuilder.cs
CabinetIndexSeedEnvelopeValidationService.cs
CabinetIndexEffectiveFieldsService.cs
CabinetIndexResolutionPoint.cs
CabinetIndexFieldOwnershipPolicy.cs
```

Contratos sugeridos:

```text
ICabinetIndexProviderExecutionContextBuilder.cs
ICabinetIndexSeedEnvelopeValidationService.cs
ICabinetIndexEffectiveFieldsService.cs
ICabinetIndexResolutionPoint.cs
ICabinetIndexFieldOwnershipPolicy.cs
```

Modelos sugeridos:

```text
CabinetIndexSeedEnvelope.cs
CabinetIndexProviderExecutionContext.cs
CabinetIndexCommonContext.cs
CabinetIndexSpecializedPayloadDescriptor.cs
```

Nombres pueden ajustarse al estilo real del repositorio, pero no cambiar el principio:

```text
CommonContext + SpecializedPayload
```

━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━

## FIELD OWNERSHIP POLICY

━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━

Crear o reutilizar:

```text
ICabinetIndexFieldOwnershipPolicy
CabinetIndexFieldOwnershipPolicy
```

Responsabilidad:

```text
Resolver conflictos entre CamposIndexacion del request y Fields del provider.
```

Regla critica:

```text
NO existe regla global "provider gana".
La fuente ganadora se decide por campo.
```

Estrategias soportadas:

```text
FrontendOwned
ProviderOwned
ProviderOwnedWhenSourceExists
FailOnConflict
WarnAndKeepRequest
WarnAndKeepProvider
```

Casos obligatorios:

```text
Campo existe solo en request
  -> conservar request.

Campo existe solo en provider
  -> conservar provider.

Campo existe en ambos
  -> aplicar FieldOwnershipPolicy por campo.

Campo protegido con conflicto no permitido
  -> fail-fast controlado.
```

RADICACION debe poder declarar:

```text
IdTipoDocumento = FrontendOwned
NombreTipoDocumento = FrontendOwned
ID_TIPODOCUMENTO = FrontendOwned
TIPODOCUMENTO = FrontendOwned
```

Cuando se detecte conflicto no bloqueante:

```text
Registrar warning de ownership conflict.
Incrementar ownershipConflicts.
Continuar con la fuente ganadora definida por politica.
```

━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━

## REPOSITORIOS

━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━

Este ticket NO debe crear repositorios de negocio por provider.

Permitido:

```text
No se requieren repositorios nuevos para el contrato base.
```

Si el agente detecta que necesita datos de RADICACION, WORKFLOW, PQRS u otro modulo:

```text
NO implementarlos en este ticket.
NO crear SQL nuevo en almacenamiento.
NO crear repositorios especializados aqui.
```

Debe dejar el punto de extension para que el provider especifico use sus repositorios en su propio ticket.

Excepcion permitida:

```text
Repositorio/servicio de metadata de gabinete si ya existe y se necesita para validar campos efectivos.
```

Pero debe reutilizar la infraestructura existente de metadata/descriptor de gabinete.

━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━

## FLUJO OFICIAL

━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━

### Flujo sin CabinetIndexSeed

```text
API almacenamiento
  -> DTO actual
  -> Build StorageContext
  -> EffectiveCamposIndexacion = CamposIndexacion actual normalizado
  -> Validacion existente
  -> MetadataAnalyzer
  -> IdentityReservation
  -> TransactionCoordinator
  -> PhysicalPhaseExecutor
```

Resultado:

```text
Comportamiento actual conservado.
```

### Flujo con CabinetIndexSeed

```text
API almacenamiento
  -> DTO actual + CabinetIndexSeed opcional
  -> Build StorageContext
  -> Build CabinetIndexProviderExecutionContext
       CommonContext:
         NombreGabinete
         RequestId
         Inventario
         Trd
         Expediente
         Workflow
         AnexoRespuesta
         CamposIndexacion
       SpecializedPayload:
         CabinetIndexSeed.Payload
  -> Validate CabinetIndexSeedEnvelope
  -> Resolve Policy
  -> Resolve unique Provider
  -> Provider validates/deserializes specialized payload
  -> Provider.BuildAsync(context)
  -> StorageCabinetIndexResolution
  -> Merge RequestSeed + Provider Fields using FieldOwnershipPolicy
  -> ICabinetIndexValidationService
  -> StorageContext.CabinetIndexResolution
  -> StorageContext.EffectiveCamposIndexacion
  -> MetadataAnalyzer
  -> IdentityReservation
  -> TransactionCoordinator
  -> PhysicalPhaseExecutor
```

Regla:

```text
La resolucion ocurre antes de cualquier transaccion.
La persistencia ocurre despues, usando EffectiveCamposIndexacion.
```

━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━

## SOURCE OF TRUTH

━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━

Fuentes de entrada:

```text
Contrato comun del request
CabinetIndexSeed.Payload
```

Fuente interna final:

```text
StorageContext.EffectiveCamposIndexacion
```

Fuente de auditoria/resolucion:

```text
StorageContext.CabinetIndexResolution
```

PROHIBIDO:

```text
StorageTransactionCoordinator recalculando indices
MetadataAnalyzer resolviendo providers
Provider escribiendo directamente en base de datos
Frontend enviando columnas fisicas arbitrarias
Payload reemplazando datos comunes ya existentes
```

━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━

## VALIDACIONES OBLIGATORIAS

━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━

### Envelope

Validar:

- `CabinetIndexSeed` null permitido;
- si no es null, `ProviderKey` requerido;
- `Version` requerido o default controlado;
- `SourceModule` requerido si la politica lo exige;
- `Payload` puede ser null solo si el provider lo permite;
- `ProviderKey` no vacio;
- `ProviderKey` registrado;
- version soportada por provider;
- payload no debe exceder tamano maximo configurado;
- payload no debe contener nombres fisicos de columnas;
- payload no debe reemplazar campos comunes cuando exista regla conocida;
- duplicados entre payload y CommonContext deben producir warning y usar CommonContext, salvo politica explicita `FailOnDuplicateCommonField`.

### CommonContext

Validar:

- `NombreGabinete` requerido;
- `RequestId` requerido o generado;
- `CamposIndexacion` no null cuando se use flujo actual;
- `Trd.IdTipoDocumento` y `Trd.NombreTipoDocumento` si el provider los declara requeridos;
- estructuras comunes pueden ser null si no aplican;
- `AnexoRespuesta.IdRespuestaRadicado` se usa desde comun si existe.

### Resolution

Validar:

- provider unico;
- `BuildAsync` una sola vez;
- resolution no null;
- fields no null;
- campos logicos permitidos por descriptor/policy;
- tipos convertibles;
- obligatorios presentes;
- ownership aplicado;
- warnings no bloqueantes;
- errores fail-fast.

━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━

## OBSERVABILIDAD OBLIGATORIA

━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━

Logs `Information`:

- request recibido con/sin `CabinetIndexSeed`;
- provider policy resolved;
- provider resolved;
- execution context built;
- payload version accepted;
- provider build executed;
- effective fields generated;
- validation passed.

Logs `Warning`:

- payload trae campo ignorado;
- payload trae dato duplicado con common context;
- common context incompleto pero no bloqueante;
- provider genero warnings;
- flujo usa fallback a `CamposIndexacion`.

Logs `Error`:

- envelope invalido;
- provider no encontrado;
- provider duplicado;
- version no soportada;
- payload invalido;
- validation fail;
- exception controlada en provider.

Campos minimos:

```text
requestId
nombreGabinete
sourceModule
providerKey
providerVersion
payloadVersion
hasCabinetIndexSeed
fieldsInputCount
fieldsResolvedCount
warningsCount
durationMs
correlationId
```

Metrica sugerida:

```text
cabinet_index_seed_received_total
cabinet_index_provider_resolution_duration_ms
cabinet_index_effective_fields_count
cabinet_index_ownership_conflicts_total
cabinet_index_validation_fail_total
cabinet_index_payload_invalid_total
```

━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━

## PRUEBAS OBLIGATORIAS

━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━

### Contrato / Backward compatibility

1. Request sin `CabinetIndexSeed` sigue funcionando.
2. Request con `CabinetIndexSeed = null` sigue funcionando.
3. JSON antiguo deserializa correctamente.
4. JSON nuevo deserializa correctamente.
5. Swagger expone `CabinetIndexSeed` como opcional.

### Envelope

6. ProviderKey vacio falla controlado.
7. Version no soportada falla controlado.
8. Payload null permitido solo si policy/provider lo permite.
9. Payload con campo fisico prohibido falla.
10. Payload demasiado grande falla.

### Ownership

11. Request gana cuando el campo es `FrontendOwned`.
12. Provider gana cuando el campo es `ProviderOwned`.
13. `ProviderOwnedWhenSourceExists` conserva request si provider no trae valor valido.
14. `FailOnConflict` falla controlado.
15. Conflicto no bloqueante genera warning.
16. Conflicto no bloqueante incrementa metrica.

### ExecutionContext

17. Construye CommonContext desde request raiz.
18. Incluye Inventario, Trd, Expediente, Workflow, AnexoRespuesta.
19. No duplica `AnexoRespuesta.IdRespuestaRadicado` en payload.
20. Conserva `CamposIndexacion` como request seed.
21. Entrega SpecializedPayload al provider.

### Flujo sin provider

22. Sin `CabinetIndexSeed`, `EffectiveCamposIndexacion` sale de `CamposIndexacion`.
23. No ejecuta PolicyResolver.
24. No ejecuta ProviderResolver.
25. No ejecuta `BuildAsync`.
26. Continua flujo existente.

### Flujo con provider

27. Ejecuta PolicyResolver.
28. Ejecuta ProviderResolver.
29. Ejecuta `BuildAsync` una sola vez.
30. Aplica `FieldOwnershipPolicy`.
31. Llena `CabinetIndexResolution`.
32. Llena `EffectiveCamposIndexacion`.
33. Ejecuta validacion antes de MetadataAnalyzer.
34. TransactionCoordinator consume datos ya resueltos.

### Fail-fast

35. Provider no encontrado detiene flujo.
36. Provider duplicado detiene flujo.
37. Payload invalido detiene flujo.
38. Resolution null detiene flujo.
39. Campos efectivos invalidos detienen flujo.

### Regression

40. Controllers existentes no cambian comportamiento.
41. Upload temporal no cambia.
42. Reemplazo PDF no cambia.
43. Publicacion IIS no cambia.
44. CamposIndexacion actuales siguen persistiendo.

━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━

## E2E

━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━

Usar:

```text
Tools/e2e-agent/
```

Crear escenarios:

```text
storage-without-cabinet-index-seed
storage-with-cabinet-index-seed-radicacion-shape
storage-cabinet-index-seed-invalid-provider
storage-cabinet-index-seed-invalid-payload
```

E2E 1 - contrato viejo:

```text
Enviar request sin CabinetIndexSeed.
Esperar almacenamiento exitoso.
Verificar que no se ejecuto provider.
```

E2E 2 - contrato nuevo con shape RADICACION:

```text
Enviar request con CabinetIndexSeed.ProviderKey = RADICACION.
Usar provider fake/test si RADICACION real no esta disponible.
Verificar EffectiveCamposIndexacion.
Verificar respuesta exitosa.
```

E2E 3 - payload invalido:

```text
Enviar ProviderKey valido con payload incompatible.
Esperar error controlado.
Verificar que no se abre transaccion.
```

E2E 4 - provider no registrado:

```text
Enviar ProviderKey inexistente.
Esperar error controlado.
Verificar logs y codigo de error.
```

Si el ambiente no permite almacenamiento real:

```text
Marcar escenario como blocked_by_environment.
Dejar fixture, request y evidencia del bloqueo.
```

━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━

## DOCUMENTACION TECNICA OBLIGATORIA DEL CAMBIO

━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━

Crear carpeta:

```text
Docs/Architecture/Almacenamiento/CabinetIndexProviders/Tickets/SCRUMCORE-[ID]-Stable-Storage-Contract/
```

Crear:

```text
01-Requerimientos.md
02-Arquitectura.md
03-Contrato-API.md
04-Diagrama-Secuencia.md
05-Diagrama-Clases.md
06-ADR-ProviderContext.md
07-ADR-FieldOwnership.md
08-Pruebas.md
09-E2E.md
10-Observabilidad.md
11-Changelog.md
```

Diagramas Mermaid obligatorios:

```text
Contrato comun + CabinetIndexSeed
Flujo sin CabinetIndexSeed
Flujo con CabinetIndexSeed
ProviderExecutionContext
Estados de resolucion
```

━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━

## ACTUALIZAR DOCUMENTACION TECNICA EXISTENTE

━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━

Actualizar:

```text
Docs/Architecture/Almacenamiento/CabinetIndexProviders/Architecture/01-Requerimientos.md
Docs/Architecture/Almacenamiento/CabinetIndexProviders/Architecture/02-Arquitectura.md
Docs/Architecture/Almacenamiento/CabinetIndexProviders/Architecture/03-Diagrama-Casos-Uso.md
Docs/Architecture/Almacenamiento/CabinetIndexProviders/Architecture/04-Diagrama-Clases.md
Docs/Architecture/Almacenamiento/CabinetIndexProviders/Architecture/05-Diagramas-Secuencia.md
Docs/Architecture/Almacenamiento/CabinetIndexProviders/Architecture/06-Diagramas-Estado.md
Docs/Architecture/Almacenamiento/CabinetIndexProviders/Architecture/07-Deuda-Tecnica-Revision.md
Docs/Architecture/Almacenamiento/CabinetIndexProviders/Architecture/README.md
```

Actualizar prompts relacionados si quedan inconsistentes:

```text
Docs/Architecture/Almacenamiento/CabinetIndexProviders/Prompts/
Docs/Architecture/Almacenamiento/CabinetIndexProviders/Prompts-Radicacion/
```

Debe quedar documentado:

```text
ProviderContext = CommonContext + SpecializedPayload
```

y:

```text
CabinetIndexSeed.Payload no reemplaza el contrato comun.
```

━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━

## CODIGOS DE ERROR

━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━

Reutilizar catalogo existente si existe.

Si faltan codigos, proponer solo estos:

```text
CABIDX_SEED_INVALID
CABIDX_SEED_PROVIDER_REQUIRED
CABIDX_SEED_VERSION_UNSUPPORTED
CABIDX_SEED_PAYLOAD_INVALID
CABIDX_EFFECTIVE_FIELDS_INVALID
```

PROHIBIDO crear codigos duplicados equivalentes a:

```text
CABIDX_POLICY_NOT_FOUND
CABIDX_POLICY_AMBIGUOUS
CABIDX_PROVIDER_NOT_FOUND
CABIDX_PROVIDER_DUPLICATED
CABIDX_PARAMETERS_INVALID
```

━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━

## CRITERIOS DE ACEPTACION

━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━

- El contrato de almacenamiento agrega `CabinetIndexSeed` como propiedad opcional.
- Requests existentes sin `CabinetIndexSeed` siguen funcionando.
- No se eliminan ni renombran propiedades existentes.
- Existe `CabinetIndexProviderExecutionContext`.
- El contexto combina CommonContext + SpecializedPayload.
- Los datos comunes no se duplican obligatoriamente en Payload.
- Payload se usa solo para parametros especializados del provider.
- Existe validacion de envelope.
- Existe validacion de payload/version por provider o servicio equivalente.
- `Version` usa semver estricto.
- Existe flujo sin provider con comportamiento actual.
- Existe flujo con provider resolviendo indices antes de transaccion.
- `BuildAsync` se ejecuta una sola vez.
- Se aplica `FieldOwnershipPolicy`.
- No existe regla global de "provider gana".
- Se llena `StorageContext.CabinetIndexResolution`.
- Se llena `StorageContext.EffectiveCamposIndexacion`.
- `StorageTransactionCoordinator` no resuelve providers.
- `MetadataAnalyzer` consume indices efectivos ya normalizados.
- No hay logica especifica de RADICACION dentro del almacenamiento base.
- No se crean repositorios de negocio especificos en este ticket.
- Observabilidad implementada.
- Pruebas unitarias pasan.
- Pruebas de integracion pasan.
- E2E con `Tools/e2e-agent` creado o documentado con bloqueo ambiental.
- Documentacion tecnica nueva creada.
- Documentacion tecnica existente actualizada.
- Swagger/OpenAPI muestra el nuevo campo opcional si aplica.

━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━

## INSTRUCCION FINAL

━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━

Implementar la extension estable del contrato de almacenamiento para Cabinet Index Providers agregando `CabinetIndexSeed` como envelope opcional, construyendo `CabinetIndexProviderExecutionContext = CommonContext + SpecializedPayload`, preservando compatibilidad con requests actuales, resolviendo providers antes de cualquier transaccion cuando aplique, normalizando indices finales en `StorageContext.EffectiveCamposIndexacion` y manteniendo el almacenamiento base libre de reglas especificas de RADICACION u otros modulos.
