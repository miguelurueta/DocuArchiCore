# Documento tecnico frontend

## 1. Objetivo Frontend

Permitir que una pantalla de gestion de respuestas consulte y renderice los anexos asociados a una respuesta radicada usando un endpoint canonico, paginado y compatible con `AppResponses`.

## 2. Alcance Funcional Para UI

La UI puede:

- Listar anexos de una respuesta radicada.
- Paginar resultados.
- Ordenar por campos permitidos.
- Mostrar estado vacio cuando no existan anexos.
- Habilitar o deshabilitar acciones usando `PermiteVisualizar` y `PermiteEliminar`.

La UI no debe:

- Enviar radicado de negocio como `idRespuestaRadicado`.
- Mostrar rutas fisicas.
- Persistir tokens, rutas internas o datos sensibles en almacenamiento local.
- Asumir que `PermiteEliminar=true` ejecuta la eliminacion sin validar el endpoint de eliminacion correspondiente.

## 3. Seguridad Y Permisos

Autenticacion: Bearer JWT.

Claims requeridos por backend:

| Claim | Requerido | Uso |
|---|---|---|
| `defaulalias` | Si | Selecciona alias de base documental. |
| `usuarioid` | Si | Identifica usuario autenticado. |

Headers:

| Header | Requerido | Valor |
|---|---|---|
| `Authorization` | Si | `Bearer <token>` |
| `X-Request-Id` | No | Identificador de trazabilidad generado por frontend. |

Feature flags: no aplica para esta API.

## 4. Tabla De Flujo Frontend

| Paso | Evento UI | Dato requerido | API | Resultado esperado | Estado UI |
|---|---|---|---|---|---|
| 1 | Usuario abre detalle de respuesta | `idRespuestaRadicado` | No aplica | Pantalla conoce el ID tecnico de respuesta. | Preparar loading. |
| 2 | UI solicita anexos | `idRespuestaRadicado`, paginacion | `GET /api/gestion-correspondencia/respuestas/{idRespuestaRadicado}/documentos-adjuntos` | `AppResponses` con lista. | Loading. |
| 3 | Backend retorna `success` con items | `Items[]` | No aplica | Tabla con anexos. | Success. |
| 4 | Backend retorna lista vacia | `Items=[]` | No aplica | Estado sin anexos. | Empty. |
| 5 | Backend retorna `400` | Error validacion | No aplica | Mensaje de dato invalido. | Validation error. |
| 6 | Backend retorna `403` | Error permiso/acceso | No aplica | Mensaje de no autorizado/no accesible. | Forbidden. |
| 7 | Usuario cambia pagina u orden | `page`, `pageSize`, `sortField`, `sortDir` | Mismo endpoint | Nueva pagina. | Loading parcial. |

## 5. Contratos Por Endpoint

Endpoint recomendado:

`GET /api/gestion-correspondencia/respuestas/{idRespuestaRadicado}/documentos-adjuntos`

Query params:

| Parametro | Tipo | Default | Regla UI |
|---|---|---|---|
| `page` | `number` | `1` | Base 1. |
| `pageSize` | `number` | `25` | No enviar mayor a `100`. |
| `sortField` | `string` | `idAnexoRespuesta` | Usar solo campos permitidos. |
| `sortDir` | `ASC` o `DESC` | `DESC` | Normalizar desde controles de tabla. |
| `includeTotal` | `boolean` | `true` | Usar `true` si hay paginador. |

Campos de respuesta:

| Campo | Tipo | Uso UI |
|---|---|---|
| `success` | `boolean` | Determina si renderizar datos o error. |
| `message` | `string` | Mensaje tecnico/funcional breve. |
| `data.IdRespuestaRadicado` | `number` | Validar que corresponde a la respuesta abierta. |
| `data.Page` | `number` | Pagina actual normalizada por backend. |
| `data.PageSize` | `number` | Tamano normalizado por backend. |
| `data.TotalRecords` | `number` | Total para paginador si `includeTotal=true`. |
| `data.Items` | `array` | Filas de tabla. |
| `meta.Status` | `string` | Estado funcional: `success`, `empty`, `invalid`, `forbidden`, `error`. |
| `errors` | `array` | Detalle de errores controlados. |

