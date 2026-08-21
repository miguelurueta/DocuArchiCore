# Pruebas

| Comando | Resultado | Evidencia |
|---|---|---|
| `npm.cmd --prefix Tools/jira-open run opsxj:test-ci-pr-validation` | PASS | Clasifica PR/push, perfiles y atestaciones. |
| `npm.cmd --prefix Tools/jira-open run opsxj:test-multirepo-contracts` | PASS | Valida contratos y unión de perfiles. |
| `npm.cmd --prefix Tools/jira-open run opsxj:test-ci-validate` | PASS | Confirma preflight local. |
| `openspec.cmd validate scrum-386-plan-ci-atestacion --strict` | PASS | Change OpenSpec válido. |
| `multirepo-manifest.ps1 -Command validate -ManifestPath openspec/changes/scrum-386-plan-ci-atestacion/build-manifest.json` | PASS | Manifiesto de siete repositorios y digest `sha256:fb8ec10c…`. |
| `dotnet build DocuArchiCore.sln --configuration Release --no-restore` | PASS con 527 advertencias heredadas | Validación proporcional del coordinador. |
| `dotnet test DocuArchiCore.sln --configuration Release --no-build` | PASS | Regresión .NET proporcional. |
| `npm.cmd --prefix Tools/e2e-agent test` (E2E) | PASS: 107 pruebas locales, 68 escenarios live omitidos | El cambio no toca API, datos ni flujo vivo; CI lo ejecuta si el perfil `e2e-node` aplica. |

Las pruebas focales usan archivos temporales y fixtures locales; no llaman Jira,
GitHub ni repositorios remotos.
