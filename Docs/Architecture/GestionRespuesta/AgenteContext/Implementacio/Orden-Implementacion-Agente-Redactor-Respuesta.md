# Orden de implementacion - Agente redactor de respuesta IA

Estado: plan arquitectonico para organizacion de tickets Jira/Sprint.

## Proposito

Consolidar el orden recomendado para implementar el agente redactor de respuestas IA y sus dependencias de contexto, evitando construir el agente antes de contar con evidencia trazable, validacion contra fuentes y contratos transversales estables.

## Ruta de publicacion de este documento

Ruta local absoluta:

```text
D:\imagenesda\GestorDocumental\DocuArchiCore\DocuArchiCore\Docs\Architecture\GestionRespuesta\AgenteContext\Implementacio\Orden-Implementacion-Agente-Redactor-Respuesta.md
```

Ruta relativa en el repo:

```text
Docs/Architecture/GestionRespuesta/AgenteContext/Implementacio/Orden-Implementacion-Agente-Redactor-Respuesta.md
```

## Regla de orden

No implementar `AgenteRedactorRespuesta` como generador de borradores antes de tener:

- contrato transversal `AgentContext`;
- contexto documental de solicitud actual;
- contexto relacionado del solicitante;
- contexto historico alineado al contrato transversal;
- fuentes resolubles por `contextRequestId + sourceType + stableSourceId + fragmentId`;
- validacion contra fuentes.

Si una dependencia no existe, el agente solo debe poder retornar `partial` o `insufficient_context`.

## Orden para Jira/Sprint

