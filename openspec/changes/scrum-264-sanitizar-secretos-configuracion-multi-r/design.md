## Context

- Jira issue key: SCRUM-264
- Jira summary: SANITIZAR-SECRETOS-CONFIGURACION-MULTI-REPO
- Jira URL: https://contasoftcompany.atlassian.net/browse/SCRUM-264
- Prompt base: `Docs/Architecture/MultiRepo/Prompts/PROMPT-07-sanitizar-secretos-y-configuracion-local-multi-repo.md`
- Auditoria base: `Docs/Architecture/DevWorkflow/MultiRepo-Architecture-Audit.md`
- Contexto obligatorio: `openspec/context/OPSXJ_BACKEND_RULES.md`

## Problem Statement

El workspace DocuArchi conserva configuracion sensible dispersa en `appsettings*.json`, `.env`, scripts, tooling, documentos operativos y ejemplos. `workspace:guard` y `workspace:doctor` ya existen, pero la deteccion de secretos todavia es basica y no existe un catalogo versionado de configuracion que indique que claves son requeridas, cuales son secretas y de donde deben resolverse.

Sin este cambio:

- el onboarding sigue dependiendo de conocimiento tribal;
- Codespaces no tiene contrato claro de secretos;
- los nuevos PRs pueden introducir secretos reales;
- los reportes pueden mezclar deuda historica con deuda nueva;
- `api:run` puede fallar por configuracion faltante sin diagnostico gobernado.

## Architecture Decision

Implementar una gobernanza incremental basada en:

```text
openspec/context/config-catalog.json
openspec/context/workspace-secrets-baseline.json
opsxj:workspace:guard
opsxj:workspace:doctor
```

`config-catalog.json` sera la fuente de verdad para claves de configuracion. `workspace-secrets-baseline.json` sera el baseline especializado para excepciones de secret scanning. `workspace:guard` bloqueara secretos nuevos en `strict -ChangedOnly`. `workspace:doctor` validara configuracion si el soporte esta disponible, sin imprimir valores.

## Compatibility With Prior SCRUMs

| Cambio | Contrato que SCRUM-264 debe respetar |
|---|---|
| SCRUM-259 | `repo-catalog.json` sigue siendo fuente de verdad de repos; `config-catalog.json` no duplica lista de repos. |
| SCRUM-260 | `workspace:guard` conserva modos `advisory`, `strict`, `ChangedOnly`, baseline general y salida JSON. |
| SCRUM-261 | `orchestrate:publish` sigue bloqueando por guard; SCRUM-264 no activa gates CI nuevos. |
| SCRUM-262 | `workspace:doctor` existe; la integracion de config debe ser no destructiva y compatible con FULL/PARTIAL/CATALOG_ONLY. |
| SCRUM-263 | `api:run` debe seguir arrancando `DocuArchi.Api`; la sanitizacion no debe romper Swagger ni launch profiles. |

## Scope

### In Scope

- Inventario de claves y marcadores sensibles en repos y tooling declarados.
- `openspec/context/config-catalog.json`.
- Templates/examples seguros donde aplique.
- `.gitignore` para configuracion local sensible.
- `openspec/context/workspace-secrets-baseline.json` si hay deuda historica no limpiada.
- Extension compatible de `workspace:guard` para secretos nuevos.
- Integracion condicional de `workspace:doctor` para validacion de configuracion.
- Reportes JSON en `Tools/jira-open/.opsxj/reports/`.
- Pruebas focalizadas en `Tools/jira-open`.
- Documentacion tecnica y guia de migracion local.

### Out Of Scope

- Enforcement obligatorio nuevo en CI/Codespaces.
- Rotacion real de credenciales.
- Integracion con vaults externos.
- Limpieza destructiva de archivos o clones.
- Cambios funcionales en API/controllers/services/repositories.
- Reescritura completa de `workspace:guard` o `workspace:doctor`.

## Config Catalog Design

Ruta:

```text
openspec/context/config-catalog.json
```

Contrato minimo:

