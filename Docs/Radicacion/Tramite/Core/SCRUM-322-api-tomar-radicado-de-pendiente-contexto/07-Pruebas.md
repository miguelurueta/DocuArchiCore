# Pruebas

## Build

Comando:

```powershell
dotnet build DocuArchiCore.sln --configuration Debug --no-restore
```

Resultado: PASS, 0 errores. Warnings existentes del repo.

## Tests Focales

Comando:

```powershell
dotnet test tests\TramiteDiasVencimiento.Tests\TramiteDiasVencimiento.Tests.csproj --filter "FullyQualifiedName~TomarRadicadoPendiente|FullyQualifiedName~RadicacionPendientesController" --no-restore
```

Resultado: PASS, 22 passed, 0 failed, 0 skipped.

## E2E Real

Comando:

```powershell
$env:RUN_SCRUM322_TOMAR_PENDIENTE_LIVE_E2E='1'
$env:E2E_BASE_URL='http://localhost:5024'
npm.cmd --prefix Tools/e2e-agent test -- test/scrum322TomarPendienteRadicacion.live.e2e.test.js
```

Resultado final: PASS, 1 passed.

Evidencia: `Tools/e2e-agent/reports/scrum-322-tomar-pendiente-radicacion-live/summary.json`.

Datos reales finales:

- Login HTTP 200.
- Target: `idEstadoRadicado=1`, `idRadicado=551`, `consecutivoRadicado=2000466703307`, `idTareaWorkflow=670`.
- Preparacion real: `POST /enviar-pendiente` dejo el target en `estado=1`.
- `POST /tomar`: HTTP 200, `estadoAnterior=1`, `estadoActual=0`, `DestinoPostRegistro=documentos`.
- Segundo `POST /tomar`: HTTP 400, `RADICACION_TOMAR_PENDIENTE_ALREADY_ACTIVE`.
- `GET /estado-activo` final confirma `TieneActivoEstado0=true`.

Primera corrida E2E real tambien evidencio bloqueo por activo existente con `RADICACION_TOMAR_PENDIENTE_ACTIVE_EXISTS`; el ambiente tenia varios activos previos y se prepararon como pendientes reales antes de obtener el caso success final.
