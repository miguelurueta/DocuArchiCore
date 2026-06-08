## 1. Discovery

- [x] 1.1 Revisar Jira SCRUM-261 y confirmar que corresponde a `PROMPT 3A - CLI gates`.
- [x] 1.2 Confirmar precondicion SCRUM-259: existe `openspec/context/repo-catalog.json`.
- [x] 1.3 Confirmar precondicion SCRUM-260: existe `openspec/context/workspace-guard-baseline.json`.
- [x] 1.4 Confirmar precondicion SCRUM-260: existe `Tools/jira-open/workspace-guard.ps1`.
- [x] 1.5 Confirmar precondicion SCRUM-260: `package.json` expone `opsxj:workspace:guard`.
- [x] 1.6 Confirmar que no se activara CI/Codespaces enforcement en este ticket.

## 2. OpenSpec Refinement

- [x] 2.1 Reemplazar plantilla generica de API por alcance real de CLI gates.
- [x] 2.2 Completar `proposal.md` con problema, decision, alcance y no-alcance.
- [x] 2.3 Completar `design.md` con puntos de integracion, workspace modes, baseline, logging y riesgos.
- [x] 2.4 Completar `specs/jira-scrum-261/spec.md` con requisitos testeables.
- [x] 2.5 Ajustar `sync.md` para reflejar impacto real: `DocuArchiCore` changed, satelites unchanged.

## 3. Guard Gate Helper

- [x] 3.1 Crear helper interno en `Tools/jira-open/opsxj.ps1` para invocar `opsxj:workspace:guard`.
- [x] 3.2 Validar precondiciones antes de invocar el guard.
- [x] 3.3 Soportar modo advisory.
- [x] 3.4 Soportar modo strict.
- [x] 3.5 Soportar `-ChangedOnly` para publish.
- [x] 3.6 Capturar stdout, stderr y exit code.
- [x] 3.7 Usar output JSON si esta disponible y fallback a salida humana si no parsea.
- [x] 3.8 Evitar duplicar reglas arquitectonicas dentro de `opsxj.ps1`.

## 4. Workspace Mode Detection

- [x] 4.1 Detectar `FULL` cuando todos los repos requeridos existen.
- [x] 4.2 Detectar `PARTIAL` cuando faltan algunos repos requeridos.
- [x] 4.3 Detectar `CATALOG_ONLY` cuando solo se puede validar catalogo/baseline/documentacion.
- [x] 4.4 Registrar workspace mode en `GuardExecutionContext`.
- [x] 4.5 Documentar comportamiento conservador si el modo no puede determinarse.

## 5. Integracion orchestrate:new

- [x] 5.1 Ejecutar guard en modo advisory durante `orchestrate:new`.
- [x] 5.2 Registrar warnings sin bloquear creacion de OpenSpec.
- [x] 5.3 Si falta catalogo o guard, registrar precondicion faltante y continuar solo como advisory.
- [x] 5.4 Verificar que `orchestrate:new` sigue creando branch, OpenSpec y PR coordinador.

## 6. Integracion orchestrate:publish

- [x] 6.1 Ejecutar guard antes de publicar PRs o hacer push final.
- [x] 6.2 Usar `-Mode strict -ChangedOnly`.
- [x] 6.3 Bloquear publish si el guard devuelve exit code distinto de cero.
- [x] 6.4 Mostrar Rule, Severity, File, Problem y Expected cuando el guard bloquee.
- [x] 6.5 Permitir warnings cuando el guard retorna exit code 0.
- [x] 6.6 Respetar baseline vigente administrado por `workspace-guard.ps1`.
- [x] 6.7 No publicar PR, push ni sync final cuando el guard falla.

## 7. Integracion orchestrate:archive

- [x] 7.1 Ejecutar guard antes de mover OpenSpec a archive.
- [x] 7.2 Usar `-Mode strict`.
- [x] 7.3 Bloquear archive si el guard devuelve exit code distinto de cero.
- [x] 7.4 No cerrar Jira ni ejecutar cleanup final si el guard falla.
- [x] 7.5 No agregar una nueva validacion de ancestry que rompa squash merge.
- [x] 7.6 Documentar la limitacion existente si el flujo actual de archive falla con squash merge por otra validacion.

## 8. Observability

- [x] 8.1 Crear `GuardExecutionContext` liviano.
- [x] 8.2 Registrar `guardRunId`, `guardMode`, `changedOnly`, `workspaceMode`, duracion y exit code.
- [x] 8.3 Registrar conteos de warnings/errors/baseline cuando JSON este disponible.
- [x] 8.4 Escribir logs con `Write-OpsxjLog`.
- [x] 8.5 Mantener output humano claro para el operador.

## 9. Tests

- [x] 9.1 Crear o extender pruebas PowerShell de `Tools/jira-open` para CLI gates.
- [x] 9.2 Probar `orchestrate:new` advisory no bloqueante.
- [x] 9.3 Probar `orchestrate:publish` strict ChangedOnly exitoso.
- [x] 9.4 Probar `orchestrate:publish` bloqueado por guard fallido.
- [x] 9.5 Probar `orchestrate:archive` strict exitoso.
- [x] 9.6 Probar `orchestrate:archive` bloqueado por guard fallido.
- [x] 9.7 Probar repo-catalog faltante bloquea publish/archive.
- [x] 9.8 Probar baseline invalido o vencido bloquea publish/archive.
- [x] 9.9 Probar que warnings no bloquean si exit code es 0.
- [x] 9.10 Probar que no se rompe squash merge por una validacion nueva.

## 10. Documentation

- [x] 10.1 Crear `Docs/Architecture/MultiRepo/SCRUM-261-Workspace-Guard-CLI-Gates.md`.
- [x] 10.2 Documentar comportamiento de `orchestrate:new`.
- [x] 10.3 Documentar comportamiento de `orchestrate:publish`.
- [x] 10.4 Documentar comportamiento de `orchestrate:archive`.
- [x] 10.5 Documentar workspace modes.
- [x] 10.6 Documentar baseline y ChangedOnly 2A.
- [x] 10.7 Documentar relacion con Prompt 2B/2C/2D.
- [x] 10.8 Actualizar `Docs/Architecture/DevWorkflow/MultiRepo-Architecture-Audit.md`.

## 11. Validation

- [x] 11.1 Ejecutar `npm.cmd --prefix Tools/jira-open run opsxj:workspace:guard -- -Mode advisory`.
- [x] 11.2 Ejecutar `npm.cmd --prefix Tools/jira-open run opsxj:workspace:guard -- -Mode strict -ChangedOnly`.
- [x] 11.3 Ejecutar pruebas focalizadas de CLI gates.
- [x] 11.4 Ejecutar `npm.cmd --prefix Tools/jira-open run opsxj:test-workspace-guard`.
- [x] 11.5 Ejecutar `openspec.cmd validate scrum-261-implementacion-workspace-guard-cli --strict`.
- [x] 11.6 Documentar que build .NET no aplica si solo se toca tooling/documentacion.

## 12. Non Regression

- [x] 12.1 Confirmar que no se modifica `repo-catalog.json`.
- [x] 12.2 Confirmar que no se recrea `workspace-guard-baseline.json`.
- [x] 12.3 Confirmar que no se modifican `.sln` ni `.csproj` productivos.
- [x] 12.4 Confirmar que no se activa CI enforcement.
- [x] 12.5 Confirmar que no se modifica Codespaces.
- [x] 12.6 Confirmar que no se implementa secret scanner enterprise.
