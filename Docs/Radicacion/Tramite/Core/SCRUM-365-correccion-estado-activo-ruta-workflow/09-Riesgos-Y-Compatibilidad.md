# Riesgos y compatibilidad

## Riesgos controlados

| Riesgo | Mitigación |
|---|---|
| Confundir ruta activa con configuración | Propiedades separadas y pruebas sin fallback. |
| Consultar Workflow con alias documental | Aliases distintos obtenidos desde claims y contrato de repositorio explícito. |
| Acoplamiento con Tipologías | Capacidad neutral bajo `Workflow/RutaTrabajo`. |
| Ruta `0` o negativa | Normalización a `null` en repositorio y proyección configurada. |
| Exposición de detalles de infraestructura | `AppResponses` sanitizado y catch sin `ex.Message` público. |

## Compatibilidad y rollback

La adición de campos anulables es compatible con consumidores que ignoran propiedades
desconocidas. En rollback se revierte coordinadamente la secuencia de PRs de DTOs, Models,
Repository, Services y API; no hay migraciones ni cambios de datos que revertir.

La ausencia de `defaulaliaswf` mantiene la respuesta funcional previa y deja la ruta nueva
en `null`, pero impide resolver su valor efectivo hasta que el claim esté configurado.
