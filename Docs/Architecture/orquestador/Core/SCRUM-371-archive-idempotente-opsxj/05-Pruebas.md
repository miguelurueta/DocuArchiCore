# Pruebas

## Cobertura focal

| Prueba | Escenario |
|---|---|
| `test-opsxj-validation-evidence.ps1` | evidencia versionada, caché y prioridad del archivo versionado |
| `test-opsxj-orchestrate-archive-flow.ps1` | preparación única, `-Resume -AutoMerge` con CI pendiente, no Jira |
| `test-opsxj-orchestrate-status.ps1` | métricas y estado Jira en JSON archivado |
| `test-ci-pr-validation.ps1` | decisión CI y contrato de concurrencia/resumen workflow |
| `dotnet build DocuArchiCore.sln --no-restore --nologo` | compilación transversal: 0 errores |
| `dotnet test DocuArchiCore.sln --no-build --nologo` | proceso finalizó correctamente |

Las pruebas de API, contratos HTTP, DI, repositorios y E2E no aplican porque
SCRUM-371 no modifica código de negocio ni expone endpoints.
