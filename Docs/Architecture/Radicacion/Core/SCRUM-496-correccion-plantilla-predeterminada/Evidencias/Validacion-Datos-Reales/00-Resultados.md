# Resultados supervisados con datos reales

Empresa2, módulo12, aliasDA, base docuarchi. API actual SCRUM-496 en proceso local propio; no certifica el despliegue IIS.

| Caso | API | Resultado | Evidencia |
|---|---|---|---|
| REAL-01 | GET plantilla-default | Aprobada | [Aprobada](01-plantilla-default-2026-11-12T12-05-59-021Z.md) |
| REAL-02 | GET listaPlantilla | Aprobada: estructura y metadatos | [Ver resultado](02-Resultado-Consolidado.md) |
| REAL-03 | POST solicitaAutoCompleteTokenRadicado | Aprobada: 4 búsquedas / 47 comprobaciones | [Ver resultado](03-autocomplete-token-2026-11-12T14-23-25-292Z.md) |
| REAL-04 | GET solicitaFechaLimiteRespuesta | Aprobada por el usuario:64 comprobaciones PASS; calendario actual aceptado | [Ver aceptación vigente](04-Resultado-Consolidado.md) / [Ejecución original](04-fecha-limite-2026-11-12T14-30-10-101Z.md) |
| REAL-05 | GET estado-activo | Aprobada: ausencia previa y activo328 real | [Sin activo](05-estado-activo-2026-11-12T14-39-26-933Z.md) / [Activo creado](09-Resultado-Consolidado.md) |
| REAL-06 | GET contador | Aprobada:131 pendientes /43 comprobaciones | [Ver resultado](06-contador-pendientes-2026-11-12T14-45-43-994Z.md) |
| REAL-07 | GET apListaRadicadosPendientes | Aprobada:131 filas /53 comprobaciones | [Ver resultado](07-listado-pendientes-get-2026-11-12T14-53-37-307Z.md) |
| REAL-08 | POST apListaRadicadosPendientes | Aprobada:11 consultas /141 comprobaciones | [Ver resultado](08-listado-pendientes-post-2026-11-12T15-40-05-817Z.md) |
| REAL-09 | POST registrar-entrante | Aprobada:2600466700158, una sola alta | [Ver consolidado](09-Resultado-Consolidado.md) |
| REAL-10 | POST enviar-pendiente | Aprobada:328 de0→1, contador131→132 /50 comprobaciones | [Ver resultado](10-enviar-pendiente-2026-11-12T16-08-56-607Z.md) |
| REAL-11 | POST tomar | Aprobada:328 de1→0, contador132→131 /54 comprobaciones | [Ver resultado](11-tomar-pendiente-2026-11-12T16-15-21-540Z.md) |

FE-REAL-02 aprobada en el ciclo observado de asignación/bloqueo y limpieza/desbloqueo mediante grabaciones reales del usuario; [ver alcance y evidencia](12-frontend-validacion-manual.md). No se identifica versión desplegada ni se captura red de estas sesiones.

Rectificación: el ID136 de la referencia es un destinatario interno válido bajo el mapeo físico histórico; no requiere corrección de datos. Véase REAL-09 consolidada.

Estado vigente de la batería:11 casos aprobados; REAL-04 por aceptación expresa del usuario del calendario existente, con ausencia de festivos activos2026 documentada como limitación aceptada. REAL-04.2 dispensada sin cargar datos ni repetir la API. FE-REAL-02 visual aprobada en el ciclo observado; conservar sus límites documentados. El registro de prueba2600466700158/documento1050/estado328 queda activo0, con tarea1140/ruta9; pendientes131 y consecutivos158/158. No hubo limpieza automática ni cierre del radicado.
