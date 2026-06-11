# SCRUM-267 Implementacion Detallada CabinetIndexSeed

## Resumen funcional

Se agrega soporte para `CabinetIndexSeed` como extension opcional del contrato
de almacenamiento. El cambio permite construir indices de gabinete con datos
del frontend y datos resueltos por provider, sin modificar endpoints ni crear
contratos raiz especializados por modulo.

## API

Endpoint existente:

```http
POST /api/gestor-documental/almacenamiento
```

No se cambia ruta ni verbo. El cambio es una propiedad opcional en el body.

## DTOs

### `AlmacenarDocumentoRequest`

Ruta:

```text
MiApp.DTOs/DTOs/GestorDocumental/AlmacenamientoDocumental/AlmacenarDocumentoRequest.cs
```

Propiedad agregada:

```csharp
public CabinetIndexSeedEnvelope? CabinetIndexSeed { get; init; }
```

### `CabinetIndexSeedEnvelope`

Ruta:

```text
MiApp.DTOs/DTOs/GestorDocumental/AlmacenamientoDocumental/CabinetIndexSeedEnvelope.cs
```

Modelo:

```csharp
public sealed class CabinetIndexSeedEnvelope
{
    public string? SourceModule { get; init; }
    public string? ProviderKey { get; init; }
    public string? Version { get; init; }
    public JsonElement? Payload { get; init; }
}
```

`Payload` se mantiene como JSON para evitar crear un DTO raiz nuevo por cada
provider.

## Modelos internos

Ruta base:

```text
MiApp.Models/Models/GestorDocumental/AlmacenamientoDocumental/CabinetIndexProviders/
```

| Modelo | Uso |
|---|---|
| `CabinetIndexCommonContext` | Datos comunes del contrato actual. |
| `CabinetIndexProviderExecutionContext` | Contexto final para ejecutar providers. |
| `CabinetIndexSpecializedPayloadDescriptor` | Descriptor de propiedades permitidas/prohibidas por provider. |
| `CabinetIndexProviderCatalogOptions` | Seccion configurable `StorageCabinetIndexProviders`. |
| `CabinetIndexProviderPolicyOptions` | Entrada configurable por provider y version. |
| `StorageCabinetIndexProviderPolicy` | Politica resultante de resolucion. |
| `StorageCabinetIndexResolution` | Resultado de campos construidos por provider. |
| `StorageCabinetIndexField` | Campo individual resuelto por provider. |
| `CabinetIndexEffectiveFieldsResult` | Resultado del merge request + provider. |
| `CabinetIndexFieldOwnershipStrategy` | Estrategia por campo ante conflictos. |

## StorageContext

Ruta:

```text
MiApp.Models/Models/GestorDocumental/AlmacenamientoDocumental/StorageContext.cs
```

Propiedades agregadas:

```csharp
public CabinetIndexSeedEnvelope? CabinetIndexSeed { get; set; }
public CabinetIndexProviderExecutionContext? CabinetIndexProviderContext { get; set; }
public StorageCabinetIndexResolution? CabinetIndexResolution { get; set; }
```

`EffectiveCamposIndexacion` se mantiene como fuente final interna para validacion
y persistencia.

## Servicios

Ruta base:

```text
MiApp.Services/Service/GestorDocumental/AlmacenamientoDocumental/CabinetIndexProviders/
```

| Servicio | Responsabilidad |
|---|---|
| `ICabinetIndexSeedEnvelopeValidationService` | Valida envelope, version, payload y duplicados prohibidos. |
| `ICabinetIndexProviderExecutionContextBuilder` | Construye common context + specialized payload. |
| `IStorageCabinetIndexProviderPolicyCatalog` | Lee el catalogo configurable de providers permitidos. |
| `IStorageCabinetIndexPolicyResolver` | Resuelve politica usando `ProviderKey` como hint. |
| `IStorageCabinetIndexProviderResolver` | Resuelve un provider unico registrado en DI. |
| `ICabinetIndexValidationService` | Valida `StorageCabinetIndexResolution`. |
| `ICabinetIndexFieldOwnershipPolicy` | Define quien gana por campo en conflictos. |
| `ICabinetIndexEffectiveFieldsService` | Genera `EffectiveCamposIndexacion`. |
| `ICabinetIndexResolutionPoint` | Orquesta el punto pre-transaccion dentro de StorageEngine. |

## Integracion en UseCase

Ruta:

```text
MiApp.Services/Service/GestorDocumental/AlmacenamientoDocumental/AlmacenarDocumentoUseCase.cs
```

Responsabilidad:

- Mapear `request.CabinetIndexSeed` hacia `AlmacenarDocumentoCommand`.
- Poblar `StorageContext.CabinetIndexSeed`.

## Integracion en Orchestrator

Ruta:

