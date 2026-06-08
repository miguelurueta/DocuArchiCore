## Context

- Jira issue key: SCRUM-266
- Jira summary: RECONSTRUIR-WORKSPACE-COMPLETO
- Jira URL: https://contasoftcompany.atlassian.net/browse/SCRUM-266

## Context Reference

- openspec/context/multi-repo-context.md
- openspec/context/OPSXJ_BACKEND_RULES.md

## Problem Statement

PROMPT 9 - RECONSTRUIR WORKSPACE COMPLETO DESDE REPOS GIT SCRUM-XXX - Workspace Reconstruction From Git Enterprise Acotado - Bootstrap Orchestration + Doctor + API Validation + Workspace Governance Metadata Campo Valor Fuente Docs/Architecture/MultiRepo/PROMPTS-Deuda-Tecnica-MultiRepo.md Documento base Docs/Architecture/DevWorkflow/MultiRepo-Architecture-Audit.md Decision base Conservar multi-repo con guardrails de CLI, catalogo versionado y CI Fecha 2026-06-05 Tipo Workspace Reconstruction Prioridad Alta Dependencia Prompt 1/SCRUM-259, Prompt 3/SCRUM-261, Prompt 4 ( workspace:bootstrap / workspace:doctor ), Prompt 5 ( api:run ) condicional Dependencia recomendada Prompt 8 ( workspace:hygiene ) para detectar clones/worktrees ambiguos antes de materializar Impacto Onboarding, local development, Codespaces, diagnostico workspace Prompt Actua como Arquitecto Senior de Developer Experience, Git Multi-Repo y Platform Engineering.

Especialidades:

- Developer Experience
- Git Multi-Repo
- Workspace Governance
- Bootstrap Automation
- Codespaces
- ASP.NET Core
- OpenSpec
- Runtime Validation
- Tooling PowerShell
- Diagnostico de reconstruccion

Necesito crear un cambio OpenSpec para que cualquier desarrollador, tester o responsable IIS pueda reconstruir el workspace backend completo desde Git con un flujo repetible, partiendo unicamente del repo coordinador `DocuArchiCore`.

---

# CONTEXTO

Hoy un usuario puede ejecutar:

```powershell
git clone https://github.com/miguelurueta/DocuArchiCore.git DocuArchiCore\DocuArchiCore
```

pero el workspace no queda funcional porque:

- faltan repos hermanos;
- faltan referencias;
- la solucion puede no compilar;
- Swagger no inicia;
- onboarding depende de conocimiento tribal;
- hay riesgo de clones ambiguos o remotos incorrectos.

El objetivo operativo final es:

```text
DocuArchiCore
  -> workspace:hygiene opcional/recomendado
  -> workspace:bootstrap
  -> workspace:doctor
  -> api:run -ValidateOnly
```

---

# ACLARACION CRITICA

Este prompt es el orquestador final de reconstruccion del workspace.

No debe duplicar la logica ya implementada o definida por:

- Prompt 4: `workspace:bootstrap` y `workspace:doctor`;
- Prompt 5: `opsxj:api:run`;
- Prompt 8: `opsxj:workspace:hygiene`.

Si esos comandos ya existen, este prompt debe reutilizarlos.

Si alguno no existe, este prompt debe:

- fallar con mensaje accionable; o
- dejar integracion condicional documentada; o
- implementar solo el wrapper/orquestador minimo sin reescribir internamente toda la logica.

---

# PRINCIPIO ARQUITECTONICO

La fuente de verdad oficial es:

```text
openspec/context/repo-catalog.json
```

Reglas:

- Bootstrap no conoce repos hardcodeados.
- Doctor no conoce rutas hardcodeadas.
- API Run no conoce `DocuArchi.Api` por ruta hardcodeada.
- Reconstruction no duplica reglas de bootstrap/doctor/api-run.

Todo debe salir de:

```text
repo-catalog.json
```

Campos reales del catalogo actual:

- `workspace.defaultBaseBranch`;
- `repos[].name`;
- `repos[].canonicalName`;
- `repos[].role`;
- `repos[].relativePath`;
- `repos[].remoteUrl`;
- `repos[].projectFile`;
- `repos[].requiredForBackendBuild`;
- `repos[].optional`;
- `repos[].materializeOnlyOnExplicitImpact`;
- `repos[].allowedBaseBranches`;
- `repos[].validationCommands`;
- `allowedProjectReferences`.

