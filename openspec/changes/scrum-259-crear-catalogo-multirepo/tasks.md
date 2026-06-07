## 1. Discovery

- [x] 1.1 Revisar Jira SCRUM-259 y confirmar que corresponde al Prompt 1: crear catalogo multi-repo versionado.
- [x] 1.2 Confirmar que el alcance es pasivo: catalogo JSON + validacion minima + OpenSpec, sin modificar runtime de `opsxj`.
- [x] 1.3 Confirmar repos a declarar: `DocuArchiCore`, `DocuArchi.Api`, `DocuArchiCore.Abstractions`, `MiApp.DTOs`, `MiApp.Models`, `MiApp.Repository`, `MiApp.Services`, `DocuArchiCore.Web`.
- [x] 1.4 Confirmar regla critica: `DocuArchiCore.Web` no pertenece al backend build principal.
- [x] 1.5 Confirmar regla critica: `MiApp.Repository` no puede depender de `MiApp.Services`.

## 2. OpenSpec Refinement

- [x] 2.1 Reemplazar plantilla generica de API por alcance real de catalogo multi-repo.
- [x] 2.2 Completar `proposal.md` con problema, decision, alcance y no-alcance.
- [x] 2.3 Completar `design.md` con estructura JSON, contratos, validaciones, riesgos y plan futuro.
- [x] 2.4 Completar `specs/jira-scrum-259/spec.md` con escenarios testeables.
- [x] 2.5 Completar `sync.md` con impacto real por repo y tipo de impacto.

## 3. Catalog Implementation

- [x] 3.1 Crear `openspec/context/repo-catalog.json`.
- [x] 3.2 Declarar `schemaVersion`, `catalogVersion` y metadata del workspace.
- [x] 3.3 Declarar layout `sibling-repositories` y repo coordinador `DocuArchiCore`.
- [x] 3.4 Declarar solucion principal `DocuArchiCore.sln` y rama base por defecto `main`.
- [x] 3.5 Declarar todos los repos backend requeridos.
- [x] 3.6 Declarar `DocuArchiCore.Web` como `optional=true`, `requiredForBackendBuild=false` y `materializeOnlyOnExplicitImpact=true`.
- [x] 3.7 Declarar rutas relativas sin rutas absolutas locales.
- [x] 3.8 Declarar URLs remotas esperadas o `TODO_REMOTE_URL` documentado si alguna URL no se puede confirmar.
- [x] 3.9 Declarar `projectFile` por repo cuando aplique; permitir `null` si el repo no tiene `.csproj` directo conocido.
- [x] 3.10 Declarar comandos de validacion por repo sin ejecutar builds destructivos.

## 4. Dependency Contract

- [x] 4.1 Crear seccion `allowedProjectReferences`.
- [x] 4.2 Declarar referencias permitidas para `DocuArchiCore`.
- [x] 4.3 Declarar referencias permitidas para `DocuArchi.Api`.
- [x] 4.4 Declarar referencias permitidas para `MiApp.Services`.
- [x] 4.5 Declarar referencias permitidas para `MiApp.Repository`.
- [x] 4.6 Declarar referencias permitidas para `MiApp.Models`.
- [x] 4.7 Validar que `MiApp.Repository -> MiApp.Services` no este permitido.
- [x] 4.8 Validar que ninguna dependencia backend apunte a `DocuArchiCore.Web`.

## 5. Passive Validation

- [x] 5.1 Crear `Tools/jira-open/test-repo-catalog.ps1`.
- [x] 5.2 Validar que `repo-catalog.json` existe.
- [x] 5.3 Validar parseo PowerShell con `Get-Content -Raw | ConvertFrom-Json`.
- [x] 5.4 Validar campos obligatorios del catalogo y de cada repo.
- [x] 5.5 Validar que se declaran todos los repos requeridos.
- [x] 5.6 Validar regla opcional de `DocuArchiCore.Web`.
- [x] 5.7 Validar existencia de `allowedProjectReferences`.
- [x] 5.8 Validar que `MiApp.Repository` no permite `MiApp.Services`.
- [x] 5.9 Validar que no hay rutas absolutas locales tipo `C:\` o `D:\`.
- [x] 5.10 Validar que no hay secretos obvios: token, password, secret, api key, bearer, connection string.
- [x] 5.11 Agregar script npm `opsxj:test-repo-catalog` si encaja con `Tools/jira-open/package.json`.

## 6. Non Regression

- [x] 6.1 Confirmar que `Tools/jira-open/opsxj.ps1` no cambia comportamiento runtime.
- [x] 6.2 Confirmar que no se modifica deteccion de repos impactados.
- [x] 6.3 Confirmar que no se modifica clonacion/materializacion de repos.
- [x] 6.4 Confirmar que no se modifica `DocuArchiCore.sln`.
- [x] 6.5 Confirmar que no se modifican referencias `.csproj`.
- [x] 6.6 Confirmar que no se materializa `DocuArchiCore.Web`.

## 7. Validation

- [x] 7.1 Ejecutar parseo directo de JSON con PowerShell.
- [x] 7.2 Ejecutar `npm.cmd --prefix Tools/jira-open run opsxj:test-repo-catalog` si se agrega el script npm.
- [x] 7.3 Ejecutar `openspec.cmd validate scrum-259-crear-catalogo-multirepo --strict`.
- [x] 7.4 Documentar que build .NET no es requerido si solo se agrega JSON/documentacion/validacion pasiva.
- [x] 7.5 Si se toca `package.json` o script PowerShell, ejecutar validacion focal del script.

## 8. Reporting

- [x] 8.1 Reportar archivos creados/modificados.
- [x] 8.2 Reportar resultado de validacion JSON.
- [x] 8.3 Reportar resultado OpenSpec.
- [x] 8.4 Reportar confirmacion de no regresion runtime.
- [x] 8.5 Reportar riesgos remanentes y siguientes prompts recomendados: workspace guard, CI/Codespaces enforcement, bootstrap/doctor.
