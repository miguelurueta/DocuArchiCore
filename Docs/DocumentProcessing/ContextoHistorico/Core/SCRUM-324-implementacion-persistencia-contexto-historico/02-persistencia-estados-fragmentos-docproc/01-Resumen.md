# SCRUM-324 - Persistencia estados y fragmentos Document Processing

## Objetivo

Implementar la capa interna que persiste resultados normalizados de Document Processing en Contexto Historico, conservando trazabilidad hacia `ra_docproc_job` y evitando indexar fragmentos corruptos o estados no listos.

## Alcance

- Servicio interno `IRespuestaHistoricalDocumentProcessingPersistenceService`.
- Guard de calidad textual `RespuestaHistoricalDocumentFragmentQualityGuard`.
- Mapeo `warning` y `low_quality` hacia `low_quality`.
- Persistencia idempotente por `fragment_hash`.
- Eventos operativos sanitizados en la tabla equivalente existente `ra_context_history_context_events`.

## Repos Impactados

| Repo | Impacto |
|---|---|
| MiApp.Models | Constante historica `low_quality`. |
| MiApp.Repository | Consulta de existencia por `fragment_hash`. |
| MiApp.Services | Servicio interno de persistencia, guard y mapper. |
| DocuArchi.Api | Registro DI modular. |
| DocuArchiCore | OpenSpec, documentacion y pruebas. |

## API Publica

No aplica API publica nueva. El consumo entra por servicios internos de Contexto Historico y por el resultado normalizado de Document Processing.

## Riesgo Principal

La actualizacion de `ra_context_history_context_index` queda conservadora: el servicio retorna `ContextSummaryUpdated=false` hasta que se conecte la politica agregada completa de lote/contexto.