No usar campos inexistentes como:

```text
defaultBranch
materializeOnlyWhenImpacted
```

---

# OBJETIVO

Permitir reconstruir un workspace backend completo partiendo unicamente de:

```powershell
git clone DocuArchiCore
```

y ejecutar una secuencia oficial que deje el workspace listo o emita diagnostico accionable:

```powershell
opsxj:workspace:bootstrap
opsxj:workspace:doctor
opsxj:api:run -- -ValidateOnly
```

---

# COMANDO OFICIAL

El comando base sigue siendo:

```powershell
npm.cmd --prefix Tools/jira-open run opsxj:workspace:bootstrap
```

Este prompt puede agregar un wrapper opcional si aporta claridad operativa:

```powershell
npm.cmd --prefix Tools/jira-open run opsxj:workspace:reconstruct
```

Regla:

- Si se crea `workspace:reconstruct`, debe orquestar comandos existentes.
- No debe duplicar internamente toda la logica de `workspace:bootstrap`, `workspace:doctor` y `api:run`.

Parametros esperados para bootstrap/reconstruct:

```powershell
-WorkspaceRoot
-DryRun
-Materialization required|on_demand
-IncludeOptionalRepos
-SkipPull
-SkipRestore
-SkipBuild
-SkipApiValidation
-NonInteractive
-SyncMode none|fetch|pull
-Output json
```

Defaults seguros:

```text
SyncMode = none
Materialization = required
SkipPull = true
SkipApiValidation = false si api:run existe; true/warnging si no existe
```

`pull` nunca debe ser default.

---

# FLUJO OFICIAL WINDOWS LOCAL

```powershell
cd D:\imagenesda\GestorDocumental

git clone https://github.com/miguelurueta/DocuArchiCore.git DocuArchiCore\DocuArchiCore

cd D:\imagenesda\GestorDocumental\DocuArchiCore\DocuArchiCore

npm.cmd --prefix Tools/jira-open run opsxj:workspace:bootstrap -- -WorkspaceRoot D:\imagenesda\GestorDocumental\DocuArchiCore -Materialization required -SyncMode none

npm.cmd --prefix Tools/jira-open run opsxj:workspace:doctor

npm.cmd --prefix Tools/jira-open run opsxj:api:run -- -ValidateOnly -NoBrowser
```

Si se implementa wrapper:

```powershell
npm.cmd --prefix Tools/jira-open run opsxj:workspace:reconstruct -- -WorkspaceRoot D:\imagenesda\GestorDocumental\DocuArchiCore -Materialization required -SyncMode none -ValidateApi
```

---

# LAYOUT ESPERADO

```text
DocuArchiCore/
  DocuArchiCore/
  DocuArchi.Api/
  DocuArchiCore.Abstractions/
  MiApp.DTOs/
  MiApp.Models/
  MiApp.Repository/
  MiApp.Services/
```

`DocuArchiCore.Web` no debe clonarse por defecto.

---

# DOCUARCHICORE.WEB

No clonar por defecto.

Solo clonar si:

```powershell
-IncludeOptionalRepos DocuArchiCore.Web
```

o si el ticket tiene impacto UI explicito y el catalogo declara:

```json
{
  "requiredForBackendBuild": false,
  "optional": true,
  "materializeOnlyOnExplicitImpact": true
}
```

---

# WORKSPACE MODES

## FULL

Todos los repos requeridos presentes.

Permite:

- doctor completo;
- restore;
- build;
- api validation;
- Swagger.

## PARTIAL

Algunos repos presentes.

Permite:

- bootstrap incremental;
- validacion parcial;
- warnings controlados.

No debe intentar build completo si faltan repos requeridos.

## CATALOG_ONLY

Solo existe repo coordinador/catalogo o no hay satelites materializados.

Permite:

- dry-run;
- plan de materializacion;
- validacion catalogo.

No permite:

- build;
- restore completo;
- run;
- Swagger real.

---

# RESOLUCION DE REPOS

Resolver desde:

```text
repo-catalog.json
```

