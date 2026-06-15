# Pruebas

## Pruebas Nuevas

```text
Tools/jira-open/test-opsxj-orchestrate-new-architecture-tasks.ps1
Tools/jira-open/test-opsxj-architecture-review-gate.ps1
```

## Scripts

```powershell
npm.cmd --prefix Tools/jira-open run opsxj:test-orchestrate-new-architecture-tasks
npm.cmd --prefix Tools/jira-open run opsxj:test-architecture-review-gate
npm.cmd --prefix Tools/jira-open test
```

## Cobertura

### Orchestrate New

- `tasks.md` referencia `backend-architecture-review`.
- `proposal.md` y `design.md` referencian el estandar.
- `tasks.md` no contiene la instruccion antigua de registrar DI en `Program.cs`.
- `tasks.md` exige extension method de modulo.
- `tasks.md` exige `DapperCrudEngine + QueryOptions`.
- `tasks.md` exige documentacion bajo `Docs/<Dominio>/<Componente>/Core/SCRUM-000-resumen-del-asunto/`.
- `tasks.md` referencia `Tools/e2e-agent/` para cambios grandes o end-to-end.

### Architecture Review Gate

- Falla si falta `architecture-review.json`.
- Falla si `status != passed`.
- Falla si `commitSha` no coincide con HEAD.
- Falla si `requiredE2E = true` sin evidencia E2E.
- Pasa si la evidencia es valida.

## E2E

No aplica para SCRUM-275 porque el cambio modifica tooling y gobernanza OPSXJ, no runtime funcional de API.
