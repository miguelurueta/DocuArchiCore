## Context

- Jira issue key: `SCRUM-266`
- Jira summary: `RECONSTRUIR-WORKSPACE-COMPLETO`
- Jira URL: https://contasoftcompany.atlassian.net/browse/SCRUM-266
- Prompt base: `Docs/Architecture/MultiRepo/Prompts/PROMPT-09-reconstruir-workspace-completo-desde-repos-git.md`
- Source of truth: `openspec/context/repo-catalog.json`

SCRUM-266 completa la experiencia de reconstruccion del workspace multi-repo desde Git. Los comandos base ya existen o fueron definidos en SCRUM anteriores:

- SCRUM-259: `repo-catalog.json`.
- SCRUM-260/SCRUM-261: `workspace:guard` y gates.
- SCRUM-262: `workspace:bootstrap` y `workspace:doctor`.
- SCRUM-263: `api:run`.
- SCRUM-265: `workspace:hygiene`.

Este cambio no debe reimplementar esas capacidades. Debe orquestarlas de forma segura para un usuario que parte de un equipo nuevo con solo el repo coordinador clonado.

## Problem Statement

Actualmente el usuario puede clonar:

```powershell
git clone https://github.com/miguelurueta/DocuArchiCore.git DocuArchiCore\DocuArchiCore
```

pero el workspace puede quedar incompleto porque faltan repos hermanos, puede existir un remote incorrecto, puede haber clones historicos ambiguos, la solucion puede no compilar o Swagger puede no iniciar. El conocimiento de que comandos ejecutar, en que orden y con que parametros seguros sigue siendo tribal.

## Design Goals

- Proveer un flujo unico de reconstruccion local desde Git.
- Mantener `repo-catalog.json` como unica fuente de verdad.
- Reutilizar comandos existentes sin duplicar reglas.
- Evitar operaciones Git destructivas o sorpresivas.
- Omitir `DocuArchiCore.Web` por defecto.
- Generar diagnostico accionable para Windows local, Codespaces y CI futuro.
- Generar reporte machine-readable.

## Non-Goals

- No crear Controllers, Services, Repositories, DTOs ni Models de negocio.
- No modificar repos satelite salvo incompatibilidad real documentada.
- No reemplazar `workspace:bootstrap`.
- No reemplazar `workspace:doctor`.
- No reemplazar `api:run`.
- No implementar un secret scanner nuevo.
- No eliminar clones/worktrees historicos.
- No hacer `git pull` por defecto.

## Proposed Command

Agregar, si la evaluacion tecnica confirma que aporta DX, el wrapper:

```powershell
npm.cmd --prefix Tools/jira-open run opsxj:workspace:reconstruct
```

Parametros esperados:

```powershell
-WorkspaceRoot
-DryRun
-Materialization required|on_demand
-IncludeOptionalRepos
-SkipRestore
-SkipBuild
-SkipApiValidation
-NonInteractive
-SyncMode none|fetch|pull
-Output json
```

Defaults:

| Parametro | Default | Justificacion |
|---|---:|---|
| `SyncMode` | `none` | Evita pull automatico y conflictos locales. |
| `Materialization` | `required` | Reconstruye solo backend requerido. |
| `SkipApiValidation` | `false` si `api:run` existe | Valida Swagger cuando el tooling esta disponible. |
| `DocuArchiCore.Web` | omitido | No pertenece al build backend por defecto. |

## Orchestration Flow

```text
workspace:reconstruct
  -> load repo-catalog.json
  -> resolve WorkspaceRoot
  -> optional workspace:hygiene advisory
  -> workspace:bootstrap
  -> workspace:guard advisory
  -> workspace:doctor
  -> optional api:run -ValidateOnly -NoBrowser
  -> workspace-reconstruction-report.json
```

The wrapper MUST call existing scripts through the npm command surface where possible. It may parse their JSON output if `-Output json` is supported. It must not copy internal parser/rule logic from those scripts.

## Catalog Usage

Use real catalog fields:

