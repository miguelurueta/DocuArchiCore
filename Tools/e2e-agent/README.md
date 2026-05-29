# DocuArchi E2E Agent

CLI tecnico para descubrir y probar APIs de `DocuArchi.Api` desde Swagger/OpenAPI con JWT, probes seguros, planner generico de flows y reportes JSON/HTML.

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

## Motor generico de flows

El unico paso fijo del motor es el login JWT. Despues lee Swagger/OpenAPI e intenta construir un plan generico desde rutas, tags, parametros, schemas y respuestas. No hay flows hardcodeados por controller.

Planear sin ejecutar negocio:

```bash
npm.cmd --prefix Tools/e2e-agent run e2e-agent -- --config config.local.json --flow auto --dry-run
```

Ejecutar flow generico sin preguntas:

```bash
npm.cmd --prefix Tools/e2e-agent run e2e-agent -- --config config.local.json --flow auto --no-interactive
```

Permitir `POST`, `PUT` y `PATCH` del flow:

```bash
npm.cmd --prefix Tools/e2e-agent run e2e-agent -- --config config.local.json --flow auto --allow-mutations --no-interactive
```

Concurrencia:

```bash
npm.cmd --prefix Tools/e2e-agent run e2e-agent -- --config config.local.json --flow auto --concurrency 20 --duration 30s --no-interactive
```

## Guias tecnicas

Para evitar que este README crezca demasiado, las guias largas viven en `docs/`:

- [Configuracion y comandos](docs/CONFIGURACION.md)
- [Ejemplo real: AlmacenamientoDocumentalController](docs/ALMACENAMIENTO_DOCUMENTAL.md)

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
- `needs_input`
- `blocked_by_policy`
- `fixture_missing`

## Exit codes

```text
0 = passed
1 = fallas criticas de ejecucion
2 = error de config, auth inicial o swagger
3 = needs_input en modo --no-interactive
```

## Seguridad

El agente no guarda passwords, JWT completo, headers Authorization, cookies ni connection strings en reportes. `DELETE` no se ejecuta por defecto cuando `allowDestructiveMethods=false`.

## Reportes

Cada ejecucion genera:

```text
Tools/e2e-agent/reports/api-probe-{timestamp}.summary.json
Tools/e2e-agent/reports/api-probe-{timestamp}.report.html
Tools/e2e-agent/reports/api-e2e-{flow}-{timestamp}.summary.json
Tools/e2e-agent/reports/api-e2e-{flow}-{timestamp}.report.html
```

## Flows de negocio

Los flows pueden ser inferidos con `--flow auto` o declarados en `config.local.json`. `almacenamiento-documental` es solo un ejemplo de flujo inferible/declarativo, no un modulo fijo del agente:

```text
init upload -> upload chunk -> status -> complete -> almacenar documento
```
