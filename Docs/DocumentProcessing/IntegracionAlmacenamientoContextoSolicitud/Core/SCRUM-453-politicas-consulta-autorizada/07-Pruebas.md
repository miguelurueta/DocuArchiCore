# Pruebas SCRUM-453

Estado: planificación; todavía no se ejecutaron las APIs nuevas.

## Cobertura E2E aprobada

El usuario aprobó cobertura trazable de los 11 endpoints en tres flujos reales: política/pausa (3), operaciones durables (6) y almacenamiento → extracción → consulta autorizada (2). [Matriz por endpoint](Pruebas/Matriz-E2E.md): E2E-01..11, resultados esperados, alternativas, controles comunes y evidencia exigida. Todos los casos siguen pendientes de implementar/ejecutar. No cerrar SCRUM-453 sin los 11 casos y los tres flujos aprobados.

La evidencia inicial `Evidencias/refinamiento.json` conserva el estado histórico anterior a esta aprobación. La ampliación de cobertura y el nuevo desglose de tareas se registran por separado en `Evidencias/aprobacion-plan-e2e.json`; ninguna de las dos constituye un resultado runtime de las APIs pendientes.

## Inventario y decisión

Se ejecutó e2e:inventory con scope DocumentProcessing: 305 hallazgos, 10 referencias live_e2e. Es un inventario de fuentes, no pruebas aprobadas. Resultado y hashes: [refinamiento](Evidencias/refinamiento.json).

Se reutilizará y ampliará Tools/e2e-agent/run-scrum452-live.cjs: host real Production, JWT, almacenamiento, MySQL y proveedores OCR/Office reales con fixtures y base aislada. Agregar consulta HTTP autorizada, revocación, cruce de bases/gabinetes, frescura con OCR apagado y worker detenido. El runner451 escribe en la base configurada; no ejecutarlo sin aislamiento. El llamado E2E308 ejecuta pruebas focales/inspección de código; no sustituye recorrido vivo. StorageProcessingDispatchHttpTests y DocumentProcessingOcrTextReadServiceTests se reutilizan como regresión focal, sin confundir dobles con integración real.

## Baseline previo

Antes del inicio se ejecutó SCRUM-452: 3/3 (PDF escaneado, PDF textual y DOCX), originales intactos, sin jobs duplicados y base propia eliminada. Esa ejecución no incluye las nuevas consultas453. Recibo local: .tmp/ocr-baseline/baseline-20261128204131643-da2386/execution.json.

## Verificación de planificación ejecutada

- OpenSpec strict: válido.
- PR Composition Strategy: válida; multi_repo_compatible_sequence, seis repos y full_reconstruct final.
- Prompt-review: exit0, sin blockers, con LEG_SCOPE_REVIEW_REQUIRED revisado manualmente como alcance C# productivo. Solo revisión textual.
- Jira: criterio de salida del núcleo y LEG sincronizados conservando descripción; hash de fuente en evidencia.

## Pendientes de implementación

Pruebas focales; integración MySQL5.1 de concurrencia/auditoría/replay; HTTP serializado Production con causa conocida/desconocida, fallos sin excepción, rollback secundario, sanitización/correlación y compatibilidad; permisos y versión antes de contar/paginar; lectura pura con flag apagado; E2E completo del núcleo; medición de presupuestos; reconstrucción final y revisiones ERR/LEG/DOC vigentes. No declarar estos casos aprobados por la validación de OpenSpec.
