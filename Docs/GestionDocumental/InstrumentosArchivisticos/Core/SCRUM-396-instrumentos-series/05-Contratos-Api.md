# Contrato API

Cobertura explícita: Request, Response, Codigos HTTP, Codigos Funcionales, Compatibilidad y Sanitizacion.

## Autenticación y claim

Requiere Bearer por `[Authorize]`. El claim de permiso `GA_MANAGER_GESTION` determina manager; `uid` identifica al restringido. Ninguno se recibe en el request.

```http
GET /api/instrumentos-archivisticos/{idInstrumento}/series
Authorization: Bearer <token>
```

`idInstrumento` es `int` positivo. No existe query `areaId` ni DTO de entrada.

```json
{
  "success": true,
  "message": "OK",
  "data": [
    {
      "idSerie": 45,
      "codigoSerie": "12",
      "nombreSerie": "Contratos",
      "idInstrumento": 123,
      "idArea": 10,
      "seleccionable": true
    }
  ],
  "errors": [],
  "meta": { "status": "success", "requestId": "..." }
}
```

| Estado | Condición implementada |
|---|---|
| 200 | Consulta autorizada; `data` puede ser `[]` |
| 400 | `idInstrumento <= 0` |
| 401 | Token ausente/inválido |
| 403 | Usuario restringido sin áreas autorizadas en el organigrama activo |
| 404 | Instrumento inexistente o no visible; evita enumeración |
| 500 | Error inesperado convertido a contrato sanitizado |

## Response y códigos HTTP

La response siempre usa `AppResponses<T>` cuando la acción es alcanzada. Los códigos HTTP son los de la tabla anterior.

## Códigos funcionales

Incluyen `INSTRUMENTO_ID_INVALID`, `INSTRUMENTO_SCOPE_UNRESOLVED`, `INSTRUMENTO_NOT_FOUND` e `INSTRUMENTO_SERIES_LIST_FAILED`.

## Compatibilidad y sanitización

Es un endpoint aditivo; no cambia listado/detalle existentes. La factory elimina SQL, secretos, rutas y stack traces.
