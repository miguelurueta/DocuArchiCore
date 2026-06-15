# Cambios Tecnicos

## Tools/jira-open/opsxj.ps1

### Write-ChangeArtifacts

Ruta: `Tools/jira-open/opsxj.ps1`

Funcion: `Write-ChangeArtifacts`

Cambio:

- Agrega referencia a `Docs/Architecture/Core/Skills/backend-architecture-review-skill-draft.md` en `proposal.md`.
- Agrega referencia al mismo estandar en `design.md`.
- Actualiza la plantilla inicial de `tasks.md`.
- Elimina la instruccion antigua de registrar interfaces directamente en `Program.cs`.
- Agrega tareas sobre rutas por repo, documentacion tecnica, DI modular, repositorios con `DapperCrudEngine + QueryOptions`, pruebas y E2E segun riesgo.

### Assert-ArchitectureReviewGate

Ruta: `Tools/jira-open/opsxj.ps1`

Funcion: `Assert-ArchitectureReviewGate`

Parametros:

- `RepoRoot`: raiz del repo coordinador `DocuArchiCore`.
- `ChangeName`: nombre del change OpenSpec activo.
- `IssueKey`: llave Jira del SCRUM.
- `Mode`: modo de ejecucion OPSXJ.
- `FlowName`: nombre del flujo que invoca el gate.

Responsabilidad:

- Validar `openspec/changes/<change>/architecture-review.json`.
- Verificar que `skill = backend-architecture-review`.
- Verificar que `status = passed`.
- Verificar que `commitSha` coincide con `HEAD`.
- Verificar que `reviewedAtUtc` existe.
- Verificar evidencia E2E cuando `requiredE2E = true`.
- Bloquear hallazgos con `blocking = true` o severidad `blocker`, `blocking`, `critical` o `error`.

### Invoke-OrchestratePublish

Ruta: `Tools/jira-open/opsxj.ps1`

Funcion: `Invoke-OrchestratePublish`

Cambio:

- Invoca `Assert-ArchitectureReviewGate` despues de `Assert-OpenSpecReviewGate`.
- Mantiene `Assert-PrCompositionStrategy` despues del nuevo gate.
- No reemplaza gates existentes.

Orden esperado:

```text
Invoke-WorkspaceGuardGate
Assert-TasksCompletedForFlow
Assert-OpenSpecReviewGate
Assert-ArchitectureReviewGate
Assert-PrCompositionStrategy
```
