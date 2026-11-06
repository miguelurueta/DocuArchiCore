# Entrega backend y resultado de publicación SCRUM-485

Se entrega el backend485 con su consumidor compatible487. React queda fuera por instrucción expresa del usuario. El cierre de las tareas de entrega10.5/10.6 no declara terminado el flujo operativo: Core759 aún debe aprobar su CI actual, mergearse y archivarse por el CLI.

| Repositorio | PR | Commit de merge | Resultado observado |
|---|---|---|---|
| MiApp.Models | [PR140](https://github.com/miguelurueta/MiApp.Models/pull/140) | 4bf5fd2c3d554521a2728625894d386538a5c1ff | Merge verificado |
| MiApp.Repository | [PR219](https://github.com/miguelurueta/MiApp.Repository/pull/219) | 5e5eebb781b68871ea8c4d5a7a79a67c63803e1e | Merge verificado |
| MiApp.Services | [PR330](https://github.com/miguelurueta/MiApp.Services/pull/330) | 29d9bce7b440c2b153dfd7f14b3f46d405858b33 | Merge verificado |
| DocuArchi.Api | [PR257](https://github.com/miguelurueta/DocuArchi.Api/pull/257) | 69de0bff456bc6a2a00050e10b84dbc0eaf31dcd | Merge verificado |
| DocuArchiCore | [PR759](https://github.com/miguelurueta/DocuArchiCore/pull/759) | Pendiente | Revalidación del manifiesto canónico antes de merge |

La [medición real](Evidencias/publicacion-medicion.md) acredita publicación con -MeasurePublish; el [registro remoto](Evidencias/publicacion-remota-cuatro-satelites.json) conserva checks, merges y retorno de los cinco repos a PRIVATE. No se confunde publicar con merge. DTOs/Abstractions son dependencias fijadas, sin PR funcional nueva.

Los [resultados vigentes](Evidencias/revalidacion-dto-canonical.json) incluyen restore locked, build Release,874 pruebas generales y31MySQL. La revalidación adicional ejecuta los perfiles documentales históricos y Node de CI, conservando cada comando y resultado real. LEG139 y las revisiones DOC/ERR se conservan ligadas a sus fuentes; DOC valida estructura, no fidelidad conductual total. El intento Node global anterior falló12casos de otras áreas y sigue registrado como fallo.

La evidencia A/B y aceptación se mantiene en [la integración y paquete QA](49-Integracion-Compatible-Y-Paquete-QA.md), [la matriz de cuatro modalidades](44-E2E-Ambos-Vinculos-Y-Matriz-Backend.md) y Evidencias/rq28-cierre-tecnico-matriz.json. El marcador22.4 tiene aceptación registrada. No se hacen nuevas altas, envíos ni cierres de negocio para publicar. El paquete QA anterior conserva su versión; la [guía de compilación y publicación](../../../../Publicacion/IIS-DocuArchiApi.md) explica la entrega IIS.

Permanecen fuera de esta entrega la aceptación UI, Docker legacy, SQL Server físico y las tareas globales4874.3/4.5. Las configuraciones no ejecutadas y diferencias históricas conservan sus límites; no se promete reparación histórica ni regresión universal. La integración compatible487 no cierra ese SCRUM.