Campos obligatorios:

- `name` o `canonicalName`;
- `role`;
- `relativePath`;
- `remoteUrl`;
- `projectFile`;
- `requiredForBackendBuild`;
- `allowedBaseBranches`;
- `validationCommands`.

Rama base:

- usar `repos[].allowedBaseBranches`;
- usar `workspace.defaultBaseBranch` como default operativo si aplica;
- no exigir campo inexistente `defaultBranch`.

---

# RUNTIME VALIDATION OBLIGATORIA

Validar:

- `repo-catalog.json` inexistente;
- `repo-catalog.json` invalido;
- `schemaVersion` invalida;
- `WorkspaceRoot` invalido;
- ruta fuera del workspace;
- repoName/canonicalName duplicado;
- repo duplicado;
- `remoteUrl` vacio;
- `remoteUrl` invalido;
- `allowedBaseBranches` vacio para repo requerido;
- repo en ubicacion incorrecta;
- git inexistente;
- dotnet inexistente;
- node inexistente;
- npm inexistente;
- `.sln` inexistente;
- `.csproj` inexistente;
- SDK incompatible;
- restore fail;
- build fail;
- api validation fail si se pidio y `api:run` existe;
- Swagger fail si se pidio y aplica.

Si falla:

- diagnostico accionable;
- error controlado;
- salida JSON si se pidio.

---

# VALIDACION DE REMOTOS

Validar `origin` contra `remoteUrl`.

Si difiere:

Modo interactivo:

- puede pedir confirmacion;
- nunca modificar automaticamente sin confirmacion explicita.

Modo `-NonInteractive`:

- FAIL.

No imprimir tokens si el remote contiene credenciales.

---

# VALIDACION CAMBIOS LOCALES

Si:

```text
git status --porcelain != empty
```

Resultado:

- no pull;
- no overwrite;
- no checkout;
- warning;
- reportar repo.

---

# SYNCMODE

Soportar:

## none

No sincroniza.

Default recomendado.

## fetch

Ejecuta:

```powershell
git fetch
```

solo si:

- repo Git valido;
- remote valido;
- sin credenciales expuestas.

## pull

Ejecuta:

```powershell
git pull
```

solo si:

- repo limpio;
- remoto valido;
- branch permitida;
- el usuario lo pidio explicitamente.

`pull` no debe ser default.

---

# RESTORE

Ejecutar:

```powershell
dotnet restore DocuArchiCore.sln
```

solo si:

```text
SkipRestore = false
```

y workspace mode permite restore.

---

# BUILD

Ejecutar build minimo:

```powershell
dotnet build DocuArchiCore.sln --no-restore
```

solo si:

```text
SkipBuild = false
```

y restore ya paso o se sabe que no es necesario.

---

# INTEGRACION CON HYGIENE

Si `opsxj:workspace:hygiene` existe:

- ejecutarlo antes de clonar en modo advisory;
- reportar clones ambiguos;
- no bloquear salvo errores de catalogo/policy;
- no eliminar nada.

Si no existe:

- warning informativo;
- continuar si bootstrap puede operar seguro.

---

# INTEGRACION CON GUARD

Ejecutar:

```powershell
npm.cmd --prefix Tools/jira-open run opsxj:workspace:guard -- -Mode advisory
```

Regla:

- nunca bloquear bootstrap por warnings advisory;
- si el comando no existe, reportar warning.

---

# INTEGRACION CON DOCTOR

Si `opsxj:workspace:doctor` existe:

- ejecutarlo despues del bootstrap;
- reportar estado;
- no duplicar sus validaciones internamente.

Si no existe:

- emitir warning accionable;
- no afirmar que doctor paso.

---

# INTEGRACION CON API RUN

Si `opsxj:api:run` existe y no se usa `-SkipApiValidation`:

```powershell
npm.cmd --prefix Tools/jira-open run opsxj:api:run -- -ValidateOnly -NoBrowser
```

Validar:

- proyecto API;
- startup;
- Swagger.

Si `api:run` no existe:

- warning accionable;
- no afirmar Swagger validado.

---

# OBSERVABILIDAD OBLIGATORIA

Campos:

