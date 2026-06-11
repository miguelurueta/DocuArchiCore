# PROMPT ARQUITECTONICO - TICKET BE

# SCRUMCORE-[ID] - MERGE RADICACION Y VALIDACION DE CAMPOS GOBERNADOS

# ENTERPRISE FINAL - Field Ownership + Conflict Policy + Effective Indexes

## ROL ESPERADO

Actua como Arquitecto de Software Senior Backend .NET especialista en:

- Cabinet Index Merge
- Runtime Validation
- Dynamic Cabinets
- StorageContext
- Error Catalog
- Observabilidad Enterprise
- Testing Enterprise
- Documentacion Tecnica

## CONTEXTO

La arquitectura general dice:

```text
Provider prevalece para campos que gobierna.
Seed frontend conserva valores cuando provider no resuelve.
```

RADICACION requiere una excepcion formal:

```text
IdTipoDocumento y NombreTipoDocumento son frontend-owned.
El provider no debe sobrescribirlos.
```

## OBJETIVO

Implementar o ajustar el servicio de merge para consolidar:

```text
RequestIndexSeed
StorageCabinetIndexResolution.Fields
FieldOwnershipPolicy
```

en:

```text
StorageContext.EffectiveCamposIndexacion
```

sin romper otros providers.

## RESTRICCIONES CRITICAS

PROHIBIDO:

- hardcodear RADICACION dentro del punto de resolucion;
- modificar controllers;
- modificar endpoints;
- modificar upload temporal;
- abrir transacciones;
- persistir;
- ejecutar provider;
- ejecutar `BuildAsync`;
- recalcular indices;
- cambiar provider-wins global para otros providers;
- permitir que RADICACION pise tipo documental frontend.

OBLIGATORIO:

- politica de ownership por provider;
- merge deterministico;
- fail-fast ante conflicto critico configurado;
- warnings para conflictos no bloqueantes;
- validacion final contra metadata de gabinete;
- pruebas de regression.

## ESTRUCTURA AFECTADA

Services:

```text
MiApp.Services/Service/GestorDocumental/AlmacenamientoDocumental/CabinetIndexProviders/
```

Modelos:

```text
StorageCabinetIndexResolution
CampoIndexacionDto
StorageContext
```

Tests:

```text
tests/TramiteDiasVencimiento.Tests/StorageEngine/CabinetIndexProviders/
```

## POLITICAS DE OWNERSHIP

Definir o reutilizar:

```text
FrontendOwned
ProviderOwned
ProviderOwnedWhenSourceExists
SeedFallback
ConflictFail
ConflictWarnAndKeepFrontend
```

RADICACION:

```text
ID_TIPODOCUMENTO -> FrontendOwned
TIPODOCUMENTO -> FrontendOwned
IdTipoDocumento -> FrontendOwned
NombreTipoDocumento -> FrontendOwned

ID_AREA -> ProviderOwnedWhenSourceExists
ID_SERIE -> ProviderOwnedWhenSourceExists
ID_SUB_SERIE -> ProviderOwnedWhenSourceExists
NOMBREAREA -> ProviderOwnedWhenSourceExists
NOMBRESERIE -> ProviderOwnedWhenSourceExists
NOMBRESUBSERIE -> ProviderOwnedWhenSourceExists
```

## FLUJO OFICIAL

```text
RequestIndexSeed
  -> normalize seed fields
StorageCabinetIndexResolution
  -> normalize provider fields
OwnershipPolicy
  -> decide precedence
Merge
  -> EffectiveCamposIndexacion
CabinetIndexValidationService
  -> validate final fields
```

## REGLAS DE MERGE

1. Si campo es `FrontendOwned`, gana seed frontend.
2. Si campo es `ProviderOwned`, gana provider.
3. Si campo es `ProviderOwnedWhenSourceExists` y provider trae valor, gana provider.
4. Si provider no trae valor, seed puede completar si la politica lo permite.
5. Si campo obligatorio queda vacio, falla validacion final.
6. Si hay duplicado por columna fisica, falla o se resuelve por politica explicita.
7. Si RADICACION intenta pisar tipo documental, conservar frontend y registrar warning.

## RUNTIME VALIDATION OBLIGATORIA

Validar:

- seed null;
- resolution null;
- fields null;
- field sin nombre logico y sin columna fisica;
- ownership desconocido;
- provider field duplicado;
- seed field duplicado;
- conflicto critico sin politica;
- resultado efectivo vacio;
- campos obligatorios no presentes;
- tipo incompatible con metadata.

## OBSERVABILIDAD OBLIGATORIA

Logs Information:

- merge started;
- ownership policy loaded;
- merge completed.

Logs Warning:

- frontend-owned protected;
- provider field ignored;
- seed fallback used;
- optional field missing.

Logs Error:

- duplicate fields;
- missing required fields;
- invalid ownership policy;
- validation fail.

Campos minimos:

```text
requestId
providerName
cabinetName
sourceModule
seedFields
providerFields
effectiveFields
warningsCount
durationMs
```

## PRUEBAS OBLIGATORIAS

1. RADICACION conserva `IdTipoDocumento` del frontend.
2. RADICACION conserva `NombreTipoDocumento` del frontend.
3. Provider completa area/serie/subserie.
4. Seed completa faltantes permitidos.
5. Campo obligatorio vacio falla.
6. Duplicado fisico falla controlado.
7. Provider-wins se conserva para provider no RADICACION.
8. Warning no bloquea.
9. ValidationService recibe campos efectivos.

## DOCUMENTACION TECNICA OBLIGATORIA

Crear:

```text
01-Arquitectura.md
02-Ownership-Policy.md
03-Diagrama-Merge.md
04-Diagrama-Clases.md
05-Pruebas.md
06-Changelog.md
```

## CRITERIOS DE ACEPTACION

- Merge deterministico.
- Tipo documental frontend-owned protegido.
- Campos provider-owned condicionales soportados.
- `EffectiveCamposIndexacion` generado.
- Validacion final ejecutable sobre campos efectivos.
- Tests verdes.
- Documentacion creada.

## INSTRUCCION FINAL

Implementar la politica de merge y validacion de campos gobernados para RADICACION, protegiendo tipo documental del frontend y permitiendo que provider complete TRD heredable sin romper la regla general de provider-wins para otros providers.
