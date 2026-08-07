# Riesgos y compatibilidad

## Riesgos controlados

| Riesgo | Mitigación |
|---|---|
| Confundir ruta activa con configuración | Propiedades separadas y pruebas sin fallback. |
| Consultar Workflow con alias documental | Aliases distintos obtenidos desde claims y contrato de repositorio explícito. |
| Acoplamiento con Tipologías | Capacidad neutral bajo `Workflow/RutaTrabajo`. |
| Ruta `0` o negativa | Normalización a `null` en repositorio y proyección configurada. |
| Consumidor del campo anidado publicado | Alias legado con el mismo valor, contrato de igualdad y deprecación documentada. |
| Exposición de detalles de infraestructura | `AppResponses` sanitizado y catch sin `ex.Message` público. |

## Compatibilidad y rollback

La adición de `data.IdRutaWorkflow` es compatible con consumidores que ignoran propiedades
desconocidas. La ruta anidada se mantiene temporalmente para los consumidores que ya la
leen; solo una versión de contrato posterior puede eliminarla. En rollback se revierten
DTOs y Services de forma coordinada; no hay migraciones ni cambios de datos que revertir.

La ausencia de `defaulaliaswf` mantiene la respuesta funcional previa y deja la ruta nueva
en `null`, pero impide resolver su valor efectivo hasta que el claim esté configurado.
