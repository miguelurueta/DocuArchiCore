# SCRUM-293 - API operativa de indexacion del contexto historico

## Objetivo

Implementar una superficie HTTP administrativa interna para operar la construccion del contexto historico de respuestas sin mezclarla con la API de consulta para agentes.

## Alcance

- Backfill administrativo con rango, checkpoint, `dryRun`, `force` y `reason`.
- Reindexacion puntual por `idRespuestaRadicado`.
- Reconciliacion acotada por ventana temporal o rango de IDs.
- Estado operativo sanitizado de indexacion.
- Reintento acotado de registros fallidos.
- Auditoria mediante `operationId`, `requestId`, usuario, alias, eventos y operaciones.

## Repos impactados

| Repo | Impacto | Cambio |
|---|---|---|
| DocuArchi.Api | implementation_required | Controller administrativo y registro DI modular. |
| MiApp.DTOs | implementation_required | DTOs request/response de indexacion administrativa. |
| MiApp.Services | implementation_required | Fachada `IRespuestaHistoricalContextIndexacionAdminService`. |
| MiApp.Repository | implementation_required | Consultas acotadas para operaciones, checkpoints y fallidos. |
| MiApp.Models | no_code_change | Se reutilizan modelos operativos existentes. |
| DocuArchiCore | implementation_required | OpenSpec, docs y pruebas focales. |

## Ruta documental

`Docs/GestionCorrespondencia/GestionRespuesta/AgentContext/ContextoHistorico/SCRUM-293-agente-resp-context-history-api-index/`

Documento canonico:

`Docs/Architecture/GestionRespuesta/Respuestas/AgentContext/ContextoHistorico/API-Operativa-Indexacion-Contexto-Historico.md`

## Riesgos residuales

- La recuperabilidad fina de errores depende de codigos persistidos en `ra_context_history_context_events`.
- El estado operativo usa consultas acotadas recientes; no reemplaza un tablero historico completo.
- La API requiere que la infraestructura de autenticacion emita rol o permiso tecnico compatible.