```text
MiApp.Services/Service/GestorDocumental/AlmacenamientoDocumental/DocumentStorageOrchestrator.cs
```

Se agrega `ICabinetIndexResolutionPoint` y se ejecuta antes de validacion,
metadata, identidad y transaccion:

```text
CabinetIndexResolutionPoint
  -> StorageValidationPipeline
  -> MetadataAnalyzer
  -> IdentityReservation
  -> TransactionCoordinator
  -> PhysicalPhaseExecutor
```

La posicion antes de `StorageValidationPipeline` permite que campos resueltos
por provider entren a la validacion de campos obligatorios del gabinete.

## DI

Ruta:

```text
DocuArchi.Api/Program.cs
```

Opciones configuradas:

```csharp
builder.Services.Configure<CabinetIndexProviderCatalogOptions>(
    builder.Configuration.GetSection("StorageCabinetIndexProviders"));
```

Se registran los servicios base:

```text
ICabinetIndexSeedEnvelopeValidationService
ICabinetIndexProviderExecutionContextBuilder
IStorageCabinetIndexProviderPolicyCatalog
IStorageCabinetIndexPolicyResolver
IStorageCabinetIndexProviderResolver
ICabinetIndexFieldOwnershipPolicy
ICabinetIndexEffectiveFieldsService
ICabinetIndexValidationService
ICabinetIndexResolutionPoint
```

Los providers reales, como RADICACION, deben registrarse en tickets posteriores.
El registro de providers concretos se hace agregando multiples implementaciones
de la misma interfaz:

```csharp
builder.Services.AddScoped<IStorageCabinetIndexProvider, RadicacionCabinetIndexProvider>();
builder.Services.AddScoped<IStorageCabinetIndexProvider, WorkflowCabinetIndexProvider>();
```

El contenedor no registra un provider por nombre. `StorageCabinetIndexProviderResolver`
recibe `IEnumerable<IStorageCabinetIndexProvider>` y selecciona exactamente uno
segun la policy.

## Catalogo configurable

Ruta:

```text
DocuArchi.Api/appsettings.json
```

Seccion:

```text
StorageCabinetIndexProviders:Providers
```

Ejemplo:

```json
{
  "ProviderKey": "RADICACION",
  "ProviderName": "RADICACION",
  "ProviderVersion": "1.0.0",
  "SourceModule": "RADICACION",
  "AllowNullPayload": false,
  "AllowedProperties": [
    "ModoResolucion",
    "IdDocumentoOrigen",
    "NombreGabineteOrigen",
    "IdImagenOrigen"
  ],
  "ForbiddenCommonProperties": [
    "IdRespuestaRadicado",
    "IdTareaWorkflow",
    "IdRutaWorkflow",
    "IdExpediente",
    "IdTipoDocumento",
    "NombreTipoDocumento"
  ],
  "FieldOwnership": {
    "IdTipoDocumento": "FrontendOwned",
    "NombreTipoDocumento": "FrontendOwned",
    "ID_TIPODOCUMENTO": "FrontendOwned",
    "TIPODOCUMENTO": "FrontendOwned"
  }
}
```

`StorageCabinetIndexPolicyResolver` no contiene nombres de providers; delega en
`StorageCabinetIndexProviderPolicyCatalog`.

## Resolucion de policy

```text
CabinetIndexSeed.ProviderKey + Version
  -> CabinetIndexSeedEnvelopeValidationService
  -> StorageCabinetIndexPolicyResolver
  -> StorageCabinetIndexProviderPolicyCatalog
  -> StorageCabinetIndexProviderPolicy
```

| Componente | Responsabilidad |
|---|---|
| `CabinetIndexSeedEnvelopeValidationService` | Valida estructura basica del seed. |
| `StorageCabinetIndexPolicyResolver` | Extrae `ProviderKey` y `Version`; no conoce providers concretos. |
| `StorageCabinetIndexProviderPolicyCatalog` | Busca una entrada por `ProviderKey + ProviderVersion`. |
| `StorageCabinetIndexProviderPolicy` | Transporta `ProviderName`, version, descriptor de payload y ownership. |

Errores:

| Caso | Codigo |
|---|---|
| No existe entrada de catalogo | `CABIDX_POLICY_NOT_FOUND` |
| Hay entradas duplicadas | `CABIDX_POLICY_AMBIGUOUS` |

## Resolucion de provider real

```text
StorageCabinetIndexProviderPolicy
  -> StorageCabinetIndexProviderResolver
  -> IEnumerable<IStorageCabinetIndexProvider>
  -> provider unico
```

Cada provider concreto debe declarar:

```csharp
public string ProviderName => "RADICACION";
public string ProviderVersion => "1.0.0";
public string SupportedProviderKey => "RADICACION";
```

El resolver compara:

```text
provider.SupportedProviderKey == policy.ProviderKey
OR
provider.ProviderName == policy.ProviderName
```

