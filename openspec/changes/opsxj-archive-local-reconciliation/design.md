## Context

El archive confirma primero la integración en remoto y puede completarse mediante una reanudación. En ese camino de reanudación, la detección de un archive ya existente retorna antes de la limpieza que ocurre en parte del camino inicial. Véase `proposal.md` para la motivación. Este es un cambio del coordinador OPSXJ; no modifica los ejecutores descritos en `openspec/context/multi-repo-context.md` ni aplica rutas, DTO o servicios de `openspec/context/OPSXJ_BACKEND_RULES.md`.

## Goals / Non-Goals

**Goals:**

- Garantizar que un archive remoto completado intente reconciliar el worktree temporal, su metadato y el checkout raíz del coordinador.
- Hacer la reconciliación idempotente y segura para reintentos.
- Informar con precisión cuándo una salvaguarda deja una acción local pendiente.

**Non-Goals:**

- No borrar worktrees que no pertenezcan al cambio archivado.
- No descartar cambios locales, ejecutar `git reset --hard`, forzar referencias ni alterar historial remoto.
- No cambiar el estado Jira ni la validez del archive remoto por una limpieza local pendiente.

## Decisions

### Reconciliación única después de verificar el archive remoto

El flujo invocará un único ayudante de reconciliación después de cada resultado que confirme el archive remoto, incluido el retorno temprano de una reanudación. Centralizar esta operación evita que un camino de éxito omita el estado local. La alternativa de duplicar limpieza en cada retorno seguiría siendo propensa a nuevas omisiones.

### Alcance identificado por el estado del archive y su metadato

El ayudante resolverá solamente la ruta de worktree y el archivo de metadatos asociados al change/issue del archive actual. Comprobará que la ruta sigue registrada y que su checkout está limpio antes de solicitar su eliminación. No utilizará barridos de directorios temporales ni operaciones masivas, por lo que otros worktrees quedan fuera de alcance.

### Cambio de checkout condicionado a una transición sin pérdida

Antes de regresar al coordinador a la rama base, el ayudante comprobará que el checkout raíz está limpio y que la rama base local puede avanzar de forma fast-forward hacia la referencia remota. Si se cumplen esas condiciones, cambiará a la rama base y aplicará únicamente un fast-forward sin commit de merge, reset ni sobrescritura de referencias. Si no, conservará el checkout y reportará una normalización pendiente. Se descartan los merges de tres vías y `reset --hard` porque podrían crear historia local o perder trabajo.

### Resultado remoto y reconciliación local separados

El resultado continuará siendo `completed` cuando el archive remoto y Jira estén confirmados, pero incluirá un resumen `localReconciliation` con acciones realizadas y pendientes. Así la automatización no repite archive remoto por un problema local, mientras el operador recibe una recuperación accionable.

## Risks / Trade-offs

- [Un worktree sucio no puede eliminarse automáticamente] → Se conserva y se marca pendiente con su ruta y causa.
- [La rama base local puede divergir] → Se evita sobrescribirla; se reporta el estado pendiente para que el operador resuelva la divergencia.
- [Una reanudación puede ejecutarse varias veces] → Las comprobaciones de existencia y limpieza hacen que limpiar recursos ya ausentes sea exitoso e idempotente.

## Migration Plan

1. Incorporar el ayudante y conectarlo a todos los caminos de éxito remoto.
2. Añadir pruebas de limpieza, reanudación y salvaguardas de estado sucio o divergente.
3. Publicar el cambio en el coordinador; los archives futuros se reconciliarán al completar o al ejecutar `-Resume`.
4. Para archives antiguos, ejecutar `-Resume` para activar la reconciliación sin volver a archivar.

Rollback: revertir el cambio del coordinador restaura el comportamiento previo sin afectar archives ya integrados ni worktrees preservados por salvaguardas.
