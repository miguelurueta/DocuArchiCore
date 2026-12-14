# jira-open Commands

`opsxj:orchestrate:new` incorpora `documentation-radiography-policy: v1` para cambios nuevos. Cada scope documental declara `qualityPolicy: radiografia-v1`: resumen de funciones con rutas, atributos/operaciones reales, secuencia propia por API con filtros/helpers, visor con zoom y SVG/PNG, revisión vigente y evidencia real de E2E/SQL cuando corresponda. El gate local de publicación bloquea omisiones. La revisión de inicio sigue siendo informativa y los cambios históricos pueden adoptar la política explícitamente. [Formato y límites](../../Docs/Architecture/Core/REGLA-VALIDACION-DOCUMENTAL-LOCAL.md#calidad-obligatoria-para-cambios-nuevos-radiografia-v1).

This folder exposes PowerShell-based integration commands for OpenSpec + Jira.

Validación documental final **solo local**: `npm.cmd --prefix Tools/jira-open run opsxj:docs-validate-local -- -ConfigPath Docs/<ruta>/documentation-local.json`.
Los cambios nuevos declaran alcance en `local-documentation.json` del cambio y llevan
`documentation-local-policy: v1`; antes de publicar se comprueban documentos, Mermaid,
símbolos Roslyn, firmas, inventario y casos. `docs-review` ejecuta el control cuando la carpeta
incluye el contrato. Los resultados vigentes se reutilizan por hashes; no se modifica CI.
[DOC-01 a DOC-08: contrato, exportación, worktrees, caché y límites](../../Docs/Architecture/Core/REGLA-VALIDACION-DOCUMENTAL-LOCAL.md).
Pruebas focales explícitas: `npm.cmd --prefix Tools/jira-open run opsxj:test-documentation-local`.

Los cambios nuevos de `opsxj:orchestrate:new -- SCRUM-XXX -NonInteractive`
incorporan [LEG-01 a LEG-08](../../Docs/Architecture/Core/REGLA-LEGIBILIDAD-METODOS.md):
nombres descriptivos en español y XML útil en métodos C# afectados.
`opsxj:orchestrate:publish` reanaliza el código y exige aceptación semántica vigente
en `architecture-review.json.codeReadabilityReview`. Requiere SDK .NET 10 si hay
fuentes productivas afectadas; usa Roslyn del SDK, sin paquetes adicionales.
Inventario manual: `npm.cmd --prefix Tools/jira-open run opsxj:code-readability -- -RequestPath <request.json>`;
agregar `-Verify` exige revisión. El JSON contiene
`repositories: [{name, root, baseRef}]` y opcionalmente `review`, con el mismo
formato de `codeReadabilityReview` explicado en la norma.
Los cambios anteriores conservan sus artefactos; pueden adoptar explícitamente
`<!-- code-readability-policy: v1 -->` en su diseño y agregar tareas/evidencia.
La validación estructural no certifica que un nombre o comentario describa el comportamiento.

`opsxj:prompt-review` también exige las instrucciones LEG en prompts que crean o
modifican funciones C# de producción. Las omisiones son BLOCKER (exit 1); un alcance
ambiguo es MAJOR (exit 0, requiere revisión). Referencias, ejemplos y código de muestra
no acreditan instrucciones. `npm.cmd --prefix Tools/jira-open run opsxj:test-prompt-review --`
ejecuta sus pruebas textuales y CLI junto a las regresiones ERR. Ejemplo completo:
`fixtures/prompt-review/legibilidad-compliant.md`. Un PASS textual no valida la implementación.

Observabilidad opcional de publicación: añadir `-MeasurePublish` a
`npm.cmd --prefix Tools/jira-open run opsxj:orchestrate:publish -- SCRUM-XXX -NonInteractive`.
Genera reportes locales ignorados sin consultas remotas adicionales.
[Uso, contrato y límites](../../Docs/Architecture/Opsxj/Core/Observabilidad-Publish-Opcional/README.md).

Consolidación entre invocaciones y diagnóstico histórico de CI: `-MeasurePublishCi`
(implica medición, añade consultas GET con `gh`). También disponible sin publicar:
`npm.cmd --prefix Tools/jira-open run opsxj:publish:report -- --repo-root D:/ruta/DocuArchiCore --issue SCRUM-XXX --collect-ci`.
[Tiempos, fallos, reintentos y cobertura](../../Docs/Architecture/Opsxj/Core/SCRUM-PENDIENTE-Consolidacion-Publish-CI/README.md).

Publicación de prompts individuales/carpetas, grupos, vínculos y actualizaciones:
[guía de opsxj:jira-batch](../../openspec/changes/archive/2026-10-23-opsxj-jira-batch/implementation.md).
Entrada: `npm.cmd --prefix Tools/jira-open run opsxj:jira-batch -- --help`.
Planifica primero; `apply` publica. No requiere un plan JSON escrito a mano.

Guia recomendada de operacion multi-repo:
- `Docs/Guia_Opsxj_MultiRepo.md`
- Politica operativa de agentes Codex:
  - `Docs/Codex-Agent-Strategy.md`

## Prerequisites

- `openspec.cmd` available in PATH
- `git` with a configured `origin` remote
- GitHub connection:
  - Preferred: `GITHUB_TOKEN` (PAT) configured in `Tools/jira-open/.jira-open.env` or env var
  - Fallback: `gh` (GitHub CLI) in PATH and authenticated (`gh auth login`)
- PowerShell execution with `-ExecutionPolicy Bypass`
- Jira config:
  - Fill `Tools/jira-open/.jira-open.env` (local file), or
  - Export env vars `JIRA_BASE_URL`, `JIRA_EMAIL`, `JIRA_API_TOKEN`
- Git/GitHub connection config in the same `Tools/jira-open/.jira-open.env`:
  - `GIT_REMOTE_NAME` (default: `origin`)
  - `GIT_BASE_BRANCH` (optional, overrides base branch auto-detection for PRs)
  - `GITHUB_TOKEN` (recommended; enables direct GitHub API auth for PR create/list/merge checks)
  - `GITHUBREPO` or `GITHUB_REPO` (optional). If empty, `opsxj` auto-detects `owner/repo` from `git remote get-url <GIT_REMOTE_NAME>`.
  - `OPSXJ_IMPACT_REPOS` (optional, comma-separated repo names from catalog; forces impacted repos for `opsxj:new`)
  - `OPSXJ_IMPLEMENTATION_REPOS` (optional, comma-separated repo names from catalog; only these satellite repos are promoted to `implementation_required` and allowed to open PRs)
  - `OPSXJ_TRACEABILITY_REPOS` (optional, comma-separated repo names from catalog; explicit label for repos that stay `traceability_only` in `sync.md`)
  - `OPSXJ_READONLY_REPOS` (optional, comma-separated repo names from catalog; marked as `solo consulta (sin cambios)` and excluded from impact)
  - `OPSXJ_MIGRATION_READONLY_REPO_PATHS` (optional, semicolon-separated absolute paths to legacy/migration repos used only as reference when issue text contains `MIGRACION-NET <NombreFuncion>`)

## Commands

Run from repository root:

```powershell
npm.cmd --prefix Tools/jira-open run opsxj:test-jira
```

Then create a change:

```powershell
npm.cmd --prefix Tools/jira-open run opsxj:new -- <ISSUE-KEY>
```

Enterprise/headless mode:

```powershell
npm.cmd --prefix Tools/jira-open run opsxj:new -- <ISSUE-KEY> -NonInteractive
```

Orchestrated multi-repo mode from `DocuArchiCore`:

```powershell
npm.cmd --prefix Tools/jira-open run opsxj:orchestrate:new -- <ISSUE-KEY> -NonInteractive
```

Inspect orchestrated ticket status without changing Jira, GitHub, Git, or OpenSpec:

```powershell
npm.cmd --prefix Tools/jira-open run opsxj:orchestrate:status -- <ISSUE-KEY>
npm.cmd --prefix Tools/jira-open run opsxj:orchestrate:status -- <ISSUE-KEY> -Output json
npm.cmd --silent --prefix Tools/jira-open run opsxj:orchestrate:status -- <ISSUE-KEY> -Output json
```

`opsxj:orchestrate:status` reads the active OpenSpec change, `tasks.md`, `sync.md`, `PR Composition Strategy`, OpenSpec review environment variables, PR references, and validation evidence when available. It reports a single `Next action` so humans and agents can resume the correct flow without relying on conversation memory.

Use `npm.cmd --silent` when a machine consumer needs raw JSON without the npm run banner.

Publish satellite PRs from real diffs:

```powershell
npm.cmd --prefix Tools/jira-open run opsxj:orchestrate:publish -- <ISSUE-KEY> -NonInteractive
```

Default publish stays lightweight: it does not run `dotnet build`, does not run `opsxj:api:run`, and does not require local build/API evidence.

Strict local evidence mode is explicit:

```powershell
npm.cmd --prefix Tools/jira-open run opsxj:orchestrate:publish -- <ISSUE-KEY> -NonInteractive -RequireValidationEvidence
```

`-RequireValidationEvidence` reads existing evidence and blocks publish when required checks are missing, failed, stale, or tied to another issue/change. It still does not execute build/API. Run validation manually, then record evidence:

```powershell
npm.cmd --prefix Tools/jira-open run opsxj:validation:evidence -- -IssueKey <ISSUE-KEY> -Type workspace_guard -Scope changed_only -Status PASS
npm.cmd --prefix Tools/jira-open run opsxj:validation:evidence -- -IssueKey <ISSUE-KEY> -Type dotnet_build -Scope repo_build -Status PASS
npm.cmd --prefix Tools/jira-open run opsxj:validation:evidence -- -IssueKey <ISSUE-KEY> -Type dotnet_build -Scope full_reconstruct -Status PASS
npm.cmd --prefix Tools/jira-open run opsxj:validation:evidence -- -IssueKey <ISSUE-KEY> -Type api_run -Scope swagger_validate -Status PASS
```

Evidence is stored at `Tools/jira-open/.opsxj/reports/validation-evidence.json` with `schemaVersion`, `generatedAtUtc`, `issueKey`, `changeName`, `commitSha`, and `checks[]`. `commitSha` is captured from `git rev-parse HEAD` when evidence is recorded. Build/API evidence is current when it matches `HEAD`, or when it points to an ancestor and the only later committed change is the evidence JSON itself.

Before publishing, complete the generated `## PR Composition Strategy` section in `design.md`.

Required values:

- `Strategy`: `docs_only`, `single_repo`, `multi_repo_independent`, `multi_repo_compatible_sequence`, or `multi_repo_breaking_sequence`
- `Final integration PR`: explicit PR, coordinator PR reference, or `n/a` for `docs_only`
- `Full reconstruct policy`: `not_required`, `final_pr_only`, `every_backend_pr`, or `manual_dispatch_only`
- `PR Plan`: concrete rows with `Repo`, `PR Type`, `Validation Mode`, dependencies and merge gate

`opsxj:orchestrate:publish` blocks while the strategy is `pending`, while the final integration PR or full reconstruct policy is unresolved, or when plan values are invalid. `opsxj:orchestrate:archive` revalidates the plan against `sync.md` and requires final integration evidence with `Validation Mode = full_reconstruct` unless the strategy is `docs_only`.

Strict evidence maps to `Validation Mode`:

- `docs_only`: no build/API evidence.
- `fast_check`: `workspace_guard` PASS with `changed_only` or stronger.
- `repo_build`: `dotnet_build` PASS with `repo_build` or `full_reconstruct`.
- `architecture_guard`: `workspace_guard` PASS with `changed_only` or stronger.
- `full_reconstruct`: `dotnet_build` PASS with `full_reconstruct`; if `sync.md` clearly marks `DocuArchi.Api` as `implementation_required`, also requires `api_run` PASS with `swagger_validate`.

Temporary repository visibility for GitHub Actions billing/minute blocks:

```powershell
npm.cmd --prefix Tools/jira-open run opsxj:repo-visibility -- -Visibility public
npm.cmd --prefix Tools/jira-open run opsxj:repo-visibility -- -Visibility public -ConfirmVisibilityChange
```

Preferred integrated flow for publish when GitHub Actions is blocked by private-repository minute limits:

```powershell
npm.cmd --prefix Tools/jira-open run opsxj:orchestrate:publish -- SCRUM-000 -NonInteractive -TemporaryPublicRepos
```

`-TemporaryPublicRepos` is explicit opt-in. Before opening the window, publish validates that the persisted `orchestration-state.json` and `sync.md` agree on each repository's declared impact. It changes only repositories declared `implementation_required` to `PUBLIC`, runs the normal publish flow, and restores them to `PRIVATE` in a `finally` block even if publish fails. A `traceability_only` or `no_code_change` row never authorizes a worktree, branch, commit, push, PR lookup/creation, or visibility change; local divergence must be handled in a separate ticket.

The first command is a dry run. The second command applies the change to the standard backend repositories:

- `miguelurueta/DocuArchiCore`
- `miguelurueta/DocuArchi.Api`
- `miguelurueta/MiApp.DTOs`
- `miguelurueta/MiApp.Repository`
- `miguelurueta/MiApp.Services`

After Actions validation and manual merge/archive finish, restore private visibility:

```powershell
npm.cmd --prefix Tools/jira-open run opsxj:repo-visibility -- -Visibility private
npm.cmd --prefix Tools/jira-open run opsxj:repo-visibility -- -Visibility private -ConfirmVisibilityChange
```

This command uses `gh repo edit --visibility <public|private> --accept-visibility-change-consequences` and requires an authenticated GitHub CLI with repository administration permission. Public visibility exposes source code, Git history, public repository metadata and any visible collaboration surface while the window remains open. Do not leave the repositories public after the validation window.

Orchestrated multi-repo archive from `DocuArchiCore`:

```powershell
npm.cmd --prefix Tools/jira-open run opsxj:orchestrate:archive -- <ISSUE-KEY|CHANGE-NAME> -NonInteractive
```

After remote verification succeeds, the command reconciles the coordinator locally: it removes only the dedicated `.tmp/opsxj-archive/<issue>` worktree and matching metadata, then returns a clean coordinator checkout to the updated base branch (normally `main`). The same reconciliation runs with `-Resume` when the archive already existed on the remote base, so it also repairs archives completed by an earlier version of the flow.

If the dedicated worktree has meaningful local changes, the coordinator checkout is dirty, or local `main` diverges from the remote base, the archive remains remotely completed and Jira remains finalized. The command reports `Archive local reconciliation: pending` with a reason, preserves local state, and can be rerun with `-Resume` after the condition is resolved; it never resets, overwrites divergent refs, or deletes another change's worktree.

Review enterprise technical documentation structure against the architecture skill and Almacenamiento reference:

```powershell
npm.cmd --prefix Tools/jira-open run opsxj:docs-review -- <DOCS-FOLDER|ISSUE-KEY>
```

`opsxj:docs-review` is local and read-only. It validates the Core/SCRUM technical documentation shape, required files, API/frontend/test/observability sections, and renderable diagrams using `Docs/Architecture/Core/Skills/backend-architecture-review-skill-draft.md` plus the Almacenamiento enterprise documentation baseline. The JSON report is written to `Tools/jira-open/.opsxj/reports/docs-review-report.json`. `opsxj:orchestrate:new` runs the same review as a non-blocking advisory when it can resolve a documentation folder for the issue.

`opsxj:prompt-review` retains its base API rules and adds [ERR-01 to ERR-08](../../Docs/Architecture/Core/REGLA-DIAGNOSTICO-ERRORES-API.md) for new APIs and explicit error-handling/contract changes. Declare applicability using the [prompt section template](../../Docs/Architecture/Core/Prompts/PLANTILLA-Contrato-Errores-Api.md). Scope ambiguity is a MAJOR requiring manual review; exit 0 still means no BLOCKER, not runtime compliance. The report schema and exit codes remain unchanged. Critical APIs keep their existing catalog/factory rules. Run `opsxj:test-prompt-review` for isolated local fixtures; to review a document, run `powershell -NoProfile -ExecutionPolicy Bypass -File Tools/jira-open/opsxj.ps1 prompt-review <path>`.

Run environment diagnostics before `new/archive`:

```powershell
npm.cmd --prefix Tools/jira-open run opsxj:doctor -- [ISSUE-KEY]
```

Validate non-interactive prerequisites:

```powershell
npm.cmd --prefix Tools/jira-open run opsxj:doctor -- [ISSUE-KEY] -NonInteractive
```

Prepare or diagnose the physical multi-repo backend workspace:

```powershell
npm.cmd --prefix Tools/jira-open run opsxj:workspace:bootstrap
npm.cmd --prefix Tools/jira-open run opsxj:workspace:doctor
npm.cmd --prefix Tools/jira-open run opsxj:workspace:reconstruct
```

Preview repository materialization without cloning:

```powershell
npm.cmd --prefix Tools/jira-open run opsxj:workspace:bootstrap -- -DryRun
npm.cmd --prefix Tools/jira-open run opsxj:workspace:reconstruct -- -DryRun -Output json
```

Run headless diagnostics or machine-readable output:

```powershell
npm.cmd --prefix Tools/jira-open run opsxj:workspace:doctor -- -Mode ci
npm.cmd --prefix Tools/jira-open run opsxj:workspace:doctor -- -Output json
```

Run the backend API resolved from `repo-catalog.json` and validate Swagger:

```powershell
npm.cmd --prefix Tools/jira-open run opsxj:api:run
npm.cmd --prefix Tools/jira-open run opsxj:api:run -- -ValidateOnly
npm.cmd --prefix Tools/jira-open run opsxj:api:run -- -NoBrowser
npm.cmd --prefix Tools/jira-open run opsxj:api:run -- -ValidateOnly -Output json
```

Reconstruct a fresh local multi-repo workspace from the coordinator repo:

```powershell
git clone https://github.com/miguelurueta/DocuArchiCore.git DocuArchiCore\DocuArchiCore
cd DocuArchiCore\DocuArchiCore
npm.cmd --prefix Tools/jira-open run opsxj:workspace:reconstruct -- -WorkspaceRoot .. -SyncMode none
```

`workspace:reconstruct` is the wrapper for onboarding and recovery. It loads `repo-catalog.json`, runs hygiene/guard advisory checks, delegates materialization to `workspace:bootstrap`, runs `workspace:doctor`, optionally builds, and validates the API through `api:run` unless skipped. It does not run `git pull` by default and does not materialize `DocuArchiCore.Web` unless explicitly requested through optional repo materialization.

Detailed documentation:

- `Docs/Architecture/MultiRepo/SCRUM-262-Workspace-Bootstrap-Doctor.md`
- `Docs/Architecture/MultiRepo/Workspace-Bootstrap-Doctor-User-Guide.md`
- `Docs/Architecture/MultiRepo/Workspace-Bootstrap-Doctor-Runbook.md`
- `Docs/Architecture/MultiRepo/SCRUM-263-ApiRun-Lifecycle.md`
- `Docs/Architecture/MultiRepo/SCRUM-266-Workspace-Reconstruction.md`

Repository target mode:

- Auto-detection (default) or explicit configuration via `OPSXJ_IMPACT_REPOS`:

```powershell
npm.cmd --prefix Tools/jira-open run opsxj:new -- <ISSUE-KEY>
```

Run PR flow tests:

```powershell
npm.cmd --prefix Tools/jira-open run opsxj:test-pr
```

Run archive flow tests:

```powershell
npm.cmd --prefix Tools/jira-open run opsxj:test-archive
```

Run orchestrated worktree flow tests:

```powershell
npm.cmd --prefix Tools/jira-open run opsxj:test-orchestrate-worktree
```

Run orchestrated publish flow tests:

```powershell
npm.cmd --prefix Tools/jira-open run opsxj:test-orchestrate-publish
```

Run PR Composition Strategy gate tests:

```powershell
npm.cmd --prefix Tools/jira-open run opsxj:test-pr-composition
```

Run validation evidence gate tests:

```powershell
npm.cmd --prefix Tools/jira-open run opsxj:test-validation-evidence
```

Run GitHub workflow metadata decision tests:

```powershell
npm.cmd --prefix Tools/jira-open run opsxj:test-ci-pr-validation
```

Run orchestrated impact classification tests:

```powershell
npm.cmd --prefix Tools/jira-open run opsxj:test-orchestrate-impact
```

Run orchestrated archive tests:

```powershell
npm.cmd --prefix Tools/jira-open run opsxj:test-orchestrate-archive
```

Run API lifecycle tests:

```powershell
npm.cmd --prefix Tools/jira-open run opsxj:test-api-run
```

Run workspace reconstruction tests:

```powershell
npm.cmd --prefix Tools/jira-open run opsxj:test-workspace-reconstruct
```

Run repository visibility tooling tests:

```powershell
npm.cmd --prefix Tools/jira-open run opsxj:test-repo-visibility
```

Validate configuration catalog and secret governance:

```powershell
npm.cmd --prefix Tools/jira-open run opsxj:test-config-catalog
npm.cmd --prefix Tools/jira-open run opsxj:workspace:guard -- -Mode strict -ChangedOnly
npm.cmd --prefix Tools/jira-open run opsxj:workspace:doctor
```

Configuration governance documentation:

- `Docs/Architecture/MultiRepo/SCRUM-264-Configuration-Catalog.md`

Audit workspace clones and worktrees without deleting anything:

```powershell
npm.cmd --prefix Tools/jira-open run opsxj:workspace:hygiene
npm.cmd --prefix Tools/jira-open run opsxj:workspace:hygiene -- -Output json
npm.cmd --prefix Tools/jira-open run opsxj:workspace:doctor -- -CheckAmbiguousClones
npm.cmd --prefix Tools/jira-open run opsxj:test-workspace-hygiene
```

Workspace hygiene documentation:

- `Docs/Architecture/MultiRepo/SCRUM-265-Workspace-Hygiene.md`

Archive by issue key (or explicit change name):

```powershell
npm.cmd --prefix Tools/jira-open run opsxj:archive -- <ISSUE-KEY|CHANGE-NAME> [-Yes] [-SkipSpecs]
```

Archive in enterprise/headless mode:

```powershell
npm.cmd --prefix Tools/jira-open run opsxj:archive -- <ISSUE-KEY|CHANGE-NAME> -NonInteractive [-Yes] [-SkipSpecs]
```

Example:

```powershell
npm.cmd --prefix Tools/jira-open run opsxj:archive -- OPSXJ-200 -Yes -SkipSpecs
```

Transition Jira issue to done state (without local archive operations):

```powershell
npm.cmd --prefix Tools/jira-open run opsxj:jira-done -- <ISSUE-KEY>
```

List pending Jira tickets (read-only):

```powershell
npm.cmd --prefix Tools/jira-open run opsxj:jira-pending -- [PROJECT-KEY|ISSUE-KEY|jql:<QUERY>]
```

## Notes

- `opsxj.ps1` imprime hints operativos de agentes Codex por comando. Son recomendaciones de uso, no seleccion automatica de modelo.
- La politica operativa de agentes esta documentada en `Docs/Codex-Agent-Strategy.md`.
- Regla rapida:
  - subagente mini para exploracion, OpenSpec, analisis focal, logs, pruebas focales y documentacion
  - agente principal para Jira/Git/GitHub, PRs, archive, validacion final y decisiones multi-repo
- `opsxj:new` creates/updates `openspec/changes/<change-name>/` artifacts (including `sync.md` impact matrix), runs `openspec.cmd validate`, transitions Jira to `En curso` after successful OpenSpec validation, creates/pushes a branch, opens or reuses a GitHub PR, transitions Jira to `En Revision` when the PR is available, and adds a Jira comment with the PR URL plus the manual-merge reminder when the PR is newly created.
- `opsxj:new -NonInteractive` keeps the same flow but requires preauthorized Jira/GitHub credentials and blocks interactive GitHub auth fallback.
- `opsxj:orchestrate:new -NonInteractive` must run from `DocuArchiCore`, keeps OpenSpec centralized there, opens only the coordinator PR, and prepares clean satellite primary checkouts on the ticket branch before deferring PR creation to `opsxj:orchestrate:publish`.
- `opsxj:orchestrate:publish -NonInteractive` promotes only satellite repos with real diffs to `implementation_required`, publishes from the prepared primary checkout when available, creates/reuses managed worktrees only as fallback, and opens PRs only for those repos.
- `opsxj:orchestrate:publish` now enforces OpenSpec gates before publishing: `tasks.md` must have no pending `- [ ]` items and review confirmation must be provided.
- `opsxj:orchestrate:publish` now enforces PR Composition Strategy before satellite PR publication. This is the integration point between OPSXJ planning and GitHub workflow expectations; GitHub Actions optimization remains a separate phase.
- GitHub Actions can now consume `.opsxj/pr-validation.json` to choose proportional PR validation. Missing metadata keeps current full reconstruct behavior.
- CI validation modes are `docs_only`, `fast_check`, `repo_build`, `architecture_guard`, and `full_reconstruct`.
- `push` to `main`, `finalIntegration=true`, and `fullReconstructRequired=true` always force `full_reconstruct`.
- Metadata guards are allowlisted. The workflow must not execute arbitrary commands from JSON.
- Managed satellite worktrees persist across reruns for the same issue/repo only when fallback isolation is required, and their metadata is tracked under `.opsxj/orchestrator/worktrees/<ISSUE>/`.
- `sync.md` now records both `Impacta?` and `Tipo impacto` with `implementation_required`, `traceability_only`, and `no_code_change`.
- `opsxj:orchestrate:new` now leaves impacted satellites deferred/tracked until `opsxj:orchestrate:publish` detects a real implementation diff.
- `opsxj:orchestrate:publish` updates `sync.md` from `traceability_only` to `implementation_required` when a satellite repo actually gets published.
- `OPSXJ_TRACEABILITY_REPOS` remains available as an explicit label for repos that should stay traceability-only in `sync.md`.
- `opsxj:orchestrate:archive -NonInteractive` must run from `DocuArchiCore` and archives only after validating merge real del branch del cambio y del PR asociado en cada repo impactado.
- `opsxj:archive` / `opsxj:orchestrate:archive` now enforce OpenSpec gates before archive: completed `tasks.md` and explicit review confirmation.
- `opsxj:orchestrate:archive` now validates PR Composition Strategy consistency with `sync.md` and requires the final integration row to declare `full_reconstruct`.
- `opsxj:orchestrate:archive` now uses merged satellite PRs as the primary signal and tolerates deleted remote branches after merge.
- `opsxj:orchestrate:archive` reconciles the dedicated archive worktree and matching metadata after remote completion, returns a clean coordinator checkout to the current base branch, and reports safe local cleanup as pending when user state must be preserved.
- `opsxj:new` requires a valid Jira issue. If Jira lookup fails, the command stops and does not create artifacts.
- `opsxj:doctor` validates tooling, clean working tree, Jira/GitHub token configuration, git remote/base branch, and optional Jira issue lookup.
- `opsxj:doctor -NonInteractive` reports `execution_mode: noninteractive` and validates the same flow for headless use.
- `opsxj:jira-pending` lists pending Jira tickets (`statusCategory != Done`) for a project or custom JQL without changing Jira/Git/GitHub state.
- Missing parameters are handled as strict validation errors (no auto-correction or fallback execution).
- Interactive repo selection is disabled by policy. Use `OPSXJ_IMPACT_REPOS` and `OPSXJ_READONLY_REPOS` in `.jira-open.env`.
- `OPSXJ_READONLY_REPOS` entries are forced as non-impacted in `sync.md` with reason `solo consulta (sin cambios)`.
- `OPSXJ_MIGRATION_READONLY_REPO_PATHS` is appended to generated `sync.md` only when Jira ticket text contains `MIGRACION-NET <NombreFuncion>`.
- Trigger example:
  - `MIGRACION-NET ExecuteQ07InsertLogRespuestaAsync`
  - `MIGRACION-NET: RegistrarRadicacionEntranteAsync`
- `opsxj:new` now includes backend update baseline rules in generated artifacts via `openspec/context/OPSXJ_BACKEND_RULES.md`.
- PR title is based on Jira ticket `summary`.
- GitHub auth priority is `GITHUB_TOKEN` first, then `gh` CLI as fallback.
- In `-NonInteractive`, GitHub auth is token-only: `GITHUB_TOKEN` is mandatory and `gh auth login` is not used as an operational fallback.
- If a PR already exists for the change branch, `opsxj:new` reports that PR instead of creating a duplicate.
- Pull requests created by `opsxj` are never merged automatically; merge remains a manual reviewer action.
- `opsxj:archive` enforces merge validations and Jira transition; policy blocks `-NoValidate` and `-SkipJira`.
- OpenSpec review gate for publish/archive:
  - Set `OPSXJ_OPENSPEC_REVIEW_CONFIRMED=1` after reviewing `proposal.md`, `design.md`, `specs/*/spec.md`, `tasks.md`, and `sync.md`.
  - Optional reviewer tag: `OPSXJ_OPENSPEC_REVIEWED_BY=<name>`.
  - Without confirmation, publish/archive is blocked by policy.
- Emergency override for incomplete tasks/review gate:
  - Use `-ForceIncompleteTasks` only when strictly necessary.
  - The script records warning logs (`tasks_validation`, `openspec_review_gate`) with override metadata.
- `opsxj:archive` can only finish after all PRs associated in `sync.md` are effectively merged.
- `opsxj:archive` transitions Jira to done before local archive to avoid local/Jira drift.
- `opsxj:jira-done` is available for explicit Jira-only transition.
- Audit entries in `openspec/logs/*.log.jsonl` include the execution mode (`legacy` or `noninteractive`).
- Tooling protection: changes under `Tools/jira-open/**` are blocked by CI unless PR/commit metadata includes `opsx:explore` and authorization key `Maria20230126*`.
- In this environment, running via `npm --prefix Tools/jira-open` from repo root is more reliable than running from `Tools/jira-open` directly.

### Evidencia de construccion de APIs (SCRUM-425)
El gate arquitectonico requiere architecture-review.json.apiErrorReview: scope y reason; para APIs aplicables, ocho requisitos ERR-01..08 con explicacion, evidencia code/test/result (path y sha256), testCommand y testOutcome. Consultar Docs/Architecture/Core/REGLA-DIAGNOSTICO-ERRORES-API.md para formato y alcance. Las revisiones anteriores deben incorporar la declaracion antes de publicar. Se conservan modos obligatorio/advisory/off; los hashes no sustituyen revision semantica. Las pruebas focales se integran en opsxj:test-prompt-review.
