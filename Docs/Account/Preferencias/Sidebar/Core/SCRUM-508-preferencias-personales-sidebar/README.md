# SCRUM-508 — Preferencias personales del sidebar

Implementación backend presente en cinco worktrees dedicados bajo .tmp/scrum508-workspace. Las pruebas de persistencia/HTTP en MySQL local 5.1.37 fueron autorizadas y aprobaron; la entrega development y el arranque real Production aprobaron. La candidata local de siete commits compila y aprueba 153 pruebas; quedan integración remota de dependencias, siete SHA finales, publicación y cierre.

- [Resumen y antecedentes](01-Resumen.md).
- [Cambios técnicos y observabilidad](02-Cambios-Tecnicos.md).
- [Casos de uso](02-Modelo-De-Requerimientos.md).
- [Contrato API](03-Contrato-API.md) y [consumo frontend](06-Contrato-Frontend.md).
- [Inventario de símbolos Roslyn](04-Funciones.md).
- [Pruebas y límites](05-Pruebas.md).
- [Migración y reversión](Sql/README.md).
- [Traspaso normativo a satélites](Traspaso-Backend.md).

Los cuatro diagramas canónicos y diagram-contract.json representan símbolos y casos reales. documentation-local.json declara el alcance documental; su validación local no certifica por sí sola fidelidad completa del comportamiento ni reemplaza pruebas funcionales.

[OpenSpec](../../../../../../openspec/changes/scrum-508-prompt-arquitect-nico-preferencias-perso/proposal.md), [diseño](../../../../../../openspec/changes/scrum-508-prompt-arquitect-nico-preferencias-perso/design.md), [tareas](../../../../../../openspec/changes/scrum-508-prompt-arquitect-nico-preferencias-perso/tasks.md) y [evidencia inicial](Evidencias/contexto-inicial-repos.json). Las evidencias históricas de refinamiento y del fallo MySQL 5.1 se conservan con su resultado original.
