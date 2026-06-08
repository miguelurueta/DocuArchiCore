## Context

- Jira issue key: SCRUM-260
- Jira summary: IMPLEMENTACION-WORKSPACE-GUARD
- Jira URL: https://contasoftcompany.atlassian.net/browse/SCRUM-260
- Source prompt: `Docs/Architecture/MultiRepo/Prompts/PROMPT-02-implementar-opsxj-workspace-guard.md`
- Architecture audit: `Docs/Architecture/DevWorkflow/MultiRepo-Architecture-Audit.md`
- Catalog dependency: `openspec/context/repo-catalog.json`
- Backend rules: `openspec/context/OPSXJ_BACKEND_RULES.md`

## Problem Statement

SCRUM-259 creo el catalogo multi-repo, pero el workspace todavia no tiene un guard local que use ese catalogo para detectar regresiones arquitectonicas. Sin ese guard, pueden reaparecer referencias no permitidas, includes cruzados, dependencias a `DocuArchiCore.Web`, repos requeridos ausentes o copias del tooling en repos satelite.

SCRUM-260 implementa una primera version segura: `workspace:guard` base. Debe reportar y bloquear deuda nueva en ejecucion local sin activar todavia enforcement obligatorio de CI/Codespaces y sin alterar los flujos de orquestacion existentes.

## Decision

Crear `Tools/jira-open/workspace-guard.ps1` y exponerlo mediante:

```powershell
npm.cmd --prefix Tools/jira-open run opsxj:workspace:guard -- -Mode advisory
npm.cmd --prefix Tools/jira-open run opsxj:workspace:guard -- -Mode strict
npm.cmd --prefix Tools/jira-open run opsxj:workspace:guard -- -Mode strict -Output json
npm.cmd --prefix Tools/jira-open run opsxj:workspace:guard -- -Mode strict -ChangedOnly
```

El guard consume `openspec/context/repo-catalog.json` como fuente de verdad. Las reglas de repos, Web opcional y dependencias permitidas vienen del catalogo. El script solo implementa validaciones genericas, parsing y reporting.

## Non Goals

- No reemplazar logica interna actual de `opsxj`.
- No modificar `orchestrate:new`.
- No modificar `orchestrate:publish`.
- No modificar `orchestrate:archive`.
- No activar CI enforcement obligatorio.
- No activar Codespaces enforcement obligatorio.
- No implementar scanner enterprise completo de secretos.
- No implementar ChangedOnly con merge-base o PR-base.
- No implementar bootstrap o doctor completo.
- No modificar `.sln`, `.csproj` ni codigo .NET de negocio.

## Command Contract

### Parameters

| Parametro | Valores | 2A behavior |
|---|---|---|
| `-Mode` | `advisory`, `strict` | `advisory` reporta; `strict` falla ante violaciones no aceptadas |
| `-Output` | `human`, `json` | default `human`; JSON limpio sin logs humanos |
| `-ChangedOnly` | switch | compara `HEAD` contra working tree local |

### Advisory

`advisory` debe:

- reportar violaciones;
- reportar baseline hits;
- devolver exit code 0 para violaciones normales;
- fallar solo por errores runtime irrecuperables: catalogo inexistente/invalido, baseline invalido si existe, `.csproj` corrupto, `.sln` corrupta.

### Strict

`strict` debe:

- fallar con exit code distinto de cero ante violaciones `error` no aceptadas por baseline;
- fallar si el baseline esta vencido;
- fallar si el catalogo es invalido;
- fallar si runtime validation critica falla.

## Source Of Truth

El guard debe leer:

```text
openspec/context/repo-catalog.json
```

Validaciones minimas:

- `schemaVersion`
- `workspace`
- `repos`
- `repo.name`
- `repo.role`
- `repo.relativePath`
- `repo.requiredForBackendBuild`
- `repo.optional`
- `repo.materializeOnlyOnExplicitImpact`
- `allowedProjectReferences`

Reglas de catalogo criticas:

- `MiApp.Repository` no debe permitir `MiApp.Services`.
- `DocuArchiCore.Web` debe tener `requiredForBackendBuild=false`, `optional=true`, `materializeOnlyOnExplicitImpact=true`.

## Baseline

Crear:

```text
openspec/context/workspace-guard-baseline.json
```

Formato:

```json
{
  "schemaVersion": "1.0",
  "entries": []
}
```

Entrada:

