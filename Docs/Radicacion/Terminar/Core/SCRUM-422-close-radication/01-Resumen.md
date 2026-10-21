# SCRUM-422: cierre de Radicación

La política de módulo 3 anunciaba CloseRadication sin exponer un comando ejecutable. La implementación agrega POST `/api/radicacion/estados/{idEstadoRadicado}/cierre` y su CommandUri en la política existente.

El usuario debe ser propietario mediante la relación Gestión → Radicación. Un cierre nuevo requiere estado 0 y clasificación consistente de módulo 3; actualiza a 2 y persiste idempotencia y auditoría en una sola transacción. Un replay autorizado devuelve el resultado original aun cuando el estado ya sea 2. No lee ni modifica tareas Workflow y no depende de IdTareaWorkflow.

Estado: implementación local en las cinco ramas satélite SCRUM-422; pruebas focales, MySQL desechable y HTTP de contrato ejecutadas. Gate del esquema real comprobado mediante lectura. E2E real aprobado sobre el radicado 2600576700077 (estado 252), con LUZ.AGUILERA: estado final 2, auditoría 1 y replay sin duplicados. Revisión arquitectónica aprobada y cinco PR satélite mergeados con CI aprobado. Pendientes el merge del coordinador y el archivo; ver 10-Integracion.md. No confundir la prueba HTTP con doble de persistencia con una prueba sobre registros reales.

La alineación de tablas reales fue autorizada y ejecutada; ver `05-Pruebas.md` y `evidencias/schema-alignment-execution.json`. No repetir el SQL de alineación en esa base.

Referencias normativas: `openspec/context/OPSXJ_BACKEND_RULES.md`, `Docs/Architecture/Core/REGLA-DIAGNOSTICO-ERRORES-API.md` (ERR-01..08), prompt Backend 01 y precisión FE-RT-13 de SCRUM-422. Aprobación G-07: `openspec/changes/scrum-422-implementacion-cerrar-radicado/g07-approval.md`.