| Orden | Tema Jira/Sprint | Prompt fuente | Ruta del prompt | Ruta esperada de publicacion tecnica |
|---:|---|---|---|---|
| 1 | Normalizacion transversal AgentContext | `Integracion-AgentContext-Respuestas-IA.md` | `Docs/Architecture/GestionRespuesta/Respuestas/AgentContext/Integracion-AgentContext-Respuestas-IA.md` | `Docs/GestionCorrespondencia/GestionRespuesta/AgentContext/Core/<SCRUM>-agentcontext-contrato-transversal/` |
| 2 | Contexto documental de solicitud - contratos | `01-diseno-base-contratos-contexto-solicitud.md` | `Docs/Architecture/GestionRespuesta/Respuestas/AgentContext/ContextoSolicitud/Prompts/01-diseno-base-contratos-contexto-solicitud.md` | `Docs/GestionCorrespondencia/GestionSolicitud/AgentContext/ContextoSolicitud/Core/<SCRUM>-contexto-solicitud-contratos/` |
| 3 | Contexto documental de solicitud - persistencia | `02-persistencia-tablas-contexto-solicitud.md` | `Docs/Architecture/GestionRespuesta/Respuestas/AgentContext/ContextoSolicitud/Prompts/02-persistencia-tablas-contexto-solicitud.md` | `Docs/GestionCorrespondencia/GestionSolicitud/AgentContext/ContextoSolicitud/Core/<SCRUM>-contexto-solicitud-persistencia/` |
| 4 | Contexto documental de solicitud - indexacion | `03-indexacion-contexto-documental-solicitud.md` | `Docs/Architecture/GestionRespuesta/Respuestas/AgentContext/ContextoSolicitud/Prompts/03-indexacion-contexto-documental-solicitud.md` | `Docs/GestionCorrespondencia/GestionSolicitud/AgentContext/ContextoSolicitud/Core/<SCRUM>-contexto-solicitud-indexacion/` |
| 5 | Contexto documental de solicitud - extraccion documental | `04-extraccion-documental-contexto-solicitud.md` | `Docs/Architecture/GestionRespuesta/Respuestas/AgentContext/ContextoSolicitud/Prompts/04-extraccion-documental-contexto-solicitud.md` | `Docs/GestionCorrespondencia/GestionSolicitud/AgentContext/ContextoSolicitud/Core/<SCRUM>-contexto-solicitud-extraccion-documental/` |
| 6 | Contexto documental de solicitud - API tool-calling | `05-api-contexto-solicitud-tool-calling.md` | `Docs/Architecture/GestionRespuesta/Respuestas/AgentContext/ContextoSolicitud/Prompts/05-api-contexto-solicitud-tool-calling.md` | `Docs/GestionCorrespondencia/GestionSolicitud/AgentContext/ContextoSolicitud/Core/<SCRUM>-contexto-solicitud-api-tool-calling/` |
| 7 | Contexto documental de solicitud - observabilidad y E2E | `06-observabilidad-pruebas-e2e-contexto-solicitud.md` | `Docs/Architecture/GestionRespuesta/Respuestas/AgentContext/ContextoSolicitud/Prompts/06-observabilidad-pruebas-e2e-contexto-solicitud.md` | `Docs/GestionCorrespondencia/GestionSolicitud/AgentContext/ContextoSolicitud/Core/<SCRUM>-contexto-solicitud-observabilidad-e2e/` |
| 8 | Contexto solicitante - contratos | `01-diseno-base-contratos-contexto-solicitante.md` | `Docs/Architecture/GestionRespuesta/Respuestas/AgentContext/ContextoSolicitante/Prompts/01-diseno-base-contratos-contexto-solicitante.md` | `Docs/GestionCorrespondencia/GestionRespuesta/AgentContext/ContextoSolicitante/Core/<SCRUM>-contexto-solicitante-contratos/` |
| 9 | Contexto solicitante - persistencia | `02-persistencia-sql-contexto-solicitante.md` | `Docs/Architecture/GestionRespuesta/Respuestas/AgentContext/ContextoSolicitante/Prompts/02-persistencia-sql-contexto-solicitante.md` | `Docs/GestionCorrespondencia/GestionRespuesta/AgentContext/ContextoSolicitante/Core/<SCRUM>-contexto-solicitante-persistencia/` |
| 10 | Contexto solicitante - indexacion de antecedentes | `03-indexacion-antecedentes-contexto-solicitante.md` | `Docs/Architecture/GestionRespuesta/Respuestas/AgentContext/ContextoSolicitante/Prompts/03-indexacion-antecedentes-contexto-solicitante.md` | `Docs/GestionCorrespondencia/GestionRespuesta/AgentContext/ContextoSolicitante/Core/<SCRUM>-contexto-solicitante-indexacion/` |
| 11 | Contexto solicitante - API tool-calling | `04-api-tool-calling-contexto-solicitante.md` | `Docs/Architecture/GestionRespuesta/Respuestas/AgentContext/ContextoSolicitante/Prompts/04-api-tool-calling-contexto-solicitante.md` | `Docs/GestionCorrespondencia/GestionRespuesta/AgentContext/ContextoSolicitante/Core/<SCRUM>-contexto-solicitante-api-tool-calling/` |
| 12 | Contexto solicitante - seguridad, observabilidad y E2E | `05-seguridad-observabilidad-pruebas-contexto-solicitante.md` | `Docs/Architecture/GestionRespuesta/Respuestas/AgentContext/ContextoSolicitante/Prompts/05-seguridad-observabilidad-pruebas-contexto-solicitante.md` | `Docs/GestionCorrespondencia/GestionRespuesta/AgentContext/ContextoSolicitante/Core/<SCRUM>-contexto-solicitante-seguridad-e2e/` |
| 13 | Contexto historico - alineacion a contrato transversal | `06-api-contexto-historico-tool-calling.md` + lineamiento transversal | `Docs/Architecture/GestionRespuesta/Respuestas/AgentContext/ContextoHistorico/Prompts/06-api-contexto-historico-tool-calling.md` | `Docs/GestionCorrespondencia/GestionRespuesta/AgentContext/ContextoHistorico/Core/<SCRUM>-contexto-historico-contrato-transversal/` |
| 14 | Contexto historico - fragmentos resolubles para agente | `12-operacion-extraccion-e2e-full-pipeline-contexto-historico.md` | `Docs/Architecture/GestionRespuesta/Respuestas/AgentContext/ContextoHistorico/Prompts/12-operacion-extraccion-e2e-full-pipeline-contexto-historico.md` | `Docs/GestionCorrespondencia/GestionRespuesta/AgentContext/ContextoHistorico/Core/<SCRUM>-contexto-historico-fragmentos-resolubles/` |
| 15 | Agente redactor - contratos base | `01-diseno-base-contratos-agente-redactor-respuesta.md` | `Docs/Architecture/GestionRespuesta/Respuestas/AgentContext/AgenteRedactorRespuesta/Prompts/01-diseno-base-contratos-agente-redactor-respuesta.md` | `Docs/GestionCorrespondencia/GestionRespuesta/AgentContext/AgenteRedactorRespuesta/Core/<SCRUM>-agente-redactor-contratos/` |
| 16 | Agente redactor - configuracion, catalogo de tools y bindings | `02-configuracion-tools-agente-redactor-respuesta.md` | `Docs/Architecture/GestionRespuesta/Respuestas/AgentContext/AgenteRedactorRespuesta/Prompts/02-configuracion-tools-agente-redactor-respuesta.md` | `Docs/GestionCorrespondencia/GestionRespuesta/AgentContext/AgenteRedactorRespuesta/Core/<SCRUM>-agente-redactor-configuracion-tools/` |
| 17 | Agente redactor - persistencia y auditoria | `03-persistencia-auditoria-agente-redactor-respuesta.md` | `Docs/Architecture/GestionRespuesta/Respuestas/AgentContext/AgenteRedactorRespuesta/Prompts/03-persistencia-auditoria-agente-redactor-respuesta.md` | `Docs/GestionCorrespondencia/GestionRespuesta/AgentContext/AgenteRedactorRespuesta/Core/<SCRUM>-agente-redactor-persistencia-auditoria/` |
| 18 | Agente redactor - orquestacion y generacion de borrador | `04-orquestacion-generacion-borrador-agente-redactor-respuesta.md` | `Docs/Architecture/GestionRespuesta/Respuestas/AgentContext/AgenteRedactorRespuesta/Prompts/04-orquestacion-generacion-borrador-agente-redactor-respuesta.md` | `Docs/GestionCorrespondencia/GestionRespuesta/AgentContext/AgenteRedactorRespuesta/Core/<SCRUM>-agente-redactor-orquestacion-generacion/` |
| 19 | Agente redactor - validacion contra fuentes | `05-validacion-borrador-contra-fuentes-agente-redactor-respuesta.md` | `Docs/Architecture/GestionRespuesta/Respuestas/AgentContext/AgenteRedactorRespuesta/Prompts/05-validacion-borrador-contra-fuentes-agente-redactor-respuesta.md` | `Docs/GestionCorrespondencia/GestionRespuesta/AgentContext/AgenteRedactorRespuesta/Core/<SCRUM>-agente-redactor-validacion-fuentes/` |
| 20 | Agente redactor - API, observabilidad, E2E y documentacion | `06-api-observabilidad-pruebas-e2e-agente-redactor-respuesta.md` | `Docs/Architecture/GestionRespuesta/Respuestas/AgentContext/AgenteRedactorRespuesta/Prompts/06-api-observabilidad-pruebas-e2e-agente-redactor-respuesta.md` | `Docs/GestionCorrespondencia/GestionRespuesta/AgentContext/AgenteRedactorRespuesta/Core/<SCRUM>-agente-redactor-api-e2e-documentacion/` |

