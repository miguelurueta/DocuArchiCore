## Context

- Jira issue key: SCRUM-366
- Jira summary: ACTUALIZACION-PR-MULTIREPO
- Jira URL: https://contasoftcompany.atlassian.net/browse/SCRUM-366

## Context Reference

- openspec/context/multi-repo-context.md
- openspec/context/OPSXJ_BACKEND_RULES.md
- Docs/Architecture/Core/Skills/backend-architecture-review-skill-draft.md

## Problem Statement

# PROMPT-06 - Corregir publish multi-repo y consistencia de evidencias

## Metadata

| Campo | Valor |
| --- | --- |
| Tipo | Corrección de tooling y gobernanza enterprise |
| Dominio | Arquitectura / Orquestador |
| Componente | `Tools/jira-open/opsxj.ps1` y workflows de CI multi-repo |
| Flujo | `opsxj:orchestrate:publish` |
| Relación | Complementa `PROMPT-05-CORREGIR-CIERRE-ARCHIVE-OPSXJ-CONSISTENCIA-REMOTA.md` |
| Prioridad | Alta |
| Objetivo | Publicar PRs multi-repo respetando dependencias y ligar evidencias al commit final |

## Problema confirmado

Los workflows reconstruyen dependencias desde `main`. Por eso un PR de Repository o Services puede fallar aunque el código sea correcto si el PR que agrega el DTO o la interfaz aún no está fusionado.

Además, `orchestrate:publish` puede modificar `sync.md` después de generar la revisión arquitectónica, dejando `architecture-review.json` y `validation-evidence.json` ligados a un commit anterior.

## Flujo requerido

Resolver el grafo desde `sync.md` y ejecutar:

```text
DTOs -> Repository -> Services -> Core / integración final
```

Para cada nodo:

1. Crear o reutilizar un único PR.
2. Registrar `dependsOn`, SHA de la dependencia y modo de validación.
3. Esperar que las dependencias estén fusionadas en `main`.
4. Relanzar CI contra el `main` actualizado.
5. Fusionar solo con checks requeridos PASS.
6. Registrar SHA de merge y continuar.

No declarar `publish` completo mientras exista una dependencia pendiente, CI fallido o PR requerido sin confirmar.

## Contrato de dependencias

Cada fila impactada de `sync.md` debe expresar:

```yaml
repo: MiApp.Services
impact: yes
impactType: implementation_required
dependsOn:
  - MiApp.DTOs
  - MiApp.Repository
validationMode: repo_build
mergeStatus: pending
```

Estados mínimos: `planned`, `pr_created`, `waiting_dependencies`, `ci_pending`, `ci_failed`, `ready_to_merge`, `merged`, `blocked`, `completed`.

## Consistencia de evidencias

El orden obligatorio es:

```text
1. Resolver dependencias y PR Plan.
2. Actualizar sync.md y trazabilidad.
3. Commit/push de esa trazabilidad.
4. Ejecutar build, pruebas, CI y E2E.
5. Obtener HEAD final.
6. Generar architecture-review.json con ese HEAD.
7. Registrar validation-evidence con ese mismo HEAD.
8. Validar hashes y estado remoto.
9. Crear o actualizar PRs.
```

Después de generar la evidencia no se puede modificar ningún archivo tracked que afecte el cambio. Si cambia `HEAD`, se deben invalidar y regenerar ambas evidencias.

Validaciones obligatorias:

```text
architecture-review.status == passed
architecture-review.commitSha == HEAD
validation-evidence.commitSha == HEAD
todos los checks requeridos == PASS
todos los PRs requeridos == MERGED o estado explícito pendiente
```

Un commit exclusivo de `architecture-review.json` solo es válido si el commit revisado es su padre y no hay otros archivos modificados. La evidencia de validación debe actualizarse después de ese commit.

## Corrección del orquestador

Modificar `Tools/jira-open/opsxj.ps1` para:

