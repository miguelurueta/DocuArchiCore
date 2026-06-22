# Modelo De Requerimientos

## Actores

- Agente o consumidor IA por tool calling.
- Usuario autenticado de GestionCorrespondencia.
- Backend DocuArchi.Api.

## Precondiciones

- Usuario autenticado con claims `defaulalias` y `usuarioid`.
- Read model de contexto historico disponible.
- Tablas `ra_context_history_context_index` y `ra_context_history_document_index` creadas.

## Reglas De Negocio

- Debe enviarse al menos un filtro: `tramiteDocumento`, `radicado`, `idTareaWf` o `idRespuestaRadicado`.
- `TRAMITE_DOCUMENTO` es clasificador, no identificador unico de caso.
- Si solo se consulta por `tramiteDocumento`, se aplican limites estrictos.
- La API solo consulta contexto preparado; no dispara backfill ni reindexacion.
- No se devuelven bytes, paths fisicos ni URLs temporales.
- El historico es precedente operativo, no prueba del caso actual.

## Criterios De Aceptacion

- Controller usa `[ApiController]`, `[Authorize]` y `AppResponses<T>`.
- Controller no contiene SQL ni accede a repositorios.
- Service valida claims delegados, request y limites.
- Repository usa `IDapperCrudEngine` y `QueryOptions`.
- Respuesta incluye `requestId`, `contextStatus`, `warnings`, `limits`, fuentes y cobertura.
