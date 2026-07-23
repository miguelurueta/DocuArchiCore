# Pruebas

## Comando Ejecutado

```powershell
dotnet test tests\TramiteDiasVencimiento.Tests\TramiteDiasVencimiento.Tests.csproj --filter "FullyQualifiedName~TercerosPlantillaValidacion"
```

Resultado: 49/49 pruebas correctas.

## Cobertura

| Prueba | Cobertura |
|---|---|
| `TercerosPlantillaValidacionControllerTests` | claims, permisos, formulario, autocomplete, CRUD |
| `TercerosPlantillaValidacionServiceTests` | formulario y metadata con permisos inyectados |
| `TercerosPlantillaValidacionDependencyInjectionTests` | registro de service, permission service y repository |

## Warnings Observados

- `NU1900`: no se pudo consultar vulnerabilidades NuGet por restriccion de red.
- `NU1903`: vulnerabilidad conocida en `Microsoft.OpenApi 2.3.0`, preexistente.
- Warnings de nullability preexistentes en varios DTOs/controllers.

## E2E

Comando ejecutado:

```powershell
npm.cmd --prefix Tools/e2e-agent test -- test/scrum332TercerosFormulario.live.e2e.test.js test/scrum336TercerosAutocomplete.live.e2e.test.js
```

Resultado: 2 pruebas live relacionadas omitidas por no tener `RUN_SCRUM332_LIVE_E2E=1`, `RUN_SCRUM336_LIVE_E2E=1` ni DB real habilitada.

Cobertura alternativa: pruebas focales con mocks sobre API, servicio, DI y contrato de permisos.