```json
{
  "schemaVersion": "1.0",
  "catalogVersion": "2026.06.08",
  "settings": [
    {
      "key": "ConnectionStrings:MySqlConnection_DA",
      "required": true,
      "secret": true,
      "category": "ConnectionString",
      "sources": ["user-secrets", "environment", "codespaces-secret"],
      "environmentVariable": "ConnectionStrings__MySqlConnection_DA",
      "exampleValue": "<REQUIRED_SECRET>",
      "description": "Conexion MySQL principal de DocuArchi.",
      "owners": ["backend"]
    }
  ]
}
```

Reglas:

- `schemaVersion`, `catalogVersion` y `settings` son obligatorios.
- `key` no puede repetirse.
- `environmentVariable` no puede repetirse cuando exista.
- `sources` solo acepta fuentes permitidas.
- `secret=true` exige placeholder seguro en `exampleValue`.
- El catalogo nunca debe contener passwords, tokens, connection strings reales, cookies, Authorization headers ni rutas absolutas locales reales.

Fuentes permitidas:

```text
user-secrets
environment
codespaces-secret
github-secret
azure-devops-variable
env-local
example-file
```

## Configuration Precedence

La documentacion debe reflejar la precedencia recomendada para ASP.NET Core:

1. Variables de entorno.
2. User Secrets en Development.
3. `.env.local` no versionado cuando tooling local lo soporte.
4. `appsettings.Development.json` sin secretos reales.
5. `appsettings.json` con defaults no sensibles o placeholders.

Si el runtime real usa otro orden, debe documentarse como riesgo o ajuste requerido. No se deben inventar valores para reemplazar secretos reales.

## Secret Baseline Design

Ruta:

```text
openspec/context/workspace-secrets-baseline.json
```

Se crea si el inventario encuentra deuda historica que no puede limpiarse dentro de SCRUM-264.

Contrato:

```json
{
  "schemaVersion": "1.0",
  "entries": [
    {
      "rule": "no-versioned-secret",
      "file": "DocuArchiCore/appsettings.Development.json",
      "owner": "backend",
      "reason": "deuda historica pendiente de migracion a User Secrets",
      "acceptedUntil": "2026-07-31",
      "severity": "warning"
    }
  ]
}
```

Validaciones:

- `rule`, `file`, `owner`, `reason`, `acceptedUntil` y `severity` son obligatorios.
- `acceptedUntil` debe ser fecha ISO `YYYY-MM-DD`.
- Baseline expirada falla.
- Baseline no puede imprimir el valor secreto.
- Si una entrada existe tambien en `workspace-guard-baseline.json`, la entrada especializada de secretos aporta owner/reason/acceptedUntil, pero no debe relajar una regla de severidad `error` sin justificacion.

## Workspace Guard Integration

`workspace:guard` debe mantener compatibilidad con los modos existentes:

```powershell
npm.cmd --prefix Tools/jira-open run opsxj:workspace:guard -- -Mode advisory
npm.cmd --prefix Tools/jira-open run opsxj:workspace:guard -- -Mode strict
npm.cmd --prefix Tools/jira-open run opsxj:workspace:guard -- -Mode strict -ChangedOnly
npm.cmd --prefix Tools/jira-open run opsxj:workspace:guard -- -Mode strict -ChangedOnly -Output json
```

Comportamiento requerido:

- `advisory`: reporta secretos historicos y nuevos sin bloquear, salvo runtime validation critica.
- `strict`: falla secretos de severidad `error` no baselineados o baseline expirado.
- `strict -ChangedOnly`: bloquea secretos nuevos en archivos cambiados.
- Salida humana y JSON nunca imprimen valores completos.
- Findings deben incluir regla, severidad, archivo, linea si existe, problema y accion esperada.

Patrones minimos:

```text
Password=
pwd=
Secret=
Token=
Bearer
ApiKey
ClientSecret
ConnectionString
PrivateKey
BEGIN PRIVATE KEY
Authorization:
```

Archivos minimos:

