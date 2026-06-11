# ADR - ProviderExecutionContext

## Decision

Usar `CabinetIndexProviderExecutionContext = CommonContext + SpecializedPayload`.

## Razones

- Evita agregar propiedades raiz por provider.
- Conserva compatibilidad con consumidores actuales.
- Permite que cada provider tipifique/deserialice su payload sin contaminar
  StorageEngine.

## Consecuencia

Los providers especificos deben documentar su `Payload` y no pueden exigir que
datos comunes se dupliquen dentro de `CabinetIndexSeed.Payload`.

## Actualizacion de implementacion

- `Policy` se obtiene desde el catalogo configurable
  `StorageCabinetIndexProviders:Providers`.
- `StorageCabinetIndexPolicyResolver` no contiene nombres de providers
  concretos.
- `ProviderKey` del frontend es un hint validado por backend, no una seleccion
  directa de clase.
