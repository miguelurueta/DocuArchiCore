# SCRUM-29 - Guia de Integracion Frontend

## Endpoint

- Metodo: `GET`
- URL: `/api/tramite/tramites/solicitaFechaLimiteRespuesta`
- Query params:
- `idTipoTramite` (int, requerido)
- `fechaBase` (`yyyy-MM-dd`, opcional desde SCRUM-340). Usar solo cuando se recalcula la fecha limite por cambio de tipo de tramite sobre un radicado existente.

Ejemplos:

```http
GET /api/tramite/tramites/solicitaFechaLimiteRespuesta?idTipoTramite=200
GET /api/tramite/tramites/solicitaFechaLimiteRespuesta?idTipoTramite=200&fechaBase=2026-07-16
```

## Contrato de respuesta

```json
{
  "success": true,
  "message": "OK",
  "errors": [],
  "data": {
    "IdTipoTramite": 200,
    "IdPlantilla": 100,
    "DiasVencimiento": 5,
    "FechaLimiteRespuesta": "2026-03-05"
  }
}
```

## DTO

`FechaLimiteRespuestaDto`

- `IdTipoTramite`: identificador del tramite solicitado.
- `IdPlantilla`: plantilla default usada para la consulta.
- `DiasVencimiento`: numero de dias habiles base.
- `FechaLimiteRespuesta`: fecha limite calculada en formato `yyyy-MM-dd`.

SCRUM-340 conserva el mismo DTO de respuesta. `fechaBase` no se retorna en `data`; solo modifica la fecha inicial del calculo cuando se envia.

## Manejo de estados esperados

- `success=true` + `message="OK"`: hay fecha calculada.
- `success=true` + `message="Sin resultados"` + `data=null`: no hay configuracion para calcular.
- `success=false`: error controlado con arreglo `errors`.

## Regla SCRUM-340

- Sin `fechaBase`, backend calcula desde la fecha actual del proveedor del servicio.
- Con `fechaBase`, backend calcula desde esa fecha y empieza a contar desde el dia calendario siguiente.
- Frontend no debe calcular feriados ni fines de semana; solo envia `fechaBase` cuando el usuario cambia el tipo de tramite sobre un radicado existente.
