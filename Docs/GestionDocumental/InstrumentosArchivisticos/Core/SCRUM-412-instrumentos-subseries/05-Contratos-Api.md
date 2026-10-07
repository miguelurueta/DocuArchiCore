# Contrato API

Solicitud: GET /api/instrumentos-archivisticos/{idInstrumento:int}/series/{idSerie:int}/subseries

## Autenticación y claims

Requiere autenticación JWT. Los claims defaulalias y usuarioId se resuelven en backend. El request no acepta alias, empresa, usuario ni área desde el cliente.

## Response 200

    {
      "success": true,
      "message": "OK",
      "data": [{
        "idSubSerie": 31,
        "codigoSubSerie": "A-3",
        "nombreSubSerie": "Contratos",
        "idSerie": 20,
        "idInstrumento": 10,
        "seleccionable": true
      }],
      "errors": [],
      "meta": { "status": "success", "requestId": "...", "total": 1 }
    }

## Codigos HTTP y codigos funcionales

400: INSTRUMENTO_ID_INVALID o INSTRUMENTO_SERIE_ID_INVALID. 401: middleware. 403: INSTRUMENTO_SCOPE_UNRESOLVED. 404: INSTRUMENTO_NOT_FOUND o INSTRUMENTO_SERIE_NOT_FOUND. 500: INSTRUMENTO_SUBSERIES_LIST_FAILED.

## Compatibilidad y sanitizacion

Es aditivo y no cambia rutas existentes. Errores no exponen SQL, rutas, stack trace, credenciales ni ex.Message.
