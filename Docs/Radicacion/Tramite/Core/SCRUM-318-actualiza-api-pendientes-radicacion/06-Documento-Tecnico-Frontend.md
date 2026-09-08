# Documento tecnico frontend

## 1. Objetivo Frontend

Consumir el listado de pendientes de radicacion desde AppTable mostrando radicado, remitente, tramite y fecha, conservando ids ocultos para la accion de asignacion.

## 2. Alcance Funcional Para UI

- Cargar pendientes.
- Paginar server-side con POST.
- Buscar por radicado, remitente o tramite.
- Ordenar por campos permitidos.
- Abrir flujo cliente de `asignacion-tarea`.

No incluye tomar pendiente ni cambiar estado.

## 3. Seguridad Y Permisos

La UI debe enviar JWT Bearer. El backend obtiene `usuarioid` y `defaulalias` desde claims; la UI no debe enviar esos valores en el body.

## 4. Tabla De Flujo Frontend

| Paso | UI | Endpoint | Datos clave | Resultado |
|---|---|---|---|---|
| 1 | Montar tabla | POST pendientes | page, pageSize, search, sort | Tabla con total |
| 2 | Buscar | POST pendientes | search | Filas filtradas o tabla vacia |
| 3 | Seleccionar fila | Contrato local | payload action | Modal/evento asignacion |

## 5. Contratos Por Endpoint

### 5.1 GET compatible

Uso: mantener consumidores existentes que ya cargan la tabla sin request body.

```http
GET /api/tramite/tramites/apListaRadicadosPendientes
Authorization: Bearer <jwt>
Accept: application/json
```

Request body: no aplica.

Response esperado:

```ts
type PendientesGetResponse = AppResponses<DynamicUiTableDto>;
```

Comportamiento:

- Retorna `success=true`.
- Retorna `DynamicUiTableDto`.
- `Pagination.Total` puede coincidir con las filas retornadas.
- Conserva compatibilidad con el listado existente.

### 5.2 POST AppTable server-side

Uso recomendado para AppTable cuando la UI requiere paginacion, busqueda simple y ordenamiento server-side.

```http
POST /api/tramite/tramites/apListaRadicadosPendientes
Authorization: Bearer <jwt>
Accept: application/json
Content-Type: application/json
```

Request body:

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

Reglas del request:

| Campo | Tipo | Obligatorio | Regla |
|---|---|---:|---|
| `tableId` | string | No | Si viene vacio, backend usa `lista-radicados-pendientes`. |
| `page` | number | No | Si viene menor o igual a 0, backend usa `1`. |
| `pageSize` | number | No | Maximo normalizado por backend: `100`. |
| `search` | string | No | Busca por radicado, remitente o tramite. |
| `sortField` | string | No | Allowlist: `id_estado_radicado`, `consecutivo_radicado`, `remitente`, `tramite`, `fecha_registro`. |
| `sortDir` | string | No | `asc` o `desc`; otro valor se normaliza a `desc`. |
| `includeConfig` | boolean | No | Backend fuerza `true`. |
| `useColumnConfigFromDb` | boolean | No | Backend fuerza `false`. |

Response esperado:

```ts
type PendientesPostResponse = AppResponses<DynamicUiTableDto>;
```

### 5.3 Contrato AppResponses

```ts
type AppResponses<T> = {
  success: boolean;
  message: string;
  data: T | null;
  meta?: unknown;
  errors?: AppError[];
};

type AppError = {
  Type?: string;
  Code?: string | null;
  Message?: string;
  UserMessage?: string | null;
  Field?: string | null;
};
```

### 5.4 Contrato DynamicUiTableDto usado por AppTable

El backend puede serializar propiedades con PascalCase. El frontend debe tolerar PascalCase y, si su capa HTTP normaliza, camelCase.