- Resolver dependencias antes de crear PRs.
- Reutilizar PRs existentes sin duplicarlos.
- No fusionar un PR con dependencias pendientes.
- Relanzar CI después de cada merge de dependencia.
- Registrar `dependencyRepo`, `dependencySha`, `ciRunId`, `mergeCommitSha` y `nextAction`.
- Validar el estado final antes de devolver `PASS`.
- Mantener `-NonInteractive` sin omitir compuertas.
- Dejar estados recuperables cuando CI o GitHub estén pendientes.

La lógica de cierre remoto, worktree aislado y verificación de `origin/main` permanece en PROMPT-05 y no se duplica aquí.

## Pruebas obligatorias

Cubrir como mínimo:

1. Repository queda en `waiting_dependencies` mientras DTOs no esté fusionado.
2. Services espera DTOs y Repository.
3. CI dependiente se relanza después del merge previo.
4. CI fallido bloquea el siguiente merge.
5. PRs existentes se reutilizan sin duplicarse.
6. `sync.md` se actualiza antes de crear evidencia.
7. Cambiar `HEAD` después de `architecture-review.json` invalida el flujo.
8. Ambos hashes coinciden con el HEAD final.
9. `-NonInteractive` devuelve una siguiente acción estructurada.

Ejecutar:

```powershell
powershell.exe -NoProfile -ExecutionPolicy Bypass -File .\Tools\jira-open\test-opsxj-orchestrate-publish-flow.ps1
powershell.exe -NoProfile -ExecutionPolicy Bypass -File .\Tools\jira-open\test-opsxj-validation-evidence.ps1
powershell.exe -NoProfile -ExecutionPolicy Bypass -File .\Tools\jira-open\test-opsxj-pr-composition-strategy.ps1
npm.cmd --prefix Tools/jira-open test
```

## Criterios de aceptación

1. Los PRs se ejecutan en orden según sus dependencias.
2. Ningún fallo de CI se oculta por dependencia no fusionada.
3. Cada merge deja SHA y CI registrados.
4. Las evidencias corresponden al commit final.
5. `publish` no produce falso PASS por cambios posteriores a la evidencia.
6. El flujo es reintentable e idempotente.
7. PROMPT-05 conserva exclusivamente el cierre remoto de `archive`.

## Entrega esperada

Reportar archivos y funciones modificados, grafo de dependencias, PR/CI/SHA por repositorio, hashes de evidencias, pruebas, bloqueos, siguiente acción y compatibilidad con `orchestrate:new`, `publish`, `status` y `archive`.

## Approach

- Convertir requerimientos del issue en deltas OpenSpec claros y testeables.
- Aplicar restricciones de repositorio, arquitectura y pruebas de OPSXJ_BACKEND_RULES.
- Aplicar el estandar backend-architecture-review antes de implementar y antes de publish.
- Definir alcance y no-alcance antes de implementar.
- Validar con openspec.cmd validate scrum-366-actualizacion-pr-multirepo.

## PR Composition Strategy

Strategy: single_repo

Allowed values:
- docs_only
- single_repo
- multi_repo_independent
- multi_repo_compatible_sequence
- multi_repo_breaking_sequence

Final integration PR: DocuArchiCore coordinator PR #481

Full reconstruct policy: final_pr_only

PR Plan:

| Order | Repo | PR Type | Validation Mode | Depends On | Merge Gate |
|---|---|---|---|---|---|
| 1 | DocuArchiCore | final_integration | full_reconstruct | none | required checks PASS; coordinator PR is the only implementation PR |

The implementation is contained in `DocuArchiCore/Tools/jira-open`; the satellite rows in
`sync.md` remain `traceability_only` and must not receive empty PRs. The dependency parser
also supports future multi-repository rows, where `Depends On` is a comma-separated list of
repository names and a dependent PR is blocked until every dependency is merged into its
base branch. Existing PR references are reused and the flow returns a recoverable
`waiting_dependencies` action instead of creating an unsafe dependent PR.
