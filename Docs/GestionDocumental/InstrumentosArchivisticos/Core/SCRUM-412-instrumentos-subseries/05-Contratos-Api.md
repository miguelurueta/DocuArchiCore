# Contratos API

Solicitud principal: `GET /api/instrumentos-archivisticos/{idInstrumento:int}/series/{idSerie:int}/subseries`.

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
      "meta": {
        "Total": 1,
        "Page": 0,
        "PageSize": 0,
        "Status": "success",
        "RequestId": "...",
        "ResponseVersion": null,
        "RetryAfterMs": null,
        "Metadata": null
      }
    }

La capitalización anterior corresponde a la salida HTTP real: la envoltura y los DTOs usan camelCase, mientras que las propiedades internas de `AppMeta` y `AppError` se serializan actualmente en PascalCase. La evidencia completa 200/400/404/401 está en [Evidencias/E2E-Real-Subseries-2026-10-07.json](Evidencias/E2E-Real-Subseries-2026-10-07.json).

## Codigos HTTP y codigos funcionales

`400`: `INSTRUMENTO_ID_INVALID` o `INSTRUMENTO_SERIE_ID_INVALID`. `401`: middleware. `403`: `INSTRUMENTO_SCOPE_UNRESOLVED`. `404`: `INSTRUMENTO_NOT_FOUND` o `INSTRUMENTO_SERIE_NOT_FOUND`. `500`: `INSTRUMENTO_SUBSERIES_LIST_FAILED`.

## Contrato de unidad de conservación

Fuentes autenticadas, sin parámetros adicionales:

- `GET /api/gestion-expedientes/create-model` → `data.unidadesConservacion`.
- `GET /api/gestion-expedientes/{idExpediente:int}/edit-model` → opciones en `data.unidadesConservacion` y selección en `data.expediente.idUnidadConservacion`.
- `GET /api/archivo/unidades-conservacion` → lista en `data`.

Cada opción tiene esta estructura:

```json
{
  "idTipoUnidadConservacion": 7,
  "nombre": "Caja",
  "descripcion": "Descripción opcional",
  "activoParaExpediente": true
}
```

La nomenclatura es inconsistente pero el comportamiento es verificable: `CrearExpedienteRequestDto.idUnidadConservacion` y `EditarExpedienteRequestDto.idUnidadConservacion` se validan contra `tipo_unidad_conservacion.ID_TIPO_UNIDAD`; el valor se persiste/lee en `expediente_archivo.TIPO_UNIDAD_ID_TIPO`. En este contexto el frontend debe enviar el `idTipoUnidadConservacion` seleccionado bajo la propiedad de payload `idUnidadConservacion`. No debe sustituirlo por `unidad_conservacion.ID_UNIDAD_CONSERVACION`, que identifica otra entidad física usada por otros módulos.

## Compatibilidad y sanitizacion

Es aditivo y no cambia rutas existentes. Errores no exponen SQL, rutas, stack trace, credenciales ni ex.Message.
