# Pruebas — estado de refinamiento

No se ejecutaron build, unit tests, integración ni E2E para SCRUM-431 en esta fase. La existencia de pruebas de otros SCRUM no acredita el nuevo endpoint. [Inventario de reutilización](Pruebas/Inventario-E2E.md) y [archivos/commits inspeccionados](Evidencias/Refinamiento/inventario-estatico.json).

Al implementar: probar contrato request/response, serialización real, validación/autenticación/ACL, empty solo tras inventario autorizado completo, partial sin preparación, contadores sin documentos prohibidos, límites y ausencia de originales/OCR. Incorporar propagación de causa, sanitización previa al truncado, correlación y Production con evidencia ERR-01..08.

El E2E real requiere host de los commits revisados, login normal, contexto RA/WF autorizado y evidencia saneada de cada request/response. Si se usa MySQL aislado con JWT sintético, identificarlo y no atribuir emisión real. Conservar conteos por caso, entradas/salidas, comandos, cambios de tablas antes/después y restauración propia si procede. Un skipped, regex o ejemplo JSON no equivale a ejecución HTTP.

La selección de casos depende de D-01. Los recorridos con preparación/fragmentos reales solo podrán declararse si existe un lector compatible con la prohibición de abrir originales y con las dependencias efectivamente integradas.
