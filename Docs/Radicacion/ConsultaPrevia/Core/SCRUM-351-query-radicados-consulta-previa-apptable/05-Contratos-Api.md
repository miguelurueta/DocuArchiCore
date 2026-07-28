# Contratos API

## Endpoint

| Campo | Valor |
|---|---|
| Metodo | `POST` |
| Ruta | `/api/radicacion/consulta-previa/query` |
| Auth | JWT requerido |
| Claims | `defaulalias`, `usuarioid` |
| Response | `AppResponses<DynamicUiTableDto>` |

## Request

```json
{
  "idPlantilla": 1,
  "tipo": "entrante",
  "filtros": [
    {
      "nombreCanonico": "radicado",
      "operador": "contains",
      "valor": "2500"
    }
  ],
  "search": "892002",
  "searchType": 1,
  "page": 1,
  "pageSize": 25,
  "sortField": "radicado",
  "sortDir": "desc",
  "sort": null,
  "includeConfig": true,
  "limits": {
    "maxPageSize": 100,
    "defaultPageSize": 25
  }
}
```

`search` es busqueda general textual. El frontend no envia `nombreCanonico` para este caso; el backend aplica el texto sobre campos fijos y dinamicos visibles/consultables de tipo texto derivados de BE-01. Puede combinarse con `filtros`, en cuyo caso el `search` general y los filtros explicitos se aplican con `AND`.

Ejemplo sin campo explicito:

```json
{
  "idPlantilla": 67,
  "tipo": "entrante",
  "search": "892002",
  "filtros": [],
  "page": 1,
  "pageSize": 10,
  "sortField": "radicado",
  "sortDir": "desc"
}
```

## Response Success

```json
{
  "success": true,
  "message": "OK",
  "data": {
    "tableId": "consultaPreviaRadicados",
    "title": "Consulta previa de radicados",
    "columns": [],
    "rows": [],
    "toolbarActions": [],
    "bulkActions": [],
    "rowActions": [],
    "menuActions": [],
    "cellActions": [],
    "userClaims": [],
    "pagination": {
      "page": 1,
      "pageSize": 25,
      "total": 0
    },
    "sorting": {
      "sortField": "radicado",
      "sortDir": "DESC"
    }
  },
  "errors": []
}
```

## Columnas Y Acciones

| Elemento | Requisito |
|---|---|
| `columns[].key` | `nombreCanonico` validado por BE-01. |
| `rows[].values` | Campos visibles retornados y campos operativos. |
| `search` | Busca en campos fijos y dinamicos visibles/consultables de texto sin requerir campo explicito. |
| `acciones` | Columna `custom`, `grid_actions`, pinned `right`, no sortable, no filterable. |
| `cellActions[0]` | `acciones_consulta_previa` sobre columna `acciones`. |
| `menuActions` | `detalle_radicado`, `copiar_datos_radicado`, `anexar_expediente`, `relacionar_radicado`. |
| `PayloadFields` | `idRadicado`, `radicado`, `idPlantilla`, `tipo`, `codigoBarras`. |

## Errores

| HTTP | Codigo | Causa |
|---|---|---|
| `400` | `CONSULTA_PREVIA_QUERY_REQUEST_INVALIDO` | Body, page o request invalido. |
| `400` | `CONSULTA_PREVIA_QUERY_ID_PLANTILLA_INVALIDO` | `idPlantilla <= 0`. |
| `400` | `CONSULTA_PREVIA_QUERY_TIPO_INVALIDO` | `tipo` fuera de `entrante|saliente`. |
| `400` | `CONSULTA_PREVIA_QUERY_CAMPO_NO_PERMITIDO` | Campo no existe en estructura BE-01. |
| `400` | `CONSULTA_PREVIA_QUERY_CAMPO_NO_VISIBLE` | Campo existe pero no se puede consultar. |
| `400` | `CONSULTA_PREVIA_QUERY_OPERADOR_INVALIDO` | Operador no soportado. |
| `400` | `CONSULTA_PREVIA_QUERY_FECHA_INVALIDA` | Rango invalido. |
| `400` | `CONSULTA_PREVIA_QUERY_PAGE_SIZE_INVALIDO` | PageSize fuera de limite. |
| `400` | `CONSULTA_PREVIA_QUERY_SORT_INVALIDO` | Sort no permitido. |
| `400` | `CONSULTA_PREVIA_QUERY_CLAIM_REQUIRED` | Falta `defaulalias` o `usuarioid`. |
| `500` | `CONSULTA_PREVIA_QUERY_REPOSITORY_ERROR` | Fallo de persistencia sanitizado. |
| `500` | `CONSULTA_PREVIA_QUERY_UNEXPECTED` | Fallo inesperado sanitizado. |
