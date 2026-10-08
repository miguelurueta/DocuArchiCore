# Documento técnico frontend

## Objetivo

Consumir el listado de series de un instrumento sin administrar autorización por área.

## Seguridad

Enviar únicamente JWT. El frontend no envía `areaId`, usuario, empresa, organigrama ni alias de base.

## Tabla de flujo

| Evento | Request | Response | Estado UI |
|---|---|---|---|
| Seleccionar instrumento | GET `/{id}/series` | 200 con lista | Opciones disponibles |
| Sin coincidencias | mismo GET | 200 `data:[]` | Vacío informativo |
| ID inválido | mismo GET | 400 | Error de selección |
| Sin sesión | mismo GET | 401 | Reautenticar |
| Sin alcance | mismo GET | 403 | Acceso denegado |
| Invisible | mismo GET | 404 | No disponible |

## Request

`GET /api/instrumentos-archivisticos/{idInstrumento}/series` con Bearer; sin body ni query de área.

## Response

`AppResponses<InstrumentoArchivisticoSerieDto[]>`; usar `idSerie`, `codigoSerie`, `nombreSerie`, `idInstrumento`, `idArea` y `seleccionable`.

## Estados UI

Cargando, con datos, vacío, no autorizado/no encontrado y error recuperable. Deshabilitar elementos con `seleccionable=false`.

## Manejo de errores

Interpretar HTTP y `errors[].code`; no mostrar detalles técnicos ni inferir existencia tras 404.

## Valores que frontend debe conservar

`idInstrumento` seleccionado e `idSerie` elegido. `idArea` es informativo, no autoridad.

## Checklist

- [ ] No enviar `areaId`.
- [ ] Conservar Bearer.
- [ ] Soportar lista vacía.
- [ ] Respetar `seleccionable`.
- [ ] Manejar 400/401/403/404/500.
# Actualización SCRUM-412

La serie seleccionada habilita la consulta separada GET /api/instrumentos-archivisticos/{idInstrumento}/series/{idSerie}/subseries. La colección de subseries no forma parte de create-model ni edit-model.
