# Contrato API y frontend

> Procedencia SCRUM-424 — Fuente: `SCRUM-397-instrumentos-ciclos-archivo/03-Contrato-Api-Frontend.md`; prompt `PROMPT-04`; API ciclos; actualización 2026-10-16.

## Contrato vigente desde SCRUM-424

`GET /api/instrumentos-archivisticos/{idInstrumento}/ciclos` deriva el resultado del tipo real del instrumento: TRD devuelve ciclos TRD y TVD devuelve ciclos TVD. No inferir ciclos por nombre o ID. Al cambiar instrumento, limpiar ciclo, serie y subserie y volver a consultar; instrumento inexistente o no visible responde `404` con `RequestId`.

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
