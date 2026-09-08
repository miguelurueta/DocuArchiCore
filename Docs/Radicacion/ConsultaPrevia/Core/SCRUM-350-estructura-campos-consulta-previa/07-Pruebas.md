# Pruebas

## Comandos Requeridos

```powershell
dotnet build DocuArchiCore.sln
dotnet test tests/TramiteDiasVencimiento.Tests/TramiteDiasVencimiento.Tests.csproj --filter "ConsultaPreviaRadicado"
openspec.cmd validate scrum-350-api-campos-radicacion-consulta-previa --strict
npm.cmd --prefix Tools/e2e-agent test -- test/consultaPreviaRadicadoEstructura.live.e2e.test.js
```

## Evidencia Actual

| Comando | Resultado | Nota |
|---|---|---|
| `openspec.cmd validate scrum-350-api-campos-radicacion-consulta-previa --strict` | PASS | Ejecutado durante preparacion de artefactos OpenSpec |
| `dotnet build DocuArchiCore.sln` | PASS | Ejecutado con permisos elevados para permitir escritura en `bin/obj` de repos hermanos. 523 warnings preexistentes, 0 errores. |
| `dotnet test tests\TramiteDiasVencimiento.Tests\TramiteDiasVencimiento.Tests.csproj --filter "ConsultaPreviaRadicado"` | PASS | 6 tests pass, 0 failed, 0 skipped. Incluye service, controller, DI y sanitizacion. |
| `npm.cmd --prefix Tools/e2e-agent test -- test/consultaPreviaRadicadoEstructura.live.e2e.test.js` | PASS live real | Ejecutada contra API local `http://localhost:5000`, JWT real, DB real y plantilla `67`. Evidencia `Tools/e2e-agent/reports/consulta-previa-radicado-estructura/evidence-2026-07-26T22-55-31-204Z.json`. Retorna 17 campos: 10 fijos y 7 de plantilla. |

## Resultado E2E Live

- `login.statusCode`: 200.
- Endpoint: `/api/radicacion/consulta-previa/plantillas/67/estructura?tipo=entrante`.
- `statusCode`: 200.
- `success`: true.
- `cantidadCampos`: 17.
- `cantidadCamposFijos`: 10.
- `cantidadCamposPlantilla`: 7.
- Validaciones negativas: `idPlantilla <= 0` retorna 400, `tipo` invalido retorna 400, sin token retorna 401.

## Evidencia

```text
Tools/e2e-agent/reports/consulta-previa-radicado-estructura/evidence-2026-07-26T22-55-31-204Z.json
```

## Comando De Reejecucion

```powershell
$env:RUN_SCRUM350_LIVE_E2E='1'
$env:E2E_BASE_URL='http://localhost:5000'
$env:CONSULTA_PREVIA_TIPO='entrante'
npm.cmd --prefix Tools/e2e-agent test -- test/consultaPreviaRadicadoEstructura.live.e2e.test.js
```
