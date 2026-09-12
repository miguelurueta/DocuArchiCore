# Contrato API y frontend

`GET /api/instrumentos-archivisticos/{idInstrumento}/ciclos`

- Autorización: bearer token, por `[Authorize]` en el controller.
- Entrada: `idInstrumento:int` obligatorio en ruta. No acepta tipo, alias, área ni organigrama.
- Salida: `AppResponses<List<CicloArchivoDto>>`.

Ejemplo `200`:

```json
{
  "success": true,
  "message": "OK",
  "data": [{
    "idCiclo": 4,
    "nombreCiclo": "Archivo Gestión",
    "idInstrumento": 3,
    "idTipoInstrumento": 1,
    "tipoInstrumento": "TRD"
  }],
  "errors": [],
  "meta": { "status": "success", "requestId": "...", "total": 1 }
}
```

Estados: `200`, `400`, `401`, `404`, `500`. Una lista válida sin configuración retorna `200` con `data: []`. El frontend no debe inferir autorización ni enviar el tipo.
