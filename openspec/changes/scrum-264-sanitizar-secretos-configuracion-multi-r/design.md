## Context

- Jira issue key: SCRUM-264
- Jira summary: SANITIZAR-SECRETOS-CONFIGURACION-MULTI-REPO
- Jira URL: https://contasoftcompany.atlassian.net/browse/SCRUM-264

## Context Reference

- openspec/context/multi-repo-context.md
- openspec/context/OPSXJ_BACKEND_RULES.md

## Problem Statement

PROMPT 7 - SANITIZAR SECRETOS Y NORMALIZAR CONFIGURACION LOCAL MULTI-REPO SCRUM-XXX - Configuration Governance Enterprise Acotado - Config Catalog + Secret Hygiene + Incremental Migration + Runtime Validation Metadata Campo Valor Fuente Docs/Architecture/MultiRepo/PROMPTS-Deuda-Tecnica-MultiRepo.md Documento base Docs/Architecture/DevWorkflow/MultiRepo-Architecture-Audit.md Decision base Conservar multi-repo con guardrails de CLI, catalogo versionado y CI Fecha 2026-06-05 Tipo Security & Configuration Governance Prioridad Alta Dependencia Prompt 1/SCRUM-259 ( repo-catalog.json ), Prompt 2/SCRUM-260 ( workspace:guard ), Prompt 4 ( workspace:doctor ) opcional/condicional Impacto Configuracion local, secretos, tooling, documentacion multi-repo Prompt Actua como Arquitecto Senior de Seguridad y Configuracion .NET.

Especialidades:

- ASP.NET Core Configuration
- User Secrets
- Environment Variables
- Secret Governance
- Codespaces
- Runtime Validation
- Workspace Tooling
- Security Hardening
- Developer Experience
- Multi-Repo Governance

Necesito crear un cambio OpenSpec para sanitizar secretos y normalizar configuracion local multi-repo sin romper el arranque local de `DocuArchi.Api` ni los flujos existentes.

---

# CONTEXTO

Actualmente existen archivos y documentacion con configuracion sensible o marcadores de secretos:

```text
appsettings*.json
.env
launchSettings.json
scripts PowerShell
documentacion operativa
tooling local
```

Posibles contenidos sensibles:

- connection strings;
- usuarios;
- passwords;
- DSN;
- JWT secrets;
- API keys;
- tokens;
- secretos de prueba;
- rutas o configuracion local no portable.

Problemas:

- onboarding complejo;
- Codespaces dificil;
- CI inconsistente;
- riesgo de exposicion;
- configuracion no gobernada;
- `workspace:guard` hoy solo detecta marcadores basicos como warning.

---

# OBJETIVO

Implementar gobernanza incremental de configuracion y secretos:

- crear catalogo versionado de configuracion;
- separar configuracion real de ejemplos;
- documentar fuentes soportadas;
- preparar migracion a User Secrets, variables de entorno y Codespaces Secrets;
- bloquear secretos nuevos en cambios futuros;
- manejar deuda historica mediante baseline con owner, razon y expiracion;
- mantener compatibilidad local;
- no imprimir secretos;
- no activar enforcement CI nuevo en este ticket.

---

# PRINCIPIO ARQUITECTONICO

La configuracion debe tener una fuente de verdad documentada:

```text
openspec/context/config-catalog.json
```

El secret scanning debe integrarse con:

```text
opsxj:workspace:guard
```

sin duplicar reglas contradictorias.

El doctor debe integrarse solo si existe:

```text
opsxj:workspace:doctor
```

Si `workspace:doctor` aun no existe, este ticket debe dejar el contrato, documentacion y pruebas preparadas, pero no debe fallar por la ausencia del comando.

---

# COMPATIBILIDAD CON PROMPTS PREVIOS Y FUTUROS

Debe respetar:

- Prompt 1/SCRUM-259: `repo-catalog.json`.
- Prompt 2/SCRUM-260: `workspace:guard`.
- Prompt 3/SCRUM-261: guard gates CLI.
- Prompt 4/SRCUM-262: `workspace:bootstrap` / `workspace:doctor`, si ya existe.
- Prompt 5/SCRUM-263: `opsxj:api:run` y Swagger, no debe romper arranque.

No debe implementar:

