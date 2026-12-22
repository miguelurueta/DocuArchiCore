# Aceptación de eventos duplicados, tardíos y revisión obsoleta

Continuación de la tarea9.9. Se extienden el runner509/433 y su driver de integración existentes con `--verificar-eventos`, sobre los documentos reales CORRESPO8258/8259 y login normal. Se repite la extracción/reconciliación real y, con los workers propios detenidos y la preparación deshabilitada, se reproducen dos eventos actuales y dos eventos antiguos `pending` del mismo contexto. Los originales y permisos se conservan.

Las aserciones exigen devolver la revisión/estado vigentes sin modificar contexto, documentos, fragmentos, eventos, checkpoints o trabajos existentes. Además se intenta una proyección con revisión antigua, construida desde referencias reales: debe rechazarse con `SOLICITUD_CONTEXTO_REVISION_CONFLICTO`, sin evento confirmado ni checkpoint avanzado. Se guardan entrada, salida y tablas anteriores/posteriores.

El replay invoca el caso de uso productivo con JWT real validado; la comprobación CAS llama directamente al repositorio productivo y se identifica como aceptación de persistencia dentro del recorrido. No es una notificación recibida automáticamente desde un productor de454. No se inventa una versión de documento ni se modifica un original para forzar el conflicto.

Comando previsto: `node Tools/e2e-agent/run-scrum509-existing-data.cjs --live --authorized-shared-test --scrum433 --multiarchivo --verificar-eventos`.

Estado inicial: preparado, ejecución pendiente. Esto no completa los casos reales de reemplazo, borrado, desvinculación o revocación de negocio del plan28. Los resultados se incorporarán al terminar; no se declara PASS anticipado.