```json
{
  "rule": "no-cross-repo-compile-include",
  "file": "../MiApp.Repository/MiApp.Repository.csproj",
  "reason": "Deuda historica aceptada temporalmente.",
  "owner": "architecture",
  "acceptedUntil": "2026-07-31",
  "severity": "error"
}
```

Validaciones:

- `rule`, `file`, `reason`, `owner`, `acceptedUntil`, `severity` obligatorios.
- `owner` y `reason` no vacios.
- `acceptedUntil` ISO `yyyy-MM-dd`.
- `severity` en `error`, `warning`, `info`.
- `strict` falla si cualquier baseline esta vencido.
- baseline hit se calcula por `rule + file` normalizados.

## Rules

| Rule | Severity default | Descripcion |
|---|---|---|
| `no-disallowed-project-reference` | error | `ProjectReference` debe estar permitido por `allowedProjectReferences` |
| `no-cross-repo-compile-include` | error | prohibe `Compile Include` cruzado sin allowlist futura |
| `no-cross-repo-none-include` | error | prohibe `None Include` cruzado sin allowlist futura |
| `no-cross-repo-content-include` | error | prohibe `Content Include` cruzado sin allowlist futura |
| `no-cross-repo-link` | error | prohibe `Link` que materialice archivo de otro repo |
| `no-backend-reference-to-web` | error | backend activo no puede referenciar `DocuArchiCore.Web` |
| `no-missing-sln-project` | error | `.sln` no puede apuntar a proyecto inexistente |
| `no-missing-required-repo` | error | repo requerido por catalogo debe existir fisicamente |
| `no-satellite-tools-jira-open-copy` | warning | repos satelite no deben contener copia de `Tools/jira-open` |
| `no-obvious-secret-marker` | warning | deteccion basica de marcadores obvios; scanner enterprise queda para 2C |

## Parsing

### `.csproj`

- Usar XML PowerShell para estructura.
- Usar lectura por lineas para numero de linea cuando sea razonable.
- Validar `ProjectReference`, `Compile`, `None`, `Content`, `Link`.
- Resolver rutas relativas contra el directorio del `.csproj`.

### `.sln`

- Leer entradas `Project(...)`.
- Extraer rutas relativas.
- Ignorar project types no `.csproj` si no apuntan a archivo de proyecto.
- Validar existencia de rutas `.csproj`.

### ChangedOnly 2A

`-ChangedOnly` en 2A limita evaluacion a archivos reportados por:

```powershell
git diff --name-only HEAD
git ls-files --others --exclude-standard
```

No usa `merge-base`, base branch ni PR metadata. Eso queda para Prompt 2B.

## Output Human

Formato minimo:

```text
FAIL workspace:guard

Rule:
no-cross-repo-compile-include

Severity:
error

File:
../MiApp.Repository/MiApp.Repository.csproj

Line:
25

Problem:
MiApp.Repository compiles source from MiApp.Services.

Expected:
Move file to Repository, Services, or approved shared project.
```

## Output JSON

`-Output json` debe producir solo JSON:

```json
{
  "status": "FAIL",
  "mode": "strict",
  "summary": {
    "violations": 1,
    "baselineHits": 0,
    "warnings": 0
  },
  "violations": []
}
```

## Implementation Scope

Archivos esperados:

- `Tools/jira-open/workspace-guard.ps1`
- `Tools/jira-open/package.json`
- `openspec/context/workspace-guard-baseline.json`
- `Docs/Architecture/MultiRepo/SCRUM-260-Workspace-Guard-Rules.md`
- `Docs/Architecture/DevWorkflow/MultiRepo-Architecture-Audit.md`

## Compatibility

Este cambio es compatible con el codigo existente porque:

- agrega un comando nuevo;
- no cambia runtime de `opsxj.ps1`;
- no cambia publish/archive/new;
- no cambia `.sln`;
- no cambia `.csproj`;
- no cambia build .NET;
- no activa CI obligatorio;
- consume el catalogo creado en SCRUM-259.

## Risks

| Riesgo | Impacto | Mitigacion |
|---|---|---|
| Deuda historica existente puede disparar `strict` | Puede bloquear validacion local inicial | Usar baseline formal con expiracion |
| Secret scanning 2A es basico | Falsos negativos posibles | Dejar scanner enterprise para 2C |
| ChangedOnly 2A es local | No representa PR base | Dejar merge-base/output CI para 2B |
| No hay CI enforcement | Guard puede no ejecutarse automaticamente | Prompt 2D activara CI/Codespaces |