- reconstructionRunId;
- bootstrapRunId;
- workspaceMode;
- catalogVersion;
- reposDetected;
- reposCloned;
- reposExisting;
- reposDirty;
- reposFailed;
- syncMode;
- restoreDurationMs;
- buildDurationMs;
- apiValidationDurationMs;
- durationMs;
- warnings;
- errors.

---

# REPORTES OBLIGATORIOS

Generar reportes en:

```text
Tools/jira-open/.opsxj/reports/
```

Reporte principal:

```text
workspace-reconstruction-report.json
```

Si se reutiliza bootstrap, tambien puede referenciar:

```text
workspace-bootstrap-report.json
workspace-doctor-report.json
workspace-hygiene-report.json
```

Formato minimo:

```json
{
  "status": "PASS",
  "workspaceMode": "full",
  "syncMode": "none",
  "reposCloned": [],
  "reposExisting": [],
  "reposDirty": [],
  "reposFailed": [],
  "restore": "passed",
  "build": "passed",
  "apiValidation": "passed",
  "warnings": [],
  "errors": []
}
```

Soportar:

```powershell
-Output json
```

---

# LOGGING

Information:

- catalogo cargado;
- repos detectados;
- repos clonados;
- restore OK;
- build OK;
- doctor OK;
- api validation OK.

Warning:

- hygiene no disponible;
- doctor no disponible;
- api:run no disponible;
- repo dirty;
- remote mismatch;
- repo faltante;
- workspace parcial;
- guard advisory warnings.

Error:

- clone fail;
- restore fail;
- build fail;
- api validation fail;
- catalogo invalido.

---

# PRUEBAS OBLIGATORIAS

Crear o extender:

```text
WorkspaceReconstructionTests
```

Casos:

- workspace vacio;
- repo faltante;
- repo limpio;
- repo dirty;
- origin correcto;
- origin incorrecto;
- repo opcional omitido;
- `DocuArchiCore.Web` omitido por defecto;
- workspace full;
- workspace partial;
- workspace catalog-only;
- `SyncMode none`;
- `SyncMode fetch`;
- `SyncMode pull`;
- `api:run` no existe -> warning;
- `api:run` existe -> ValidateOnly invocado;
- output json;
- reportes generados.

Las pruebas no deben clonar GitHub real.

Usar:

- repos temporales;
- bare repos locales;
- fixtures de catalogo;
- mocks de comandos opcionales.

---

# PRUEBAS E2E DE TOOLING

## E2E-001

Workspace vacio.

Resultado:

```text
bootstrap OK
```

## E2E-002

Repo faltante.

Resultado:

```text
clone OK
```

## E2E-003

Repo existente limpio.

Resultado:

```text
sync none/fetch OK segun modo
```

## E2E-004

Repo dirty.

Resultado:

```text
warning, no pull
```

## E2E-005

Origin incorrecto.

Resultado:

```text
fail en NonInteractive
```

## E2E-006

Repo opcional omitido.

Resultado:

```text
PASS
```

## E2E-007

`api:run` disponible.

Resultado:

