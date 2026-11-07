# SCRUM-428 — Propagación y diagnóstico de errores Workflow

Implementación verificada con reconstrucción final y trazabilidad de PRs. No implica despliegue.

Continuidad separada: [SCRUM-487 — envío inicial manual de Radicación y sus causas técnicas](../SCRUM-487-envio-inicial-radicacion-manual/01-Resumen.md). Su implementación y evidencias permanecen en su propia carpeta.

Operación: `POST /api/workflow/tareas/{idTarea}/terminaciones`. El comando conserva causa y diagnóstico seguro; incumplimiento documental devuelve 422 y configuración documental incompleta 409. Consulta/registro fallido no equivale a resultado vacío. Se conserva el contrato público de los demás escenarios y el primer error del catálogo.

- [01 Resumen](01-Resumen.md), [02 Requerimientos](02-Modelo-De-Requerimientos.md), [03 Cambios](03-Cambios-Tecnicos.md), [04 Funciones](04-Funciones.md).
- [05 Contrato y catálogo](05-Contratos-Api.md), [06 Frontend](06-Documento-Tecnico-Frontend.md), [07 Pruebas](07-Pruebas.md), [08 Observabilidad](08-Observabilidad.md), [09 Riesgos](09-Riesgos-Y-Compatibilidad.md).
- [Secuencia](Diagramas/01-Secuencia.md), [Clases](Diagramas/02-Clases.md), [evidencia ejecutada](evidencias/test-results.json), [E2E real](evidencias/live-workflow.json).

Resultado local: 463 pruebas Workflow/HTTP correctas; 6 pruebas MySQL reales correctas; 11 escenarios E2E con login real LUZ.AGUILERA, API Production y MySQL desechable. Los skips del lote focal se separan de las seis pruebas MySQL reejecutadas; SQL Server real no ejecutado. Compatibilidad del helper React real comprobada con respuestas capturadas, sin modificar React.

DapperCrudEngine base y contratos DTO públicos sin cambios. No se agregan lectores productivos, tablas de negocio ni migraciones; DDL sólo en datos de prueba desechables. Documentación previa: [376](../SCRUM-376-conectores-regla-terminar-tarea/), [377](../SCRUM-377-motor-transaccion-atomica-terminar-tarea/), [379](../SCRUM-379-conectores-finales/), [418](../SCRUM-418-terminar-tarea-completar-gestion/), [419](../SCRUM-419-corregir-contrato-token-version/), [421](../SCRUM-421-unificar-resolucion-ruta-flujo/).

Reconstrucción final: [resultado nativo](evidencias/final-reconstruction.json) y [SHAs fusionados](evidencias/merged-satellites.json). El perfil de reconstrucción puede diferir la validación del host API; esa omisión figura expresamente en el reporte y el host Production se verificó en el E2E real.
