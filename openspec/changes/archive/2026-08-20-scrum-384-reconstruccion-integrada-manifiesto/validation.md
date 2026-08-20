## Validación local — SCRUM-384

Ejecutado el 2026-08-20 en Windows, sin GitHub, red ni secretos para los
fixtures de integración:

| Comando | Resultado |
|---|---|
| `npm.cmd --prefix Tools/jira-open run opsxj:test-multirepo-contracts` | PASS — contratos, normalización, fixtures y SHA inaccesible. |
| `npm.cmd --prefix Tools/jira-open run opsxj:test-multirepo-manifest` | PASS — siete bare remotes, plan no mutante, SHA congelado y destino dedicado. |
| `npm.cmd --prefix Tools/jira-open run opsxj:test-workspace-reconstruct` | PASS — compatibilidad del flujo legado. |
| `npm.cmd --prefix Tools/jira-open run opsxj:test-workspace-reconstruct-manifest` | PASS — caller dirty intacto, perfil Release, plan recibido, reporte sanitizado y DryRun no mutante. |
| `npm.cmd --prefix Tools/jira-open run opsxj:test-multirepo-dependencies` | PASS — regresión de resolución de dependencias. |
| `npm.cmd --prefix Tools/jira-open run opsxj:test-ci-pr-validation` | PASS — regresión de decisión de validación CI. |
| `powershell -NoProfile -ExecutionPolicy Bypass -File Tools/Validate-OpenSpecContextReference.ps1 -ChangeName scrum-384-reconstruccion-integrada-manifiesto` | PASS. |
| `openspec.cmd validate scrum-384-reconstruccion-integrada-manifiesto --strict` | PASS. |
| `git diff --check` | PASS. |

`openspec validate` se ejecuta como `openspec.cmd` porque el shim
`openspec.ps1` está sujeto a la política local de firma; no se modificó esa
política.
