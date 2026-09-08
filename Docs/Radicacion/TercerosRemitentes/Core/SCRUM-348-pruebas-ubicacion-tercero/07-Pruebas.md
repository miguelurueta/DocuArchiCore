# Pruebas

## Build

```powershell
dotnet build tests\TramiteDiasVencimiento.Tests\TramiteDiasVencimiento.Tests.csproj --no-restore
```

Resultado: compilacion correcta, 0 errores.

## Tests Focales

```powershell
dotnet test tests\TramiteDiasVencimiento.Tests\TramiteDiasVencimiento.Tests.csproj --no-restore --filter "TercerosPlantillaValidacion|TercerosPlantillaUbicacion"
```

Resultado:

- Estado: PASS
- Total: 68
- Superado: 68
- Error: 0
- Omitido: 0
- Duracion reportada: 311 ms

## Cobertura Agregada

- `TercerosPlantillaUbicacionContractTests`
  - Controller con `[ApiController]`, `[Authorize]` y ruta base.
  - Endpoints de ubicacion con `ProducesResponseType` 200/400/500.
  - Contrato JSON de `AppResponses<TerceroFormularioResponseDto>` con `ubicacion`.
  - DTOs modernos sin nombres `drowlist` ni `campo_tip`.

- `TercerosPlantillaUbicacionDebtGuardTests`
  - Bloquea `FindControl`, `UpdatePanel`, `Hidden`, `HiddenField`, `HtmlInputHidden`, `DropDownList`, `drowlist`, `drowlis` y funciones legacy de cascadas en codigo productivo moderno.
  - Verifica que `Program.cs` use extension method modular y no registros individuales del modulo.
  - Permite `departemento` solo como compatibilidad localizada, no como nombre moderno de clase/metodo/DTO.

- `TercerosPlantillaUbicacionServiceTests`
  - `idScript <= 0`.
  - `idPais <= 0`.
  - `idDepartamento <= 0`.
  - Ubicacion habilitada sin campos visibles.
  - Valor historico inexistente conserva `valorActual` y no inventa `idValorActual`.

## E2E

SCRUM-348 no agrega API ni cambia comportamiento productivo. La E2E real de SCRUM-347 sigue siendo la evidencia end-to-end de la funcionalidad:

`Tools/e2e-agent/test/scrum347TercerosUbicacion.live.e2e.test.js`

Evidencia previa: `Tools/e2e-agent/reports/scrum-347-terceros-ubicacion-live/summary.json`.
