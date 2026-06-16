# Observabilidad

## Eventos existentes relevantes

`CabinetIndexResolutionPoint` ya registra:

- seed ausente;
- warnings de CabinetIndex;
- resolucion final con conteos de campos y warnings.

## Warnings funcionales

`CabinetIndexEffectiveFieldsService` devuelve warnings para conflictos de ownership:

- conserva request;
- conserva provider;
- provider sin valor, conserva request.

`CabinetIndexResolutionPoint` consolida esos warnings con los warnings del provider y emite un log warning con:

- `requestId`;
- `providerKey`;
- `providerName`;
- `warningsCount`;
- `ownershipConflicts`.

## Errores controlados

Las validaciones agregadas fallan con `CABIDX_EFFECTIVE_FIELDS_INVALID` mediante `CabinetIndexStorageValidation`.

Casos:

- campo seed sin nombre logico;
- campo provider sin nombre logico;
- duplicado seed;
- duplicado provider;
- campos efectivos vacios;
- campo obligatorio vacio.

## Datos prohibidos

No se agregan logs con:

- tokens;
- passwords;
- connection strings;
- contenido documental;
- SQL;
- valores SQL sensibles.