## 6. Tabla General De Campos

| Campo | Tipo | Obligatorio | Fuente | Regla | Uso UI |
|---|---|---|---|---|---|
| `IdAnexoRespuesta` | `number` | Si | Backend | Identificador tecnico del anexo. | Key de fila. |
| `IdRespuestaRadicado` | `number` | Si | Backend | Debe coincidir con la respuesta consultada. | Agrupacion/validacion. |
| `IdImagen` | `number` | Si | Backend | Identificador documental logico. | Acciones de visualizacion. |
| `Gabinete` | `string` | Si | Backend | Nombre logico, no ruta fisica. | Columna secundaria. |
| `NombreArchivo` | `string` | No | Backend | Puede estar vacio. | Texto principal. |
| `TipoAdjunto` | `string` | Si | Backend | Valor esperado `AnexoRespuesta`. | Etiqueta o filtro. |
| `Radicado` | `string?` | No | Backend | Informativo si se puede resolver. | Contexto. |
| `Asunto` | `string?` | No | Backend | Informativo si se puede resolver. | Tooltip/detalle. |
| `PermiteVisualizar` | `boolean` | Si | Backend | Habilita boton de ver. | Accion UI. |
| `PermiteEliminar` | `boolean` | Si | Backend | Habilita boton de eliminar si existe flujo. | Accion UI. |

## 7. Relacion Entre Pasos

La pantalla debe recibir `idRespuestaRadicado` desde el contexto de respuesta, no desde el radicado documental. Si la pantalla solo tiene el radicado de negocio, debe resolver primero la respuesta radicada por el flujo correspondiente antes de llamar esta API.

Ejemplo real validado:

| Dato | Valor |
|---|---|
| Radicado negocio | `2200466700018` |
| ID tecnico requerido | `552` |
| Anexos reales | `2` |

## 8. Valores Que Frontend Debe Conservar

- `idRespuestaRadicado` de la respuesta abierta.
- `page`, `pageSize`, `sortField`, `sortDir` para mantener estado de tabla.
- `X-Request-Id` si la aplicacion maneja trazabilidad por operacion.

Frontend no debe conservar:

- Token en logs.
- Rutas fisicas.
- Connection strings.
- Respuestas completas con datos sensibles fuera del estado de sesion necesario.

## 9. Reglas De Validacion Y Negocio

- `idRespuestaRadicado` debe ser mayor que cero.
- `page` debe iniciar en `1`.
- `pageSize` no debe superar `100`.
- `sortField` debe pertenecer a: `idAnexoRespuesta`, `idImagen`, `nombreArchivo`, `gabinete`.
- `sortDir` debe ser `ASC` o `DESC`.
- Un resultado vacio con `success=true` no es error.
- `403` debe tratarse como no autorizado o no accesible para el contexto.

## 10. Estados De UI Recomendados

| Estado | Condicion | UI |
|---|---|---|
| Loading | Request en curso. | Skeleton o spinner de tabla. |
| Success | `success=true` e `Items.length > 0`. | Tabla con acciones. |
| Empty | `success=true` e `Items.length == 0`. | Mensaje "Sin anexos". |
| Validation | HTTP `400`. | Mensaje de dato invalido o sesion incompleta. |
| Forbidden | HTTP `403`. | Mensaje de no autorizado/no accesible. |
| Error | HTTP `500` o red. | Mensaje tecnico recuperable y boton reintentar. |

## 11. Manejo De Errores

| HTTP | Escenario | Mensaje UI sugerido | Accion UI |
|---|---|---|---|
| `400` | Parametro o claim invalido. | "No fue posible consultar los anexos por datos de sesion o respuesta invalidos." | No reintentar automatico. |
| `403` | Respuesta no accesible. | "No tienes acceso a los anexos de esta respuesta." | Ocultar acciones. |
| `500` | Falla tecnica. | "No fue posible cargar los anexos. Intenta nuevamente." | Permitir reintento. |
| `0/red` | API no disponible. | "Servicio no disponible." | Reintento manual. |

## 12. Ejemplos End To End

Request:

