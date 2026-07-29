# Criterios De Aceptacion

- Existe endpoint `GET /api/radicacion/consulta-previa/{radicado}/detalle`.
- Usa `[ApiController]`, `[Authorize]`, claims `defaulalias` y `usuarioid`.
- Retorna `AppResponses<ConsultaPreviaRadicadoDetalleDto>`.
- Radicado inexistente retorna `404` con `CONSULTA_PREVIA_DETALLE_NOT_FOUND`.
- Request invalido retorna `400` catalogado.
- Sin token retorna `401`.
- E2E real pasa y deja evidencia JSON.