| Caso | Resultado |
|---|---|
| Ningun provider coincide | `CABIDX_PROVIDER_NOT_FOUND` |
| Un provider coincide | Ejecuta `BuildAsync` una vez |
| Mas de un provider coincide | `CABIDX_PROVIDER_DUPLICATED` |

## Como agregar un nuevo provider

1. Crear clase que implemente `IStorageCabinetIndexProvider`.
2. Declarar `ProviderName`, `ProviderVersion` y `SupportedProviderKey`.
3. Registrar la clase en DI como `IStorageCabinetIndexProvider`.
4. Agregar entrada en `StorageCabinetIndexProviders:Providers`.
5. Definir `AllowedProperties`, `ForbiddenCommonProperties` y `FieldOwnership`.
6. Agregar pruebas de catalogo, payload, provider resolver y flujo.

Regla:

```text
PROHIBIDO agregar condiciones por provider dentro de StorageCabinetIndexPolicyResolver.
```

## Validaciones implementadas

- `CabinetIndexSeed` nulo permitido.
- `ProviderKey` requerido cuando hay seed.
- `Version` requerida en formato semver: `1.0.0`.
- `Payload` debe ser objeto JSON.
- Payload no debe exceder tamano maximo.
- Payload no debe contener nombres fisicos ni SQL-like.
- Payload no debe duplicar campos del contrato comun.
- Policy inexistente falla con error controlado.
- Provider inexistente falla antes de transaccion.
- Resolution nula o inconsistente falla antes de transaccion.
- Campos efectivos vacios fallan cuando aplica.

## Errores agregados

Ruta:

```text
MiApp.Services/Service/GestorDocumental/AlmacenamientoDocumental/Errors/StorageErrorCatalog.cs
```

Codigos:

```text
CABIDX_SEED_INVALID
CABIDX_SEED_PROVIDER_REQUIRED
CABIDX_SEED_VERSION_UNSUPPORTED
CABIDX_SEED_PAYLOAD_INVALID
CABIDX_POLICY_NOT_FOUND
CABIDX_POLICY_AMBIGUOUS
CABIDX_PROVIDER_NOT_FOUND
CABIDX_PROVIDER_DUPLICATED
CABIDX_PARAMETERS_INVALID
CABIDX_EFFECTIVE_FIELDS_INVALID
```

## Reglas de ownership

Estrategias soportadas:

- `FrontendOwned`
- `ProviderOwned`
- `ProviderOwnedWhenSourceExists`
- `FailOnConflict`
- `WarnAndKeepRequest`
- `WarnAndKeepProvider`

Para RADICACION, `IdTipoDocumento` y `NombreTipoDocumento` quedan gobernados
por frontend porque son campos que el usuario selecciona o confirma desde UI.
Esta regla vive en `StorageCabinetIndexProviders:Providers[*].FieldOwnership`,
no en codigo del resolver.

## Diagrama de clases

```mermaid
classDiagram
    class AlmacenarDocumentoRequest {
      CabinetIndexSeedEnvelope? CabinetIndexSeed
      List~CampoIndexacionDto~ CamposIndexacion
      Inventario
      Trd
      Expediente
      Workflow
      AnexoRespuesta
    }

    class CabinetIndexSeedEnvelope {
      string SourceModule
      string ProviderKey
      string Version
      JsonElement Payload
    }

    class StorageContext {
      CabinetIndexSeedEnvelope CabinetIndexSeed
      CabinetIndexProviderExecutionContext CabinetIndexProviderContext
      StorageCabinetIndexResolution CabinetIndexResolution
      IReadOnlyList~CampoIndexacionDto~ EffectiveCamposIndexacion
    }

    class CabinetIndexProviderExecutionContext {
      CabinetIndexCommonContext CommonContext
      JsonElement SpecializedPayload
      StorageCabinetIndexProviderPolicy Policy
    }

    class CabinetIndexResolutionPoint {
      ResolveAsync(StorageContext)
    }

    class StorageCabinetIndexPolicyResolver {
      Resolve(StorageContext)
    }

    class StorageCabinetIndexProviderPolicyCatalog {
      Resolve(providerKey, version)
    }

    class IStorageCabinetIndexProvider {
      ProviderName
      ProviderVersion
      SupportedProviderKey
      BuildAsync(CabinetIndexProviderExecutionContext)
    }

    AlmacenarDocumentoRequest --> CabinetIndexSeedEnvelope
    StorageContext --> CabinetIndexSeedEnvelope
    StorageContext --> CabinetIndexProviderExecutionContext
    StorageContext --> StorageCabinetIndexResolution
    StorageCabinetIndexPolicyResolver --> StorageCabinetIndexProviderPolicyCatalog
    CabinetIndexResolutionPoint --> IStorageCabinetIndexProvider
```
