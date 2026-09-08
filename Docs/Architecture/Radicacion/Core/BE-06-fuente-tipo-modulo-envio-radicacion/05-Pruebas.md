# Pruebas

## Unitarias y repository

Comando ejecutado:

```powershell
dotnet test tests\TramiteDiasVencimiento.Tests\TramiteDiasVencimiento.Tests.csproj --filter "RegistroRadicacionPolicyServiceTests|RegistrarRadicacionEntranteRepositoryTransactionTests"
```

Resultado:

- 29 pruebas superadas.
- 0 fallidas.
- 0 omitidas.

Casos cubiertos:

- `util_tipo_modulo_envio = 2` y `tipoModuloRadicacion = 1` ejecuta Q08.
- `util_tipo_modulo_envio = 3` y `tipoModuloRadicacion = 1` ejecuta Q08.
- `util_tipo_modulo_envio = 1` y `tipoModuloRadicacion = 2` no ejecuta Q08.
- `util_tipo_modulo_envio = 0` y `tipoModuloRadicacion = 2` ejecuta Q08 por fallback.
- `citaEstructuraTipoDoEntrante = null` usa fallback compatible.
- `request = null` usa backend cuando existe.

## E2E live

Archivo:

`Tools/e2e-agent/test/scrum329TipoModuloEnvioRadicacion.live.e2e.test.js`

La prueba queda creada, pero no se ejecuta por defecto. Requiere:

- `RUN_SCRUM329_LIVE_E2E=1`
- `E2E_USER`
- `E2E_PASSWORD`
- `SCRUM329_MYSQL_CONNECTION_STRING` o `MySqlConnection_DA` en appsettings local.
- `Radicacion:E2ERequestDump:Enabled = false`

La prueba realiza login/JWT real, envia request equivalente al frontend con `tipoModuloRadicacion=1`, valida que el tipo documental tenga `util_tipo_modulo_envio = 2/3`, ejecuta radicacion real y verifica registros en:

- `ra_rad_estados_modulo_radicacion`
- `ra_registro_general_radicacion`

Luego intenta limpieza controlada de registros relacionados y escribe evidencia JSON en:

`Tools/e2e-agent/reports/scrum-329-tipo-modulo-envio-radicacion-live/summary.json`

## E2E no-live

Comando ejecutado:

```powershell
npm.cmd --prefix Tools/e2e-agent test -- --test-name-pattern "SCRUM-329"
```

Resultado: exitoso. Las pruebas SCRUM-329 live quedan omitidas sin bandera explicita.
