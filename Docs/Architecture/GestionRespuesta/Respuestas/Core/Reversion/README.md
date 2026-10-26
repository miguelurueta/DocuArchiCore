# Reversión controlada de respuesta

Funcionalidad organizada en carpeta propia. Los prompts publicados anteriormente en Jira conservan sus rutas bajo Core/Implementacion; no se trasladan ni se duplican. Los prompts 14-BE y 15-FE de esta carpeta todavía no tienen ticket asignado.

## Archivos y orden

| Orden | Contenido | Ruta |
|---|---|---|
| 1 | Evidencia y reglas aprobadas | [Exploración](Exploracion/Exploracion-Reversion-Controlada-Respuesta.md) |
| 2 | Preparación y ejecución durable de reversión | [14-BE](Prompts/BackEnd/14-BE-reversion-controlada-respuesta.md) |
| 3 | Acción, confirmación y seguimiento en React | [15-FE](Prompts/FrontEnd/15-FE-reversion-controlada-respuesta.md) |
| 4 | Revisión textual backend | [Reporte](Revision/14-BE-reversion-controlada-respuesta.review.json) y [resumen con hash](Revision/resumen.json) |

Consultar dependencias en la [guía general](../Implementacion/README.md). La reversión conserva radicado, historia documental y plazos; no reabre tareas finalizadas ni revierte envíos ejecutados. Decisión aprobada: FECHA_RESPUETA/HORA_RESPUESTA se limpian a NULL y sus valores previos se auditan en la misma transacción local. Validar la matriz de lectores antes de activar. La revisión textual no acredita implementación ni pruebas runtime.

## Publicación Jira — 2026-10-24

BE-14 publicado como [SCRUM-484](https://contasoftcompany.atlassian.net/browse/SCRUM-484); [evidencia](Revision/Publicacion-Jira-20261024.md). FE-15 permanece sin publicar.