```ts
type DynamicUiTableDto = {
  TableId: string;
  Title?: string;
  Columns: DynamicUiColumn[];
  Rows: DynamicUiRow[];
  Pagination: {
    Page: number;
    PageSize: number;
    Total: number;
  };
  Sorting?: {
    SortField: string;
    SortDir: 'asc' | 'desc';
  };
  CellActions?: DynamicUiCellAction[];
};

type DynamicUiColumn = {
  Key: string;
  Field: string;
  DataIndex: string;
  HeaderName: string;
  DataType: 'number' | 'text' | 'date' | string;
  RenderType: 'hidden' | 'grid_text' | 'grid_date' | string;
  Visible: boolean;
  Sortable: boolean;
  Order: number;
  Width?: number;
};

type DynamicUiRow = {
  Id?: string;
  Values: Partial<ListaRadicadosPendientesRow>;
};

type DynamicUiCellAction = {
  ColumnKey: 'actions' | string;
  Action: {
    ActionId: 'asignacion-tarea' | string;
    Label?: string;
    Placement?: string;
    Presentation?: string;
    Behavior?: string;
    Tone?: string;
    Request?: {
      RowIdField: 'id_estado_radicado' | string;
      PayloadFields: Record<string, string>;
    };
  };
};
```

### 5.5 Payload de accion `asignacion-tarea`

La UI debe tomar estos campos desde `Rows[].Values` usando el mapa de `PayloadFields`.

```json
{
  "RowIdField": "id_estado_radicado",
  "PayloadFields": {
    "id_estado_radicado": "id_estado_radicado",
    "id_tarea_workflow": "id_tarea_workflow",
    "consecutivo_radicado": "consecutivo_radicado"
  }
}
```

## 6. Tabla General De Campos

| Campo | Tipo TS | Fuente | UI | Requerido |
|---|---|---|---|---|
| `id_estado_radicado` | number | backend | hidden/action | Si |
| `id_tarea_workflow` | number | backend | hidden/action | Si |
| `consecutivo_radicado` | string | backend | columna | Si |
| `remitente` | string | backend | columna | Si |
| `tramite` | string | backend | columna | Si |
| `fecha_registro` | string | backend | columna fecha | Si |

## 7. Relacion Entre Pasos

El response de tabla alimenta directamente AppTable. La accion `asignacion-tarea` debe conservar los valores ocultos de la fila para que el siguiente flujo pueda operar sin volver a consultar.

## 8. Valores Que Frontend Debe Conservar

- `id_estado_radicado`
- `id_tarea_workflow`
- `consecutivo_radicado`

## 9. Reglas De Validacion Y Negocio

- No enviar usuario ni alias en body.
- No asumir que GET es paginado.
- Usar POST para paginacion.
- Manejar `Rows = []` como estado vacio funcional.
- No interpretar ausencia del radicado buscado como error tecnico.

## 10. Estados De UI Recomendados

| Estado | Condicion |
|---|---|
| loading | request en curso |
| success | `success=true` con filas |
| empty | `success=true` y `Rows=[]` |
| validation | HTTP 400 o `success=false` por claims |
| error | HTTP 500 o error no recuperable |

## 11. Manejo De Errores

Mostrar mensaje funcional generico. No mostrar detalles tecnicos. Registrar `requestId` si backend lo entrega.

## 12. Ejemplos End To End

E2E real validado:

- GET retorno 58 filas.
- POST paginado retorno 5 filas y total 58.
- Busqueda de `2200466700018` retorno tabla vacia valida con total 0.

### 12.1 Ejemplo POST con datos reales

Request:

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

Response reducido basado en E2E real:

