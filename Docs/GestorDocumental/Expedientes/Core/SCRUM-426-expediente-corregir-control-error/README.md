# SCRUM-426 — diagnóstico seguro de errores al crear expedientes

Carpeta técnica propia de [SCRUM-426](https://contasoftcompany.atlassian.net/browse/SCRUM-426), Finalizado en Jira. Implementación integrada mediante Repository #209, Services #320, API #247 y Core #718; archivo mediante Core #720. Esta reorganización documental es posterior al cierre.

| Documento | Contenido |
|---|---|
| [01 — Resumen](01-Resumen.md) | Objetivo y alcance. |
| [02 — Requerimientos](02-Modelo-De-Requerimientos.md) | Comportamientos y trazabilidad. |
| [03 — Cambios técnicos](03-Cambios-Tecnicos.md) | Archivos, capas y decisiones. |
| [04 — Funciones](04-Funciones.md) | Símbolos y responsabilidades. |
| [05 — Contratos API](05-Contratos-Api.md) | Respuesta pública y Metadata. |
| [06 — Consumidor frontend](06-Documento-Tecnico-Frontend.md) | Compatibilidad comprobada y límites. |
| [07 — Pruebas](07-Pruebas.md) | 137 casos .NET y siete escenarios E2E reales. |
| [08 — Observabilidad](08-Observabilidad.md) | Sanitización, eventos y correlación. |
| [09 — Riesgos](09-Riesgos-Y-Compatibilidad.md) | Recuperación y compatibilidad. |
| [10 — Catálogo de códigos de error](10-Catalogo-De-Codigos-De-Error.md) | Significado, posibles causas, HTTP y revisión sugerida por código. |
| [Informe de implementación](SCRUM-426-Discovery-Y-Plan.md) | Investigación, decisiones e integración. |
| [Secuencia](Diagramas/02-Secuencia.md) | Flujo de propagación y respuesta segura. |
| [Evidencia E2E](evidencias/scrum426/live-diagnostics.json) | API, JWT, MySQL y XML reales. |
| [Evidencia de CI](evidencias/scrum426/ci-final.json) | CI completo de la implementación. |
| [Diseño archivado](../../../../../openspec/changes/archive/2026-10-22-scrum-426-expediente-corregir-control-error/design.md) | Decisiones aprobadas de OpenSpec. |

Las evidencias se copiaron sin alterar sus bytes. Sus originales permanecen en SCRUM-401 para conservar las rutas históricas de la revisión archivada. Los documentos técnicos de SCRUM-401 enlazan esta carpeta; el archivo OpenSpec conserva las decisiones tomadas antes de esta reorganización.

Las pruebas no incluyen navegador ni acreditan la resolución del incidente histórico de IIS. Esta reorganización no vuelve a ejecutar las pruebas funcionales ni modifica el backend.
