# Pruebas

## dotnet build

El comando `dotnet test` ejecutado compilo `MiApp.DTOs`, `MiApp.Repository`, `MiApp.Services`, `DocuArchi.Api` y el proyecto de pruebas.

## dotnet test

```powershell
dotnet test tests\TramiteDiasVencimiento.Tests\TramiteDiasVencimiento.Tests.csproj --no-restore --filter "TercerosPlantillaValidacion|TercerosPlantillaUbicacion"
```

## Resultado

- Total: 56
- Superado: 56
- Fallidas: 0
- Omitidas: 0

## Evidencia

La salida de consola mostro `Correctas! - Con error: 0, Superado: 56, Omitido: 0`.

## E2E

No ejecutado. Requiere API levantada, JWT valido, catalogos reales y base de datos con `Habilita_Ubicacion`. Se deja como riesgo residual no bloqueante por falta de entorno end-to-end en esta sesion.
