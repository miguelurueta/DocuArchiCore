## Context

- Jira issue key: SCRUM-267
- Jira summary: IMPLEMENTACION-EXTENSION-CONTRATO-AMACENAMIENTO-PROVIDES
- Jira URL: https://contasoftcompany.atlassian.net/browse/SCRUM-267
- Backend rules: `openspec/context/OPSXJ_BACKEND_RULES.md`
- Multi repo context: `openspec/context/multi-repo-context.md`

La API de almacenamiento ya recibe datos comunes suficientes para varios
providers:

- `NombreGabinete`, `RutaTemporalId`, `NombreDocumento`, `RequestId`
- `Documentos`
- `CamposIndexacion`
- `Inventario`
- `Trd`
- `Expediente`
- `Workflow`
- `AnexoRespuesta`
- `FullText`
- `NumeroPaginasDeclaradas`

El problema no es que falten todos los datos. El problema es que cada provider
puede requerir parametros especializados para consultar sus fuentes. Esos
parametros no deben crecer el contrato raiz ni duplicar datos comunes.

## Decision

Agregar una propiedad opcional:

```csharp
public CabinetIndexSeedEnvelope? CabinetIndexSeed { get; set; }
```

El almacenamiento construye:

```text
CabinetIndexProviderExecutionContext
  = CommonContext desde el contrato actual
  + SpecializedPayload desde CabinetIndexSeed.Payload
```

`CabinetIndexSeed.ProviderKey` es un hint para la politica. No selecciona el
provider directamente. La seleccion oficial sigue siendo:

```text
PolicyResolver -> ProviderResolver -> Provider.BuildAsync()
```

## API Contract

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

- `CabinetIndexSeed` es opcional.
- Requests existentes sin `CabinetIndexSeed` deben funcionar igual.
- `Version` usa semver estricto, por ejemplo `1.0.0`.
- `Payload` solo contiene parametros especializados del provider.
- `Payload` no puede transportar nombres fisicos de columnas.
- `Payload` no puede reemplazar `Inventario`, `Trd`, `Expediente`, `Workflow`,
  `AnexoRespuesta`, `CamposIndexacion` ni otros datos comunes.

Ejemplo RADICACION valido:

```json
{
  "CabinetIndexSeed": {
    "SourceModule": "RADICACION",
    "ProviderKey": "RADICACION",
    "Version": "1.0.0",
    "Payload": {
      "ModoResolucion": "RespuestaRadicado",
      "IdDocumentoOrigen": 456
    }
  }
}
```

`IdRespuestaRadicado` no va en `Payload` porque ya existe en
`AnexoRespuesta.IdRespuestaRadicado`. `IdTipoDocumento` y
`NombreTipoDocumento` no van en `Payload` porque ya existen en `Trd`.

## Internal Model

Agregar o reutilizar modelos equivalentes:

- `CabinetIndexSeedEnvelope`
- `CabinetIndexProviderExecutionContext`
- `CabinetIndexCommonContext`
- `CabinetIndexSpecializedPayloadDescriptor`

Extender `StorageContext` o modelo equivalente con:

```csharp
public CabinetIndexSeedEnvelope? CabinetIndexSeed { get; set; }
public CabinetIndexProviderExecutionContext? CabinetIndexProviderContext { get; set; }
public StorageCabinetIndexResolution? CabinetIndexResolution { get; set; }
public IReadOnlyList<CampoIndexacionDto>? EffectiveCamposIndexacion { get; set; }
```

`EffectiveCamposIndexacion` es la fuente interna final para validacion,
metadata, XML, inventario, workflow log e insercion dinamica.

## Flow

Sin `CabinetIndexSeed`:

```text
API request actual
  -> Build StorageContext
  -> EffectiveCamposIndexacion = CamposIndexacion normalizado
  -> flujo existente de almacenamiento
```

Con `CabinetIndexSeed`:

```text
API request actual + CabinetIndexSeed
  -> Build StorageContext
  -> Validate CabinetIndexSeedEnvelope
  -> Build CabinetIndexProviderExecutionContext
  -> PolicyResolver
  -> ProviderResolver
  -> Provider.BuildAsync(context)
  -> StorageCabinetIndexResolution
  -> FieldOwnershipPolicy merge
  -> CabinetIndexValidationService
  -> StorageContext.CabinetIndexResolution
  -> StorageContext.EffectiveCamposIndexacion
  -> flujo existente de almacenamiento
```

