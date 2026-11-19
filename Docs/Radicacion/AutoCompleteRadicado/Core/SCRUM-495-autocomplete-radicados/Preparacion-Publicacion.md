# Preparación local de publicación — SCRUM-495

Estado: seis textos preparados localmente para revisión. Los cinco checkouts satélite están limpios y sus HEAD coinciden con el manifiesto de implementación. Core conserva el PR coordinador #785; su texto se actualizará sobre el conjunto final. Esta preparación no crea ni actualiza PR remotos, no completa aceptación ni aprueba la revisión arquitectónica.

| Orden | Repositorio | Integrar después de | Borrador local |
|---|---|---|---|
| 1 | MiApp.DTOs | Ninguno del ticket | [Contratos](Evidencias/Preparacion-PR/01-MiApp.DTOs.md) |
| 2 | MiApp.Models | MiApp.DTOs | [Modelos](Evidencias/Preparacion-PR/02-MiApp.Models.md) |
| 3 | MiApp.Repository | MiApp.DTOs, MiApp.Models | [Lectura documental](Evidencias/Preparacion-PR/03-MiApp.Repository.md) |
| 4 | MiApp.Services | MiApp.DTOs, MiApp.Models, MiApp.Repository | [Caso de uso y errores](Evidencias/Preparacion-PR/04-MiApp.Services.md) |
| 5 | DocuArchi.Api | MiApp.DTOs, MiApp.Models, MiApp.Repository, MiApp.Services | [Frontera HTTP](Evidencias/Preparacion-PR/05-DocuArchi.Api.md) |
| 6 | DocuArchiCore | Los cinco satélites | [Integración y actualización de #785](Evidencias/Preparacion-PR/06-DocuArchiCore.md) |

Los commits completos, bases de comparación, archivos cambiados y hashes de los textos constan en [el manifiesto de preparación](Evidencias/Preparacion-PR/preparacion-publicacion.json). Cada texto transporta expresamente AGENTS y LEG/ERR/DOC al repositorio hermano, las rutas locales de evidencia y los commits inspeccionados. El [traspaso de implementación](Traspaso-Implementacion.md) conserva las obligaciones completas. Antes de publicar debe guardarse el checkpoint coordinador que contenga los resultados nuevos y enlazar esa evidencia desde el commit que efectivamente la publique; los borradores no presentan archivos locales como referencias remotas existentes.

## Separación de las tareas de aceptación y cierre

La plantilla original conserva la marca `<!-- opsxj:post-publish -->` para publicación y entrega. El refinamiento perdió esa marca al reescribir el bloque final. Se restaura exclusivamente en 10.2, 10.3, 10.4 y 10.5, que requieren publicar, integrar, archivar o cerrar. Todas mantienen la casilla pendiente. El gate nativo difiere esas acciones terminales para evitar exigir la publicación antes de publicar; no elimina los controles propios de PR, CI, merges, archivo ni entrega final.

Las tareas previas 8.5 y 8.8 siguen pendientes y sin marca diferida. Falta ejecutar BE-02 con un segundo contexto real autorizado y completar su trazabilidad. Los seis perfiles de los dos archivos locales revisados representan la misma cuenta/empresa/módulo. La [matriz de aceptación](Evidencias/matriz-aceptacion-actualizada.json) y la revisión global mantienen ese bloqueo. No se utiliza ninguna opción de omisión de tareas o de revisión.

La [reconstrucción y Swagger locales](Evidencias/reconstruccion-swagger-20261119.json), las [67 pruebas focales](Evidencias/continuidad-20261119.json), las revisiones por hash y la E2E real de entrada/salida en un contexto son evidencia disponible. CI remoto y entrega final sobre ramas integradas corresponden a etapas posteriores. El total permanece en 61/67 tareas; preparar textos y diferir las acciones terminales no las acredita como ejecutadas.

La [validación documental de esta preparación](Evidencias/documentacion-preparacion-publicacion-20261119.json) renueva la correspondencia estructural tras añadir los documentos de preparación. Conserva el alcance de 79 símbolos y las limitaciones DOC; no sustituye la aceptación real pendiente.
