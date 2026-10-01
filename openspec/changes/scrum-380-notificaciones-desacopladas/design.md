## Context

- Jira issue key: SCRUM-380
- Jira summary: NOTIFICACIONES-DESACOPLADAS
- Jira URL: https://contasoftcompany.atlassian.net/browse/SCRUM-380

## Context Reference

- openspec/context/multi-repo-context.md
- openspec/context/OPSXJ_BACKEND_RULES.md
- Docs/Architecture/Core/Skills/backend-architecture-review-skill-draft.md

## Problem Statement

# Prompt 06 — Notificaciones desacopladas y outbox

Actúa como arquitecto de integración .NET 10. Implementa notificaciones solo después de D-08 y sobre una transición que ya persista auditoría e idempotencia.

## Decisión innegociable

Workflow no usa repositorios, clases, tablas, SMTP, proveedores ni secretos del sistema legacy de correo. La única dependencia permitida es un puerto contractual:

```text
INotificationGateway
  -> nuevo Servicio de Notificaciones
```

## Flujo requerido

```text
COMMIT transición WF/DA
  + INSERT outbox de notificación en la misma transacción
    -> dispatcher/worker
      -> INotificationGateway
        -> Servicio de Notificaciones
```

## Comando mínimo

Publicar una intención tipada con `transitionId`, `idTarea`, `idConector`, evento (`TransitionCompleted` o `FinalizationCompleted`), usuario origen, destino lógico, `templateKey`, datos permitidos, prioridad y `idempotencyKey`.

## Propiedad de responsabilidades

| Workflow | Servicio de Notificaciones |
|---|---|
| Decide si el conector solicita notificación y publica intención. | Resuelve proveedor, secretos, plantilla física, variables permitidas y destinatarios finales. |
| Mantiene outbox, correlación y estado de publicación. | Entrega correo, reintenta, administra cola de errores y estado de entrega. |
| No contiene SMTP ni repositorios legacy. | No modifica el estado de Workflow. |

## Política de fallo

El fallo del correo ordinario no revierte una transición confirmada. Se reintenta idempotentemente. Una notificación bloqueante solo se permite con decisión funcional documentada y no es el comportamiento predeterminado.

## Pruebas

Verificar una sola intención por transición, reintento sin correo duplicado, indisponibilidad del servicio sin rollback de WF/DA, payload sin secretos y ausencia de referencias al repositorio legacy.

## Approach

- Convertir requerimientos del issue en deltas OpenSpec claros y testeables.
- Aplicar restricciones de repositorio, arquitectura y pruebas de OPSXJ_BACKEND_RULES.
- Aplicar el estandar backend-architecture-review antes de implementar y antes de publish.
- Definir alcance y no-alcance antes de implementar.
- Validar con openspec.cmd validate scrum-380-notificaciones-desacopladas.

## PR Composition Strategy

Strategy: pending

Topology template: none

Allowed topology templates:
- none
- dto-service-api-core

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