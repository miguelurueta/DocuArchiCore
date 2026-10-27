# SCRUM-430 — Contrato transversal AgentContext

Estado: implementación terminada y aceptación local real de 20 pruebas sin omisiones; reconstrucción integrada, revisión y publicación verificadas. Activación productiva deshabilitada. Jira: https://contasoftcompany.atlassian.net/browse/SCRUM-430. Coordinador: PR 746.

Índice: [resumen](01-Resumen.md), [requisitos](02-Modelo-De-Requerimientos.md), [cambios técnicos](03-Cambios-Tecnicos.md), [funciones](04-Funciones.md), [contratos API](05-Contratos-Api.md), [frontend](06-Documento-Tecnico-Frontend.md), [pruebas](07-Pruebas.md), [observabilidad](08-Observabilidad.md), [riesgos](09-Riesgos-Y-Compatibilidad.md), [traspasos](Traspaso-Repos.md).

Antecedentes: [diseño transversal](../../../../../Architecture/GestionRespuesta/Respuestas/AgentContext/Integracion-AgentContext-Respuestas-IA.md), [histórico](../../../../../Architecture/GestionRespuesta/Respuestas/AgentContext/ContextoHistorico/Sql/estructura-tablas-contexto-historico-respuestas.sql), [SCRUM-450](../../../../../DocumentProcessing/IntegracionAlmacenamientoContextoSolicitud/Core/SCRUM-450-politica-identidad-persistencia/README.md). OpenSpec: openspec/changes/scrum-430-agente-redactor-respuesta-integracion/.

Los cambios, contratos, pruebas y resultados de 430 se registran aquí; no se acumulan en las carpetas originales. El diseño Jira inicial y el contexto anterior se conservan en Evidencias/. No se ejecutó SQL ni se consultó contenido documental durante el refinamiento.

Documentación existente actualizada: [contrato canónico del endpoint](../../../../../Architecture/GestionRespuesta/Respuestas/AgentContext/ContextoHistorico/API-Contexto-Historico-ToolCalling.md) y [ficha técnica original SCRUM-294](../../ContextoHistorico/Core/SCRUM-294-api-contexto-historico-tool-calling/01-Resumen.md). Allí se corrigió el casing documentado y se enlazó la evolución compatible; la documentación y evidencia nuevas permanecen en esta carpeta.

Aceptación: [pruebas y límites](07-Pruebas.md). El endpoint de login, OCR y los proveedores futuros no están certificados por estas pruebas. SQL solo ejecutado en bases sintéticas propias.
