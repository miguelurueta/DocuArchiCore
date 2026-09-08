# Pruebas

| Comando | Escenario | Resultado |
|---|---|---|
| `powershell ... test-ci-pr-validation.ps1` | docs, tooling, código, manifest y push a main. | PASS. |
| `powershell ... test-multirepo-manifest.ps1` | siete/required SHA, remoto y checkout tras avance de `main`. | PASS. |
| `powershell ... test-opsxj-orchestrate-publish-flow.ps1` | Resume sin mutar HEAD, estado ni CI. | PASS. |
| `powershell ... test-opsxj-orchestrate-archive-flow.ps1` | archive preparado, evidencia y reintento. | PASS. |
| GitHub Actions PR #499, ejecución `31558187982` | Detector, suite OPSXJ y compilación multi-repo. | SUCCESS. |

No aplica E2E: no cambia un flujo funcional ni una interfaz de negocio. El build completo se ejecutó correctamente en CI con los repositorios privados y `MULTIREPO_READ_TOKEN`.
