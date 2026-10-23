# Inventario Jira de prompts del agente redactor

Auditoria de lectura: 2026-10-22. Proyecto SCRUM (DocuAchiCore). Fuente: guia de 20 pasos y consulta Jira actual. No se modificaron tickets en esta auditoria.

## Resultado

Actualizacion posterior a la auditoria: las seis fases OCR/almacenamiento se publicaron y verificaron en el sprint INTEGRACION-OCR-ALMACENAMIENTO (1887), asignadas a Miguel Angel Urueta Miranda, estado Por hacer. La ausencia indicada mas abajo corresponde a la fotografia anterior y queda resuelta por esta publicacion. Cobertura documental: 20 pasos principales + 6 fases OCR = 26 tareas.

| Fase OCR | Ticket | Entrega |
|---|---|---|
| 01 | [SCRUM-450](https://contasoftcompany.atlassian.net/browse/SCRUM-450) | Politica, identidad y persistencia |
| 02 | [SCRUM-451](https://contasoftcompany.atlassian.net/browse/SCRUM-451) | Intencion durable y confirmacion fisica |
| 03 | [SCRUM-452](https://contasoftcompany.atlassian.net/browse/SCRUM-452) | Worker y extraccion compartida |
| 04 | [SCRUM-453](https://contasoftcompany.atlassian.net/browse/SCRUM-453) | Politicas y consulta autorizada |
| 05 | [SCRUM-454](https://contasoftcompany.atlassian.net/browse/SCRUM-454) | Integracion con contexto de solicitud |
| 06 | [SCRUM-455](https://contasoftcompany.atlassian.net/browse/SCRUM-455) | E2E, documentacion y despliegue |

Cada ticket OCR incluye el prompt completo, anexo normativo 00-contrato-comun.md, rutas, hashes, resumen, etiquetas y dependencias descritas. Se verificaron mediante GET descripcion, titulo, proyecto, tipo, responsable, etiquetas y sprint tras crear. Evidencia local: `.tmp/jira-ocr-almacenamiento-create/manifest.json` y archivos `SCRUM-450-verified.json` a `SCRUM-455-verified.json`. No se crearon enlaces formales Blocks ni se certifica implementacion runtime.

20/20 pasos tienen ticket. Todos estan Por hacer y asignados a Miguel Angel Urueta Miranda. El contenido textual normalizado de cada descripcion coincide con el prompt local: se omiten diferencias de formato Markdown/ADF, preambulos de publicacion y puntuacion. No es comparacion binaria ni certificacion de implementacion.

| Paso | Ticket | Prompt local | Sprint ID | Contenido |
|---|---|---|---|---|
| 1 | [SCRUM-430](https://contasoftcompany.atlassian.net/browse/SCRUM-430) | `Docs/Architecture/GestionRespuesta/Respuestas/AgentContext/Integracion-AgentContext-Respuestas-IA.md` | 1884 | Coincide |
| 2 | [SCRUM-431](https://contasoftcompany.atlassian.net/browse/SCRUM-431) | `Docs/Architecture/GestionRespuesta/Respuestas/AgentContext/ContextoSolicitud/Prompts/01-diseno-base-contratos-contexto-solicitud.md` | 1884 | Coincide |
| 3 | [SCRUM-432](https://contasoftcompany.atlassian.net/browse/SCRUM-432) | `Docs/Architecture/GestionRespuesta/Respuestas/AgentContext/ContextoSolicitud/Prompts/02-persistencia-tablas-contexto-solicitud.md` | 1884 | Coincide |
| 4 | [SCRUM-433](https://contasoftcompany.atlassian.net/browse/SCRUM-433) | `Docs/Architecture/GestionRespuesta/Respuestas/AgentContext/ContextoSolicitud/Prompts/03-indexacion-contexto-documental-solicitud.md` | 1884 | Coincide |
| 5 | [SCRUM-434](https://contasoftcompany.atlassian.net/browse/SCRUM-434) | `Docs/Architecture/GestionRespuesta/Respuestas/AgentContext/ContextoSolicitud/Prompts/04-extraccion-documental-contexto-solicitud.md` | 1884 | Coincide |
| 6 | [SCRUM-435](https://contasoftcompany.atlassian.net/browse/SCRUM-435) | `Docs/Architecture/GestionRespuesta/Respuestas/AgentContext/ContextoSolicitud/Prompts/05-api-contexto-solicitud-tool-calling.md` | 1884 | Coincide |
| 7 | [SCRUM-436](https://contasoftcompany.atlassian.net/browse/SCRUM-436) | `Docs/Architecture/GestionRespuesta/Respuestas/AgentContext/ContextoSolicitud/Prompts/06-observabilidad-pruebas-e2e-contexto-solicitud.md` | 1884 | Coincide |
| 8 | [SCRUM-437](https://contasoftcompany.atlassian.net/browse/SCRUM-437) | `Docs/Architecture/GestionRespuesta/Respuestas/AgentContext/ContextoSolicitante/Prompts/01-diseno-base-contratos-contexto-solicitante.md` | 1885 | Coincide |
| 9 | [SCRUM-438](https://contasoftcompany.atlassian.net/browse/SCRUM-438) | `Docs/Architecture/GestionRespuesta/Respuestas/AgentContext/ContextoSolicitante/Prompts/02-persistencia-sql-contexto-solicitante.md` | 1885 | Coincide |
| 10 | [SCRUM-439](https://contasoftcompany.atlassian.net/browse/SCRUM-439) | `Docs/Architecture/GestionRespuesta/Respuestas/AgentContext/ContextoSolicitante/Prompts/03-indexacion-antecedentes-contexto-solicitante.md` | 1885 | Coincide |
| 11 | [SCRUM-440](https://contasoftcompany.atlassian.net/browse/SCRUM-440) | `Docs/Architecture/GestionRespuesta/Respuestas/AgentContext/ContextoSolicitante/Prompts/04-api-tool-calling-contexto-solicitante.md` | 1885 | Coincide |
| 12 | [SCRUM-441](https://contasoftcompany.atlassian.net/browse/SCRUM-441) | `Docs/Architecture/GestionRespuesta/Respuestas/AgentContext/ContextoSolicitante/Prompts/05-seguridad-observabilidad-pruebas-contexto-solicitante.md` | 1885 | Coincide |
| 13 | [SCRUM-442](https://contasoftcompany.atlassian.net/browse/SCRUM-442) | `Docs/Architecture/GestionRespuesta/Respuestas/AgentContext/ContextoHistorico/Prompts/06-api-contexto-historico-tool-calling.md` | 1886 | Coincide |
| 14 | [SCRUM-443](https://contasoftcompany.atlassian.net/browse/SCRUM-443) | `Docs/Architecture/GestionRespuesta/Respuestas/AgentContext/ContextoHistorico/Prompts/12-operacion-extraccion-e2e-full-pipeline-contexto-historico.md` | 1886 | Coincide |
| 15 | [SCRUM-444](https://contasoftcompany.atlassian.net/browse/SCRUM-444) | `Docs/Architecture/GestionRespuesta/Respuestas/AgentContext/AgenteRedactorRespuesta/Prompts/01-diseno-base-contratos-agente-redactor-respuesta.md` | 1886 | Coincide |
| 16 | [SCRUM-445](https://contasoftcompany.atlassian.net/browse/SCRUM-445) | `Docs/Architecture/GestionRespuesta/Respuestas/AgentContext/AgenteRedactorRespuesta/Prompts/02-configuracion-tools-agente-redactor-respuesta.md` | 1886 | Coincide |
| 17 | [SCRUM-446](https://contasoftcompany.atlassian.net/browse/SCRUM-446) | `Docs/Architecture/GestionRespuesta/Respuestas/AgentContext/AgenteRedactorRespuesta/Prompts/03-persistencia-auditoria-agente-redactor-respuesta.md` | 1886 | Coincide |
| 18 | [SCRUM-447](https://contasoftcompany.atlassian.net/browse/SCRUM-447) | `Docs/Architecture/GestionRespuesta/Respuestas/AgentContext/AgenteRedactorRespuesta/Prompts/04-orquestacion-generacion-borrador-agente-redactor-respuesta.md` | 1886 | Coincide |
| 19 | [SCRUM-448](https://contasoftcompany.atlassian.net/browse/SCRUM-448) | `Docs/Architecture/GestionRespuesta/Respuestas/AgentContext/AgenteRedactorRespuesta/Prompts/05-validacion-borrador-contra-fuentes-agente-redactor-respuesta.md` | 1886 | Coincide |
| 20 | [SCRUM-449](https://contasoftcompany.atlassian.net/browse/SCRUM-449) | `Docs/Architecture/GestionRespuesta/Respuestas/AgentContext/AgenteRedactorRespuesta/Prompts/06-api-observabilidad-pruebas-e2e-agente-redactor-respuesta.md` | 1886 | Coincide |

## Distribucion y dependencias

- Sprint 1884: AGENTE-REDACTOR-RESPUESTA, pasos 1–7 (contrato transversal y contexto de solicitud).
- Sprint 1885: AGENTE-CONTEXTO-SOLICITANTE, pasos 8–12.
- Sprint 1886: AGENTE-REDACTOR-RESPUESTA, pasos 13–20 (historico y agente). Los dos nombres iguales no representan tareas duplicadas.

El inventario principal no incorpora como filas las seis fases de OCR/almacenamiento referenciadas en la cabecera de la guia. Se buscaron nombres de archivo y encabezados en las descripciones de las 441 tareas accesibles del proyecto, y se inspeccionaron los titulos relacionados. Una referencia a un archivo no equivale a tarea de implementacion.

| Fase OCR/almacenamiento | Coincidencias encontradas |
|---|---|
| `01-politica-identidad-persistencia.md` | Sin coincidencia de archivo/encabezado |
| `02-almacenamiento-intencion-durable.md` | Sin coincidencia de archivo/encabezado |
| `03-worker-extraccion-compartida.md` | Sin coincidencia de archivo/encabezado |
| `04-api-politicas-consulta-autorizada.md` | Sin coincidencia de archivo/encabezado |
| `05-adaptador-contexto-solicitud.md` | SCRUM-433 (referencia) |
| `06-e2e-documentacion-despliegue.md` | Sin coincidencia de archivo/encabezado |

No se identificaron seis tareas propias que cubran este paquete actualizado. Los tickets antiguos de OCR/almacenamiento no acreditan automaticamente su alcance nuevo. SCRUM-301 (SERVICIO-OCR-RESUSABLE, Por hacer) requiere contraste de alcance antes de reutilizarse; no se da por equivalente a estas seis fases.

Los 20 tickets consultados tienen cero enlaces formales de dependencia en issuelinks. Las dependencias descritas en texto no crean automaticamente enlaces Blocks/Is blocked by. Queda pendiente formalizar esos enlaces si se quiere que Jira controle el orden y los bloqueos.

## Evidencia y limites

- Respuesta Jira completa y comparacion por paso: `.tmp/jira-agente-historico-sync/issues.json` y `audit-20.json`.
- Barrido del proyecto y dependencias: `.tmp/jira-agente-historico-sync/all-project-issues.json` y `audit-dependencies.json`.
- Se comprobaron estado, asignacion, sprint y contenido; no transiciones, ejecucion backend, SQL, despliegue ni CI.
- Documentos de apoyo (SQL/disenos/guia) siguen en el repositorio y estan referenciados desde tickets; este inventario no afirma que todos esten adjuntos en Jira.
- Administracion historica FE-01–FE-09 y futura pantalla React del agente quedan fuera de la lista principal de 20 pasos.
