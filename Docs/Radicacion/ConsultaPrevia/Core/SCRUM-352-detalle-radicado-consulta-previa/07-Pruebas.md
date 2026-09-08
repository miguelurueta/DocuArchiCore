# Pruebas

## Build

Comando:

```powershell
dotnet build ..\DocuArchi.Api\DocuArchi.Api.csproj --no-restore
```

Resultado: PASS, 0 errores. Advertencias preexistentes de nulabilidad y NU1903.

## Unit/Focal

Comando:

```powershell
dotnet test tests\TramiteDiasVencimiento.Tests\TramiteDiasVencimiento.Tests.csproj --filter "ConsultaPreviaRadicado" --no-restore
```

Resultado: PASS, 28/28.

## E2E Real

Comando:

```powershell
$env:RUN_CONSULTA_PREVIA_DETALLE_LIVE_E2E='1'
$env:CONSULTA_PREVIA_BASE_URL='http://localhost:5000'
npm.cmd --prefix Tools/e2e-agent test -- test/consultaPreviaRadicadoDetalle.live.e2e.test.js
```

Resultado: PASS, 1/1.

Evidencia:
`Tools/e2e-agent/reports/consulta-previa-radicado-detalle/evidence-2026-07-29T14-43-55-910Z.json`

Datos reales:
- radicado: `2600466700062`
- idPlantilla: `67`
- tipo: `entrante`
- camposCount: `17`
- destacadosCount: `6`
- campo oculto validado: `GRUPOETNICO`

