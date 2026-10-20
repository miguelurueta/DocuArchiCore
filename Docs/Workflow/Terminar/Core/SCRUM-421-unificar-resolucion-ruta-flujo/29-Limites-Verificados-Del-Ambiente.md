# Límites comprobados para las pruebas reales

La inspección de MySQL y del registro de dependencias de la API quedó preservada en [la evidencia de restricciones](evidencias/boundaries-observed-20261019.json). Es una inspección real de solo lectura, **no una aprobación E2E**. Los siguientes cinco casos permanecen pendientes en el catálogo; no se modificó el esquema para fabricar sus condiciones.

| Caso pendiente | Evidencia observada | Consecuencia para la prueba |
|---|---|---|
| `source/null-state-flow` | `estados_tarea_workflow.ID_FLUJO_TRABAJO` es `NOT NULL`. | No puede guardarse el valor nulo que requiere el caso. |
| `source/null-dynamic-flow` | `dat_adic_tarcontabilidadccv.FLUJO_TRABAJO_WF` es `NOT NULL`. | No puede guardarse el valor nulo que requiere el caso. |
| `source/negative-state-flow` | El campo del estado es `int unsigned`. | No admite el valor negativo requerido. |
| `normalization/global-versus-specific-duplicate` | El ID del conector es clave primaria única; el JOIN toma el usuario fuente de esa misma fila. | Un mismo ID no puede producir simultáneamente un usuario fuente global y otro específico mediante esos datos. |
| `regression/outbox-once` | La API registra `DisabledWorkflowEventCatalogRepository` y `DisabledWorkflowOutboxRepository`. | Cero eventos después de una transición no demuestra la creación de exactamente un evento. |

Las defensas ante nulos, negativos y usuarios fuente contradictorios tienen cobertura unitaria complementaria en `TransitionConnectorCanonicalValidationTests`. El TRX `.tmp/scrum421-canonical-results/scrum421-focal-final.trx` registra resultados `Passed` para `NullOrNegativeStateFlowIsNotRoute` (nulo y -1), `InvalidDynamicEvidenceRejectsWithoutReadingConnectors` (incluido nulo) y `FlowSourceUserNormalizationPreservesAuthorizationScope` (incluidos global/específico incompatibles). Estas pruebas usan dobles de repositorio y **no se suman a las aprobaciones E2E**.

El 2026-10-20 el usuario indicó cerrar SCRUM-421 después de recibir la propuesta de aceptar estos cinco límites documentados. Se registra esa autorización en [la decisión de aceptación](evidencias/acceptance-decision.json): cuatro condiciones no representables bajo el esquema vigente y outbox no aplicable mientras está deshabilitado. Se acepta la implementación con 78 E2E reales; estos cinco casos no se contabilizan como E2E aprobados. Los gates de CI, dependencias, publicación y archivo se mantienen independientes.
