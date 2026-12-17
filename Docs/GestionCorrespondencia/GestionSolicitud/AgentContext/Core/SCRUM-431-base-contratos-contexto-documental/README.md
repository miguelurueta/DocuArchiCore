# SCRUM-431 — Base contractual del contexto documental de solicitud

Estado: refinamiento en curso. [Jira SCRUM-431](https://contasoftcompany.atlassian.net/browse/SCRUM-431), [PR coordinador 817](https://github.com/miguelurueta/DocuArchiCore/pull/817).

Esta carpeta conserva la documentación y evidencia propias de esta entrega. El endpoint todavía no está implementado. Ya existe una entrega interna del adaptador con 65 pruebas .NET aprobadas; los hallazgos iniciales conservan su clasificación de inspección estática. [Resultado y límites](Evidencias/Adaptador/README.md).

Implementación interna: [cambios técnicos](03-Cambios-Tecnicos.md), [funciones con rutas](04-Funciones-Resumen.md), [clases con miembros](Diagramas/Clases-Adaptador.md), [secuencia interna](Diagramas/Secuencia-Adaptador.md) y [normas para Services](Traspaso-Services.md). Las exportaciones visuales y el control DOC completo de la API permanecen pendientes.

Recorrido detallado en texto: [Flujo-Tecnico-Operacion.txt](Diagramas/Flujo-Tecnico-Operacion.txt). Se contrasta con las fuentes actuales y marca las piezas pendientes; su actualización contra la implementación final es obligatoria antes de publicar y se entregará dentro del mismo SCRUM. El esquema de ra_respuesta_radicado aportado por el usuario está registrado como fuente pendiente de integrar, sin presentar un fallback inexistente como código terminado.

Fuentes: [prompt 01](../../../../../Architecture/GestionRespuesta/Respuestas/AgentContext/ContextoSolicitud/Prompts/01-diseno-base-contratos-contexto-solicitud.md), [diseño de solicitud](../../../../../Architecture/GestionRespuesta/Respuestas/AgentContext/ContextoSolicitud/Diseno-API-Contexto-Documental-Solicitud-IA.md), [contrato transversal SCRUM-430](../../../../GestionRespuesta/AgentContext/Core/SCRUM-430-agentcontext-contrato-transversal/README.md) y [núcleo SCRUM-450](../../../../../DocumentProcessing/IntegracionAlmacenamientoContextoSolicitud/Core/SCRUM-450-politica-identidad-persistencia/01-Resumen.md).

Los contratos se concretarán después de resolver la identidad de entrada. El código disponible resuelve radicado y contextos Workflow, pero la exploración inicial no identificó un resolutor autorizado de `idSolicitud` aislado. La consulta al responsable está pendiente; no se inventa su relación con el radicado.

La documentación final seguirá la numeración 01–09 del prompt y añadirá resumen de funciones con rutas, diagramas con miembros reales, una secuencia por API y visor/exportaciones con revisión local. DOC-01..08, LEG-01..08 y ERR-01..08 se aplican conforme a las normas del coordinador; esta carpeta inicial no acredita su cumplimiento de implementación.
