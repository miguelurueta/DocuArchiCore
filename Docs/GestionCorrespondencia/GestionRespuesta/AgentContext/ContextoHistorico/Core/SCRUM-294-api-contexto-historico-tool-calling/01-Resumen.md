# SCRUM-294 - API contexto historico tool calling

## Objetivo

Endurecer la API existente `POST api/GestionCorrespondencia/respuestas/contexto-historico` para consumo por tool calling, manteniendo compatibilidad con los componentes ya implementados.

## Alcance

- Reutilizar controller, service, DTOs, repository y DI existentes.
- Agregar trazabilidad top-level `fuentes[]`.
- Respetar flags `IncluirResumen`, `IncluirFragmentos` e `IncluirUrlsTemporales`.
- Evitar exponer `failed` como estado publico de contexto exitoso; se mapea a `partial`.
- Parametrizar el filtro `IN` del repository con `QueryOptions.MultiValueFilters`.
- Documentar contrato y restricciones de seguridad.

## Repos impactados

| Repo | Impacto |
|---|---|
| DocuArchi.Api | Reutiliza controller existente, sin cambios funcionales directos. |
| MiApp.DTOs | Extiende response con `Fuentes` y coverage adicional. |
| MiApp.Services | Endurece validaciones, warnings, limits, coverage y mapping. |
| MiApp.Repository | Corrige `IN` a filtro parametrizado. |
| DocuArchiCore | OpenSpec, pruebas y documentacion. |

## Documento Canonico

`Docs/Architecture/GestionRespuesta/Respuestas/AgentContext/ContextoHistorico/API-Contexto-Historico-ToolCalling.md`

## Evolución compatible SCRUM-430

La API existente incorpora una extensión opcional y diagnóstico seguro. El [contrato vigente](05-Contratos-Api.md) enlaza la [implementación SCRUM-430](../../../Core/SCRUM-430-agentcontext-contrato-transversal/README.md), donde se conservan sus cambios, migración, commits y evidencias. El contexto y los resultados originales de SCRUM-294 permanecen como antecedentes.

## Contexto Del Ticket

El contexto del ticket quedo separado por tema en:

`00-Contexto-Del-Ticket/`

- `01-Jira.md`
- `02-Alcance.md`
- `03-Componentes-Existentes.md`
- `04-Reglas-Criticas.md`
- `05-Criterios-De-Aceptacion.md`
- `06-Decision-De-Implementacion.md`
