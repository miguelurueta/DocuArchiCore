# Modelo de requerimientos

Fuente ejecutable: `openspec/changes/scrum-452-03-ocr-almacenamiento-worker-y-extraccio/specs/jira-scrum-452/spec.md`; decisiones en `refinement.md` del mismo cambio.

Objetivo: convertir intención confirmada en extracción recuperable de todos sus archivos. Actores: host del sistema, administrador autorizado para backfill y consumidor autenticado de jobs. Precondiciones: fases 1–2 disponibles, identidad de base/gabinete resuelta por servidor y estructura SQL definida antes de crear modelos adicionales. Postcondiciones: referencias versionadas o estado pendiente/parcial/fallido explícito, sin perder original ni causa.

Reglas: misma política e idempotencia para despacho ordinario/backfill; propietario vencido no publica; página desconocida es null; completo requiere todos los archivos. Flujo: claim, política, manifiesto, creación/recuperación de job por archivo, vínculo y reconciliación posterior. Criterios: escenarios RQ-01..RQ-12 ejecutados con la infraestructura requerida. Fuera De Alcance: APIs de fase 4, React, contexto de Solicitud y activación productiva.

| Requisito | Resultado exigido | Decisiones |
|---|---|---|
| RQ-01 | Claim, fencing y presupuesto distribuido | D-02 |
| RQ-02 | Política efectiva por despacho y pausa dinámica | D-03 |
| RQ-03 | Manifiesto completo y estable | D-04 |
| RQ-04 | Camino de integración siempre asíncrono | D-05 |
| RQ-05 | Unicidad durable padre/hijo/vínculo | D-05 |
| RQ-06 | Routing real y originales intactos | D-04, D-06 |
| RQ-07 | Referencias OCR/Office y página nullable | D-06 |
| RQ-08 | Completitud/vigencia documental | D-06, D-07 |
| RQ-09 | Backfill explícito paginado/reanudable | D-08 |
| RQ-10 | Recuperación, backoff y reconciliación | D-07 |
| RQ-11 | HTTP compatible y ERR-01..08 | D-09 |
| RQ-12 | Evidencia, documentación, responsabilidades y SQL MySQL 5.1 con prefijo ra_ sin procedimientos | D-01, D-10, D-11 |

Cada requisito tiene al menos un escenario observable en OpenSpec. `tasks.md` enlaza cada entregable y su verificación primaria. Esta matriz describe aceptación pendiente, no resultados de pruebas.
