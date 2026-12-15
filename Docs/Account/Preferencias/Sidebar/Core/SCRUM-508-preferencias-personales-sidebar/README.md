# SCRUM-508 — Preferencias personales del sidebar

Implementación backend presente en cinco worktrees dedicados bajo .tmp/scrum508-workspace. Las pruebas de persistencia/HTTP en MySQL local 5.1.37 fueron autorizadas y aprobaron; la entrega development y el arranque real Production aprobaron. La candidata local de siete commits compila y aprueba 153 pruebas; los cinco satélites ya están fusionados con CI aprobado y los siete SHA finales están fijados. El full_reconstruct remoto de esta unidad aprobó con los siete SHA contrastados. Core también está fusionado y su entrega local final quedó verificada. La evidencia de archivo conserva las comprobaciones previas al cierre remoto/Jira.

- [Resumen y antecedentes](01-Resumen.md).
- [Cambios técnicos y observabilidad](02-Cambios-Tecnicos.md).
- [Casos de uso](02-Modelo-De-Requerimientos.md).
- [Contrato API](03-Contrato-API.md) y [consumo frontend](06-Contrato-Frontend.md).
- [Inventario de símbolos Roslyn](04-Funciones.md).
- [Resumen de funciones y responsabilidades](04-Funciones-Resumen.md).
- [Visor de diagramas con zoom](Diagramas/Visor.html): [GET: consultar preferencias](Diagramas/02-Secuencia-GET.md), [PUT: guardar preferencias](Diagramas/02-Secuencia.md), [controlador/servicio](Diagramas/04-Clases.md), [identidad](Diagramas/05-Clases-Identidad.md), [persistencia](Diagramas/06-Clases-Persistencia.md) y [datos](Diagramas/07-Clases-Datos.md).
- [Radiografía por API y mapa de llamadas de FronteraHttpPreferenciaSidebar](Diagramas/00-Radiografia-Por-Api.md), con detalle de [GET](Diagramas/09-Secuencia-GET-Frontera-Errores.md) y [PUT](Diagramas/10-Secuencia-PUT-Frontera-Errores.md) para correlación, errores y resultado JSON.
- [Pruebas y límites](05-Pruebas.md).
- [Migración y reversión](Sql/README.md).
- [Traspaso normativo a satélites](Traspaso-Backend.md).

Los cuatro diagramas canónicos y diagram-contract.json representan símbolos y casos reales. documentation-local.json declara el alcance documental; su validación local no certifica por sí sola fidelidad completa del comportamiento ni reemplaza pruebas funcionales.

El cierre adopta `radiografia-v1`: diez diagramas, 61 miembros representados en clases, secuencias GET/PUT con los siete métodos de la frontera HTTP y detalle de helpers/errores. [Revisión vigente](Evidencias/Revision-Calidad-Documental.md). La [mejora general del flujo OPSXJ](../../../../../Architecture/Core/Opsxj/SCRUM-PENDIENTE-calidad-documentacion/README.md), solicitada durante esta revisión, conserva documentación y pruebas propias.

[OpenSpec](../../../../../../openspec/changes/archive/2026-12-14-scrum-508-prompt-arquitect-nico-preferencias-perso/proposal.md), [diseño](../../../../../../openspec/changes/archive/2026-12-14-scrum-508-prompt-arquitect-nico-preferencias-perso/design.md), [tareas](../../../../../../openspec/changes/archive/2026-12-14-scrum-508-prompt-arquitect-nico-preferencias-perso/tasks.md) y [evidencia inicial](Evidencias/contexto-inicial-repos.json). Las evidencias históricas de refinamiento y del fallo MySQL 5.1 se conservan con su resultado original.

[Integración final de los siete repositorios](10-Integracion.md): SHA, PR, CI y trazabilidad del cierre.
