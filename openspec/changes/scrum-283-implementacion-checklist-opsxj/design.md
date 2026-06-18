## Context

- Jira issue key: SCRUM-283
- Jira summary: IMPLEMENTACION-CHECKLIST-OPSXJ
- Jira URL: https://contasoftcompany.atlassian.net/browse/SCRUM-283

## Context Reference

- openspec/context/multi-repo-context.md
- openspec/context/OPSXJ_BACKEND_RULES.md
- Docs/Architecture/Core/Skills/backend-architecture-review-skill-draft.md

## Problem Statement

Actúa como arquitecto senior y maintainer del tooling OPSXJ en DocuArchiCore. Contexto: El repositorio coordinador es DocuArchiCore. El flujo multi-repo orquestado se ejecuta con: npm.cmd --prefix Tools/jira-open run opsxj:orchestrate:new -- SCRUM-XX -NonInteractive npm.cmd --prefix Tools/jira-open run opsxj:orchestrate:publish -- SCRUM-XX -NonInteractive npm.cmd --prefix Tools/jira-open run opsxj:orchestrate:archive -- SCRUM-XX -NonInteractive Actualmente el flujo tiene gates en publish/archive, pero no existe un comando único que muestre el estado completo del ticket. Esto hace que agentes de IA y humanos pierdan contexto entre OpenSpec, sync.md, tasks.md, PR Composition Strategy, workspace guard, PRs y archive. Objetivo: Implementar un nuevo comando oficial: npm.cmd --prefix Tools/jira-open run opsxj:orchestrate:status -- SCRUM-XX npm.cmd --prefix Tools/jira-open run opsxj:orchestrate:status -- SCRUM-XX -Output json El comando debe diagnosticar el estado del flujo orquestado para un ticket Jira/OpenSpec sin modificar archivos, sin publicar PRs, sin archivar y sin ejecutar acciones destructivas. Alcance obligatorio: Agregar script npm en Tools/jira-open/package.json: opsxj:orchestrate:status Extender Tools/jira-open/opsxj.ps1: aceptar comando orchestrate:status resolver IssueKey o ChangeName validar que se ejecuta desde DocuArchiCore localizar openspec/changes/<change-name> leer proposal.md, design.md, tasks.md, sync.md y specs/*/spec.md leer/parsear PR Composition Strategy desde design.md usando helpers existentes si ya existen leer filas de sync.md usando helpers existentes si ya existen detectar tareas pendientes en tasks.md usando helper existente consultar estado de PRs si sync.md contiene URLs no crear commits no hacer push no modificar Jira no modificar GitHub no modificar OpenSpec El comando debe mostrar un resumen humano por defecto: ticket change name estado de artefactos OpenSpec estado de tasks.md estado de revisión OpenSpec según env vars estado de PR Composition Strategy estado de sync.md/repos impactados estado de PR coordinador/satélites cuando haya URLs estado esperado del siguiente paso bloqueantes detectados El comando debe soportar: -Output text default -Output json El JSON debe ser estable y machine-readable: { "issueKey": "SCRUM-XX", "changeName": "...", "status": "PASS|WARN|BLOCKED|NOT_STARTED|UNKNOWN", "nextAction": "...", "checks": [ { "id": "openspec_artifacts", "status": "PASS|WARN|FAIL|PENDING|UNKNOWN", "message": "...", "blocking": true } ], "repos": [ { "repo": "DocuArchiCore", "impact": "yes", "impactType": "implementation_required", "pr": "...", "prState": "open|merged|missing|not_required|unknown" } ] } Estados esperados: NOT_STARTED: no existe change para el ticket. BLOCKED: falta artefacto obligatorio, tasks.md pendiente, PR Composition Strategy inválida, PR requerido sin merge antes de archive, etc. WARN: hay información incompleta pero el siguiente paso todavía puede ser new/publish/review. PASS: el estado actual no tiene bloqueantes para el siguiente paso detectado. UNKNOWN: no se pudo determinar por falta de datos externos. El comando debe sugerir exactamente un “Next action”. Ejemplos: Ejecutar orchestrate:new Completar PR Composition Strategy en design.md Completar tasks.md Confirmar revisión OpenSpec con OPSXJ_OPENSPEC_REVIEW_CONFIRMED=1 Ejecutar orchestrate:publish Mergear PRs según PR Plan Ejecutar orchestrate:archive Revisar errores del workspace guard No duplicar lógica si ya existen helpers en opsxj.ps1. Reutilizar preferentemente: Resolve-ChangeNameFromIssueKey Get-OpenSpecPendingTasks Assert/Get PR Composition Strategy helpers Get-SyncImpactEntries Get-PullRequestMergeStatus Write-OpsxjLog si aplica para observabilidad, pero sin mutaciones funcionales Agregar pruebas focales en Tools/jira-open: - test-opsxj-orchestrate-status.ps1 Cubrir: - ticket sin change - change con artefactos completos - tasks.md pendiente - PR Composition Strategy pending - sync.md con repo traceability_only - sync.md con PR requerido no mergeado - salida JSON válida - comando no modifica archivos Agregar script npm: - opsxj:test-orchestrate-status Actualizar documentación: - Tools/jira-open/README.md - Docs/Architecture/MultiRepo o DevWorkflow, según convención existente Restricciones: No cambiar la interfaz de orchestrate:new/publish/archive. No hacer refactors grandes fuera de Tools/jira-open salvo documentación necesaria. No introducir dependencias externas. Mantener compatibilidad PowerShell Windows. No usar comandos destructivos. No usar git reset, git clean ni eliminación de carpetas. No tocar lógica de Jira/GitHub salvo lectura de estado. Si GitHub/Jira no están disponibles, degradar a UNKNOWN/WARN, no fallar innecesariamente salvo que el dato sea obligatorio para determinar archive. Criterio de aceptación: Al ejecutar: npm.cmd --prefix Tools/jira-open run opsxj:orchestrate:status -- SCRUM-XX el usuario debe entender en menos de 10 segundos: dónde está el ticket en el flujo qué está bloqueado cuál es el siguiente comando correcto qué PRs/repos están pendientes si publish/archive puede ejecutarse o no Validaciones finales: Ejecutar: npm.cmd --prefix Tools/jira-open run opsxj:test-orchestrate-status npm.cmd --prefix Tools/jira-open run opsxj:test-pr-composition npm.cmd --prefix Tools/jira-open run opsxj:test-orchestrate-publish npm.cmd --prefix Tools/jira-open run opsxj:test-orchestrate-archive Entregar resumen final con: archivos modificados comando nuevo pruebas ejecutadas limitaciones conocidas Mi recomendación arquitectónica: este cambio debería implementarse como un SCRUM propio, por ejemplo SCRUM-XXX - OPSXJ Orchestrate Status, porque toca contrato de tooling, documentación y pruebas.

## Approach

- Convertir requerimientos del issue en deltas OpenSpec claros y testeables.
- Aplicar restricciones de repositorio, arquitectura y pruebas de OPSXJ_BACKEND_RULES.
- Aplicar el estandar backend-architecture-review antes de implementar y antes de publish.
- Definir alcance y no-alcance antes de implementar.
- Validar con openspec.cmd validate scrum-283-implementacion-checklist-opsxj.

## PR Composition Strategy

Strategy: pending

Allowed values:
- docs_only
- single_repo
- multi_repo_independent
- multi_repo_compatible_sequence
- multi_repo_breaking_sequence

Final integration PR: pending

Full reconstruct policy: pending

PR Plan:

| Order | Repo | PR Type | Validation Mode | Depends On | Merge Gate |
|---|---|---|---|---|---|
| 1 | pending | pending | pending | pending | pending |