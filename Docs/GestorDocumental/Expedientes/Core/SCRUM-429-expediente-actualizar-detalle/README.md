# SCRUM-429 — actualización del detalle de expediente

Estado: refinamiento; backend todavía no implementado ni probado. Jira: [SCRUM-429](https://contasoftcompany.atlassian.net/browse/SCRUM-429). PR coordinador: [#723](https://github.com/miguelurueta/DocuArchiCore/pull/723).

Esta carpeta pertenece a la nueva implementación. El manual canónico del componente sigue en [SCRUM-394](../SCRUM-394-seleccion-consulta-expediente/05-Contratos-Api.md), y las reglas de edición en [SCRUM-402](../SCRUM-402-editar-expediente/05-Contratos-Api.md); su actualización focal forma parte de las tareas. La instrucción actual del usuario/AGENTS de crear carpeta propia prevalece sobre la ubicación única sugerida por el prompt inicial.

| Artefacto | Contenido |
|---|---|
| [Refinamiento](../../../../../openspec/changes/scrum-429-expediente-actualizar-detalle/refinement.md) | Hallazgos y matriz de las 31 propiedades. |
| [Diseño](../../../../../openspec/changes/scrum-429-expediente-actualizar-detalle/design.md) | Diez decisiones, compatibilidad, pruebas y secuencia de PR. |
| [Tareas](../../../../../openspec/changes/scrum-429-expediente-actualizar-detalle/tasks.md) | Trabajo atómico con archivos, origen y comprobación. |
| [Esquema inspeccionado](evidencias/refinamiento/schema-readonly.json) | Consultas de metadatos y conteos agregados de solo lectura. |
| [Inventario E2E](evidencias/refinamiento/e2e-inventory.json) | 502 hallazgos y 22 runners; no equivale a pruebas ejecutadas. |
| [Fuentes revisadas](evidencias/refinamiento/source-inspection.json) | HEAD locales, hashes y límites de la inspección. |

Durante implementación se completarán documentos 01–10, catálogo de errores y diagramas con resultados reales. No se copian como propios los resultados históricos de otros SCRUM. No se consultó ni modificó el expediente del incidente; no hubo escrituras de negocio o esquema. No se promete diagnóstico automático en la consola React ni se cambia su código.
