# Requisitos

La especificación normativa y escenarios se mantienen en `openspec/changes/archive/2026-10-27-scrum-451-02-ocr-almacenamiento-intencion-durable/specs/jira-scrum-451/spec.md`.

| Requisito | Pieza implementada | Verificación/límite |
|---|---|---|
| RQ-01 atomicidad | RegisterEnlistedAsync y hook previo a commit | DB aislada rollback/commit; prueba de fallo del hook |
| RQ-02 conjunto completo | snapshot v2 y StorageProcessingPhysicalManifest | archivos reales faltantes, temporales, alterados y adicionales |
| RQ-03 recuperación | PendingPageAsync y cursor del hosted | páginas reales; recuperación con conexiones/servicios nuevos después del fallo del escritor real; no prueba corte eléctrico |
| RQ-04 compensación | CancelAtomicAsync y exclusión previa a borrar | carrera real contra materialización; retención ante fallo de cancelación |
| RQ-05 independencia OCR | Enabled=false omite trabajo nuevo; confirmación posterior no altera éxito | E2E real con integración deshabilitada, worker detenido y ejecutables OCR inexistentes; guardado HTTP 200 |
| RQ-06 inconsistencia derivada | confirmación por archivos y XML propio, independiente del resultado del índice de expediente | fallo del índice cubierto en fase física; DB/archivos reales bloquean falta de XML propio y confirman sin exigir índice derivado |
| RQ-07 vigencia | hooks de reemplazo/borrado y guardia OCR por job/vínculo/manifiesto | ejecutor PDF real invalida contenido; borrado invalida registro ausente; matriz de editor y límites en Mutaciones-Y-Recuperacion.md |
| RQ-08 errores | factory existente extendida y causa controlada | HTTP Production y consumidor React; revisión final por norma y cinco pruebas HTTP finales aprobadas |
| RQ-09 capas/DI | componentes existentes y servicio scoped | DI resuelve dentro del scope y rechaza raíz; hosted recorre dos ticks con scopes nuevos y cursor |
| RQ-10 trazabilidad | carpeta propia, tareas y evidencia por SHA | commits identificados, reconstrucción build/API PASS; publicación secuencial pendiente |
