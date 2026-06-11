# PROMPT ARQUITECTONICO - TICKET BE

# SCRUMCORE-[ID] - RADICACIONCABINETINDEXPROVIDER

# ENTERPRISE FINAL - TRD Priority + Frontend Document Type Authority + Provider Resolution

## ROL ESPERADO

Actua como Arquitecto de Software Senior Backend .NET especialista en:

- StorageEngineV2
- Cabinet Index Providers
- Radicacion
- Dynamic Cabinets
- Dynamic Indexes
- Runtime Validation
- Clean Architecture
- Observabilidad Enterprise
- Testing Enterprise
- Documentacion Tecnica

## CONTEXTO

Ya deben existir o quedar disponibles por tickets previos:

```text
IStorageCabinetIndexProvider
StorageCabinetIndexResolution
RequestIndexSeed
RequestTrdSeed
IRadicacionCabinetIndexSourceRepository
IStorageGabineteMetadataProvider
StorageCabinetIndexProviderOptionsValidationService
```

Este ticket implementa el provider RADICACION.

No integra todavia el servicio RADICACION ni el punto de resolucion que invoca almacenamiento; ese trabajo pertenece al ticket de integracion acotada del servicio.

## OBJETIVO

Implementar:

```text
RadicacionCabinetIndexProvider
```

para construir una `StorageCabinetIndexResolution` aplicando la prioridad oficial:

```text
1. Expediente relacionado para TRD heredable.
2. Documento/radicado origen si no existe expediente.
3. Seed frontend para completar faltantes permitidos.
4. IdTipoDocumento y NombreTipoDocumento siempre desde frontend.
```

## RESTRICCIONES CRITICAS

PROHIBIDO:

- modificar controllers;
- modificar endpoints;
- modificar upload temporal;
- abrir transacciones;
- persistir;
- llamar APIs externas;
- crear repositories nuevos si ya existen los del ticket anterior;
- consultar SQL directamente desde el provider;
- ejecutar mas de un provider;
- ejecutar `BuildAsync` recursivamente;
- pisar `IdTipoDocumento`;
- pisar `NombreTipoDocumento`.

OBLIGATORIO:

- provider unico para RADICACION;
- fail-fast en configuracion invalida;
- warnings no bloqueantes cuando fuente opcional falte;
- trazabilidad de fuente por campo;
- tests de prioridad;
- documentacion por ticket.

## ESTRUCTURA AFECTADA

Services:

```text
MiApp.Services/Service/GestorDocumental/AlmacenamientoDocumental/CabinetIndexProviders/
```

Models:

```text
MiApp.Models/Models/GestorDocumental/AlmacenamientoDocumental/
```

DI:

```text
DocuArchi.Api/Program.cs
```

Tests:

```text
tests/TramiteDiasVencimiento.Tests/StorageEngine/CabinetIndexProviders/
```

Docs:

```text
Docs/Architecture/Almacenamiento/CabinetIndexProviders/Tickets/SCRUMCORE-[ID]/
```

## FLUJO OFICIAL DEL PROVIDER

```text
BuildAsync(context, seed)
  -> validate context
  -> validate RADICACION options
  -> validate frontend-owned document type seed
  -> try expediente source
      -> if found: use expediente TRD heredable
  -> if expediente not found:
      -> try documento origen source
      -> if found: use documento origen TRD heredable
  -> apply seed fallback for allowed empty fields
  -> force document type from frontend seed
  -> build StorageCabinetIndexResolution
  -> return resolution with warnings
```

## CAMPOS GOBERNADOS

Provider puede resolver:

```text
ID_AREA
ID_SERIE
ID_SUB_SERIE
NOMBREAREA
NOMBRESERIE
NOMBRESUBSERIE
```

Provider debe conservar desde frontend:

```text
ID_TIPODOCUMENTO
TIPODOCUMENTO
NombreTipoDocumento
IdTipoDocumento
```

Si documento origen trae:

```text
ID_TIPODOCUMENTO != seed.IdTipoDocumento
TIPODOCUMENTO != seed.NombreTipoDocumento
```

Resultado:

```text
NO bloquear por defecto.
NO sobrescribir.
Registrar warning tecnico con source=documento_origen_ignored_document_type.
```

## SALIDA ESPERADA

La resolucion debe incluir:

```text
ProviderName = RadicacionCabinetIndexProvider
ProviderVersion
CabinetName
SourceModule = RADICACION
Fields
Warnings
Diagnostics opcional
```

Cada field debe incluir:

```text
logicalName
physicalColumn
value
source
isRequired si aplica
ownership
```

Fuentes validas:

```text
EXPEDIENTE
DOCUMENTO_ORIGEN
REQUEST_SEED
RADICACION_PROVIDER
```

## RUNTIME VALIDATION OBLIGATORIA

Validar:

- `StorageContext` null;
- seed null;
- TRD seed null cuando document type obligatorio;
- `IdTipoDocumento <= 0`;
- `NombreTipoDocumento` vacio;
- gabinete destino vacio;
- metadata gabinete vacia;
- repository result null;
- result `Found=true` sin campos;
- fields duplicados por columna fisica;
- provider version vacia;
- source module distinto de RADICACION;
- warnings null si el contrato exige lista vacia;
- campos obligatorios sin valor despues del provider.

Errores:

```text
usar Error Catalog de Cabinet Index Providers.
no crear codigos equivalentes si ya existe uno.
```

## OBSERVABILIDAD OBLIGATORIA

Logs Information:

- provider start;
- expediente source checked;
- documento origen source checked;
- resolution built.

Logs Warning:

- expediente not found;
- documento origen not found;
- document type from documento origen ignored;
- optional field missing.

Logs Error:

- seed invalido;
- source inconsistente;
- resolution invalida.

Campos minimos:

```text
requestId
providerName
providerVersion
cabinetName
sourceModule
expedienteFound
documentoOrigenFound
fieldsResolved
warningsCount
durationMs
```

## PRUEBAS OBLIGATORIAS

1. Con expediente: area/serie/subserie vienen de expediente.
2. Con expediente: no consulta documento origen.
3. Sin expediente y con documento origen: area/serie/subserie vienen de documento origen.
4. Sin expediente ni documento origen: usa seed permitido.
5. `IdTipoDocumento` siempre queda desde frontend.
6. `NombreTipoDocumento` siempre queda desde frontend.
7. Documento origen con tipo distinto genera warning.
8. Seed sin tipo documental obligatorio falla.
9. Provider retorna warnings sin bloquear.
10. Provider no abre transaccion.
11. Provider no usa controller ni HTTP.

## DOCUMENTACION TECNICA OBLIGATORIA

Crear:

```text
01-Arquitectura.md
02-Prioridad-TRD.md
03-Diagrama-Secuencia.md
04-Diagrama-Clases.md
05-Runtime-Validation.md
06-Pruebas.md
07-Changelog.md
```

## CRITERIOS DE ACEPTACION

- `RadicacionCabinetIndexProvider` implementado.
- Prioridad expediente -> documento origen -> seed aplicada.
- Tipo documental frontend-owned preservado.
- Warnings no bloquean.
- Runtime validation implementada.
- Tests verdes.
- Documentacion creada.

## INSTRUCCION FINAL

Implementar `RadicacionCabinetIndexProvider` para construir indices de gabinete RADICACION antes de transaccion, heredando TRD desde expediente si existe, usando documento origen solo como fallback, y preservando siempre `IdTipoDocumento` y `NombreTipoDocumento` del frontend.
