## Why

El preview y la preparación de terminación manual consultan conectores con reglas diferentes de identidad, grupo y fuente Ruta/Flujo. SCRUM-421 debe impedir que una opción mostrada y una opción ejecutable diverjan para el mismo contexto.

## What Changes

- Consolidar la resolución en ITransitionConnectorResolver y reutilizarla en GET, preparación manual y adaptador del motor existente.
- Comprobar coincidencia entre el flujo del estado activo y FLUJO_TRABAJO_WF en DAT_ADIC_TAR{NombreRuta}; conservar tablas y columnas.
- Aplicar filtros comunes de Ruta/Flujo, identidad efectiva, normalización, deduplicación y orden determinista.
- Revalidar la selección actual y distinguir acceso denegado, configuración incompleta, conector no disponible y conflicto de estado.
- Proteger paridad y regresiones mediante pruebas y documentación. El reemplazo del conector usa un ID nuevo y se detecta revalidando el anterior, sin ampliar HTTP ni frontend por ese caso. El cambio administrativo de grupo responsable exige también eliminar primero el conector; se conserva la resolución vigente del motor.

## Capabilities

### New Capabilities
- jira-scrum-421: Selección canónica de conectores para terminación manual de tareas.

### Modified Capabilities
- None.

## Impact

- Jira issue: https://contasoftcompany.atlassian.net/browse/SCRUM-421
- OpenSpec change path: openspec/changes/scrum-421-terminar-tarea-unificar-resolucion-ruta/
- Backend rules reference: openspec/context/OPSXJ_BACKEND_RULES.md
- Backend architecture review standard: Docs/Architecture/Core/Skills/backend-architecture-review-skill-draft.md
- Multi-repo context: openspec/context/multi-repo-context.md
- Implementación base: MiApp.Models, MiApp.Repository, MiApp.Services y DocuArchi.Api; DocuArchiCore coordina especificación, pruebas y evidencia.
- Se preservan motor transaccional, idempotencia, auditoría, outbox, notificaciones y modalidad gestionada; no modificar tablas ni datos.
