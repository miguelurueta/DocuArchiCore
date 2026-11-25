# SCRUM-500 — Actualización de tipología en Workflow y Radicación

Estado vigente: 49/52 tareas completas. La matriz E2E real acordada queda trazada por variante en [38](38-Cobertura-E2E-Real-Acordada.md). El [caso Workflow entre series/subseries](37-Caso-Real-Workflow-Cambio-Serie-15398.md) cambió CONTABIL/15398 de 200 a 44 y de clasificación 13/18 a 5/9, con HTTP 200 y preservación de los otros siete documentos SQL/XML; el [negativo RA de Carolina](36-Preparacion-E2E-Radicacion-Sin-Permiso-Carolina.md) respondió 403 con WF presente y RA ausente. Hosts detenidos. Restan integración de commits finales, publicación y entrega (7.13, 8.10, 8.11); revisión arquitectónica global pendiente. Las anotaciones históricas siguientes no sustituyen este estado ni acreditan variantes reales no ejecutadas.


Estado: API implementada en los cinco repositorios del cambio. Las revisiones vigentes LEG/ERR/DOC y su corrección de causa JSON se documentan en [32](32-Revision-ERR-Y-Causa-JSON.md); el progreso actual se consulta en tasks.md y el checkpoint 282. Existen resultados reales parciales WF/RA; sus matrices completas, integración final y publicación conservan sus gates.

El cambio crea una API de actualización para Workflow/Radicación y los componentes comunes que consumirán después [SCRUM-501](https://contasoftcompany.atlassian.net/browse/SCRUM-501) y [SCRUM-502](https://contasoftcompany.atlassian.net/browse/SCRUM-502). Una selección positiva aplica la clasificación de la regla del trámite; `null` explícito quita solo tipología cuando la política lo permite. Permisos, acceso al recurso, firmas y estado de expediente se comprueban en servidor.

Fuentes y antecedentes, conservados en sus carpetas originales:

- [Prompt 04](../../../../../Architecture/GestorDocumental/TipologiasDocumentales/Core/SCRUM-PENDIENTE-actualizacion-tipologia-documental/PROMPT-04-API-Workflow-Radicacion-Y-Componentes-Comunes.md) y [exploración con D-01..D-12 y V-01..V-10](../../../../../Architecture/GestorDocumental/TipologiasDocumentales/Core/SCRUM-PENDIENTE-actualizacion-tipologia-documental/EXPLORACION-Actualizacion-Tipologia-Documental.md).
- [SCRUM-303: catálogo de tipologías](../../../Core/SCRUM-303-tipologias-documentales-carga-archivos/01-Resumen.md).
- [SCRUM-304: resolución de contexto](../../../Core/SCRUM-304-resolver-contexto-tipologias-externas/02-Cambios-Tecnicos.md).
- [SCRUM-309: resolución de ruta Workflow](../../../Core/SCRUM-309-idrutawf-opcional-contexto/01-Resumen.md).
- [SCRUM-393: obligatoriedad y unicidad](../../../Core/SCRUM-393-obligatoriedad-tipologias-documentales/01-Resumen.md).
- [SCRUM-408: contextos explícitos](../../../Core/SCRUM-408-contextos-explicitos-extensibles/01-Resumen.md).
- [Cambio OpenSpec](../../../../../../openspec/changes/scrum-500-prompt-04-api-workflow-radicaci-n-y-comp/proposal.md), [Jira](https://contasoftcompany.atlassian.net/browse/SCRUM-500) y [PR coordinador](https://github.com/miguelurueta/DocuArchiCore/pull/792).

La carpeta propia de SCRUM-500 contiene su cierre previo y sus evidencias. No sustituye la documentación histórica ni acredita implementadas las APIs de Producción y Migración. Para consumir el PATCH desde React, consultar la [guía de integración frontend WF/RA](30-Integracion-Frontend-Workflow-Radicacion.md), con contexto, identidades, catálogo, permisos, errores y refresco. El alcance, comando y resultado del control documental local se consultan en [29](29-Validacion-Documental-Local.md).

Consultar [contrato HTTP](06-Contrato-HTTP.md), [pruebas](05-Pruebas.md), [avance](10-Avance-Implementacion.md), [inventario técnico](27-Inventario-Tecnico.md), [casos con revisión HTTP](28-Casos-De-Uso-Y-Revision-HTTP.md) y [revisión semántica LEG](31-Revision-Semantica-LEG.md). Los cinco diagramas canónicos y de recuperación están en [Diagramas](Diagramas/01-Casos-De-Uso.md); [documentation-local.json](documentation-local.json) declara los 61 archivos completos de cinco repositorios, con firmas Roslyn y revisión ligada al código.

Los casos reales están en 15..24: cambios RA sin expediente y RA/WF con expediente, misma asignación en ambos módulos y rechazos de permiso WF, documento ausente, retirada obligatoria, expediente cerrado e indicador de firma. El [checkpoint 247](Evidencias/247-checkpoint-e2e-estados-temporales-restaurados.json) conserva la restauración de los estados temporales. El indicador ensayado no constituye una firma criptográfica real. La suite focalizada de coordinación/recuperación pasó 69 pruebas automatizadas en [252](Evidencias/252-checkpoint-aceptacion-ventanas-protocolo.json); no se suman como 69 pruebas únicas a las suites históricas de 337 y 97.

Persisten casos de las matrices reales, cierre administrativo, LEG/ERR, integración final y publicación. Documento e inventario existentes son obligatorios; no tener expediente legítimamente no bloquea. Solo se cambia la tipología del nodo XML existente, sin agregar documentos. Almacenamiento queda fuera de modificación por D-16. [Gestión Respuesta](26-Refinamiento-Propuesto-Gestion-Respuesta-Workflow.md) conserva su exploración como propuesta para un ticket dependiente; no amplía el contrato vigente.
