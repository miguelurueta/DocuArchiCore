# SCRUM-264 - Configuration Catalog And Secret Governance

## Objetivo

SCRUM-264 introduce gobernanza incremental de configuracion y secretos para el workspace multi-repo DocuArchi.

El cambio crea una fuente de verdad versionada para claves de configuracion, reemplaza secretos versionados por placeholders seguros, agrega baseline especializado para deuda historica y extiende `workspace:guard` / `workspace:doctor` para detectar regresiones sin imprimir valores sensibles.

## Artefactos Implementados

| Artefacto | Tipo | Cambio | Mejora | Correccion |
|---|---|---|---|---|
| `openspec/context/config-catalog.json` | Catalogo | Nuevo catalogo de claves | Centraliza claves, fuentes y owners | Evita conocimiento tribal |
| `openspec/context/workspace-secrets-baseline.json` | Baseline | Nuevo baseline especializado | Permite excepciones historicas con expiracion | Separa deuda vieja de deuda nueva |
| `appsettings.json` | Config runtime | Sanitizado a valores vacios/no sensibles | Permite que secrets vengan de entorno/User Secrets | Quita connection strings reales versionadas |
| `appsettings.Development.example.json` | Template | Nuevo example seguro | Onboarding local sin secretos | Sustituye copiar valores reales |
| `appsettings.Local.example.json` | Template | Nuevo example seguro | Documenta configuracion local opcional | Evita versionar local config real |
| `.env.local.template` | Template | Nuevo template seguro | Facilita Codespaces/local env | Evita `.env.local` con secretos en Git |
| `.gitignore` | Politica Git | Ignora local config sensible | Reduce riesgo de commit accidental | Cubre `.env.local`, `appsettings.Local.json`, `.jira-open.env` y config local E2E |
| `Tools/jira-open/workspace-guard.ps1` | Tooling | Secret scanner incremental | Bloquea secretos nuevos en `strict -ChangedOnly` | Redacta valores y genera reporte |
| `Tools/jira-open/workspace-doctor.ps1` | Tooling | Validacion de config catalog | Diagnostica claves requeridas sin valores | Genera reporte de configuracion |
| `Tools/jira-open/test-config-catalog.ps1` | Test | Nueva prueba dedicada | Valida contrato del catalogo | Evita duplicados y ejemplos inseguros |
| `Tools/jira-open/test-workspace-guard.ps1` | Test | Casos de secretos/baseline | Verifica bloqueo changed-only | Valida redaccion |
| `Tools/jira-open/test-workspace-doctor.ps1` | Test | Casos de config catalog | Verifica reporte sin secretos | Valida duplicados |

## Catalogo De Configuracion

Ruta:

```text
openspec/context/config-catalog.json
```

Campos por clave:

| Campo | Descripcion |
|---|---|
| `key` | Clave ASP.NET Core o tooling. |
| `required` | Indica si la clave es obligatoria para runtime/flujo esperado. |
| `secret` | Indica si el valor nunca debe versionarse. |
| `category` | Tipo: `ConnectionString`, `Dsn`, `Password`, `Token`, etc. |
| `sources` | Fuentes permitidas. |
| `environmentVariable` | Nombre equivalente para variables de entorno. |
| `exampleValue` | Placeholder seguro. |
| `description` | Uso de la clave. |
| `owners` | Responsable tecnico. |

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

## Precedencia Recomendada

Para desarrollo local y Codespaces:

1. Variables de entorno.
2. User Secrets en Development.
3. `.env.local` no versionado si el tooling lo carga.
4. `appsettings.Development.json` local no versionado.
5. `appsettings.json` versionado solo con defaults no sensibles.

## User Secrets

Ejemplo local:

