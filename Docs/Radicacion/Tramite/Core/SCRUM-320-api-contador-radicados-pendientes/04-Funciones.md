# Funciones

## RadicacionPendientesController.Contador

Ruta: `DocuArchi.Api/Controllers/Radicacion/Tramite/RadicacionPendientesController.cs`

Firma:

```csharp
Task<ActionResult<AppResponses<RadicacionPendientesContadorDto>>> Contador()
```

Responsabilidad: validar claims, construir `requestId`, delegar al service y mapear `success=false` a `BadRequest`.

Parametros: no recibe body/query. Usa claims `defaulalias` y `usuarioid`.

Retorno: `AppResponses<RadicacionPendientesContadorDto>`.

Errores: claim faltante, usuario no numerico, error controlado del service, error inesperado sanitizado.

## RadicacionPendientesContadorService.SolicitaTotalPendientes

Ruta: `MiApp.Services/Service/Radicacion/Tramite/RadicacionPendientesContadorService.cs`

Firma:

```csharp
Task<AppResponses<RadicacionPendientesContadorDto>> SolicitaTotalPendientes(
    int idUsuarioGestion,
    string defaultDbAlias,
    string? requestId = null)
```

Responsabilidad: validar entradas, resolver usuario radicador, resolver plantilla default, llamar repository y mapear total.

Dependencias:

- `IRemitDestInternoR`
- `ISystemPlantillaRadicadoR`
- `IRadicacionPendientesContadorRepository`

## RadicacionPendientesContadorRepository.SolicitaTotalPendientes

Ruta: `MiApp.Repository/Repositorio/Radicador/Tramite/RadicacionPendientesContadorRepository.cs`

Firma:

```csharp
Task<AppResponses<int>> SolicitaTotalPendientes(
    int idPlantilla,
    int idUsuarioRadicacion,
    string defaultDbAlias)
```

Responsabilidad: ejecutar conteo directo parametrizado de pendientes `estado=1`.

Retorno: entero no negativo en `AppResponses<int>`.

Errores: alias faltante, error engine, excepcion sanitizada.

## RadicacionPendientesContadorDto

Ruta: `MiApp.DTOs/DTOs/Radicacion/Tramite/RadicacionPendientesContadorDto.cs`

Campos:

```csharp
int TotalPendientes
```