- `workspace.defaultBaseBranch`
- `repos[].name`
- `repos[].canonicalName`
- `repos[].role`
- `repos[].relativePath`
- `repos[].remoteUrl`
- `repos[].projectFile`
- `repos[].requiredForBackendBuild`
- `repos[].optional`
- `repos[].materializeOnlyOnExplicitImpact`
- `repos[].allowedBaseBranches`
- `repos[].validationCommands`
- `allowedProjectReferences`

Do not introduce references to nonexistent fields such as `defaultBranch` or `materializeOnlyWhenImpacted`.

## Workspace Modes

| Mode | Meaning | Allowed actions |
|---|---|---|
| `full` | All required backend repos are present. | Doctor, restore, build and API validation may run. |
| `partial` | Some required repos are absent or failed. | Bootstrap incremental and controlled diagnostics. |
| `catalog_only` | Only coordinator/catalog context is available or dry-run is requested. | Plan/report only; no build/run/Swagger claims. |

## Git Safety

The reconstruction flow must be conservative:

- Do not run `git pull` unless `-SyncMode pull` is explicitly passed.
- Do not pull a dirty repo.
- Do not overwrite, checkout, reset, clean or delete user files.
- In `-NonInteractive`, fail on remote mismatch instead of asking.
- Sanitize remotes before logging if credentials are embedded.

## Optional Web Repo

`DocuArchiCore.Web` remains excluded by default. It may only be materialized when explicitly requested and when the catalog allows optional/on-demand materialization.

## Command Integration

| Command | When invoked | Blocking behavior |
|---|---|---|
| `workspace:hygiene` | Before materialization, if available. | Advisory; does not delete anything. |
| `workspace:bootstrap` | Main materialization step. | Blocking on controlled bootstrap failure. |
| `workspace:guard` | After bootstrap, `-Mode advisory`. | Findings reported; strict blocking belongs to publish/CI. |
| `workspace:doctor` | After bootstrap, if available. | Blocking only for command/runtime failure; warnings reported. |
| `api:run` | If available and API validation is not skipped. | Validation failure is reported as API validation failure. |

If a command is unavailable, reconstruction must record a warning and must not claim that command's validation passed.

## Reports

Create:

```text
Tools/jira-open/.opsxj/reports/workspace-reconstruction-report.json
```

Minimum fields:

```json
{
  "status": "PASS",
  "workspaceMode": "full",
  "syncMode": "none",
  "reposCloned": [],
  "reposExisting": [],
  "reposDirty": [],
  "reposFailed": [],
  "hygiene": "warning",
  "bootstrap": "passed",
  "guard": "advisory",
  "doctor": "passed",
  "apiValidation": "passed",
  "warnings": [],
  "errors": []
}
```

`-Output json` must write machine-readable JSON to stdout.

## Testing Strategy

Tests must avoid real GitHub cloning. Use temporary folders, local bare repos and catalog fixtures.

Required coverage:

- Fresh workspace/dry-run.
- Missing repo materialization.
- Existing clean repo.
- Dirty repo protection.
- Origin mismatch in `-NonInteractive`.
- Optional `DocuArchiCore.Web` omitted by default.
- `SyncMode none`, `fetch`, `pull`.
- Missing `api:run` warning without false Swagger pass.
- Existing `api:run` invoked when expected.
- JSON output and report generation.

## Documentation Strategy

Create:

```text
Docs/Architecture/MultiRepo/SCRUM-266-Workspace-Reconstruction.md
```

Update:

- `Tools/jira-open/README.md`
- `Docs/Architecture/DevWorkflow/MultiRepo-Architecture-Audit.md`

Documentation must include:

- New machine setup from `git clone`.
- Difference between bootstrap and reconstruct.
- Windows local examples.
- Codespaces notes.
- Troubleshooting for dirty repos, remote mismatch, missing SDK and Swagger validation.

## Risks

| Risk | Mitigation |
|---|---|
| Wrapper duplicates logic and diverges from bootstrap/doctor. | Wrapper only orchestrates commands and parses reports. |
| Pull causes unexpected local changes. | `SyncMode=none` by default; pull explicit only. |
| Web repo gets cloned accidentally. | Respect catalog optional flags and omit by default. |
| Swagger is reported valid without running API validation. | Report skipped/unavailable validations explicitly. |
| Tests depend on network. | Use local fixtures and bare repos. |
