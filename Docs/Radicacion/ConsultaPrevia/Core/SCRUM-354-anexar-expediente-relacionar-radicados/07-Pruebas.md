# Pruebas

## Build

Comando:

```powershell
dotnet build DocuArchiCore.sln
```

Resultado: correcto, 0 errores.

## Tests Focales

Comando:

```powershell
dotnet test tests\TramiteDiasVencimiento.Tests\TramiteDiasVencimiento.Tests.csproj --filter "ConsultaPreviaRadicado"
```

Resultado: 42 pruebas superadas, 0 fallos.

Cobertura agregada:

- Dry-run de anexar expediente.
- Permiso insuficiente 403.
- Duplicado controlado con `duplicadoEvitado=true`.
- Validación de modo y tipo de relación.
- DI del repository de acciones.

## E2E Real

Comando:

```powershell
$env:RUN_CONSULTA_PREVIA_ACCIONES_LIVE_E2E='1'
$env:E2E_BASE_URL='http://localhost:5288'
npm.cmd --prefix Tools/e2e-agent test -- test/consultaPreviaRadicadoAcciones.live.e2e.test.js
```

Resultado: 1 prueba superada, 0 fallos.

Evidencia:

`Tools/e2e-agent/reports/consulta-previa-radicado-acciones/evidence-2026-07-30T00-58-49-931Z.json`

Datos reales:

| Campo | Valor |
|---|---|
| radicadoOrigen | `2500466700033` |
| idRadicadoOrigen | `852` |
| idPlantillaOrigen | `67` |
| idExpediente | `526` |
| expediente | `Egresos mayo 16-31 2025` |
| radicadoDestino | `2500496700032` |
| idRadicadoDestino | `851` |
| idPlantillaDestino | `67` |

Validaciones negativas reales:

| Escenario | Status |
|---|---|
| modo invalido | 400 |
| radicado origen inexistente | 404 |
| sin token | 401 |
| duplicado controlado | 200 con `duplicadoEvitado=true` |
| sin defaulalias | bloqueado sin fixture JWT específico |