La resolucion ocurre antes de cualquier transaccion. La persistencia solo ocurre
despues, consumiendo los campos efectivos ya normalizados.

## Field Ownership

No existe regla global "provider gana". El ganador se define por campo mediante
`FieldOwnershipPolicy`.

Estrategias requeridas:

- `FrontendOwned`
- `ProviderOwned`
- `ProviderOwnedWhenSourceExists`
- `FailOnConflict`
- `WarnAndKeepRequest`
- `WarnAndKeepProvider`

RADICACION debe poder declarar como `FrontendOwned`:

- `IdTipoDocumento`
- `NombreTipoDocumento`
- `ID_TIPODOCUMENTO`
- `TIPODOCUMENTO`

Conflictos no bloqueantes generan warning y metrica. Conflictos protegidos
fallan de forma controlada.

## Validation

Validaciones de envelope:

- `CabinetIndexSeed` null permitido.
- Si no es null, `ProviderKey` requerido.
- `Version` requerido o default controlado por politica.
- `Version` semver estricto.
- `Payload` permitido solo si cumple version y descriptor.
- `Payload` no excede tamano maximo.
- `Payload` no contiene columnas fisicas ni SQL.
- `Payload` no duplica datos comunes prohibidos.

Validaciones de ejecucion:

- provider unico.
- `BuildAsync` exactamente una vez.
- resolution no null.
- fields no null.
- campos logicos permitidos.
- campos obligatorios presentes.
- ownership aplicado.
- warnings consistentes.
- fail-fast antes de metadata, identidad y transaccion.

## Error Catalog

Reutilizar codigos existentes:

- `CABIDX_POLICY_NOT_FOUND`
- `CABIDX_POLICY_AMBIGUOUS`
- `CABIDX_PROVIDER_NOT_FOUND`
- `CABIDX_PROVIDER_DUPLICATED`
- `CABIDX_PARAMETERS_INVALID`

Proponer solo si faltan equivalentes:

- `CABIDX_SEED_INVALID`
- `CABIDX_SEED_PROVIDER_REQUIRED`
- `CABIDX_SEED_VERSION_UNSUPPORTED`
- `CABIDX_SEED_PAYLOAD_INVALID`
- `CABIDX_EFFECTIVE_FIELDS_INVALID`

## Observability

Logs `Information`:

- request con/sin `CabinetIndexSeed`
- context built
- policy resolved
- provider resolved
- payload version accepted
- build executed
- effective fields generated
- validation passed

Logs `Warning`:

- payload trae dato ignorado
- payload duplica dato comun
- common context incompleto pero no bloqueante
- provider genero warnings
- ownership conflict no bloqueante

Logs `Error`:

- envelope invalido
- version no soportada
- provider no encontrado o duplicado
- payload invalido
- resolution invalida
- validacion fail

Campos minimos:

- `requestId`
- `nombreGabinete`
- `sourceModule`
- `providerKey`
- `providerVersion`
- `payloadVersion`
- `hasCabinetIndexSeed`
- `fieldsInputCount`
- `fieldsResolvedCount`
- `warningsCount`
- `ownershipConflicts`
- `durationMs`
- `correlationId`

## Repositories

Este ticket no crea repositorios de negocio por provider.

Permitido:

- reutilizar metadata/descriptor de gabinete si ya existe.
- crear servicios de contrato, contexto, validacion y ownership.

Prohibido:

- SQL especifico de RADICACION, WORKFLOW o PQRS.
- repositorios para resolver datos funcionales de providers.
- APIs externas desde almacenamiento base.

## Documentation

Crear documentacion del ticket en:

```text
Docs/Architecture/Almacenamiento/CabinetIndexProviders/Tickets/SCRUMCORE-[ID]-Stable-Storage-Contract/
```

Actualizar documentacion existente en:

```text
Docs/Architecture/Almacenamiento/CabinetIndexProviders/Architecture/
Docs/Architecture/Almacenamiento/CabinetIndexProviders/Prompts/
Docs/Architecture/Almacenamiento/CabinetIndexProviders/Prompts-Radicacion/
```

La documentacion debe dejar explicito:

- `CabinetIndexSeed.Payload` no reemplaza el contrato comun.
- `ProviderExecutionContext = CommonContext + SpecializedPayload`.
- `EffectiveCamposIndexacion` es fuente interna final.
- `StorageTransactionCoordinator` no resuelve providers.
