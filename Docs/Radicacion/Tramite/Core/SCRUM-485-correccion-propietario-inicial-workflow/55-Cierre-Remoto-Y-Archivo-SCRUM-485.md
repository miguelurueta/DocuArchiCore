# Cierre remoto y archivo SCRUM-485

SCRUM-485 quedó integrado y archivado en el repositorio canónico; Jira issue confirmed: SCRUM-485 -> Finalizado. Tareas159/159. [Evidencia completa](Evidencias/cierre-remoto-scrum485.json).

| Repositorio | PR mergeada | SHA de merge |
|---|---|---|
| MiApp.Models | [#140](https://github.com/miguelurueta/MiApp.Models/pull/140) | 4bf5fd2c3d554521a2728625894d386538a5c1ff |
| MiApp.Repository | [#219](https://github.com/miguelurueta/MiApp.Repository/pull/219) | 5e5eebb781b68871ea8c4d5a7a79a67c63803e1e |
| MiApp.Services | [#330](https://github.com/miguelurueta/MiApp.Services/pull/330) | 29d9bce7b440c2b153dfd7f14b3f46d405858b33 |
| DocuArchi.Api | [#257](https://github.com/miguelurueta/DocuArchi.Api/pull/257) | 69de0bff456bc6a2a00050e10b84dbc0eaf31dcd |
| DocuArchiCore | [#759](https://github.com/miguelurueta/DocuArchiCore/pull/759) | bfe4c022eb5ef0172b666381f3d98fe0cc631b6c |

[Archivo del SCRUM](https://github.com/miguelurueta/DocuArchiCore/pull/760), merge 702a7896296121be3399f823001dc3eeb63f8a93. El cambio activo ya no existe en origin/main y está conservado en openspec/changes/archive/2026-11-06-scrum-485-radicacion-coreecion-propietario-workflo. Los cinco repositorios terminaron PRIVATE, comprobados después de ambos flujos. No se usaron force, admin ni checks fallidos para mergear. Los jobs condicionales omitidos por el workflow conservan SKIPPED; la puerta inmutable actual fue SUCCESS.

905pruebas backend aprobadas; perfiles documentales .NET de14,9y51casos y23pruebas documentales negativas Node. Las121unidades Node previas y una omisión se conservan por separado; el perfil Node filtrado de CI no se contabiliza como E2E de negocio. LEG139, DOC485674/4/11 yDOC487630/5/8. Ver [revalidación de contexto](53-Contexto-Canonico-DTOs-Y-Revalidacion-CI.md) y [entrega con alcance](54-Entrega-Backend-Y-Resultado-De-Publicacion.md).

React quedó fuera y no fue modificado. La integración compatible487 no cierra su ticket ni sus tareas globales4.3/4.5. Docker legacy, SQLServer físico y configuraciones no ejecutadas conservan sus límites. No se realizaron nuevas altas, cierres o envíos de negocio durante la publicación.

El checkout original y los repos hermanos mantienen sus ramas, índices y cambios locales. Su seguimiento485 se actualizó desde el archivo canónico, conservando copia anterior; su arquitectura pendiente no se convierte en una aprobación del HEAD original. La fuente operativa de cierre está en el main canónico, no en este checkout compartido.
