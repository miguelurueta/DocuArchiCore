# ADR - FieldOwnershipPolicy

## Decision

Resolver conflictos campo por campo mediante `FieldOwnershipPolicy`.

## Estrategias

- `FrontendOwned`
- `ProviderOwned`
- `ProviderOwnedWhenSourceExists`
- `FailOnConflict`
- `WarnAndKeepRequest`
- `WarnAndKeepProvider`

## Regla RADICACION

`IdTipoDocumento`, `NombreTipoDocumento`, `ID_TIPODOCUMENTO` y `TIPODOCUMENTO`
pueden declararse `FrontendOwned` para preservar el tipo documental enviado por
front.

## Implementacion

- La regla vive en configuracion bajo
  `StorageCabinetIndexProviders:Providers[*].FieldOwnership`.
- No debe vivir hardcodeada en `StorageCabinetIndexPolicyResolver`.
- Cada provider nuevo debe declarar sus reglas de ownership en su entrada de
  catalogo.
