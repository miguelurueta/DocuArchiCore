# Criterios De Aceptacion

- Existe endpoint `POST api/GestionCorrespondencia/respuestas/contexto-historico`.
- Retorna `AppResponses<RespuestaHistoricalContextResponseDto>`.
- Usa `[ApiController]` y `[Authorize]`.
- Valida `defaulalias` y `usuarioid`.
- Service valida alias, usuario, request, filtros y limites.
- `TRAMITE_DOCUMENTO` se trata como clasificador, no identificador unico.
- Respuesta incluye `contextStatus`, `clasificacion`, `fuentes`, `respuestas`, `documentos`, `datosFaltantes`, `warnings`, `limits` y `sourceCoverage`.
- `IncluirResumen=false` omite resumenes.
- `IncluirFragmentos=false` omite fragmentos.
- `IncluirUrlsTemporales=false` no devuelve URLs temporales.
- Repository usa `IDapperCrudEngine`, `DapperCrudEngine` y `QueryOptions`.
- Consultas parametrizadas.
- Errores funcionales incluyen `requestId`, `Code`, `UserMessage` y `meta.Status`.
- Pruebas focales, build, validacion OpenSpec y E2E documentados.