```text
appsettings*.json
launchSettings.json
.env
.ps1
.cmd
.yml
.yaml
docs operativas
GitHub workflows
tooling scripts
```

## Workspace Doctor Integration

`workspace:doctor` ya existe. SCRUM-264 debe integrarse de forma compatible:

- validar que `config-catalog.json` existe y es valido;
- validar que examples/templates no contienen secretos reales;
- validar claves requeridas sin imprimir valores;
- reportar origen esperado (`user-secrets`, `environment`, `codespaces-secret`, etc.);
- generar `workspace-config-report.json`;
- conservar compatibilidad con FULL/PARTIAL/CATALOG_ONLY.

Si alguna clave requerida no puede validarse por falta de entorno local, el mensaje debe indicar la clave y fuente esperada, con `<redacted>` o sin valor.

## Templates And Ignore Policy

Crear o actualizar segun aplique:

```text
appsettings.Development.example.json
appsettings.Local.example.json
.env.local.template
```

Reglas:

- solo placeholders;
- sin valores reales;
- estructura equivalente a la configuracion esperada;
- comentarios solo en formatos que los soporten;
- `.env.local` y `appsettings.Local.json` deben quedar ignorados salvo politica existente documentada y segura.

## Reports

Ruta:

```text
Tools/jira-open/.opsxj/reports/
```

Reportes:

```text
workspace-config-report.json
workspace-secret-scan-report.json
```

Campos minimos:

```json
{
  "status": "WARN",
  "workspaceMode": "partial",
  "configCatalogVersion": "2026.06.08",
  "settingsChecked": 0,
  "secretsDetected": 0,
  "baselineMatches": 0,
  "newViolations": 0,
  "warnings": [],
  "errors": []
}
```

## Runtime Validation

Debe validar:

- catalogo inexistente o JSON invalido;
- `schemaVersion` invalida;
- `catalogVersion` ausente;
- claves duplicadas;
- `environmentVariable` duplicada;
- source invalido;
- `secret=true` con `exampleValue` sospechoso;
- templates invalidos;
- templates con secreto real;
- baseline invalida;
- baseline expirada;
- secreto nuevo no baselineado en `ChangedOnly`.

## Test Strategy

Pruebas en `Tools/jira-open`:

- catalogo valido;
- catalogo invalido;
- clave duplicada;
- source invalido;
- example con secreto real;
- secreto nuevo en `ChangedOnly` falla;
- secreto baselineado vigente no falla;
- baseline expirada falla;
- output JSON no contiene valores secretos;
- doctor/config report sin valores;
- `.env.local` y `appsettings.Local.json` ignorados.

Fixtures deben usar valores dummy claramente falsos:

```text
__TEST_SECRET_VALUE__
<REQUIRED_SECRET>
server=example.invalid;uid=<USER>;pwd=<PASSWORD>
```

## Documentation

Crear:

```text
Docs/Architecture/MultiRepo/SCRUM-264-Configuration-Catalog.md
```

Actualizar:

```text
Docs/Architecture/DevWorkflow/MultiRepo-Architecture-Audit.md
Tools/jira-open/README.md
```

La documentacion debe cubrir:

- catalogo;
- claves;
- fuentes;
- precedencia;
- User Secrets;
- variables de entorno;
- Codespaces Secrets;
- guard;
- baseline;
- doctor;
- troubleshooting;
- migracion incremental;
- deuda remanente.

## Risks

| Riesgo | Mitigacion |
|---|---|
| Bloquear deuda historica y frenar al equipo | Baseline con owner, razon y expiracion. |
| Imprimir secretos por error | Redaccion obligatoria y pruebas de output. |
| Romper `api:run` | Validar `opsxj:api:run -- -ValidateOnly -NoBrowser` si el entorno lo permite. |
| Duplicar reglas de guard | Centralizar scanner/helper dentro del tooling existente. |
| Repos satelite quedan con cambios no planeados | `sync.md` debe separar `implementation_required`, `validation_only` y `no_code_change`. |
