## Tests Focales

Comando:

```powershell
dotnet test tests\TramiteDiasVencimiento.Tests\TramiteDiasVencimiento.Tests.csproj --filter "FullyQualifiedName~EnviarRadicadoPendiente|FullyQualifiedName~RadicacionPendientesController" --no-restore
```

Resultado: PASS, 19 tests, 0 fallidos, 0 omitidos.

Cobertura:

- Success `estado 0 -> 1`.
- Id invalido.
- Registro ya pendiente.
- Estado distinto de 0.
- Registro de otro usuario.
- Error repository sanitizado.
- Concurrencia/update con 0 filas.
- Claim `usuarioid` no numerico.
- Service error desde controller.
- Configuracion `QueryOptions` parametrizada para select/update.

## Build

Comando:

```powershell
dotnet build DocuArchiCore.sln --configuration Debug --no-restore
```

Resultado: PASS, 0 errores. Se mantienen warnings existentes del repositorio.

## E2E

Comando:

```powershell
$env:RUN_SCRUM321_ENVIAR_PENDIENTE_LIVE_E2E='1'
$env:E2E_BASE_URL='http://localhost:5024'
npm.cmd --prefix Tools/e2e-agent test -- test/scrum321EnviarPendienteRadicacion.live.e2e.test.js
```

Resultado: PASS, 1 test, 0 fallidos.

Evidencia: `Tools/e2e-agent/reports/scrum-321-enviar-pendiente-radicacion-live/summary.json`.

Datos reales usados:

| Campo | Valor |
|---|---|
| `idEstadoRadicado` | `197` |
| `consecutivoRadicado` | `2600466700013` |
| estado inicial | `0` |
| estado final | `1` |
| primer POST | `200`, `success=true` |
| segundo POST concurrencia/idempotencia estricta | `400`, `RADICACION_ENVIAR_PENDIENTE_ALREADY_PENDING` |

La prueba real valida login, consulta de estado activo, mutacion `0 -> 1` y rechazo de segunda ejecucion sobre el mismo registro.
