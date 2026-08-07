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

## Continuidad SCRUM-365

La extensión de ruta Workflow se validó adicionalmente con 27 pruebas focales sin fallos,
compilación integral sin errores, Swagger de Radicación y E2E real. La E2E confirmó
`IdRutaWorkflow=9` en la raíz, alias legado `9` y ruta configurada `9`.

La evidencia detallada está en
[SCRUM-365/07-Pruebas.md](../SCRUM-365-correccion-estado-activo-ruta-workflow/07-Pruebas.md).
La validación local debe complementarse con CI y repetirse desde el artefacto mergeado.
