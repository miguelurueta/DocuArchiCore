## 1. Discovery

- [x] 1.1 Revisar `Docs/Architecture/MultiRepo/Prompts/PROMPT-09-reconstruir-workspace-completo-desde-repos-git.md` y confirmar que SCRUM-266 corresponde a reconstruccion de workspace, no a backend funcional.
- [x] 1.2 Inventariar comandos existentes en `Tools/jira-open/package.json`: `opsxj:workspace:bootstrap`, `opsxj:workspace:doctor`, `opsxj:workspace:hygiene`, `opsxj:workspace:guard` y `opsxj:api:run`.
- [x] 1.3 Revisar contratos reales de `workspace-bootstrap.ps1`, `workspace-doctor.ps1`, `workspace-hygiene.ps1`, `workspace-guard.ps1` y `api-run.ps1`.
- [x] 1.4 Confirmar campos reales de `openspec/context/repo-catalog.json` antes de usar nombres de propiedades.
- [x] 1.5 Confirmar que `DocuArchiCore.Web` esta marcado como opcional/no requerido para backend y no debe materializarse por defecto.

## 2. OpenSpec

- [x] 2.1 Completar `specs/jira-scrum-266/spec.md` con escenarios testeables de reconstruccion desde Git.
- [x] 2.2 Mantener trazabilidad explicita con SCRUM-266 y el prompt 9.
- [x] 2.3 Documentar no-alcance: no Controllers, no Services de negocio, no Repository de negocio, no cambios satelite salvo incompatibilidad real.
- [x] 2.4 Validar el cambio con `openspec.cmd validate scrum-266-reconstruir-workspace-completo --strict`.

## 3. Implementation

- [x] 3.1 Crear `Tools/jira-open/workspace-reconstruct.ps1` como orquestador, si aporta valor frente a ejecutar comandos manualmente.
- [x] 3.2 Agregar script npm `opsxj:workspace:reconstruct` en `Tools/jira-open/package.json`.
- [x] 3.3 El orquestador debe reutilizar comandos existentes y no duplicar su logica interna.
- [x] 3.4 Resolver workspace y repos desde `repo-catalog.json`; no usar rutas hardcodeadas de repos satelite.
- [x] 3.5 Soportar parametros minimos:
  - `-WorkspaceRoot`
  - `-DryRun`
  - `-Materialization required|on_demand`
  - `-IncludeOptionalRepos`
  - `-SkipRestore`
  - `-SkipBuild`
  - `-SkipApiValidation`
  - `-NonInteractive`
  - `-SyncMode none|fetch|pull`
  - `-Output json`
- [x] 3.6 Definir defaults seguros: `SyncMode=none`, `Materialization=required`, sin `pull` por defecto, sin `DocuArchiCore.Web` por defecto.
- [x] 3.7 Ejecutar `workspace:hygiene` en modo advisory si existe, antes de materializar repos.
- [x] 3.8 Ejecutar `workspace:bootstrap` con parametros recibidos.
- [x] 3.9 Ejecutar `workspace:guard -- -Mode advisory` si existe y reportar hallazgos sin bloquear por warnings.
- [x] 3.10 Ejecutar `workspace:doctor` despues del bootstrap si existe.
- [x] 3.11 Ejecutar `api:run -- -ValidateOnly -NoBrowser` solo si existe y no se especifica `-SkipApiValidation`.
- [x] 3.12 No afirmar Swagger validado si `api:run` no existe o fue omitido.
- [x] 3.13 Generar `Tools/jira-open/.opsxj/reports/workspace-reconstruction-report.json`.
- [x] 3.14 Sanitizar logs/remotos para no imprimir credenciales embebidas.

## 4. Tests

- [x] 4.1 Crear `Tools/jira-open/test-workspace-reconstruct.ps1`.
- [x] 4.2 Cubrir workspace vacio usando fixtures/repos temporales locales, sin clonar GitHub real.
- [x] 4.3 Cubrir repo faltante, repo existente limpio, repo dirty, origin correcto, origin incorrecto y repo opcional omitido.
- [x] 4.4 Cubrir `DocuArchiCore.Web` omitido por defecto.
- [x] 4.5 Cubrir `SyncMode none`, `fetch` y `pull`, asegurando que `pull` no sea default.
- [x] 4.6 Cubrir ausencia/presencia de `api:run` y el comportamiento de `-SkipApiValidation`.
- [x] 4.7 Cubrir `-Output json` y generacion de reporte.
- [x] 4.8 Ejecutar pruebas existentes relacionadas: bootstrap, doctor, hygiene, api-run y guard ChangedOnly cuando aplique.

## 5. Documentation

- [x] 5.1 Crear `Docs/Architecture/MultiRepo/SCRUM-266-Workspace-Reconstruction.md`.
- [x] 5.2 Documentar flujo de equipo nuevo desde `git clone DocuArchiCore`.
- [x] 5.3 Documentar diferencia entre `workspace:bootstrap` y `workspace:reconstruct`.
- [x] 5.4 Documentar limites frente a Prompt 4, Prompt 5 y Prompt 8.
- [x] 5.5 Actualizar `Tools/jira-open/README.md` con el comando oficial y ejemplos.
- [x] 5.6 Actualizar `Docs/Architecture/DevWorkflow/MultiRepo-Architecture-Audit.md` con la estrategia de reconstruccion.

## 6. Validation

- [x] 6.1 Ejecutar `npm.cmd --prefix Tools/jira-open run opsxj:test-workspace-reconstruct`.
- [x] 6.2 Ejecutar `npm.cmd --prefix Tools/jira-open run opsxj:workspace:reconstruct -- -DryRun -Output json`.
- [x] 6.3 Ejecutar `npm.cmd --prefix Tools/jira-open run opsxj:workspace:doctor`.
- [x] 6.4 Ejecutar `npm.cmd --prefix Tools/jira-open run opsxj:workspace:guard -- -Mode strict -ChangedOnly`.
- [x] 6.5 Ejecutar `openspec.cmd validate scrum-266-reconstruir-workspace-completo --strict`.
- [x] 6.6 Reportar comandos ejecutados, resultados, warnings esperados y riesgos residuales.
