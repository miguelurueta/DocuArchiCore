# Pruebas

## Build

```powershell
dotnet build DocuArchiCore.sln --configuration Debug --no-restore
```

Resultado: PASS, 0 errores.

## Tests Focales

```powershell
dotnet test tests\TramiteDiasVencimiento.Tests\TramiteDiasVencimiento.Tests.csproj --filter "FullyQualifiedName~RadicacionPendienteEstadoActivo|FullyQualifiedName~RadicacionPendientesController"
```

Resultado: PASS, 11 pruebas.

## E2E Real

```powershell
$env:RUN_SCRUM319_ESTADO_ACTIVO_LIVE_E2E='1'
$env:E2E_BASE_URL='http://localhost:5022'
npm.cmd --prefix Tools/e2e-agent test -- test/scrum319EstadoActivoRadicacion.live.e2e.test.js
```

Resultado: PASS, 1 prueba.

Evidencia: `Tools/e2e-agent/reports/scrum-319-estado-activo-radicacion-live/summary.json`.

Datos reales observados:

- `idEstadoRadicado=197`
- `consecutivoRadicado=2600466700013`
- `idTareaWorkflow=945`
- `estadoActual=0`
- `destinoPostRegistro=documentos`
- `metaStatus=multiple-active-warning`
