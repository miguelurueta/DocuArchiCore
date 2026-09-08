# Contratos API

## Endpoint

```http
GET /api/tramite/tramites/solicitaFechaLimiteRespuesta?idTipoTramite=1
GET /api/tramite/tramites/solicitaFechaLimiteRespuesta?idTipoTramite=1&fechaBase=2026-07-16
```

## Query Params

| Campo | Tipo | Requerido | Regla |
|---|---|---|---|
| `idTipoTramite` | int | Si | Debe ser mayor que cero. |
| `fechaBase` | date `yyyy-MM-dd` | No | Fecha base para radicado existente. |

## Response Success

```json
{
  "success": true,
  "message": "OK",
  "errors": [],
  "data": {
    "IdTipoTramite": 1,
    "IdPlantilla": 100,
    "DiasVencimiento": 1,
    "FechaLimiteRespuesta": "2026-07-17"
  }
}
```

## Response Sin Configuracion

```json
{
  "success": true,
  "message": "Sin resultados",
  "errors": [],
  "data": null
}
```

## Response Error Validacion

```json
{
  "success": false,
  "message": "IdTipoTramite requerido",
  "errors": [
    {
      "Field": "idTipoTramite",
      "Message": "IdTipoTramite requerido",
      "Type": "Validation"
    }
  ],
  "data": null
}
```

## Compatibilidad

El DTO de salida no cambia. `fechaBase` solo existe como query param.