```text
ValidateOnly invocado y reportado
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

- onboarding;
- reproducibilidad;
- local development;
- Codespaces;
- DX;
- reduccion de conocimiento tribal.

## design.md

Definir:

- orquestacion;
- dependencias;
- fallback si comandos no existen;
- sync;
- workspace modes;
- reportes;
- observabilidad;
- no duplicacion de bootstrap/doctor/api-run.

## tasks.md

Debe incluir:

1. revisar comandos disponibles;
2. parser catalogo;
3. orquestacion bootstrap;
4. sync mode seguro;
5. restore;
6. build;
7. guard advisory;
8. doctor conditional;
9. api validation conditional;
10. reportes;
11. pruebas;
12. documentacion.

## sync.md

Impacto esperado:

| Repo | Impacto esperado |
| --- | --- |
| DocuArchiCore | implementation_required |
| Tools/jira-open | implementation_required |
| DocuArchi.Api | validation_only |
| MiApp.Services | validation_only |
| MiApp.Repository | validation_only |
| CI | no_code_change |
| Codespaces | documentation_only |

No modificar repos satelite salvo que el descubrimiento demuestre una incompatibilidad real y se documente.

---

# SPECS OBLIGATORIAS

Agregar escenarios:

- workspace reconstruible desde solo repo coordinador;
- repos requeridos se materializan desde catalogo;
- `DocuArchiCore.Web` se omite por defecto;
- origin incorrecto falla en NonInteractive;
- repo dirty no recibe pull;
- `SyncMode pull` no es default;
- build usa `--no-restore` despues de restore;
- `api:run` se invoca solo si existe y no se omite;
- si `api:run` no existe, no se afirma Swagger validado;
- reportes se generan en `Tools/jira-open/.opsxj/reports/`.

---

# DOCUMENTACION TECNICA OBLIGATORIA

Crear:

```text
Docs/Architecture/MultiRepo/SCRUM-XXX-Workspace-Reconstruction.md
```

Debe incluir:

- bootstrap;
- doctor;
- api run;
- hygiene;
- workspace modes;
- troubleshooting;
- reportes;
- local Windows;
- Codespaces;
- limites frente a Prompt 4, 5 y 8.

Actualizar:

```text
Docs/Architecture/DevWorkflow/MultiRepo-Architecture-Audit.md
```

Agregar:

- workspace reconstruction;
- bootstrap;
- doctor;
- api validation;
- governance;
- reconstruccion desde Git.

---

# BUILD / VALIDACION

Ejecutar segun alcance implementado:

```powershell
npm.cmd --prefix Tools/jira-open run opsxj:workspace:bootstrap -- -DryRun -Output json
```

```powershell
npm.cmd --prefix Tools/jira-open run opsxj:workspace:doctor
```

```powershell
npm.cmd --prefix Tools/jira-open run opsxj:api:run -- -ValidateOnly -NoBrowser
```

Si se crea wrapper:

```powershell
npm.cmd --prefix Tools/jira-open run opsxj:workspace:reconstruct -- -DryRun -Output json
```

Validar OpenSpec:

```powershell
openspec.cmd validate <change-name> --strict
```

Build .NET completo solo aplica si se ejecuta reconstruccion real con repos disponibles. Si las pruebas usan fixtures, documentar alcance.

---

# ENTREGABLES

Codigo:

- orquestacion reconstruction si aplica;
- parametros seguros;
- reportes;
- observabilidad;
- pruebas.

OpenSpec:

- proposal;
- design;
- tasks;
- sync;
- specs.

Documentacion:

- reconstruction;
- onboarding;
- troubleshooting;
- comandos oficiales.

Reporte:

- builds;
- validaciones;
- riesgos residuales;
- comandos ausentes;
- deuda fuera de alcance.

---

# CRITERIOS DE ACEPTACION

- Workspace reconstruible desde Git usando comandos oficiales.
- `repo-catalog.json` es unica fuente de verdad de repos.
- No rutas hardcodeadas.
- No overwrite de cambios locales.
- Soporte FULL/PARTIAL/CATALOG_ONLY.
- Soporte `SyncMode`.
- `SyncMode pull` no es default.
- `DocuArchiCore.Web` se omite por defecto.
- Usa `materializeOnlyOnExplicitImpact`.
- Usa `allowedBaseBranches`.
- Guard advisory integrado.
- Doctor integrado si existe.
- API validation integrada si `api:run` existe.
- Si `api:run` no existe, no se afirma Swagger validado.
- Reportes generados en ruta controlada.
- Documentacion actualizada.
- OpenSpec completo y valido.

---

# INSTRUCCION FINAL

Implementar reconstruccion completa del workspace DocuArchi desde Git como orquestacion segura sobre `workspace:bootstrap`, `workspace:doctor`, `workspace:hygiene` y `api:run` cuando existan, utilizando exclusivamente `repo-catalog.json`, con sincronizacion controlada, sin rutas hardcodeadas, sin `pull` por defecto, sin sobrescribir cambios locales, sin afirmar validaciones no ejecutadas y garantizando compatibilidad con Windows local, Codespaces y diagnostico futuro.

## Approach

- Convertir requerimientos del issue en deltas OpenSpec claros y testeables.
- Aplicar restricciones de repositorio, arquitectura y pruebas de OPSXJ_BACKEND_RULES.
- Definir alcance y no-alcance antes de implementar.
- Validar con openspec.cmd validate scrum-266-reconstruir-workspace-completo.