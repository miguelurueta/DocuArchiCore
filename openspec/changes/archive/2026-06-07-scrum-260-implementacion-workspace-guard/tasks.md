## 1. Discovery

- [x] 1.1 Revisar Jira SCRUM-260 y confirmar que corresponde al Prompt 2A: `opsxj:workspace:guard` base.
- [x] 1.2 Confirmar precondicion: `openspec/context/repo-catalog.json` existe por SCRUM-259.
- [x] 1.3 Confirmar que el guard consume `repo-catalog.json` y no redefine matrices arquitectonicas.
- [x] 1.4 Confirmar que no se activara CI/Codespaces enforcement obligatorio en este ticket.
- [x] 1.5 Confirmar que no se modificaran `orchestrate:new`, `orchestrate:publish` ni `orchestrate:archive`.

## 2. OpenSpec Refinement

- [x] 2.1 Reemplazar plantilla generica de API por alcance real de Workspace Guard 2A.
- [x] 2.2 Completar `proposal.md` con problema, decision, alcance y no-alcance.
- [x] 2.3 Completar `design.md` con arquitectura del guard, reglas, baseline, output y limites.
- [x] 2.4 Completar `specs/jira-scrum-260/spec.md` con escenarios testeables.
- [x] 2.5 Completar `sync.md` con impacto real por repo.

## 3. Guard Command

- [x] 3.1 Crear `Tools/jira-open/workspace-guard.ps1`.
- [x] 3.2 Agregar script npm `opsxj:workspace:guard` en `Tools/jira-open/package.json`.
- [x] 3.3 Soportar parametro `-Mode advisory|strict`.
- [x] 3.4 Soportar parametro `-Output human|json`.
- [x] 3.5 Soportar parametro `-ChangedOnly` con definicion 2A: HEAD contra working tree local.
- [x] 3.6 Garantizar que el output JSON no mezcle logs humanos.

## 4. Catalog Runtime Validation

- [x] 4.1 Fallar si `openspec/context/repo-catalog.json` no existe.
- [x] 4.2 Fallar si `repo-catalog.json` no parsea como JSON.
- [x] 4.3 Validar `schemaVersion`, `workspace`, `repos` y `allowedProjectReferences`.
- [x] 4.4 Validar campos minimos por repo: `name`, `role`, `relativePath`, `requiredForBackendBuild`, `optional`, `materializeOnlyOnExplicitImpact`.
- [x] 4.5 Validar que `MiApp.Repository` no tenga permitido depender de `MiApp.Services`.
- [x] 4.6 Validar que `DocuArchiCore.Web` tenga `requiredForBackendBuild=false`, `optional=true`, `materializeOnlyOnExplicitImpact=true`.

## 5. Baseline

- [x] 5.1 Crear `openspec/context/workspace-guard-baseline.json`.
- [x] 5.2 Validar `schemaVersion`.
- [x] 5.3 Validar campos obligatorios por entrada: `rule`, `file`, `reason`, `owner`, `acceptedUntil`, `severity`.
- [x] 5.4 Validar `severity` en `error`, `warning`, `info`.
- [x] 5.5 Validar `acceptedUntil` como fecha ISO `yyyy-MM-dd`.
- [x] 5.6 Hacer que `strict` falle si una entrada baseline esta vencida.
- [x] 5.7 Reportar baseline hits y diferenciar deuda historica aceptada de deuda nueva.

## 6. Rules

- [x] 6.1 Implementar `no-disallowed-project-reference`.
- [x] 6.2 Implementar `no-cross-repo-compile-include`.
- [x] 6.3 Implementar `no-cross-repo-none-include`.
- [x] 6.4 Implementar `no-cross-repo-content-include`.
- [x] 6.5 Implementar `no-cross-repo-link`.
- [x] 6.6 Implementar `no-backend-reference-to-web`.
- [x] 6.7 Implementar `no-missing-sln-project`.
- [x] 6.8 Implementar `no-missing-required-repo`.
- [x] 6.9 Implementar `no-satellite-tools-jira-open-copy`.
- [x] 6.10 Implementar `no-obvious-secret-marker` basico para advisory/alta confianza.

## 7. Parsing

- [x] 7.1 Parsear `.csproj` con XML de PowerShell.
- [x] 7.2 Preservar numero de linea cuando sea razonablemente posible.
- [x] 7.3 Parsear `.sln` leyendo entradas `Project(...)`.
- [x] 7.4 Normalizar rutas relativas al workspace.
- [x] 7.5 Manejar `.csproj` o `.sln` corruptos como runtime validation.

## 8. Tests

- [x] 8.1 Crear pruebas focalizadas para catalogo valido/inexistente/invalido.
- [x] 8.2 Crear pruebas focalizadas para baseline valido/invalido/vencido/severity invalida.
- [x] 8.3 Crear pruebas para `Compile Include`, `None Include`, `Content Include` y `Link` cruzados.
- [x] 8.4 Crear pruebas para `ProjectReference` prohibido.
- [x] 8.5 Crear pruebas para backend referenciando `DocuArchiCore.Web`.
- [x] 8.6 Crear pruebas para repo requerido ausente y `.sln` con proyecto inexistente.
- [x] 8.7 Crear pruebas para output JSON valido y limpio.
- [x] 8.8 Crear pruebas para `ChangedOnly` local HEAD vs working tree.

## 9. Documentation

- [x] 9.1 Crear `Docs/Architecture/MultiRepo/SCRUM-260-Workspace-Guard-Rules.md`.
- [x] 9.2 Documentar regla, severidad, ejemplo, solucion, excepciones y baseline.
- [x] 9.3 Documentar modos `advisory` y `strict`.
- [x] 9.4 Documentar limites de 2A y roadmap 2B/2C/2D.
- [x] 9.5 Actualizar `Docs/Architecture/DevWorkflow/MultiRepo-Architecture-Audit.md`.

## 10. Validation

- [x] 10.1 Ejecutar `npm.cmd --prefix Tools/jira-open run opsxj:workspace:guard -- -Mode advisory`.
- [x] 10.2 Ejecutar `npm.cmd --prefix Tools/jira-open run opsxj:workspace:guard -- -Mode strict -Output json`.
- [x] 10.3 Ejecutar `npm.cmd --prefix Tools/jira-open run opsxj:workspace:guard -- -Mode strict -ChangedOnly`.
- [x] 10.4 Ejecutar pruebas focalizadas del guard.
- [x] 10.5 Ejecutar `openspec.cmd validate scrum-260-implementacion-workspace-guard --strict`.
- [x] 10.6 Documentar que build .NET no aplica si solo se toca tooling/documentacion.

## 11. Non Regression

- [x] 11.1 Confirmar que `orchestrate:new` no cambia comportamiento.
- [x] 11.2 Confirmar que `orchestrate:publish` no cambia comportamiento.
- [x] 11.3 Confirmar que `orchestrate:archive` no cambia comportamiento.
- [x] 11.4 Confirmar que no se modifican `.sln` ni `.csproj`.
- [x] 11.5 Confirmar que no se activa CI/Codespaces enforcement.
