# Contratos

## Contratos publicos

No cambian:

- Endpoints HTTP.
- Rutas.
- DTOs publicos.
- JSON request.
- JSON response.
- `AppResponses`.
- Swagger.

## Contratos internos

### CabinetIndexProviderExecutionContext

Ruta:

```text
MiApp.Models/Models/GestorDocumental/AlmacenamientoDocumental/CabinetIndexProviders/CabinetIndexProviderExecutionContext.cs
```

Campo agregado:

| Propiedad | Tipo | Obligatorio | Motivo |
| --- | --- | --- | --- |
| `DefaultDbAlias` | `string?` | Runtime para RADICACION | Permite que el provider consuma el source service sin depender de sesion ni controller. |

La propiedad es opcional en el modelo para no romper inicializadores existentes. El provider RADICACION la valida como obligatoria durante ejecucion.

### StorageCabinetIndexResolution

Se preserva el contrato existente. El provider retorna:

| Propiedad | Valor |
| --- | --- |
| `ProviderName` | `RadicacionCabinetIndexProvider` |
| `ProviderVersion` | `1.0.0` |
| `CabinetName` | Nombre gabinete del contexto |
| `SourceModule` | `RADICACION` |
| `Fields` | Campos TRD efectivos |
| `Warnings` | Advertencias no bloqueantes |

## Reglas de frontera

- `MiApp.Services` consume source services.
- `MiApp.Repository` no cambia en SCRUM-280.
- `DocuArchi.Api` solo registra DI en `AddStorageEngine(...)`.
- `Program.cs` no recibe registros directos.

