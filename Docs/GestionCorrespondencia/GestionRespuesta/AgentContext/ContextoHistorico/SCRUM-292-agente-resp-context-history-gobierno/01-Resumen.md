# SCRUM-292 - Gobierno, calidad y operacion del contexto historico

## Objetivo

Definir e implementar la capa de gobierno del contexto historico de respuestas para que el agente consuma evidencia historica con estado, calidad, frescura, confianza y advertencias operativas.

El componente no genera respuestas con IA, no modifica documentos fuente y no ejecuta acciones transaccionales. Su responsabilidad es consolidar y calificar contexto historico para consumo por tool calling.

## Alcance

- Estados deterministas: `ready`, `partial`, `empty`, `stale`, `failed`.
- Scores: `qualityScore`, `completenessScore`, `freshnessScore`, `classificationConfidence`.
- Priorizacion por evidencia estable antes de `TRAMITE_DOCUMENTO`.
- Deteccion de posible mala clasificacion sin modificar la fuente.
- Politica de retencion, versionado, reindexacion y reconstruccion.
- Observabilidad sin contenido documental sensible.
- Busqueda semantica opcional, gobernada y fuera del MVP obligatorio.

## Repos impactados

| Repo | Impacto | Observacion |
|---|---|---|
| DocuArchiCore | implementation_required | OpenSpec, documentacion y PR final de integracion. |
| DocuArchi.Api | traceability_only | Controller administrativo opcional en fase posterior. |
| MiApp.DTOs | traceability_only | Contratos si se materializa API/servicio. |
| MiApp.Services | traceability_only | Servicio de gobierno si se materializa implementacion. |
| MiApp.Repository | traceability_only | Repositorios con DapperCrudEngine y QueryOptions si aplica. |
| MiApp.Models | traceability_only | Modelos internos si aplica. |

## Ruta documental

Documentacion tecnica principal:

`Docs/GestionCorrespondencia/GestionRespuesta/AgentContext/ContextoHistorico/SCRUM-292-agente-resp-context-history-gobierno/`

Documento canonico de gobierno:

`Docs/Architecture/GestionRespuesta/Respuestas/AgentContext/ContextoHistorico/Gobierno-Calidad-Operacion-Contexto-Historico.md`

