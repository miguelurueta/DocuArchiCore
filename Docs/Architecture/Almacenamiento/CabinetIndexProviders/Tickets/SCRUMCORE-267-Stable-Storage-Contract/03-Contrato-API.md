# SCRUM-267 - Contrato API

Se agrega al request actual:

```csharp
public CabinetIndexSeedEnvelope? CabinetIndexSeed { get; init; }
```

Envelope:

```csharp
public sealed class CabinetIndexSeedEnvelope
{
    public string? SourceModule { get; init; }
    public string? ProviderKey { get; init; }
    public string? Version { get; init; }
    public JsonElement? Payload { get; init; }
}
```

Ejemplo RADICACION:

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

`IdRespuestaRadicado`, `IdTipoDocumento` y `NombreTipoDocumento` no van en
`Payload` porque ya existen en el contrato comun.

## Validacion backend del ProviderKey

`ProviderKey` no selecciona directamente una clase. Backend lo valida contra:

```text
StorageCabinetIndexProviders:Providers
```

Si no existe una entrada para `ProviderKey + Version`, falla con:

```text
CABIDX_POLICY_NOT_FOUND
```

Si existe policy pero no existe provider registrado en DI, falla con:

```text
CABIDX_PROVIDER_NOT_FOUND
```

Los providers concretos se registran como multiples implementaciones de:

```csharp
IStorageCabinetIndexProvider
```
