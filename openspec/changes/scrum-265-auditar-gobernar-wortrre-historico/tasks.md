## 1. Discovery And Scope

- [x] 1.1 Confirmar que SCRUM-265 implementa Prompt 8: higiene no destructiva de clones/worktrees historicos.
- [x] 1.2 Confirmar que no se implementan controllers, DTOs, models, services, repositories ni cambios `.csproj` productivos.
- [x] 1.3 Confirmar que repos satelite quedan `traceability_only` sin PRs vacios.
- [x] 1.4 Confirmar que `repo-catalog.json` sigue siendo la fuente de verdad de repos oficiales.
- [x] 1.5 Confirmar que `workspace-layout-policy.json` solo define layout auxiliar y no duplica repos/remotos.

## 2. OpenSpec Refinement

- [x] 2.1 Refinar `proposal.md` con objetivo, alcance, no-alcance e impacto real.
- [x] 2.2 Refinar `design.md` con policy, algoritmo, severidades, safety contract, reportes e integraciones condicionales.
- [x] 2.3 Refinar `specs/jira-scrum-265/spec.md` con escenarios testeables.
- [x] 2.4 Refinar `sync.md` con matriz multi-repo real.
- [x] 2.5 Validar OpenSpec con `openspec.cmd validate scrum-265-auditar-gobernar-wortrre-historico --strict`.

## 3. Workspace Layout Policy

- [x] 3.1 Crear `openspec/context/workspace-layout-policy.json`.
- [x] 3.2 Definir `schemaVersion`, `policyVersion`, `allowedAuxiliaryPaths`, `managedWorktreeRoots`, `ambiguousNamePatterns` y `defaultSeverity`.
- [x] 3.3 Validar que la policy no contiene rutas absolutas, URLs remotas, secretos ni repos oficiales duplicados.
- [x] 3.4 Documentar la diferencia entre `repo-catalog.json` y `workspace-layout-policy.json`.

## 4. CLI Command

- [x] 4.1 Crear `Tools/jira-open/workspace-hygiene.ps1`.
- [x] 4.2 Agregar script npm `opsxj:workspace:hygiene`.
- [x] 4.3 Soportar `-WorkspaceRoot`.
- [x] 4.4 Soportar `-Output human|json`.
- [x] 4.5 Soportar `-CheckOnlineRemotes` sin usar red por defecto.
- [x] 4.6 Generar exit code distinto de 0 solo para errores, no para warnings historicos.

## 5. Catalog And Policy Runtime Validation

- [x] 5.1 Validar existencia y JSON valido de `repo-catalog.json`.
- [x] 5.2 Validar existencia y JSON valido de `workspace-layout-policy.json`.
- [x] 5.3 Validar `WorkspaceRoot` dentro de path resoluble.
- [x] 5.4 Validar Git disponible para inspeccion local.
- [x] 5.5 Validar paths normalizados y bloqueo de escapes fuera del workspace.
- [x] 5.6 Emitir errores accionables sin stack traces innecesarios.

## 6. Detection Engine

- [x] 6.1 Detectar repos oficiales declarados y presentes.
- [x] 6.2 Detectar repos declarados ausentes como warning.
- [x] 6.3 Detectar clones ambiguos por patron `*.scrum*`, `*.clean*`, `*.local*`.
- [x] 6.4 Detectar `duplicate-origin` usando origin normalizado.
- [x] 6.5 Detectar `unknown-repository` para Git repos no declarados.
- [x] 6.6 Detectar `invalid-location` frente a catalogo y policy.
- [x] 6.7 Detectar worktrees gestionados, no gestionados y huerfanos cuando Git lo permita.
- [x] 6.8 Generar `suggestedAction` para cada hallazgo.

## 7. Non-Destructive Guardrails

- [x] 7.1 Garantizar que el comando productivo no ejecuta `Remove-Item`, `Move-Item`, `Rename-Item`, `git clean`, `git reset`, `git checkout`, `git switch` ni `git worktree prune`.
- [x] 7.2 Permitir limpieza con `Remove-Item` solo en pruebas y solo dentro de carpetas temporales creadas por el test.
- [x] 7.3 Documentar que la limpieza de clones historicos es manual y fuera del comando.

## 8. Output And Reports

- [x] 8.1 Implementar salida humana compacta.
- [x] 8.2 Implementar salida JSON estable.
- [x] 8.3 Generar `Tools/jira-open/.opsxj/reports/workspace-hygiene-report.json`.
- [x] 8.4 Incluir `runId`, `timestamp`, `workspaceRoot`, `catalogVersion`, `policyVersion`, hallazgos y recomendaciones.
- [x] 8.5 No generar reportes en raiz del repo.

## 9. Doctor And Bootstrap Integration

- [x] 9.1 Agregar opcion `-CheckAmbiguousClones` a `workspace-doctor.ps1`.
- [x] 9.2 Integrar resumen de hygiene en reporte de doctor sin bloquear por warnings.
- [x] 9.3 Evaluar integracion ligera con `workspace-bootstrap.ps1` antes de clonar.
- [x] 9.4 Si la integracion con bootstrap requiere refactor amplio, documentarla como deuda futura sin bloquear SCRUM-265.

## 10. Tests

- [x] 10.1 Crear `Tools/jira-open/test-workspace-hygiene.ps1`.
- [x] 10.2 Agregar script npm `opsxj:test-workspace-hygiene`.
- [x] 10.3 Probar repo oficial valido.
- [x] 10.4 Probar catalogo inexistente e invalido.
- [x] 10.5 Probar policy inexistente e invalida.
- [x] 10.6 Probar clone ambiguo por patron.
- [x] 10.7 Probar duplicate origin.
- [x] 10.8 Probar unknown repository.
- [x] 10.9 Probar output JSON.
- [x] 10.10 Probar reporte generado.
- [x] 10.11 Probar no-red por defecto.
- [x] 10.12 Probar ausencia de comandos destructivos en script productivo.

## 11. Documentation

- [x] 11.1 Crear `Docs/Architecture/MultiRepo/SCRUM-265-Workspace-Hygiene.md`.
- [x] 11.2 Documentar comandos, policy, hallazgos, severidades y reportes.
- [x] 11.3 Documentar limpieza manual segura y no destruccion.
- [x] 11.4 Actualizar `Docs/Architecture/DevWorkflow/MultiRepo-Architecture-Audit.md`.
- [x] 11.5 Actualizar `Tools/jira-open/README.md` con el nuevo comando.

## 12. Validation

- [x] 12.1 Ejecutar `npm.cmd --prefix Tools/jira-open run opsxj:workspace:hygiene`.
- [x] 12.2 Ejecutar `npm.cmd --prefix Tools/jira-open run opsxj:workspace:hygiene -- -Output json`.
- [x] 12.3 Ejecutar `npm.cmd --prefix Tools/jira-open run opsxj:test-workspace-hygiene`.
- [x] 12.4 Ejecutar `npm.cmd --prefix Tools/jira-open run opsxj:workspace:guard -- -Mode strict -ChangedOnly`.
- [x] 12.5 Ejecutar `openspec.cmd validate scrum-265-auditar-gobernar-wortrre-historico --strict`.
- [x] 12.6 Documentar que build .NET completo no aplica si solo se tocan tooling, docs, OpenSpec y context JSON.
