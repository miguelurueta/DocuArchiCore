# PROMPT ARQUITECTONICO - TICKET BE

# SCRUMCORE-[ID] - CONTRATO RADICACION SEED TRD

# ENTERPRISE FINAL - Request Seed + TRD Ownership + StorageContext Transport + No Regression

## ROL ESPERADO

Actua como Arquitecto de Software Senior Backend .NET especialista en:

- StorageEngineV2
- DocumentStorageOrchestrator
- Dynamic Cabinets
- Dynamic Indexes
- Cabinet Index Providers
- Clean Architecture
- DTO contracts
- Runtime Validation
- Dependency Injection
- Testing Enterprise
- Documentacion Tecnica

## CONTEXTO

Se esta preparando el primer provider real para RADICACION. El frontend puede enviar campos de indexacion como seed y tambien puede enviar un bloque TRD:

```json
{
  "Trd": {
    "IdArea": 0,
    "IdSerie": 0,
    "IdSubSerie": 0,
    "IdTipoDocumento": 0,
    "NombreArea": "string",
    "NombreSerie": "string",
    "NombreSubSerie": "string",
    "NombreTipoDocumento": "string"
  }
}
```

Regla aprobada:

```text
IdTipoDocumento y NombreTipoDocumento son propiedad del frontend.
El provider RADICACION no debe sobrescribirlos.
Area, serie y subserie pueden ser completadas por provider desde expediente o documento origen.
```

## OBJETIVO

Crear o ajustar el contrato interno para transportar seed de RADICACION hacia Cabinet Index Providers sin romper el flujo actual basado en `Command.CamposIndexacion`.

El resultado debe permitir que prompts posteriores implementen:

```text
Request -> RequestIndexSeed -> RadicacionCabinetIndexProvider -> StorageCabinetIndexResolution -> EffectiveCamposIndexacion
```

## RESTRICCIONES CRITICAS

PROHIBIDO:

- modificar controllers si el contrato actual ya puede transportar la informacion;
- modificar endpoints;
- modificar upload temporal;
- abrir transacciones;
- consultar base de datos;
- crear repositories;
- resolver provider;
- ejecutar `BuildAsync`;
- persistir indices;
- cambiar semantica del flujo sin provider.

OBLIGATORIO:

- mantener compatibilidad con `Command.CamposIndexacion`;
- modelar seed de TRD de forma explicita;
- distinguir campos frontend-owned y provider-owned;
- dejar runtime validation para seed null/incompleto;
- dejar tests del contrato/mapping;
- documentar el ticket.

## ESTRUCTURA AFECTADA

Models/DTOs candidatos:

```text
MiApp.DTOs/
MiApp.Models/Models/GestorDocumental/AlmacenamientoDocumental/
MiApp.Services/Service/GestorDocumental/AlmacenamientoDocumental/
```

Modificar solo si existe:

```text
StorageContext.cs
AlmacenarDocumentoRequest/Command equivalente
RequestIndexSeed.cs
StorageCabinetIndexResolution.cs
```

Docs:

```text
Docs/Architecture/Almacenamiento/CabinetIndexProviders/Tickets/SCRUMCORE-[ID]/
```

## CONTRATO ESPERADO

Agregar o ajustar modelos equivalentes:

```csharp
public sealed class RequestIndexSeed
{
    public IReadOnlyCollection<CampoIndexacionDto> CamposIndexacion { get; init; }
    public RequestTrdSeed? Trd { get; init; }
    public string? SourceModule { get; init; }
    public string? RequestId { get; init; }
}

public sealed class RequestTrdSeed
{
    public int IdArea { get; init; }
    public int IdSerie { get; init; }
    public int IdSubSerie { get; init; }
    public int IdTipoDocumento { get; init; }
    public string? NombreArea { get; init; }
    public string? NombreSerie { get; init; }
    public string? NombreSubSerie { get; init; }
    public string? NombreTipoDocumento { get; init; }
}
```

Si ya existen clases equivalentes, reutilizarlas y no duplicarlas.

## OWNERSHIP DE CAMPOS

Frontend-owned para RADICACION:

```text
IdTipoDocumento
NombreTipoDocumento
ID_TIPODOCUMENTO
TIPODOCUMENTO
```

Provider-owned condicional:

```text
IdArea
IdSerie
IdSubSerie
NombreArea
NombreSerie
NombreSubSerie
ID_AREA
ID_SERIE
ID_SUB_SERIE
NOMBREAREA
NOMBRESERIE
NOMBRESUBSERIE
```

Regla:

```text
El contrato debe permitir transportar ambos grupos sin resolver todavia la precedencia.
La precedencia se implementa en prompts posteriores.
```

## RUNTIME VALIDATION OBLIGATORIA

Validar:

- request null;
- seed null;
- `CamposIndexacion` null;
- `Trd` null cuando la politica RADICACION lo exija;
- `IdTipoDocumento <= 0` cuando sea obligatorio para gabinete;
- `NombreTipoDocumento` vacio cuando sea obligatorio para gabinete;
- strings con espacios solamente;
- nombres duplicados entre `CamposIndexacion` y `Trd`;
- `SourceModule` inconsistente.

Errores:

```text
usar Error Catalog existente si existe.
si no existe codigo especifico, documentar necesidad antes de crear uno nuevo.
```

## OBSERVABILIDAD

Logs Information:

- seed construido;
- TRD recibido;
- cantidad de campos seed.

Logs Warning:

- TRD ausente pero permitido;
- campos frontend-owned incompletos.

Campos minimos:

```text
requestId
sourceModule
hasTrdSeed
camposIndexacionCount
idTipoDocumento
nombreTipoDocumentoPresent
```

## PRUEBAS OBLIGATORIAS

1. Construye seed con `CamposIndexacion`.
2. Construye seed con `Trd`.
3. Conserva `IdTipoDocumento` y `NombreTipoDocumento`.
4. Permite area/serie/subserie vacios para ser completados por provider.
5. Falla controlado si TRD obligatorio no viene.
6. No cambia comportamiento cuando no hay provider.
7. Controller y endpoints permanecen intactos.

## DOCUMENTACION TECNICA OBLIGATORIA

Crear:

```text
Docs/Architecture/Almacenamiento/CabinetIndexProviders/Tickets/SCRUMCORE-[ID]/
```

Con:

```text
01-Arquitectura.md
02-Contrato-Seed-Trd.md
03-Diagrama-Secuencia.md
04-Diagrama-Clases.md
05-Pruebas.md
06-Changelog.md
```

Actualizar si aplica:

```text
Docs/Architecture/Almacenamiento/CabinetIndexProviders/Architecture/02-Arquitectura.md
Docs/Architecture/Almacenamiento/CabinetIndexProviders/Architecture/04-Diagrama-Clases.md
Docs/Architecture/Almacenamiento/CabinetIndexProviders/Architecture/05-Diagramas-Secuencia.md
```

## CRITERIOS DE ACEPTACION

- Seed TRD modelado.
- Campos frontend-owned identificables.
- Campos provider-owned condicionales identificables.
- `StorageContext` o equivalente puede transportar el seed.
- Flujo actual sin provider no cambia.
- Tests verdes.
- Documentacion creada.

## INSTRUCCION FINAL

Implementar el contrato de seed RADICACION y TRD como insumo pre-transaccion para Cabinet Index Providers, dejando claro que `IdTipoDocumento` y `NombreTipoDocumento` pertenecen al frontend y que area/serie/subserie quedan disponibles para resolucion posterior por provider.