```json
{
  "success": true,
  "message": "OK",
  "data": {
    "TableId": "lista-radicados-pendientes",
    "Columns": [
      {
        "Key": "id_estado_radicado",
        "Field": "id_estado_radicado",
        "HeaderName": "IdEstadoRadicado",
        "DataType": "number",
        "RenderType": "hidden",
        "Visible": false
      },
      {
        "Key": "id_tarea_workflow",
        "Field": "id_tarea_workflow",
        "HeaderName": "IdTareaWorkflow",
        "DataType": "number",
        "RenderType": "hidden",
        "Visible": false
      },
      {
        "Key": "consecutivo_radicado",
        "Field": "consecutivo_radicado",
        "HeaderName": "Numero Radicado",
        "DataType": "text",
        "RenderType": "grid_text",
        "Visible": true
      },
      {
        "Key": "remitente",
        "Field": "remitente",
        "HeaderName": "Remitente",
        "DataType": "text",
        "RenderType": "grid_text",
        "Visible": true
      },
      {
        "Key": "tramite",
        "Field": "tramite",
        "HeaderName": "Tramite",
        "DataType": "text",
        "RenderType": "grid_text",
        "Visible": true
      },
      {
        "Key": "fecha_registro",
        "Field": "fecha_registro",
        "HeaderName": "Fecha",
        "DataType": "date",
        "RenderType": "grid_date",
        "Visible": true
      }
    ],
    "Rows": [
      {
        "Values": {
          "id_estado_radicado": 199,
          "id_tarea_workflow": 941,
          "consecutivo_radicado": "2600466700015",
          "remitente": "valor omitido en ejemplo",
          "tramite": "OFICIO",
          "fecha_registro": "valor de fecha"
        }
      }
    ],
    "Pagination": {
      "Page": 1,
      "PageSize": 5,
      "Total": 58
    },
    "Sorting": {
      "SortField": "id_estado_radicado",
      "SortDir": "desc"
    },
    "CellActions": [
      {
        "ColumnKey": "actions",
        "Action": {
          "ActionId": "asignacion-tarea",
          "Request": {
            "RowIdField": "id_estado_radicado",
            "PayloadFields": {
              "id_estado_radicado": "id_estado_radicado",
              "id_tarea_workflow": "id_tarea_workflow",
              "consecutivo_radicado": "consecutivo_radicado"
            }
          }
        }
      }
    ]
  },
  "errors": []
}
```

### 12.2 Ejemplo POST sin resultados para radicado de contexto

Request:

```json
{
  "tableId": "lista-radicados-pendientes",
  "page": 1,
  "pageSize": 5,
  "search": "2200466700018",
  "sortField": "id_estado_radicado",
  "sortDir": "desc",
  "includeConfig": true,
  "useColumnConfigFromDb": false
}
```

Response esperado:

```json
{
  "success": true,
  "message": "OK",
  "data": {
    "TableId": "lista-radicados-pendientes",
    "Rows": [],
    "Pagination": {
      "Page": 1,
      "PageSize": 5,
      "Total": 0
    },
    "Sorting": {
      "SortField": "id_estado_radicado",
      "SortDir": "desc"
    },
    "Columns": [
      { "Key": "id_estado_radicado", "Visible": false },
      { "Key": "id_tarea_workflow", "Visible": false },
      { "Key": "consecutivo_radicado", "Visible": true },
      { "Key": "remitente", "Visible": true },
      { "Key": "tramite", "Visible": true },
      { "Key": "fecha_registro", "Visible": true },
      { "Key": "actions", "Visible": true }
    ]
  },
  "errors": []
}
```

### 12.3 Ejemplo de construccion de payload para accion

```ts
function buildAsignacionPayload(row: ListaRadicadosPendientesRow) {
  return {
    id_estado_radicado: row.id_estado_radicado,
    id_tarea_workflow: row.id_tarea_workflow,
    consecutivo_radicado: row.consecutivo_radicado
  };
}
```

## 13. Tipos/Helpers Frontend

```ts
type ListaRadicadosPendientesRow = {
  id_estado_radicado: number;
  id_tarea_workflow: number;
  consecutivo_radicado: string;
  remitente: string;
  tramite: string;
  fecha_registro: string;
};

type PendientesRequest = {
  tableId: 'lista-radicados-pendientes';
  page: number;
  pageSize: number;
  search?: string;
  sortField?: 'id_estado_radicado' | 'consecutivo_radicado' | 'remitente' | 'tramite' | 'fecha_registro';
  sortDir?: 'asc' | 'desc';
  includeConfig: true;
  useColumnConfigFromDb: false;
};

type PendientesResponse = AppResponses<DynamicUiTableDto>;
```

## 14. Checklist De Integracion Y Debug

- Confirmar JWT vigente.
- Confirmar que AppTable lee `Pagination.Total`.
- Confirmar que columnas ocultas llegan en `Rows.Values`.
- Confirmar que action payload incluye los tres campos requeridos.
- Confirmar estado empty cuando `Total=0`.

## 15. Compatibilidad Y Restricciones

- GET no se elimina.
- POST no cambia estados.
- No hay SearchType ni StructuredFilters en esta fase.
- No guardar JWT, claims ni payload sensible en logs frontend.
