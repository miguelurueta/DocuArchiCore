# SCRUM-509 — Autorización administrativa RBAC de StorageProcessing

Estado: implementación local en curso, con 439 pruebas de regresión, 21 ensayos SQL aislados y once casos E2E-R aprobados. Entrega de desarrollo verificada; diagnóstico existente con dos logins y 35 intercambios ejecutado. Los dos SQL ya están aplicados en docuarchi; nuevos logins reales emitieron las tres capacidades para 141, en una comprobación posterior de 25 intercambios. E2E-A completado: [6 escenarios y 98 HTTP](Evidencias/E2E/A/scrum509-e2ea-a3698b57483d4b7c/README.md). Aceptación positiva E2E-D y aprobación final siguen pendientes. El refinamiento está publicado en PR 815.

Se sustituyen nueve guardas administrativas por capacidades CONSULTAR/CONFIGURAR/OPERAR independientes. Las dos lecturas documentales conservan IdUsuarioDa y ACL persistida. No se modifica el esquema ni el flujo de procesamiento.

Antecedentes: [SCRUM-453](../SCRUM-453-politicas-consulta-autorizada/README.md), [diseño vigente](../../../../../openspec/changes/archive/2026-12-17-scrum-509-migrar-nueve-apis-administrativas-de-sto/design.md), [referencia SQL revisada](../../../../../openspec/changes/archive/2026-12-17-scrum-509-migrar-nueve-apis-administrativas-de-sto/Evidencias/Refinamiento/Referencia-SQL-Administracion.md).

Lectura inicial: [resumen](01-Resumen.md), [arquitectura y alcance](01-Arquitectura.md), [casos por API](02-Modelo-De-Requerimientos.md), [cambios](03-Cambios-Tecnicos.md), [funciones y rutas](04-Funciones-Resumen.md), [contratos](05-Contratos-Api.md), [consumidores](06-Documento-Tecnico-Frontend.md), [SQL](Sql/README.md), [pruebas](07-Pruebas.md), [observabilidad](08-Observabilidad.md) y [riesgos](09-Riesgos-Y-Compatibilidad.md). El inventario actual contiene 611 símbolos en 34 fuentes seleccionadas. Se entregan 50 diagramas, once secuencias por API y un [visor con zoom](Diagramas/Visor.html). La revisión y el resultado del validador local se documentan por separado; el resultado documental no sustituye E2E ni aplicación SQL; ambas procedencias se distinguen en sus evidencias.

Prevalidación real de solo lectura: [resultado](Evidencias/Preflight/resultado.json). Traspaso y normas: [Services/API](Implementacion/Traspaso-Services-Api.md).

Delimitación confirmada por el usuario: implementar backfill acotado queda fuera de SCRUM-509. Se retira la propuesta de exigir una tarea Jira de esa mejora como dependencia. Los casos E2E-D no ejecutados conservan su estado y sus limitaciones reales. [Detalle](Pruebas/Hallazgos-E2E-D.md).

Estado final: [cierre verificado de SCRUM-509](10-Cierre.md).
