# Cambios Tecnicos

## MiApp.Services

- `Service/Radicacion/Tramite/Configuracion/RadicacionCamposFijosOptions.cs`
- `Service/Radicacion/Tramite/Configuracion/IRadicacionCampoFijoPolicyService.cs`
- `Service/Radicacion/Tramite/Configuracion/RadicacionCampoFijoPolicyService.cs`
- `Service/Radicacion/Tramite/ValidaDimensionCamposService.cs`
- `Service/Radicacion/PlantillaRadicado/PlantillaRadicacionL.cs`

La politica central resuelve nombre canonico, alias y longitud funcional. `ValidaDimensionCamposService` usa `Math.Min(longitudFisica, longitudFuncional)` cuando el campo esta gobernado por configuracion. `PlantillaRadicacionL` usa la misma politica para poblar `max_leng_campo` de `ASUNTO` y `ANEXOS_COR`.

## DocuArchi.Api

- `Infrastructure/DependencyInjection/RadicacionServiceCollectionExtensions.cs`
- `Program.cs`
- `appsettings.json`
- `appsettings.Development.json`

`Program.cs` queda limitado a registrar el modulo con `builder.Services.AddRadicacionCore(builder.Configuration)`.

## Contratos

No se modifica el request de radicacion ni la estructura del endpoint existente que entrega el formulario. El frontend sigue enviando `ASUNTO` y `ANEXOS_COR`.
