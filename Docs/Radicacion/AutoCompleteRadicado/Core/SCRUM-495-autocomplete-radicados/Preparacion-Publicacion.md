# Preparación de publicación — SCRUM-495

Aceptación backend completa: 63/67 tareas. Las cuatro pendientes corresponden a publicar, integrar, archivar y cerrar Jira. La E2E de entrada/salida aprobó 30 casos y [8.5 aprobó cinco casos reales](Evidencias/contexto-real-8.5.json) con usuarios 141/140, misma empresa/módulo/alias. La [matriz de aceptación](Evidencias/aceptacion-e2e.json) conserva el alcance de cada frontera; React visual no se ejecutó.

Los [seis textos actualizados](Evidencias/Preparacion-PR/Actualizada/preparacion-publicacion.json) describen el resultado final. Los [borradores anteriores](Evidencias/Preparacion-PR/preparacion-publicacion.json) se conservan como fotografía histórica, con sus hashes originales. Los satélites siguen limpios en los commits revisados. Core utiliza el PR #785 existente.

| Orden | Repositorio | Dependencias de integración |
|---|---|---|
| 1 | MiApp.DTOs | Ninguna del ticket |
| 2 | MiApp.Models | MiApp.DTOs |
| 3 | MiApp.Repository | DTOs y Models |
| 4 | MiApp.Services | DTOs, Models y Repository |
| 5 | DocuArchi.Api | Los cuatro anteriores |
| 6 | DocuArchiCore | Los cinco satélites |

Antes de publicar: guardar evidencia final, completar la revisión global de código/contratos/LEG/ERR/DOC y renovar los controles ligados al commit actual. Después: publicar y comprobar CI, integrar por dependencia, acreditar entrega final, archivar y cerrar Jira. Se utiliza el orquestador nativo; no se omiten tareas ni revisiones. Cada texto transporta las normas explícitas del coordinador y las rutas de evidencia conforme al [traspaso](Traspaso-Implementacion.md).

La marca `opsxj:post-publish` conserva el sentido original de las tareas 10.2..10.5 y evita exigir publicación antes de publicar; sus casillas permanecen pendientes hasta ejecutar y acreditar cada acción. La validación documental local no sustituye comportamiento runtime ni CI.
