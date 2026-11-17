# SCRUM-494 — Identidades al copiar datos

Corrección del preview de copiar datos en implementación. La lectura actual interpreta columnas históricas al revés del escritor entrante y consulta rad_gestion de forma fija; la existencia de un número en otro dominio no acredita su rol. Hay implementación en cuatro worktrees y pruebas controladas aprobadas; la aceptación de la corrección por HTTP real está pendiente.

[Traspaso](Traspaso-Implementacion.md), [matriz de planificación](02-Matriz-Referencias.md), [inspección vigente](Evidencias/inspeccion-fuentes-planificacion.json) e [inventario E2E](Evidencias/inventario-e2e-inicial.json). La documentación final de funciones/contratos/diagramas se completará contra código real según DOC.

Antecedentes: [SCRUM-391](../../../../Radicacion/ConsultaPrevia/Core/SCRUM-391-correcion-consulta-previa/README.md), [exploración del defecto](../AutocompleteRadicadosYDetalleDocumental/Exploracion/01-Exploracion-Consolidada.md), [resolución SCRUM-491](../SCRUM-491-resolucion-documental-compartida/01-Resumen.md), [lecturas SCRUM-492](../SCRUM-492-consultas-consulta-previa/01-Resumen.md) y [acciones SCRUM-493](../SCRUM-493-anexar-expediente-relacionar-radicados/01-Resumen.md). Los resultados anteriores no son aceptación de este ticket.

[Baseline HTTP real](Evidencias/baseline-http-real.json): login real y API completa devolvieron 200 pero sin referencias, manteniendo copiar. [163 pruebas controladas](Evidencias/pruebas-controladas.json) pasaron sin omisiones. [LEG](Evidencias/validacion-legibilidad.json) revisó 19 miembros, con cuatro excepciones de nombre por compatibilidad. Estos resultados no cierran la aceptación E2E ni la documentación DOC final.
