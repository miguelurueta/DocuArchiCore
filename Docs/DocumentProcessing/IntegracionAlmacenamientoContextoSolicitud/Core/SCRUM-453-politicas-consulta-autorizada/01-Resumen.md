# SCRUM-453 — Resumen

La fase 04 incorpora once rutas bajo `/api/document-processing/storage`: nueve administrativas y dos de lectura textual. Política, pausa, intenciones y operaciones usan `gd.manager.configuracion` y el actor administrativo de la sesión. Texto y búsqueda usan `IdUsuarioDa` y permisos persistidos de gabinete, con la precedencia histórica de grupo sobre usuario.

Se reutilizan almacenamiento, manifiestos, jobs, procesadores, backfill, checkpoint, leases y workers de [SCRUM-450](../SCRUM-450-politica-identidad-persistencia/README.md), [SCRUM-451](../SCRUM-451-intencion-durable-confirmacion-fisica/README.md) y [SCRUM-452](../SCRUM-452-worker-extraccion-compartida/README.md). La tabla nueva registra idempotencia administrativa; no constituye otra cola ni otro worker.

Las consultas comprueban el conjunto físico vigente incluso con OCR deshabilitado. No llaman a admisión, no publican enlaces, no crean copias `.docproc-input` y no marcan intenciones obsoletas durante GET. El resultado textual diferencia disponibilidad de cantidad de coincidencias y conserva diagnósticos conocidos de extracción.

Estado: código incorporado en los cinco repos hermanos; 264 pruebas del componente, cinco de regresión histórica y once casos E2E en tres flujos aprobados. Revisiones ERR/LEG/DOC y entrega local de desarrollo aprobadas; cinco satélites integrados con CI correcto. Pendiente integración final del coordinador. Esta descripción no declara despliegue ni activación productiva.
