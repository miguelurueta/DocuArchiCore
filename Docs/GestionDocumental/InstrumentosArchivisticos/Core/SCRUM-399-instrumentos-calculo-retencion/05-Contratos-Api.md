# Contrato API

`GET /api/instrumentos-archivisticos/{idInstrumento:int}/retencion?idSerie={int}&idSubSerie={int?}&fechaBase={yyyy-MM-dd}`

Requiere JWT por `[Authorize]`. `alias`, `usuarioId` y `requestId` se resuelven en backend. No exige `GA_MANAGER_GESTION`.

Respuesta: `AppResponses<InstrumentoArchivisticoRetencionDto>` con identificadores, tipo, fecha base, fechas de retención y warnings. Salidas implementadas: 200, 400, 401, 403 para contexto inválido entregado al servicio, 404, 422 y 500. El mapeo global de la `SecurityException` previa al servicio no fue verificado y no se le asigna un HTTP inventado.