- enforcement CI/Codespaces obligatorio: pertenece a Prompt 2D;
- bootstrap/doctor completo: pertenece a Prompt 4;
- API runner: pertenece a Prompt 5;
- limpieza destructiva de clones o archivos: pertenece a Prompt 8;
- reconstruccion completa del workspace: pertenece a Prompt 9.

Este prompt puede absorber el alcance de secret scanner enterprise solo en forma incremental y compatible:

- `strict -ChangedOnly` bloquea secretos nuevos;
- deuda historica se registra en baseline;
- no se exige limpiar toda la deuda historica en el mismo SCRUM.

---

# CONFIG CATALOG OBLIGATORIO

Crear:

```text
openspec/context/config-catalog.json
```

Formato minimo:

```json
{
  "schemaVersion": "1.0",
  "catalogVersion": "2026.06.XX",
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

- `exampleValue` nunca debe contener un valor real si `secret = true`;
- para secretos usar placeholders como `<REQUIRED_SECRET>` o `<SET_WITH_USER_SECRETS>`;
- no guardar passwords, tokens ni connection strings reales en el catalogo;
- no guardar rutas absolutas locales salvo que sean placeholders documentados.

---

# FUENTES SOPORTADAS

Documentar y soportar como fuentes validas:

- User Secrets;
- Variables de Entorno;
- Codespaces Secrets;
- GitHub Secrets;
- Azure DevOps Variables;
- `.env.local` no versionado;
- archivos example versionados sin secretos.

Precedencia recomendada para ASP.NET Core:

1. Variables de entorno.
2. User Secrets en Development.
3. `appsettings.Development.json` sin secretos reales.
4. `appsettings.json` con placeholders o defaults no sensibles.

Documentar la precedencia real que aplique al proyecto.

---

# PROHIBIDO VERSIONAR

Nunca deben quedar nuevos secretos reales en Git:

- passwords;
- connection strings reales;
- JWT secrets;
- API keys;
- Client Secrets;
- Storage Keys;
- certificados;
- certificados password;
- tokens;
- secretos cloud;
- DSN reales;
- cookies;
- Authorization headers.

Aplica incluso si son:

```text
DEV
QA
LOCAL
TEST
```

---

# ALCANCE INCREMENTAL OBLIGATORIO

No intentar limpiar toda la deuda historica sin baseline.

Fase de este prompt:

1. Inventariar claves y secretos.
2. Crear `config-catalog.json`.
3. Crear examples/templates seguros.
4. Actualizar `.gitignore`.
5. Agregar baseline de secretos historicos si aplica.
6. Integrar guard para bloquear secretos nuevos/changed-only.
7. Integrar doctor de forma condicional si existe.
8. Documentar migracion local.

No hacer:

- borrar configuracion necesaria sin alternativa;
- reemplazar valores reales por valores inventados;
- rotar secretos desde el codigo;
- exponer secretos en logs;
- activar CI enforcement nuevo;
- romper `DocuArchi.Api` local.

---

# INVENTARIO OBLIGATORIO

Analizar como minimo:

- `DocuArchi.Api`;
- `DocuArchiCore`;
- `MiApp.Services`;
- `MiApp.Repository`;
- `Tools/jira-open`;
- `Tools/e2e-agent`;
- `Tools/iis-deploy`;
- scripts PowerShell;
- `.env` y ejemplos;
- `launchSettings.json`;
- documentos de publicacion que incluyan ejemplos de secrets.

Identificar:

- clave;
- repo;
- archivo;
- entorno;
- si es requerido;
- si es secreto;
- fuente esperada;
- propietario;
- plan de migracion.

---

# ARCHIVOS EXAMPLE Y TEMPLATES

Crear o actualizar segun aplique:

```text
appsettings.Development.example.json
appsettings.Local.example.json
.env.local.template
```

Reglas:

- placeholders solamente;
- sin secretos reales;
- estructura equivalente a la configuracion esperada;
- comentarios solo si el formato lo permite;
- documentar como copiar o mapear a User Secrets/env vars.

No versionar:

```text
.env.local
appsettings.Local.json
```

salvo que el repo ya tenga una politica diferente documentada y sin secretos.

---

# USER SECRETS

Documentar uso local:

```powershell
dotnet user-secrets init --project <ApiProject>
dotnet user-secrets set "ConnectionStrings:MySqlConnection_DA" "<valor-local>" --project <ApiProject>
```

Reglas:

- no imprimir valores reales en documentacion;
- si se necesita `UserSecretsId` en `.csproj`, justificarlo y validar que no cambia runtime productivo;
- no obligar User Secrets para CI o Codespaces.

---

# VARIABLES DE ENTORNO

Documentar formato:

```text
ConnectionStrings__MySqlConnection_DA
Jwt__Key
```

Por cada clave:

- nombre;
- entorno;
- obligatorio/opcional;
- fuente recomendada;
- ejemplo placeholder;
- impacto si falta.

---

# CODESPACES

Soportar mediante documentacion y templates:

- Codespaces Secrets;
- variables por repo/org;
- `.env.local.template` seguro;
- comandos de verificacion sin imprimir valores.

No crear ni modificar configuracion Codespaces obligatoria en este ticket salvo que ya exista estructura y sea necesario.

---

# BASELINE DE SECRETOS

Crear:

```text
openspec/context/workspace-secrets-baseline.json
```

solo si hay deuda historica que no se pueda limpiar en este SCRUM.

Debe coexistir claramente con:

```text
openspec/context/workspace-guard-baseline.json
```

Regla de precedencia:

- `workspace-guard-baseline.json` conserva baseline general de guard.
- `workspace-secrets-baseline.json` contiene excepciones especificas de secret scanning.
- Si una regla existe en ambos, la entrada mas especifica de secrets baseline gana para datos de owner/reason/acceptedUntil, pero el resultado final debe seguir siendo consistente.

Formato:

```json
{
  "schemaVersion": "1.0",
  "entries": [
    {
      "rule": "no-versioned-secret",
      "file": "appsettings.json",
      "owner": "backend",
      "reason": "deuda historica pendiente de migracion",
      "acceptedUntil": "YYYY-MM-DD",
      "severity": "warning"
    }
  ]
}
```

Validar:

- `schemaVersion`;
- `rule`;
- `file`;
- `owner`;
- `reason`;
- `acceptedUntil`;
- `severity`;
- expiracion.

Baseline expirada debe fallar.

---

# WORKSPACE:GUARD

Extender `workspace:guard` de forma compatible.

Reglas:

- `advisory`: reporta secretos historicos y nuevos.
- `strict`: falla errores no baselineados.
- `strict -ChangedOnly`: bloquea secretos nuevos en archivos cambiados.

Detectar patrones:

- `Password=`;
- `pwd=`;
- `Secret=`;
- `Token=`;
- `Bearer`;
- `ApiKey`;
- `ClientSecret`;
- `ConnectionString`;
- certificados;
- DSN reales.

Archivos:

- `appsettings*.json`;
- `launchSettings.json`;
- `.env`;
- `.ps1`;
- `.cmd`;
- `.yml`;
- `.yaml`;
- workflows;
- tooling scripts;
- docs operativas con ejemplos reales.

No duplicar reglas en varios scripts sin una fuente comun o funcion reusable.

No bloquear deuda historica si esta baselineada y no expirada.

---

# WORKSPACE:DOCTOR

Integracion condicional:

Si existe:

```text
opsxj:workspace:doctor
```

debe validar:

- clave requerida existe;
- origen valido;
- configuracion consistente;
- examples no contienen secretos;
- valores no se imprimen.

Si no existe:

- documentar contrato esperado;
- agregar tests/fixtures si aplica;
- no fallar implementacion solo por ausencia de doctor.

Ejemplo de salida permitida:

```text
PASS configuration

