# Riesgos y compatibilidad

| Riesgo | Mitigación |
|---|---|
| GitHub no disponible | Retry acotado, estado `blocked`, código seguro y siguiente acción. |
| Rama eliminada tras merge | PR fusionado y SHA remoto son fallback válido. |
| CI duplicado | Huella de dependencias persistida. |
| Merge indebido | `-AutoMerge` es explícito y exige `success`. |
| Estado/sync divergentes | Estado atómico seguido de proyección tras cada transición. |
| Gate circular de tareas | Solo 8.1/8.2 con marcador `opsxj:post-publish` se difieren durante publish; todas las demás tareas pendientes bloquean. |

Comparación con SCRUM-368: se elimina la reconstrucción manual de PR/SHA/orden al reanudar; el tiempo objetivo pasa de investigación manual por satélite a una sola ejecución de reconciliación con salida estructurada.

## Rollback

No hay migración ni cambio de datos de negocio. Para rollback de tooling, revertir el commit coordinador; los merges de satélites no se revierten automáticamente y requieren una operación GitHub explícita y revisada.