## Rutas canonicas de arquitectura

Prompts y disenos de arquitectura:

```text
Docs/Architecture/GestionRespuesta/Respuestas/AgentContext/
```

Administracion operativa de contexto historico:

```text
Docs/Architecture/GestionRespuesta/AgenteContext/ContextoHistorico/
```

Plan consolidado de implementacion:

```text
Docs/Architecture/GestionRespuesta/AgenteContext/Implementacio/
```

## Rutas canonicas de documentacion por Sprint/Jira

Contexto documental de solicitud:

```text
Docs/GestionCorrespondencia/GestionSolicitud/AgentContext/ContextoSolicitud/Core/<SCRUM>-<slug>/
```

Contexto historico de respuestas:

```text
Docs/GestionCorrespondencia/GestionRespuesta/AgentContext/ContextoHistorico/Core/<SCRUM>-<slug>/
```

Contexto relacionado del solicitante:

```text
Docs/GestionCorrespondencia/GestionRespuesta/AgentContext/ContextoSolicitante/Core/<SCRUM>-<slug>/
```

Agente redactor de respuesta:

```text
Docs/GestionCorrespondencia/GestionRespuesta/AgentContext/AgenteRedactorRespuesta/Core/<SCRUM>-<slug>/
```

## Archivos minimos por cada Sprint/Jira

Cada ticket debe crear o actualizar, como minimo:

```text
00-Contexto-Del-Ticket/01-Jira.md
00-Contexto-Del-Ticket/02-Alcance.md
00-Contexto-Del-Ticket/03-Componentes-Existentes.md
00-Contexto-Del-Ticket/04-Reglas-Criticas.md
00-Contexto-Del-Ticket/05-Criterios-De-Aceptacion.md
00-Contexto-Del-Ticket/06-Decision-De-Implementacion.md
01-Resumen.md
02-Modelo-De-Requerimientos.md
03-Cambios-Tecnicos.md
04-Funciones.md
05-Contratos-Api.md
06-Documento-Tecnico-Frontend.md
07-Pruebas.md
08-Observabilidad.md
09-Riesgos-Y-Compatibilidad.md
Diagramas/01-Casos-De-Uso.md
Diagramas/02-Secuencia.md
Diagramas/03-Estados.md
Diagramas/04-Clases.md
```

## Dependencias funcionales

```text
Contrato transversal AgentContext
  -> SolicitudDocumentalContext
  -> SolicitanteRelatedContext
  -> RespuestaHistoricalContext alineado
  -> AgenteRedactorRespuesta contratos/configuracion/persistencia
  -> Orquestacion de borrador
  -> Validacion contra fuentes
  -> API y E2E del agente
```

## Criterio de listo para iniciar el agente redactor

Antes del item 15 deben estar listos:

- `get_solicitud_document_context` con fuentes de solicitud actual.
- `get_historical_response_context` con `SourceRef` compatible.
- `get_solicitante_related_context` con `relationshipReason` y `confidence`.
- `schemaVersion` en todos los proveedores.
- `contextRequestId` en fuentes.
- `fragmentId` resoluble cuando existan fragmentos.
- pruebas E2E reales de cada proveedor.

## Riesgo si se altera el orden

Si se implementa el agente redactor antes de sus proveedores de contexto, el resultado esperado no debe ser `draft`; debe ser `partial` o `insufficient_context`, porque no existira evidencia factual primaria suficiente para sostener un borrador confiable.
