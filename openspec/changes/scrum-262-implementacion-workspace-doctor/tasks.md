## 1. Discovery And Scope

- [x] 1.1 Confirmar que SCRUM-262 implementa Prompt 4: `workspace:bootstrap` y `workspace:doctor`.
- [x] 1.2 Confirmar precondiciones existentes: `repo-catalog.json`, `workspace-guard.ps1`, `package.json` y SCRUM-261 gates.
- [x] 1.3 Confirmar que no se modificaran controllers, DTOs, modelos, services productivos ni `.csproj` productivos salvo incompatibilidad real documentada.
- [x] 1.4 Confirmar que repos satelite quedan como `validation_only` o `traceability_only`.

## 2. OpenSpec Refinement

- [x] 2.1 Refinar `proposal.md` con objetivo, alcance, no-alcance e impacto real.
- [x] 2.2 Refinar `design.md` con arquitectura de bootstrap, doctor, workspace modes, reportes y riesgos.
- [x] 2.3 Refinar `specs/jira-scrum-262/spec.md` con escenarios testeables.
- [x] 2.4 Refinar `sync.md` con matriz multi-repo real.
- [x] 2.5 Validar OpenSpec con `openspec.cmd validate scrum-262-implementacion-workspace-doctor --strict`.

## 3. Bootstrap Implementation

- [x] 3.1 Crear `Tools/jira-open/workspace-bootstrap.ps1`.
- [x] 3.2 Leer y validar `openspec/context/repo-catalog.json`.
- [x] 3.3 Resolver `WorkspaceRoot`, repos requeridos, repos opcionales y rutas absolutas seguras.
- [x] 3.4 Validar Git, dotnet, Node y npm.
- [x] 3.5 Implementar materializacion de repos requeridos faltantes sin clonar opcionales por defecto.
- [x] 3.6 Bloquear overwrite de carpetas existentes no Git.
- [x] 3.7 Detectar origin mismatch sin modificar remotos.
- [x] 3.8 Detectar working tree sucio y no hacer pull/checkout.
- [x] 3.9 Soportar `-DryRun`, `-WorkspaceRoot`, `-Materialization`, `-IncludeOptionalRepos`, `-SkipRestore` y `-Output json`.
- [x] 3.10 Generar `Tools/jira-open/.opsxj/reports/workspace-bootstrap-report.json`.

## 4. Doctor Implementation

- [x] 4.1 Crear `Tools/jira-open/workspace-doctor.ps1`.
- [x] 4.2 Leer y validar `repo-catalog.json`.
- [x] 4.3 Detectar workspace modes `FULL`, `PARTIAL` y `CATALOG_ONLY`.
- [x] 4.4 Validar presencia de repos requeridos, rutas, `.csproj` y `DocuArchiCore.sln`.
- [x] 4.5 Validar SDK usando `.csproj`, `global.json` si existe y `dotnet --list-sdks`.
- [x] 4.6 Validar ProjectReferences reales contra `allowedProjectReferences`.
- [x] 4.7 Validar que backend no dependa de `DocuArchiCore.Web`.
- [x] 4.8 Detectar clones ambiguos basicos sin eliminar nada.
- [x] 4.9 Validar secretos basicos sin imprimir valores.
- [x] 4.10 Ejecutar `workspace:guard` en modo advisory y agregar resumen al reporte.
- [x] 4.11 Soportar `-Mode ci`, `-ValidateSwagger` liviano y `-Output json`.
- [x] 4.12 Generar `Tools/jira-open/.opsxj/reports/workspace-doctor-report.json`.

## 5. NPM And Documentation

- [x] 5.1 Agregar scripts npm `opsxj:workspace:bootstrap` y `opsxj:workspace:doctor`.
- [x] 5.2 Agregar scripts npm `opsxj:test-workspace-bootstrap` y `opsxj:test-workspace-doctor`.
- [x] 5.3 Crear `Docs/Architecture/MultiRepo/SCRUM-262-Workspace-Bootstrap-Doctor.md` como documento tecnico de implementacion.
- [x] 5.4 Documentar arquitectura interna de `workspace-bootstrap.ps1`: funciones, parametros, flujo, validaciones, reportes y exit codes.
- [x] 5.5 Documentar arquitectura interna de `workspace-doctor.ps1`: funciones, parametros, workspace modes, guard advisory, validaciones, reportes y exit codes.
- [x] 5.6 Crear `Docs/Architecture/MultiRepo/Workspace-Bootstrap-Doctor-User-Guide.md` o seccion equivalente para usuario final.
- [x] 5.7 Incluir en el manual de usuario comandos reales para local Windows, Codespaces, dry-run, bootstrap requerido, doctor normal, doctor CI, `-ValidateSwagger` y `-Output json`.
- [x] 5.8 Crear `Docs/Architecture/MultiRepo/Workspace-Bootstrap-Doctor-Runbook.md` o seccion equivalente de troubleshooting.
- [x] 5.9 Documentar decision tree para repo faltante, remote mismatch, dirty repo, SDK faltante, ProjectReference invalido, Web ausente y guard advisory warnings.
- [x] 5.10 Documentar ubicacion y esquema de reportes `workspace-bootstrap-report.json` y `workspace-doctor-report.json`.
- [x] 5.11 Actualizar `Tools/jira-open/README.md` con comandos cortos y enlace a manual/runbook.
- [x] 5.12 Actualizar `Docs/Architecture/DevWorkflow/MultiRepo-Architecture-Audit.md`.

## 6. Tests

- [x] 6.1 Crear `Tools/jira-open/test-workspace-bootstrap.ps1` con repos locales temporales.
- [x] 6.2 Crear `Tools/jira-open/test-workspace-doctor.ps1` con fixtures controlados.
- [x] 6.3 Probar bootstrap workspace vacio/parcial/full sin GitHub real.
- [x] 6.4 Probar `DocuArchiCore.Web` omitido por defecto.
- [x] 6.5 Probar carpeta existente no Git, origin mismatch y dirty repo.
- [x] 6.6 Probar doctor con repo faltante, ProjectReference prohibido, Web referenciado, clone ambiguo y secret marker.
- [x] 6.7 Probar `-Output json` y reportes generados.

## 7. Validation

- [x] 7.1 Ejecutar `npm.cmd --prefix Tools/jira-open run opsxj:test-workspace-bootstrap`.
- [x] 7.2 Ejecutar `npm.cmd --prefix Tools/jira-open run opsxj:test-workspace-doctor`.
- [x] 7.3 Ejecutar `npm.cmd --prefix Tools/jira-open run opsxj:workspace:doctor`.
- [x] 7.4 Ejecutar `npm.cmd --prefix Tools/jira-open run opsxj:workspace:doctor -- -Mode ci`.
- [x] 7.5 Ejecutar `npm.cmd --prefix Tools/jira-open run opsxj:workspace:guard -- -Mode advisory`.
- [x] 7.6 Ejecutar `openspec.cmd validate scrum-262-implementacion-workspace-doctor --strict`.
- [x] 7.7 Verificar que la documentacion tecnica describe artefactos creados, rutas, comandos, reportes, warnings y deuda fuera de alcance.
- [x] 7.8 Verificar que el manual de usuario permite operar bootstrap/doctor sin leer el codigo fuente.
- [x] 7.9 Verificar que el runbook contiene pasos de diagnostico no destructivos.
