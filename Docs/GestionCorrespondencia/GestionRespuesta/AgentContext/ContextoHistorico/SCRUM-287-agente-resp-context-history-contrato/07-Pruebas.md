# Pruebas

## Build

```powershell
dotnet build DocuArchi.Api.csproj
```

Resultado: exitoso, 0 errores. Se mantienen advertencias existentes del proyecto.

## Pruebas Focales

```powershell
dotnet test tests/TramiteDiasVencimiento.Tests/TramiteDiasVencimiento.Tests.csproj --filter "RespuestaHistoricalContext"
```

Resultado: no ejecutable por bloqueo de compilacion preexistente en `EmailContractsTests.cs`.

Errores no relacionados:

- `MiApp.DTOs.DTOs.Email` no existe.
- `MiApp.Models.Models.Email` no existe.

## Pruebas Agregadas

- `RespuestaHistoricalContextServiceTests`
- `RespuestaHistoricalContextDependencyInjectionTests`

Cubren:

- request nulo.
- request sin filtros.
- limites estrictos cuando solo llega `tramiteDocumento`.
- contexto vacio con `success=true`.
- registro DI del service y repository.
