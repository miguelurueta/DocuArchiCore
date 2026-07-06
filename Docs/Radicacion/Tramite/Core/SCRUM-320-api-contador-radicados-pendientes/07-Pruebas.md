# Pruebas

## Tests Focales

Comando:

```powershell
dotnet test tests\TramiteDiasVencimiento.Tests\TramiteDiasVencimiento.Tests.csproj --filter "FullyQualifiedName~RadicacionPendientesContador|FullyQualifiedName~RadicacionPendientesController"
```

Resultado:

- 15 passed
- 0 failed
- 0 skipped

Cobertura:

- Repository configura `COUNT(*) AS TotalPendientes`.
- Repository usa `RawParameters`.
- Repository no consulta Dapper si falta alias.
- Service retorna total positivo.
- Service retorna cero como success.
- Service sanitiza errores.
- Service valida usuario radicador y plantilla.
- Controller retorna OK.
- Controller retorna BadRequest por claim invalido.
- Controller retorna BadRequest si service falla.

## Build

Comando:

```powershell
dotnet build DocuArchiCore.sln --configuration Debug --no-restore
```

Resultado:

- Build correcto.
- 0 errores.
- Warnings existentes del repositorio.

## E2E Real

Comando:

```powershell
$env:RUN_SCRUM320_CONTADOR_PENDIENTES_LIVE_E2E='1'
$env:E2E_BASE_URL='http://localhost:5022'
npm.cmd --prefix Tools/e2e-agent test -- test/scrum320ContadorPendientesRadicacion.live.e2e.test.js
```

Resultado:

- 1 passed
- 0 failed

Evidencia:

`Tools/e2e-agent/reports/scrum-320-contador-pendientes-radicacion-live/summary.json`

Datos reales:

- `httpStatus=200`
- `success=true`
- `message=YES`
- `totalPendientes=58`
- `requestId=0HNMRLS792Q8T:00000002`