```http
GET /api/gestion-correspondencia/respuestas/552/documentos-adjuntos?page=1&pageSize=25&includeTotal=true
Authorization: Bearer <token>
X-Request-Id: frontend-respuesta-552
```

Respuesta resumida real validada en E2E:

```json
{
  "success": true,
  "message": "YES",
  "data": {
    "IdRespuestaRadicado": 552,
    "Page": 1,
    "PageSize": 25,
    "TotalRecords": 2,
    "Items": [
      {
        "IdAnexoRespuesta": 168,
        "IdRespuestaRadicado": 552,
        "IdImagen": 9989,
        "Gabinete": "CORRESPO",
        "TipoAdjunto": "AnexoRespuesta",
        "PermiteVisualizar": true,
        "PermiteEliminar": true
      }
    ]
  },
  "meta": { "Status": "success" },
  "errors": []
}
```

## 13. Tipos/Helpers Frontend

```ts
export type SortDir = 'ASC' | 'DESC';
export type SortField = 'idAnexoRespuesta' | 'idImagen' | 'nombreArchivo' | 'gabinete';

export interface AppResponse<T> {
  success: boolean;
  message: string;
  data: T;
  meta?: {
    Total?: number;
    Page?: number;
    PageSize?: number;
    Status?: string;
    RequestId?: string;
  };
  errors: Array<{
    Type?: string;
    Code?: string;
    Field?: string;
    Message?: string;
    UserMessage?: string;
  }>;
}

export interface DocumentoAdjuntoRespuestaItem {
  IdAnexoRespuesta: number;
  IdRespuestaRadicado: number;
  IdImagen: number;
  Gabinete: string;
  NombreArchivo?: string | null;
  TipoAdjunto: string;
  Radicado?: string | null;
  Asunto?: string | null;
  PermiteVisualizar: boolean;
  PermiteEliminar: boolean;
}

export interface DocumentoAdjuntoRespuestaList {
  IdRespuestaRadicado: number;
  Page: number;
  PageSize: number;
  TotalRecords: number;
  Items: DocumentoAdjuntoRespuestaItem[];
}
```

Helper:

```ts
export async function listarAnexosRespuesta(
  baseUrl: string,
  token: string,
  idRespuestaRadicado: number,
  options: {
    page?: number;
    pageSize?: number;
    sortField?: SortField;
    sortDir?: SortDir;
    includeTotal?: boolean;
    requestId?: string;
  } = {}
): Promise<AppResponse<DocumentoAdjuntoRespuestaList>> {
  const params = new URLSearchParams({
    page: String(options.page ?? 1),
    pageSize: String(options.pageSize ?? 25),
    sortField: options.sortField ?? 'idAnexoRespuesta',
    sortDir: options.sortDir ?? 'DESC',
    includeTotal: String(options.includeTotal ?? true)
  });

  const response = await fetch(
    `${baseUrl}/api/gestion-correspondencia/respuestas/${idRespuestaRadicado}/documentos-adjuntos?${params}`,
    {
      headers: {
        Authorization: `Bearer ${token}`,
        ...(options.requestId ? { 'X-Request-Id': options.requestId } : {})
      }
    }
  );

  return response.json();
}
```

## 14. Checklist De Integracion Y Debug

- Confirmar que la pantalla tiene `idRespuestaRadicado`, no solo radicado de negocio.
- Confirmar token vigente con claims `defaulalias` y `usuarioid`.
- Confirmar que `pageSize <= 100`.
- Confirmar que `sortField` pertenece a la lista permitida.
- Revisar `meta.Status` antes de renderizar errores.
- Para E2E local validado, usar `idRespuestaRadicado=552`.
- Si aparece HTTP `0`, validar disponibilidad de API local.
- Si aparece cierre de conexion local, revisar provider Windows EventLog en entorno de desarrollo.

## 15. Compatibilidad Y Restricciones

- La ruta legacy sigue disponible para pantallas existentes.
- Nuevas pantallas deben usar la ruta canonica paginada.
- No hay cambio de serializacion JSON del contrato legacy.
- El backend no devuelve bytes ni URL temporal de visualizacion.
- El frontend debe usar endpoints especializados para visualizar o eliminar documentos si esas acciones existen.
