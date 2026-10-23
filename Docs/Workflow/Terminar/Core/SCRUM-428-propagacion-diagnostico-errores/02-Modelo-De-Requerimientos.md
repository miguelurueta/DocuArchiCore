# Modelo de requerimientos

| RQ | Requisito | Verificación |
|---|---|---|
| RQ-01 | Causa documental conservada | WorkflowDocumentRequirementEvaluatorTests / WorkflowTerminationPreparationResolverTests; host Production con evaluador/preparación/servicio reales y lectores/repos controlados |
| RQ-02 | Clasificación 422/409 | WorkflowTerminationErrorHostingTests; missing-reader y final-missing-reader reales |
| RQ-03 | Principal estable y detalle permitido | WorkflowTerminationErrorResponseFactoryTests; JSON HTTP real |
| RQ-04 | Sanitización y causas conocidas/desconocidas | WorkflowDatabaseCauseTests; host técnico/timeout; query-failure/write-failure reales |
| RQ-05 | Correlación e intención independientes | HTTP header/meta/logs; replay Normal y Final reales |
| RQ-06 | Cero efectos y secundario de rollback | WorkflowSecondaryFailureTests para ambos proveedores; seis MySQL reales y snapshots E2E |
| RQ-07 | Compatibilidad delimitada | Regresión de catálogo/controlador/gestionado; helper React real con capturas |
| RQ-08 | HTTP Production | WorkflowTerminationErrorHostingTests y host Kestrel real del runner |
| RQ-09 | E2E con MySQL real | live-workflow.json, 11 escenarios, contenedor propio eliminado |
| RQ-10 | Documentación propia | Carpeta de este SCRUM, enlaces históricos, catálogo y diagramas |
| RQ-11 | Revisión con evidencia | architecture-review.json y manifest de integración; cerrar sólo con revisión vigente |
| RQ-12 | Sin errores vacíos ni consultas fallidas ocultas | Pruebas de los 20 estados; Cause conservada; fallo de conectores no retorna lista vacía |
| RQ-13 | Catálogo completo | 05-Contratos-Api.md y verificación de cobertura contra código runtime |

D-01..12 y RQ-01..13 se trazan en el OpenSpec activo. La evidencia de publicación/reconstrucción se completa con SHAs definitivos; esta matriz no sustituye resultados ejecutados.