```powershell
dotnet user-secrets init --project ..\DocuArchi.Api\DocuArchi.Api.csproj
dotnet user-secrets set "ConnectionStrings:MySqlConnection_DA" "<valor-local>" --project ..\DocuArchi.Api\DocuArchi.Api.csproj
dotnet user-secrets set "ConnectionStrings:MySqlConnection_WFR" "<valor-local>" --project ..\DocuArchi.Api\DocuArchi.Api.csproj
dotnet user-secrets set "ConnectionStrings:MySqlConnection_WF" "<valor-local>" --project ..\DocuArchi.Api\DocuArchi.Api.csproj
```

No documentar valores reales. Los placeholders deben reemplazarse solo en la maquina local o gestor de secretos.

## Variables De Entorno

Formato ASP.NET Core:

```text
ConnectionStrings__MySqlConnection_DA
ConnectionStrings__MySqlConnection_WFR
ConnectionStrings__MySqlConnection_WF
ConnectionStrings__OdbcServices
ConnectionStrings__OdbcServicesGestor
DbEngine
```

Para E2E/tooling:

```text
E2E_USER
E2E_PASSWORD
JIRA_API_TOKEN
GITHUB_TOKEN
```

## Codespaces

Usar Codespaces Secrets por repo u organizacion:

```text
ConnectionStrings__MySqlConnection_DA
ConnectionStrings__MySqlConnection_WFR
ConnectionStrings__MySqlConnection_WF
E2E_PASSWORD
JIRA_API_TOKEN
GITHUB_TOKEN
```

No subir `.env.local` al repo. Usar `.env.local.template` como guia.

## Guard

Comandos:

```powershell
npm.cmd --prefix Tools/jira-open run opsxj:workspace:guard -- -Mode advisory
npm.cmd --prefix Tools/jira-open run opsxj:workspace:guard -- -Mode strict -ChangedOnly
npm.cmd --prefix Tools/jira-open run opsxj:workspace:guard -- -Mode strict -ChangedOnly -Output json
```

Comportamiento:

- `advisory`: muestra deuda historica y warnings sin bloquear.
- `strict -ChangedOnly`: bloquea secretos nuevos de alta confianza en archivos cambiados.
- No imprime valores completos.
- Genera `Tools/jira-open/.opsxj/reports/workspace-secret-scan-report.json`.

## Doctor

Comando:

```powershell
npm.cmd --prefix Tools/jira-open run opsxj:workspace:doctor
```

Valida:

- existencia y contrato de `config-catalog.json`;
- templates seguros;
- claves requeridas y fuentes esperadas;
- salida sin valores sensibles.

Genera:

```text
Tools/jira-open/.opsxj/reports/workspace-config-report.json
```

## Baseline De Secretos

Ruta:

```text
openspec/context/workspace-secrets-baseline.json
```

Uso:

- deuda historica que no se puede eliminar en el mismo SCRUM;
- falsos positivos justificados;
- excepciones con owner y fecha.

Regla:

```text
baseline expirada = FAIL
```

## Troubleshooting

| Sintoma | Causa probable | Accion |
|---|---|---|
| `config_catalog_missing` | No existe `config-catalog.json` | Restaurar catalogo SCRUM-264. |
| `config_catalog_duplicate_key` | Clave repetida | Mantener una entrada por clave. |
| `config_required_not_resolved` | Variable/User Secret no configurada localmente | Configurar variable o User Secret. |
| `no-versioned-secret` | Se agrego secreto nuevo | Mover valor a User Secrets/env/Codespaces. |
| `expired-secrets-baseline` | Excepcion vencida | Remover deuda o renovar con aprobacion. |
| `config_template_secret_value` | Template contiene valor real | Reemplazar por placeholder. |

## Deuda Remanente

`workspace:doctor` puede seguir mostrando warnings historicos de:

- clones ambiguos existentes;
- repos presentes sin `.git`;
- marcadores antiguos en tooling/documentacion;
- variables requeridas no configuradas en el entorno actual.

Estos warnings no deben confundirse con secretos nuevos: `workspace:guard strict -ChangedOnly` es el gate que bloquea regresiones.

