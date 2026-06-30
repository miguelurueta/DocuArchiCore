# Pruebas

## Unitarias Y Focales

Comando ejecutado:

```powershell
dotnet test tests\TramiteDiasVencimiento.Tests\TramiteDiasVencimiento.Tests.csproj --filter "TipologiasDocumentales|ContextoTipologiaResolver|SolicitaListaTipologiasDocumentales"
```

Resultado:

```text
40 superadas, 0 fallidas, 0 omitidas
```

## Casos Obligatorios

| Caso | Parametros | Resultado esperado |
|---|---|---|
| Workflow sin ruta | `contexto=WORKFLOW`, `idTareaWf=156` | Resuelve `idRutaWf` desde `INICIO_TAREAS_WORKFLOW` |
| Workflow ruta cero | `contexto=WORKFLOW`, `idTareaWf=156`, `idRutaWf=0` | Igual a omitir `idRutaWf` |
| Workflow ruta correcta | `contexto=WORKFLOW`, `idTareaWf=156`, `idRutaWf=9` | Continua resolucion y retorna tipologias |
| Workflow ruta inconsistente | `contexto=WORKFLOW`, `idTareaWf=156`, `idRutaWf=999999` | Error `TIPDOC-WF-ROUTE-MISMATCH` |
| Workflow tarea sin ruta | `contexto=WORKFLOW`, `idTareaWf` sin ruta | Error `TIPDOC-WF-ROUTE-NOT-RESOLVED` |
| Directo por tramite | `contexto=WORKFLOW`, `idTipoTramite > 0` | No consulta ruta por tarea |

## E2E Viva

Archivo:

```text
Tools/e2e-agent/test/tipologiasContextoResolver.live.e2e.test.js
```

Con `RUN_TIPDOC_CONTEXT_LIVE_E2E=1`, los escenarios de workflow sin ruta, ruta cero, ruta correcta y ruta inconsistente son obligatorios. No se acepta evidencia skipped para cerrar el cambio.

Comando ejecutado:

```powershell
$env:RUN_TIPDOC_CONTEXT_LIVE_E2E='1'
$env:TIPDOC_E2E_ID_TAREA_WF='156'
$env:TIPDOC_E2E_ID_RUTA_WF='9'
$env:TIPDOC_E2E_ID_RUTA_WF_INVALID='999999'
$env:TIPDOC_E2E_RADICADO_EXTERNO='S001541210'
$env:TIPDOC_E2E_MATRICULA='213876'
$env:TIPDOC_E2E_NOMBRE_GABINETE='MERCANTIL'
npm.cmd --prefix Tools\e2e-agent run test -- test\tipologiasContextoResolver.live.e2e.test.js
```

Resultado:

```text
pass 1
fail 0
skipped 0
duration_ms 3335.4741
```

Evidencia generada:

```text
Tools/e2e-agent/reports/tipologias-contexto-resolver-live/summary.json
```

| Escenario | HTTP | `success` | Filas/Codigo |
|---|---:|---|---|
| `workflow-sin-idTipoTramite-solo-idTareaWf` | 200 | `true` | 2 filas |
| `workflow-sin-idTipoTramite-idRutaWf-cero` | 200 | `true` | 2 filas |
| `workflow-sin-idTipoTramite-idRutaWf-correcto` | 200 | `true` | 2 filas |
| `workflow-ruta-inconsistente` | 400 | `false` | `TIPDOC-WF-ROUTE-MISMATCH` |
| `radicado-externo-expediente` | 200 | `true` | 26 filas |
| `sii-cache-expediente` | 200 | `true` | 26 filas |
| `error-controlado-workflow-sin-datos` | 400 | `false` | `TIPDOC-CTX-NOT-RESOLVED` |