Key:
ConnectionStrings:MySqlConnection_DA

Source:
UserSecrets

Value:
<redacted>
```

---

# RUNTIME VALIDATION OBLIGATORIA

Validar:

- `config-catalog.json` inexistente;
- `config-catalog.json` invalido;
- `schemaVersion` invalida;
- `catalogVersion` ausente;
- clave requerida faltante;
- clave duplicada;
- clave conflictiva;
- `source` invalido;
- `environmentVariable` duplicada;
- user secret faltante si esa es la fuente elegida;
- variable entorno faltante si esa es la fuente elegida;
- `appsettings.example` invalido;
- example con secreto real;
- baseline invalida;
- baseline expirada;
- configuracion inconsistente.

Mensajes:

- accionables;
- sin valores secretos;
- con archivo/clave/tipo;
- con salida JSON cuando aplique.

---

# REPORTES OBLIGATORIOS

Generar en ruta controlada, no en raiz:

```text
Tools/jira-open/.opsxj/reports/
```

Reportes:

```text
workspace-config-report.json
workspace-secret-scan-report.json
```

Formato minimo:

```json
{
  "status": "WARN",
  "workspaceMode": "partial",
  "configCatalogVersion": "2026.06.XX",
  "settingsChecked": 0,
  "secretsDetected": 0,
  "baselineMatches": 0,
  "newViolations": 0,
  "warnings": [],
  "errors": []
}
```

---

# OBSERVABILIDAD OBLIGATORIA

Campos:

- runId;
- workspaceMode;
- configCatalogVersion;
- secretsDetected;
- baselineMatches;
- newViolations;
- durationMs;
- warnings;
- errors.

Logs:

Information:

- catalogo cargado;
- claves resueltas;
- reportes generados.

Warning:

- clave faltante no bloqueante;
- secreto baselineado;
- deuda historica.

Error:

- secreto nuevo;
- catalogo invalido;
- baseline expirada;
- example con secreto real.

---

# PRUEBAS OBLIGATORIAS

Crear pruebas en `Tools/jira-open` o extender las existentes:

- ConfigurationCatalogTests;
- SecretScanningTests;
- WorkspaceDoctorConfigurationTests si doctor existe;
- WorkspaceGuardSecretBaselineTests.

Casos minimos:

- catalogo valido;
- catalogo invalido;
- clave requerida faltante;
- clave duplicada;
- source invalido;
- user secret faltante;
- variable entorno faltante;
- secreto detectado;
- secreto nuevo en ChangedOnly falla;
- secreto baselineado no falla si no expiro;
- baseline expirada falla;
- falso positivo baselineado;
- appsettings.example valido;
- appsettings.example con secreto falla;
- no se imprimen valores.

Las pruebas no deben usar secretos reales.

Usar fixtures temporales con valores dummy claramente falsos:

```text
__TEST_SECRET_VALUE__
<REQUIRED_SECRET>
server=example.invalid;uid=<USER>;pwd=<PASSWORD>
```

---

# PRUEBAS E2E DE TOOLING

## E2E-001

Workspace con catalogo de configuracion valido.

Resultado:

```text
doctor/preflight OK o WARN controlado
```

## E2E-002

Clave requerida faltante.

Resultado:

```text
doctor/preflight FAIL si doctor existe, o reporte FAIL del validador de config
```

## E2E-003

Secreto nuevo en archivo cambiado.

Resultado:

```text
workspace:guard strict -ChangedOnly FAIL
```

## E2E-004

Secreto historico baselineado.

Resultado:

```text
warning, no FAIL si baseline vigente
```

## E2E-005

Codespaces Secrets documentado.

Resultado:

```text
PASS documental / validacion de catalogo
```

---

# OPENSPEC OBLIGATORIO

Crear:

```text
proposal.md
design.md
tasks.md
sync.md
```

## proposal.md

Justificar:

- seguridad;
- onboarding;
- Codespaces;
- gobernanza;
- reduccion de riesgo;
- migracion incremental.

## design.md

Definir:

- `config-catalog.json`;
- fuentes de configuracion;
- precedencia;
- baseline;
- integracion guard;
- integracion doctor condicional;
- validaciones;
- limites de alcance.

## tasks.md

Debe incluir:

1. inventario;
2. config-catalog;
3. examples/templates;
4. `.gitignore`;
5. baseline si aplica;
6. guard changed-only;
7. doctor conditional integration;
8. tests;
9. documentacion;
10. validaciones.

## sync.md

Impacto esperado:

| Repo | Impacto esperado |
| --- | --- |
| DocuArchiCore | implementation_required |
| DocuArchi.Api | validation_or_config_examples |
| MiApp.Services | validation_only |
| MiApp.Repository | validation_only |
| Tools/jira-open | implementation_required |
| Tools/e2e-agent | validation_or_config_examples |
| Tools/iis-deploy | validation_or_docs |
| CI | no_code_change |
| Codespaces | documentation_only |

No modificar repos satelite salvo que el inventario demuestre secretos versionados que deban ser reemplazados por placeholders/examples y se documente en sync.

---

# SPECS OBLIGATORIAS

Agregar escenarios:

- config catalog existe y es valido;
- config catalog no contiene secretos reales;
- appsettings examples existen y no contienen secretos;
- `.env.local` queda ignorado;
- guard detecta secreto nuevo;
- guard respeta baseline vigente;
- guard falla baseline expirada;
- doctor/preflight valida claves sin imprimir valores;
- API conserva compatibilidad de arranque con User Secrets/env vars;
- Codespaces Secrets quedan documentados;
- deuda historica queda baselineada con owner, reason y acceptedUntil.

---

# DOCUMENTACION TECNICA OBLIGATORIA

Crear:

```text
Docs/Architecture/MultiRepo/SCRUM-XXX-Configuration-Catalog.md
```

Debe incluir:

- catalogo;
- claves;
- fuentes;
- precedencia;
- User Secrets;
- variables entorno;
- Codespaces Secrets;
- guard;
- baseline;
- doctor condicional;
- troubleshooting;
- migracion incremental;
- deuda remanente.

Actualizar:

```text
Docs/Architecture/DevWorkflow/MultiRepo-Architecture-Audit.md
```

Agregar:

- configuracion gobernada;
- secret management;
- config catalog;
- runtime validation;
- estrategia changed-only;
- baseline de deuda historica.

---

# BUILD / VALIDACION

Ejecutar:

```powershell
npm.cmd --prefix Tools/jira-open run opsxj:workspace:guard -- -Mode advisory
```

```powershell
npm.cmd --prefix Tools/jira-open run opsxj:workspace:guard -- -Mode strict -ChangedOnly
```

Si se implementan tests:

```powershell
npm.cmd --prefix Tools/jira-open run opsxj:test-workspace-guard
```

```powershell
npm.cmd --prefix Tools/jira-open run opsxj:test-config-catalog
```

Si existe `workspace:doctor`:

```powershell
npm.cmd --prefix Tools/jira-open run opsxj:workspace:doctor
```

Validar OpenSpec:

```powershell
openspec.cmd validate <change-name> --strict
```

Build .NET completo solo aplica si se tocan `.csproj`, configuracion productiva o codigo runtime. Si solo se toca tooling/documentacion/examples, documentar que no aplica.

---

# ENTREGABLES

Codigo/config:

- `openspec/context/config-catalog.json`;
- examples/templates seguros;
- `.gitignore` actualizado;
- baseline de secretos si aplica;
- integracion guard;
- integracion doctor condicional si aplica;
- tests.

Documentacion:

- catalogo;
- User Secrets;
- env vars;
- Codespaces;
- baseline;
- troubleshooting.

Reporte:

- secretos inventariados;
- secretos migrados;
- deuda baselineada;
- riesgos residuales;
- validaciones ejecutadas.

---

# CRITERIOS DE ACEPTACION

- `config-catalog.json` existe.
- `config-catalog.json` no contiene secretos reales.
- Archivos example/template existen donde aplica.
- `.env.local` y configuracion local sensible quedan ignoradas.
- User Secrets documentado.
- Variables de entorno documentadas.
- Codespaces Secrets documentado.
- `workspace:guard strict -ChangedOnly` bloquea secretos nuevos.
- Deuda historica queda baselineada con expiracion o eliminada.
- Baseline expirada falla.
- Doctor valida configuracion si existe, sin imprimir valores.
- No se activa enforcement CI nuevo.
- No se rompe arranque local de `DocuArchi.Api`.
- Documentacion actualizada.
- OpenSpec completo y valido.

---

# INSTRUCCION FINAL

Implementar gobernanza incremental de configuracion y secretos basada en `config-catalog.json`, eliminando o baselineando deuda historica de forma segura, bloqueando secretos nuevos mediante `workspace:guard strict -ChangedOnly`, soportando User Secrets, variables de entorno y Codespaces Secrets, manteniendo compatibilidad con el arranque local de `DocuArchi.Api` y sin invadir el alcance de Prompt 2D, Prompt 4, Prompt 5, Prompt 8 o Prompt 9.

## Approach

- Convertir requerimientos del issue en deltas OpenSpec claros y testeables.
- Aplicar restricciones de repositorio, arquitectura y pruebas de OPSXJ_BACKEND_RULES.
- Definir alcance y no-alcance antes de implementar.
- Validar con openspec.cmd validate scrum-264-sanitizar-secretos-configuracion-multi-r.