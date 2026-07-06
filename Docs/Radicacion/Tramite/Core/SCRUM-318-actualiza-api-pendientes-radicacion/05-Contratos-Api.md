# Contratos API

## GET listado compatible

- Metodo: `GET`
- Ruta: `/api/tramite/tramites/apListaRadicadosPendientes`
- Controller: `TramiteController`
- Autenticacion: Bearer JWT.
- Claims requeridos: `usuarioid`, `defaulalias`.
- Body: no aplica.
- Response: `AppResponses<DynamicUiTableDto>`.

## POST listado AppTable

- Metodo: `POST`
- Ruta: `/api/tramite/tramites/apListaRadicadosPendientes`
- Controller: `TramiteController`
- Autenticacion: Bearer JWT.
- Claims requeridos: `usuarioid`, `defaulalias`.
- Body: `DynamicUiTableQueryRequestDto`.

Ejemplo request:

```json
{
  "tableId": "lista-radicados-pendientes",
  "page": 1,
  "pageSize": 5,
  "search": "",
  "sortField": "id_estado_radicado",
  "sortDir": "desc",
  "includeConfig": true,
  "useColumnConfigFromDb": false
}
```

## Campos De Fila

| Campo | Tipo | Visible | Uso |
|---|---|---:|---|
| `id_estado_radicado` | number | No | Identificador funcional del pendiente |
| `id_tarea_workflow` | number | No | Identificador de tarea workflow |
| `consecutivo_radicado` | string | Si | Numero de radicado |
| `remitente` | string | Si | Remitente |
| `tramite` | string | Si | Descripcion del tramite |
| `fecha_registro` | string/date | Si | Fecha de registro |

## Accion De Fila

ActionId: `asignacion-tarea`

Payload:

```json
{
  "id_estado_radicado": "id_estado_radicado",
  "id_tarea_workflow": "id_tarea_workflow",
  "consecutivo_radicado": "consecutivo_radicado"
}
```

## Response Success

```json
{
  "success": true,
  "message": "OK",
  "data": {
    "TableId": "lista-radicados-pendientes",
    "Columns": [],
    "Rows": [],
    "Pagination": {
      "Page": 1,
      "PageSize": 5,
      "Total": 58
    },
    "Sorting": {
      "SortField": "id_estado_radicado",
      "SortDir": "desc"
    },
    "CellActions": []
  },
  "errors": []
}
```

## Response Sin Resultados POST

POST con busqueda sin coincidencias retorna success funcional:

```json
{
  "success": true,
  "message": "OK",
  "data": {
    "Rows": [],
    "Pagination": {
      "Page": 1,
      "PageSize": 5,
      "Total": 0
    }
  },
  "errors": []
}
```

## Codigos HTTP

| Codigo | Escenario |
|---:|---|
| 200 | Consulta exitosa con o sin filas |
| 400 | Claim faltante, alias faltante o usuario invalido |
| 500 | Error no esperado sanitizado |

## Compatibilidad

- GET conserva el mismo path y contrato general.
- POST es aditivo.
- Los campos nuevos son aditivos.
- No se eliminan columnas existentes.

