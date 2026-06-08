## 1. Discovery And Scope

- [x] 1.1 Confirmar que SCRUM-263 implementa Prompt 5: `opsxj:api:run` y validacion Swagger.
- [x] 1.2 Confirmar precondiciones existentes: `repo-catalog.json`, `workspace-doctor.ps1`, `workspace-guard.ps1` y scripts npm.
- [x] 1.3 Confirmar que no se modificaran controllers, DTOs, modelos, services productivos, repositories productivos ni `.csproj` productivos salvo incompatibilidad real documentada.
- [x] 1.4 Confirmar que repos satelite quedan como `validation_only` sin PR satelite.

## 2. OpenSpec Refinement

- [x] 2.1 Refinar `proposal.md` con objetivo, alcance, no-alcance e impacto real.
- [x] 2.2 Refinar `design.md` con lifecycle, startup, Swagger, workspace modes, reportes y riesgos.
- [x] 2.3 Refinar `specs/jira-scrum-263/spec.md` con escenarios testeables.
- [x] 2.4 Refinar `sync.md` con matriz multi-repo real.
- [x] 2.5 Validar OpenSpec con `openspec.cmd validate scrum-263-implementacion-validacion-swagger --strict`.

## 3. Api Run Implementation

- [x] 3.1 Crear `Tools/jira-open/api-run.ps1`.
- [x] 3.2 Leer y validar `openspec/context/repo-catalog.json`.
- [x] 3.3 Resolver `DocuArchi.Api` desde catalogo sin rutas hardcodeadas.
- [x] 3.4 Rechazar explicitamente `DocuArchiCore.csproj` como startup project.
- [x] 3.5 Detectar workspace modes `FULL`, `PARTIAL` y `CATALOG_ONLY`.
- [x] 3.6 Ejecutar `workspace:doctor` advisory si existe y fallback de preflight minimo si no existe.
- [x] 3.7 Validar ProjectReferences requeridas para `DocuArchi.Api`.
- [x] 3.8 Validar `-Port`, `-Urls`, `-TimeoutSeconds`, `-LaunchProfile`, `-NoBrowser`, `-ValidateOnly`, `-KeepRunning` y `-Output json`.
- [x] 3.9 Validar puerto ocupado y puerto alternativo solo cuando se usan defaults.
- [x] 3.10 Arrancar `dotnet run` con el proyecto resuelto desde catalogo.
- [x] 3.11 Esperar startup con timeout controlado.
- [x] 3.12 Validar `/swagger/v1/swagger.json`.
- [x] 3.13 Implementar health fallback no bloqueante.
- [x] 3.14 Detener proceso siempre en `-ValidateOnly`.
- [x] 3.15 Generar `Tools/jira-open/.opsxj/reports/api-run-report.json`.

## 4. NPM And Documentation

- [x] 4.1 Agregar script npm `opsxj:api:run`.
- [x] 4.2 Agregar script npm `opsxj:test-api-run`.
- [x] 4.3 Crear `Docs/Architecture/MultiRepo/SCRUM-263-ApiRun-Lifecycle.md`.
- [x] 4.4 Documentar lifecycle normal, `-ValidateOnly`, `-NoBrowser`, `-KeepRunning`, puerto/URLs y Codespaces.
- [x] 4.5 Documentar troubleshooting de catalogo invalido, API ausente, launch profile faltante, puerto ocupado, startup timeout y Swagger invalido.
- [x] 4.6 Actualizar `Tools/jira-open/README.md`.
- [x] 4.7 Actualizar `Docs/Architecture/DevWorkflow/MultiRepo-Architecture-Audit.md`.

## 5. Tests

- [x] 5.1 Crear `Tools/jira-open/test-api-run.ps1` con fixtures temporales.
- [x] 5.2 Probar catalogo valido/invalido.
- [x] 5.3 Probar API ausente y `.csproj` ausente.
- [x] 5.4 Probar rechazo de `DocuArchiCore.csproj`.
- [x] 5.5 Probar launch profile ausente.
- [x] 5.6 Probar puerto ocupado y puerto alternativo.
- [x] 5.7 Probar Swagger OK e invalido con servidor/proceso controlado.
- [x] 5.8 Probar `CATALOG_ONLY + -ValidateOnly` y `CATALOG_ONLY + run`.
- [x] 5.9 Probar `PARTIAL` con y sin referencias requeridas.
- [x] 5.10 Probar `-ValidateOnly` sin proceso colgado.
- [x] 5.11 Probar `-Output json`.
- [x] 5.12 Probar `-Urls http://0.0.0.0:<port>` para Codespaces.

## 6. Validation

- [x] 6.1 Ejecutar `npm.cmd --prefix Tools/jira-open run opsxj:test-api-run`.
- [x] 6.2 Ejecutar `npm.cmd --prefix Tools/jira-open run opsxj:api:run -- -ValidateOnly`.
- [x] 6.3 Ejecutar `npm.cmd --prefix Tools/jira-open run opsxj:api:run -- -NoBrowser` si el entorno permite startup real. Validado como `-ValidateOnly -NoBrowser` para no dejar proceso persistente.
- [x] 6.4 Ejecutar `npm.cmd --prefix Tools/jira-open run opsxj:workspace:guard -- -Mode strict -ChangedOnly`.
- [x] 6.5 Ejecutar `openspec.cmd validate scrum-263-implementacion-validacion-swagger --strict`.
