# Pruebas

| Comando o escenario | Resultado | Evidencia |
|---|---|---|
| `powershell -File Tools/jira-open/test-validation-gate.ps1` | PASS | Contrato schema 2, bloqueos y compatibilidad de intérprete. |
| `powershell -File Tools/jira-open/test-ci-pr-validation.ps1` | PASS | Plan, manifest y clasificación de archive. |
| `openspec.cmd validate scrum-387-validacion-gate-archive --strict` | PASS | Artefactos OpenSpec válidos. |
| `dotnet build` | No aplica | No se modifica un proyecto .NET compilable. |
| `dotnet test` | No aplica | No se modifica una suite .NET. |
| E2E | No aplica | No hay API, UI, persistencia ni flujo funcional de usuario. |

El Resultado remoto requerido sigue siendo `Immutable validation gate` exitoso. La Evidencia remota es la atestación schema 2 publicada por GitHub Actions.
