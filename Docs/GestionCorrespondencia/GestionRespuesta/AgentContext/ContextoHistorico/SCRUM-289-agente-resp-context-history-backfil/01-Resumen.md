# SCRUM-289 - Backfill Historico Contexto Respuestas

## Objetivo

Implementar el proceso base de backfill historico para poblar el read model de contexto historico de respuestas sin ejecutarlo dentro de una request HTTP y sin exponer API administrativa nueva.

## Alcance

- Modelos internos de opciones, fila fuente, candidato documental y resultado de lote.
- Repositorio fuente para leer respuestas efectivas desde `ra_respuesta_radicado`.
- Resolucion documental del documento principal con gabinete `IMP03GESTIONTMP`.
- Resolucion de anexos reutilizando el repositorio existente de adjuntos de respuesta.
- Servicio batch reentrante con checkpoint, eventos, operacion, conteos y logs por lote.
- Pruebas focales para identidad estable, validacion `force/reason` y `dryRun`.

## No Alcance

- No se crea controller HTTP.
- No se crea contrato DTO publico.
- No se modifica `multirepo-backend-build.yml`.
- No se modifica `DapperCrudEngine`.
- No se ejecuta OCR ni extraccion pesada de texto.
- No se crea UI nueva.

## Pull Requests

| Repo | PR | Estado |
|---|---|---|
| `MiApp.Models` | https://github.com/miguelurueta/MiApp.Models/pull/84 | Mergeado |
| `MiApp.Repository` | https://github.com/miguelurueta/MiApp.Repository/pull/111 | Mergeado |
| `MiApp.Services` | https://github.com/miguelurueta/MiApp.Services/pull/191 | Mergeado |
| `DocuArchiCore` | https://github.com/miguelurueta/DocuArchiCore/pull/382 | Coordinador |

## Ruta Canonica

`Docs/GestionCorrespondencia/GestionRespuesta/AgentContext/ContextoHistorico/SCRUM-289-agente-resp-context-history-backfil/`

