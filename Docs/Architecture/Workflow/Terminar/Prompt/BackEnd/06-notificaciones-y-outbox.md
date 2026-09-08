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
