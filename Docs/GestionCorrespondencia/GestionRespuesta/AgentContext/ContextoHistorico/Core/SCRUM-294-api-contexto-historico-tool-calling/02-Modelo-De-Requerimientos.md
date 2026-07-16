# Modelo De Requerimientos

## Actores

- Agente de IA generativa mediante tool calling.
- Backend autorizado de Gestion Correspondencia.
- Revisor tecnico del contexto historico.

## Precondiciones

- Usuario autenticado con `defaulalias` y `usuarioid`.
- Read models preparados en `ra_context_history_context_index` y `ra_context_history_document_index`.

## Reglas

- La API es solo consulta.
- No lee documentos fisicos.
- No ejecuta OCR, extraccion online, backfill, reindexacion, reconciliacion ni retry.
- `TRAMITE_DOCUMENTO` clasifica tipo de tramite y no identifica un caso unico.
- La respuesta debe ser estable y trazable para citas por agente.

## Criterios De Aceptacion

- Retorna `AppResponses<RespuestaHistoricalContextResponseDto>`.
- Incluye `requestId`, `contextStatus`, `fuentes`, `sourceCoverage`, `warnings` y limites.
- Omite resumenes y fragmentos cuando los flags lo indiquen.
- No devuelve URLs temporales por defecto.
- Repository usa `DapperCrudEngine` y `QueryOptions`.
