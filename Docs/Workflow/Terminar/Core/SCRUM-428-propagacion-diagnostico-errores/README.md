# SCRUM-428 — Propagación y diagnóstico de errores de terminación Workflow

Estado: **refinamiento, implementación y pruebas funcionales pendientes**. Este documento no acredita corrección ni despliegue.

Operación: `POST /api/workflow/tareas/{idTarea}/terminaciones`.

El cambio preservará las causas documentales que hoy terminan como 503, distinguirá incumplimiento (422) de configuración incompleta (409) y añadirá diagnóstico seguro con correlación HTTP independiente de idempotencia. Mantendrá los demás contratos y garantías transaccionales.

Plan revisable: [diseño](../../../../../openspec/changes/scrum-428-terminar-tarea-workflow-corregir-pprop-e/design.md), [tareas](../../../../../openspec/changes/scrum-428-terminar-tarea-workflow-corregir-pprop-e/tasks.md), [exploración y pruebas previstas](../../../../../openspec/changes/scrum-428-terminar-tarea-workflow-corregir-pprop-e/refinement.md).

Documentación previa del componente, cuya evidencia histórica se conserva:

- [SCRUM-376: reglas](../SCRUM-376-conectores-regla-terminar-tarea/)
- [SCRUM-377: transacción](../SCRUM-377-motor-transaccion-atomica-terminar-tarea/)
- [SCRUM-379: Final](../SCRUM-379-conectores-finales/)
- [SCRUM-418: destino gestionado](../SCRUM-418-terminar-tarea-completar-gestion/)
- [SCRUM-419: tokenVersion](../SCRUM-419-corregir-contrato-token-version/)
- [SCRUM-421: resolución](../SCRUM-421-unificar-resolucion-ruta-flujo/)

Ya está disponible el [catálogo de errores y contratos](05-Contratos-Api.md): 20 códigos públicos observados y diagnóstico técnico propuesto para consultas, registros y rollback. Cada entrada incluye descripción y orientación de resolución. Ningún fallo debe quedar sin descripción ni ocultarse como consulta exitosa sin datos.

La implementación completará aquí 01-Resumen, 02-Modelo-De-Requerimientos, 03-Cambios-Tecnicos, 04-Funciones, 06-Documento-Tecnico-Frontend, 07-Pruebas, 08-Observabilidad, 09-Riesgos-Y-Compatibilidad, Diagramas y evidencias propias, y actualizará 05-Contratos-Api con resultados capturados. El catálogo distingue valores propuestos de comportamiento realmente implementado.

Límites conocidos: no se encontraron lectores documentales concretos registrados ni un consumidor React de ese POST en el checkout revisado. Las pruebas con lectores controlados y los E2E API/MySQL reales se registrarán por separado. No se modifica React, preview, DDL ni el cierre directo SCRUM-422.
