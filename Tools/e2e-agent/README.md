# DocuArchi E2E Agent

CLI tecnico para descubrir y probar APIs de `DocuArchi.Api` desde Swagger/OpenAPI con JWT, probes seguros y reportes JSON/HTML.

## Instalacion

Desde la raiz del repo:

```bash
npm.cmd --prefix Tools/e2e-agent install
```

Tambien funciona en entornos donde `npm` no este bloqueado por PowerShell:

```bash
npm --prefix Tools/e2e-agent install
```

## Configuracion

Copie el archivo de ejemplo:

```bash
copy Tools\e2e-agent\config.local.example.json Tools\e2e-agent\config.local.json
```

Defina credenciales fuera de git:

```powershell
$env:E2E_USER="usuario.prueba"
$env:E2E_PASSWORD="password"
```

`config.local.json`, `.env`, `reports/` y `.tmp/` estan ignorados por git.

## Probe

```bash
npm.cmd --prefix Tools/e2e-agent run probe -- --config config.local.json
```

Desde la carpeta del agente:

```bash
cd Tools/e2e-agent
npm run probe -- --config config.local.json
```

## Dry run

```bash
npm.cmd --prefix Tools/e2e-agent run probe -- --config config.local.json --dry-run
```

Dry-run autentica, lee Swagger y clasifica endpoints, pero no llama endpoints de negocio descubiertos.

## Clasificaciones

- `passed`
- `warning`
- `business_or_validation`
- `auth_failed`
- `unexpected_500`
- `not_executable`
- `swagger_error`
- `missing_path_param`
- `unsupported_content_type`
- `missing_required_schema`

## Exit codes

```text
0 = passed
1 = fallas criticas de ejecucion
2 = error de config, auth inicial o swagger
```

## Seguridad

El agente no guarda passwords, JWT completo, headers Authorization, cookies ni connection strings en reportes. `DELETE` no se ejecuta por defecto cuando `allowDestructiveMethods=false`.

## Reportes

Cada ejecucion genera:

```text
Tools/e2e-agent/reports/api-probe-{timestamp}.summary.json
Tools/e2e-agent/reports/api-probe-{timestamp}.report.html
```

## Extension futura: almacenamiento documental

El MVP no implementa flujos reales de negocio. Un futuro flujo `almacenamiento-documental` deberia deducir y ejecutar:

```text
init upload -> upload chunk -> status -> complete -> almacenar documento
```

Uso esperado futuro:

```bash
npm run e2e-agent -- --flow almacenamiento-documental --env local
```

Ese flujo futuro debera manejar fixtures, calculo de SHA256, chunks binarios, datos de negocio, limpieza segura y reporte de recursos creados.
