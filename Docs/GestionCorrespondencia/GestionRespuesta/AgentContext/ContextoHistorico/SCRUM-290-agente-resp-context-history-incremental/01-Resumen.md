# SCRUM-290 - Incremental Historico Contexto Respuestas

## Objetivo

Implementar el nucleo incremental para mantener actualizado el contexto historico de respuestas despues del backfill inicial, sin ejecutar el proceso dentro de una request HTTP y sin crear API administrativa nueva.

## Alcance

- Modelos internos para opciones incrementales, reconciliacion, fila fuente, modos, capacidades y resultado de lote.
- Repositorio fuente para leer registros nuevos por `ID_RESPUESTA_RADICADO`.
- Repositorio fuente para leer registros por fecha solo cuando exista columna confiable aprobada.
- Ventana de reconciliacion para cubrir cambios antiguos o fuentes sin `UPDATED_AT`.
- Servicio batch reentrante con checkpoint, resolucion documental, persistencia del read model, eventos, operacion, hash y observabilidad.
- Pruebas focales para `force/reason`, modo por ID y modo por fecha.

## No Alcance

- No se crea controller HTTP.
- No se crea contrato DTO publico.
- No se registra worker/scheduler productivo.
- No se modifica `multirepo-backend-build.yml`.
- No se modifica `DapperCrudEngine`.
- No se crea campo SQL `UPDATED_AT`; solo se soporta si ya existe y se aprueba.
- No se crea UI nueva.

## Pull Requests

| Repo | PR | Estado |
|---|---|---|
| `MiApp.Models` | https://github.com/miguelurueta/MiApp.Models/pull/85 | Mergeado |
| `MiApp.Repository` | https://github.com/miguelurueta/MiApp.Repository/pull/112 | Mergeado |
| `MiApp.Services` | https://github.com/miguelurueta/MiApp.Services/pull/192 | Mergeado |
| `DocuArchiCore` | https://github.com/miguelurueta/DocuArchiCore/pull/383 | Coordinador |

## Ruta Canonica

`Docs/GestionCorrespondencia/GestionRespuesta/AgentContext/ContextoHistorico/SCRUM-290-agente-resp-context-history-incremental/`

