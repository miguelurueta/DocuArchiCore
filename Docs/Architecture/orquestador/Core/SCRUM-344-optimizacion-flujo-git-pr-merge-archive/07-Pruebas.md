# Pruebas

## dotnet build

No aplica. El cambio es PowerShell tooling, no .NET.

## dotnet test

No aplica. No hay proyecto .NET modificado.

## E2E

No aplica E2E de API. La validacion equivalente es CLI real/focal con fixtures Git/OpenSpec/Jira/GitHub simulados.

## Comandos

```powershell
powershell.exe -NoProfile -ExecutionPolicy Bypass -File .\Tools\jira-open\test-opsxj-orchestrate-status.ps1
powershell.exe -NoProfile -ExecutionPolicy Bypass -File .\Tools\jira-open\test-opsxj-orchestrate-archive-flow.ps1
powershell.exe -NoProfile -ExecutionPolicy Bypass -File .\Tools\jira-open\test-opsxj-orchestrate-publish-flow.ps1
powershell.exe -NoProfile -ExecutionPolicy Bypass -File .\Tools\jira-open\test-opsxj-orchestrate-worktree-flow.ps1
openspec.cmd validate scrum-344-actualizacion-orchestador-fjujo --strict
npm.cmd --prefix Tools/jira-open test
```

## Resultado

```text
PASS: opsxj:orchestrate:status reports checklist state without modifying files.
PASS: opsxj:orchestrate:archive trusts merged PRs and cleans issue artifacts.
PASS: opsxj:orchestrate:publish opens satellite PRs only after real implementation diffs exist and restores temporary public repositories.
PASS: orchestrated publish isolates busy repos, reuses managed worktrees, and only opens PRs after real diffs.
Change 'scrum-344-actualizacion-orchestador-fjujo' is valid
PASS: opsxj orchestrated suite completed.
```

## Evidencia

- `status` valida lifecycle `archived`.
- `archive` valida que no quede active change.
- `publish` promueve `traceability_only` a PR cuando aparece diff real.
- `worktree` valida aislamiento de repos ocupados.
- OpenSpec valida requisitos SCRUM-344.
