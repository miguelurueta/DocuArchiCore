# Pruebas

## Pruebas focales ejecutadas

```powershell
powershell.exe -NoProfile -ExecutionPolicy Bypass -File .\Tools\jira-open\test-opsxj-orchestrate-status.ps1
powershell.exe -NoProfile -ExecutionPolicy Bypass -File .\Tools\jira-open\test-opsxj-orchestrate-archive-flow.ps1
```

Resultado:

```text
PASS: opsxj:orchestrate:status reports checklist state without modifying files.
PASS: opsxj:orchestrate:archive trusts merged PRs and cleans issue artifacts.
```

## Validacion cubierta

- `orchestrate:status` resuelve changes archivados.
- JSON de status incluye `lifecycle = archived`.
- `orchestrate:archive` conserva archive y elimina active change.
- `orchestrate:archive` mantiene limpieza de logs/metadata/worktrees.
- `archive` emite `Timing summary`.

## Correccion de fixture publish

El fallo historico de publish se corrigio ajustando la regla de `traceability_only`: si un repo declarado como trazabilidad desarrolla diff real antes de `publish`, el flujo lo promueve a PR de implementacion. `no_code_change` se mantiene como exclusion estricta.
