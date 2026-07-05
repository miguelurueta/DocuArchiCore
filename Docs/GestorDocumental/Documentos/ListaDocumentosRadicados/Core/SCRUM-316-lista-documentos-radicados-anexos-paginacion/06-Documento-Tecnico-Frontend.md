# Documento Tecnico Frontend

## Objetivo Frontend

Permitir que los consumidores UI del listado de documentos radicados refresquen y presenten documentos relacionados sin perder filas por paginacion y sin mezclar anexos de respuesta cuando la pantalla requiere solo documentos principales.

El cambio agrega un control explicito para frontend:

- `DocumentRelationScope`: define si el listado excluye anexos de respuesta, los incluye o devuelve solo anexos.
- `EnablePagination`: permite pedir el conjunto completo cuando el flujo necesita refrescar despues de almacenar un documento o anexo.
- `meta.total` y `data.pagination.total`: reflejan el total real del filtro, no solamente la cantidad de filas de la pagina.

## Alcance UI

| Superficie UI | Uso esperado | Scope recomendado | Paginacion recomendada |
|---|---|---|---|
| Arbol/lista principal del radicado | Mostrar documentos base del tramite sin anexos de respuesta. | `documentsOnly` | `true` si hay tabla paginada; `false` si el arbol necesita todos los nodos. |
| Refresco posterior a almacenar documento/anexo | Garantizar que el documento nuevo aparezca aunque quede fuera de la primera pagina. | `includeResponseAttachments` si el flujo espera ver anexos; `documentsOnly` si solo espera principales. | `false` |
| Vista "todos los relacionados" | Mostrar documentos y anexos de respuesta en una sola tabla. | `includeResponseAttachments` | `true` para grillas grandes. |
| Vista exclusiva de anexos de respuesta | Mostrar solo filas que tienen relacion en `ra_anexos_respuesta`. | `responseAttachmentsOnly` | `true` o `false` segun volumen esperado. |
| Busqueda por radicado desde modulo externo | Resolver por `NombreGabinete`, `CampoRadicado` y `Radicado`. | Definir desde el caso de uso, no asumir default si la pantalla muestra anexos. | Definir desde la UI. |

No se crea pantalla nueva. El frontend existente debe ajustar el payload del endpoint cuando el caso funcional requiera anexos o lista completa.

## Endpoint Consumido

| Propiedad | Valor |
|---|---|
| Metodo | `POST` |
| Ruta | `/api/GestorDocumental/Documentos/ListaDocumentosRadicados/query` |
| Controller | `DocuArchi.Api/Controllers/GestorDocumental/Documentos/ListaDocumentosRadicados/ListaDocumentosRadicadoController.cs` |
| DTO request | `MiApp.DTOs/DTOs/GestorDocumental/Documentos/ListaDocumentosRadicados/ListaDocumentosRadicadosDtos.cs` |
| Service | `MiApp.Services/Service/GestorDocumental/Documentos/ListaDocumentosRadicados/ListaDocumentosRadicadoService.cs` |
| Repository | `MiApp.Repository/Repositorio/GestorDocumental/Documentos/ListaDocumentosRadicados/IListaDocumentosRadicadosRepository.cs` |
| Envelope | `AppResponses<object>` |
| Autenticacion | Bearer token |
| Claims backend requeridos | `defaulalias`, `usuarioid` |

## Headers, Claims Y Permisos

| Elemento | Requerido | Fuente | Uso frontend |
|---|---|---|---|
| `Authorization: Bearer <token>` | Si | Sesion autenticada | Enviar en cada request. No persistir en logs, reportes ni querystring. |
| `Content-Type: application/json` | Si | Cliente HTTP | Enviar body JSON. |
| Claim `defaulalias` | Si | Token backend | Frontend no lo envia en el body. Backend lo usa como alias de conexion. |
| Claim `usuarioid` | Si | Token backend | Frontend no lo envia en el body. Backend lo usa para trazabilidad/validacion. |
| Feature flag UI | No aplica | No hay flag nuevo | El cambio es compatible con consumidores actuales. |

Si el token no contiene claims requeridos, la UI debe tratarlo como error de autenticacion/configuracion de sesion y no como "sin datos".

## Flujo De Consumo Frontend

| Paso | Evento UI | Payload recomendado | Resultado esperado | Estado UI posterior |
|---|---|---|---|---|
| 1 | Carga inicial de documentos principales | `DocumentRelationScope=documentsOnly`, `EnablePagination=true`, `Page=1`, `PageSize=25` | Backend devuelve primera pagina y total real de documentos principales. | Tabla cargada con paginador. |
| 2 | Carga de arbol completo | `DocumentRelationScope=documentsOnly`, `EnablePagination=false` | Backend devuelve todos los documentos principales sin `Limit/Offset`. | Arbol completo sin depender de pagina. |
| 3 | Refresco despues de almacenar anexo de respuesta | `DocumentRelationScope=includeResponseAttachments`, `EnablePagination=false` | Backend devuelve documentos y anexos; el anexo nuevo puede aparecer aunque no pertenezca a la primera pagina. | Refrescar tabla/arbol y seleccionar la fila si la UI conserva el id. |
| 4 | Cambio de filtro a solo anexos | `DocumentRelationScope=responseAttachmentsOnly`, `EnablePagination=true` | Backend devuelve solo filas con relacion en `ra_anexos_respuesta`. | Tabla de anexos con paginador. |
| 5 | Usuario cambia pagina | Mantener filtros, `DocumentRelationScope`, `Page` nuevo y `PageSize` actual | Backend devuelve filas de la pagina solicitada y conserva `total`. | Actualizar filas y contador. |
| 6 | Validacion funcional backend | Payload invalido o scope no permitido | Backend responde `success=false`, `meta.status=validation`. | Mostrar mensaje funcional; no reintentar con otro scope. |

## Campos Del Request

| Campo | Tipo/Formato | Obligatorio | Fuente | Regla | Uso UI | Comportamiento |
|---|---|---|---|---|---|---|
| `ViewMode` | string | No | UI | Mantener valor usado por el consumidor existente, por ejemplo `flatDocuments`. | Selecciona forma de presentacion/consumo. | No cambia por SCRUM-316. |
| `NombreGabinete` | string | Si | Configuracion/flujo de negocio | No vacio. Ejemplo E2E: `CORRESPO`. | Identifica gabinete/tabla dinamica. | Backend valida y consulta metadata. |
| `CampoRadicado` | string | Si | Configuracion del modulo | Valor esperado por el backend. Ejemplo E2E: `ENLASE`. | Define campo usado para filtrar radicado. | Backend valida contra allowlist existente. |
| `Radicado` | string | Si | Pantalla/flujo actual | No vacio. Evidencia E2E: `2200466700018`. | Radicado a consultar. | Backend filtra documentos relacionados. |
| `DocumentRelationScope` | string | No | UI | `documentsOnly`, `includeResponseAttachments` o `responseAttachmentsOnly`. Default backend: `documentsOnly`. | Controla si se muestran anexos de respuesta. | Valor invalido retorna validacion funcional. |
| `EnablePagination` | bool/null | No | UI | `false` desactiva `Limit/Offset`; `true` o `null` usa paginacion. | Controla carga completa o paginada. | Con `false`, `rows.length` puede ser mayor que `PageSize`. |
| `Page` | number entero | Si cuando se pagina | Estado de tabla | Mayor a cero. Default recomendado UI: `1`. | Pagina actual. | Backend lo usa para `Offset`. |
| `PageSize` | number entero | Si cuando se pagina | Estado de tabla | Mayor a cero. Default recomendado UI: `25`. | Tamano de pagina. | Backend lo usa para `Limit`. |
| `Sorts` | array | No | Tabla UI | Mantener formato actual si la tabla lo usa. | Ordenamiento. | No cambia por SCRUM-316. |
| `Filters` / `StructuredFilters` | array/object | No | Tabla/filtros UI | Enviar solo filtros permitidos. | Filtros adicionales. | Backend valida filtros estructurados. |

## Valores De DocumentRelationScope

| Valor | Descripcion | Cuándo usarlo | Resultado UI esperado |
|---|---|---|---|
| `documentsOnly` | Excluye filas presentes en `ra_anexos_respuesta`. Es el default. | Lista principal, arbol base, pantallas existentes que no deben mostrar anexos de respuesta. | La UI no ve anexos de respuesta. |
| `includeResponseAttachments` | Incluye documentos y anexos de respuesta. | Refresco despues de almacenar, vista completa de documentos relacionados. | La UI puede ver documentos principales y anexos. |
| `responseAttachmentsOnly` | Devuelve solo filas relacionadas en `ra_anexos_respuesta`. | Pestana o filtro de anexos de respuesta. | La UI lista un subconjunto de anexos. |

Frontend no debe inferir si una fila es anexo solo por nombre o extension. La inclusion/exclusion depende del scope enviado y de la relacion backend contra `ra_anexos_respuesta`.

## Ejemplo Request

```json
{
  "ViewMode": "flatDocuments",
  "DocumentRelationScope": "includeResponseAttachments",
  "EnablePagination": false,
  "CampoRadicado": "ENLASE",
  "Radicado": "2200466700018",
  "NombreGabinete": "CORRESPO",
  "Page": 1,
  "PageSize": 25
}
```

## Ejemplo Response Success

```json
{
  "success": true,
  "message": "OK",
  "data": {
    "tableId": "InboxListaDocumentosRadicado",
    "columns": [],
    "rows": [
      {
        "id": "9567",
        "values": {}
      }
    ],
    "pagination": {
      "page": 1,
      "pageSize": 25,
      "total": 7
    }
  },
  "meta": {
    "status": "success",
    "total": 7,
    "page": 1,
    "pageSize": 25
  },
  "errors": []
}
```

Notas para UI:

- `data.rows` alimenta tabla/arbol.
- `meta.total` y `data.pagination.total` deben usarse para el contador total.
- Cuando `EnablePagination=false`, `data.pagination.total` debe interpretarse como total del resultado completo; no como total de la pagina.
- Si `columns` llega desde Dynamic UI, frontend debe preservar el render dinamico existente.

## Ejemplo Response Validacion

```json
{
  "success": false,
  "message": "Validacion",
  "data": null,
  "meta": {
    "status": "validation"
  },
  "errors": [
    {
      "field": "DocumentRelationScope",
      "message": "DocumentRelationScope invalido"
    }
  ]
}
```

La UI debe mostrar el mensaje funcional asociado al campo y permitir corregir la configuracion del filtro. No debe reintentar automaticamente con `documentsOnly`, porque eso ocultaria errores de configuracion.

## Matriz De Errores Para UI

| Codigo HTTP | Codigo Funcional | Escenario | Mensaje UI Sugerido | Accion UI |
|---|---|---|---|---|
| `200` | `success` | Consulta exitosa con filas. | No mostrar alerta global. Actualizar tabla. | Renderizar filas, total y paginador. |
| `200` | `success_empty` inferido por `rows.length=0` | Consulta valida sin documentos. | No hay documentos para el radicado y filtros seleccionados. | Mostrar estado vacio y permitir cambiar filtros. |
| `400` | `validation` | `DocumentRelationScope`, `Page`, `PageSize`, `NombreGabinete`, `CampoRadicado`, `Radicado` o filtros invalidos. | Revisa los datos de busqueda o filtros del listado. | Mostrar mensaje inline/global y no reintentar con fallback silencioso. |
| `401` | `unauthorized` | Token ausente o expirado. | Tu sesion expiro. Inicia sesion nuevamente. | Redirigir a login o renovar sesion segun patron de la app. |
| `403` | `forbidden` | Usuario autenticado sin permiso. | No tienes permisos para consultar estos documentos. | Bloquear accion y ocultar controles no permitidos si aplica. |
| `500` | `error` | Error tecnico no recuperable. | No fue posible cargar los documentos. Intenta nuevamente. | Permitir reintento manual y registrar `requestId` si esta disponible. |

## Estados UI

| Estado | Condicion | Comportamiento visual | Acciones habilitadas |
|---|---|---|---|
| `idle` | Pantalla lista antes de consultar. | Tabla vacia sin error. | Buscar/cargar si hay radicado. |
| `loading` | Request en curso. | Skeleton/spinner en tabla; bloquear doble click de recarga. | Cancelar si el cliente HTTP lo soporta; no cambiar pagina hasta terminar. |
| `success` | `success=true` y `rows.length>0`. | Renderizar filas, columnas dinamicas, total y paginador. | Cambiar pagina, cambiar scope, refrescar. |
| `empty` | `success=true` y `rows.length=0`. | Estado vacio contextual. | Cambiar filtros/scope, refrescar. |
| `validation` | HTTP 400 o `meta.status=validation`. | Mensaje funcional, preferiblemente cerca del filtro afectado. | Corregir campos; no reintento automatico. |
| `unauthorized` | HTTP 401. | Mensaje de sesion expirada. | Renovar sesion/login. |
| `forbidden` | HTTP 403. | Mensaje de permisos. | Ocultar acciones de consulta si el modulo lo permite. |
| `error` | HTTP 500, timeout o fallo de red. | Mensaje global con reintento. | Reintentar manualmente. |

## Mapeo Response A Componentes

| Componente | Fuente response | Regla de mapeo |
|---|---|---|
| Tabla/listado | `data.rows` | Renderizar cada fila con el adaptador Dynamic UI existente. No deduplicar por nombre de archivo. |
| Columnas | `data.columns` | Respetar metadata backend; no hardcodear columnas nuevas para SCRUM-316. |
| Paginador | `data.pagination.page`, `pageSize`, `total` | Usar `total` del backend. Si `EnablePagination=false`, el paginador puede ocultarse o mostrarse deshabilitado segun pantalla. |
| Contador total | `meta.total` preferido; fallback `data.pagination.total` | Mostrar total real del filtro aplicado. |
| Filtro de tipo de relacion | Estado UI local `DocumentRelationScope` | Enviar en cada request. Mantenerlo al cambiar pagina o refrescar. |
| Mensajes inline | `errors[].field`, `errors[].message` | Asociar a campos cuando sea posible. |
| Mensaje global | `message`, `meta.status`, HTTP status | Mostrar solo en validacion/error. |
| Boton refrescar | Estado `loading` | Deshabilitar mientras hay request activo. |

## Tipos TypeScript Sugeridos

```ts
export type DocumentRelationScope =
  | "documentsOnly"
  | "includeResponseAttachments"
  | "responseAttachmentsOnly";

export interface ListaDocumentosRadicadosQueryRequest {
  ViewMode?: string;
  NombreGabinete: string;
  CampoRadicado: string;
  Radicado: string;
  DocumentRelationScope?: DocumentRelationScope;
  EnablePagination?: boolean | null;
  Page?: number;
  PageSize?: number;
  Sorts?: unknown[];
  Filters?: unknown[];
  StructuredFilters?: unknown;
}

export interface DynamicUiPagination {
  page: number;
  pageSize: number;
  total: number;
}

export interface DynamicUiTableResponse {
  tableId?: string;
  columns?: unknown[];
  rows: unknown[];
  pagination?: DynamicUiPagination;
}

export interface AppResponse<T> {
  success: boolean;
  message?: string;
  data: T | null;
  meta?: {
    status?: string;
    total?: number;
    page?: number;
    pageSize?: number;
    requestId?: string;
    [key: string]: unknown;
  };
  errors?: Array<{
    field?: string;
    code?: string;
    message?: string;
    [key: string]: unknown;
  }>;
}
```

## Helper HTTP Sugerido

```ts
export async function consultarListaDocumentosRadicados(
  http: { post<T>(url: string, body: unknown): Promise<T> },
  request: ListaDocumentosRadicadosQueryRequest
): Promise<AppResponse<DynamicUiTableResponse>> {
  const payload: ListaDocumentosRadicadosQueryRequest = {
    ...request,
    DocumentRelationScope: request.DocumentRelationScope ?? "documentsOnly",
    Page: request.Page ?? 1,
    PageSize: request.PageSize ?? 25
  };

  return http.post<AppResponse<DynamicUiTableResponse>>(
    "/api/GestorDocumental/Documentos/ListaDocumentosRadicados/query",
    payload
  );
}
```

## Mapeo Response A Estado UI

```ts
type ListaDocumentosUiState =
  | { kind: "loading" }
  | { kind: "success"; rows: unknown[]; total: number }
  | { kind: "empty"; total: 0 }
  | { kind: "validation"; message: string; field?: string }
  | { kind: "error"; message: string; requestId?: string };

export function mapListaDocumentosResponse(
  response: AppResponse<DynamicUiTableResponse>
): ListaDocumentosUiState {
  if (!response.success) {
    const firstError = response.errors?.[0];
    return {
      kind: response.meta?.status === "validation" ? "validation" : "error",
      message: firstError?.message ?? response.message ?? "No fue posible cargar los documentos.",
      field: firstError?.field,
      requestId: typeof response.meta?.requestId === "string" ? response.meta.requestId : undefined
    };
  }

  const rows = response.data?.rows ?? [];
  const total = response.meta?.total ?? response.data?.pagination?.total ?? rows.length;

  if (rows.length === 0) {
    return { kind: "empty", total: 0 };
  }

  return { kind: "success", rows, total };
}
```

## Reglas De Paginacion

| Caso | Request | Regla UI |
|---|---|---|
| Tabla paginada normal | `EnablePagination=true`, `Page`, `PageSize` | Usar paginador y total backend. |
| `EnablePagination` omitido | Backend trata como paginado segun comportamiento existente. | Frontend debe enviar explicitamente el valor para evitar ambiguedad en nuevos flujos. |
| Refresco completo | `EnablePagination=false` | No limitar por `PageSize`; usar filas completas para refrescar arbol/lista. |
| Cambio de pagina | Mantener `DocumentRelationScope` y filtros | No reiniciar scope al cambiar pagina. |
| Cambio de scope | Reiniciar `Page=1` | Evita pedir una pagina inexistente despues de reducir el universo. |

## Reglas De Preservacion Entre Pasos

Frontend debe conservar entre recargas, cambios de pagina y refrescos:

- `NombreGabinete`
- `CampoRadicado`
- `Radicado`
- `DocumentRelationScope`
- filtros activos
- ordenamiento activo
- `PageSize`

Frontend debe reiniciar:

- `Page` a `1` cuando cambia `DocumentRelationScope`, `Radicado`, `CampoRadicado`, `NombreGabinete` o filtros estructurados.

Frontend no debe enviar ni calcular:

- `usuarioid`
- `defaulalias`
- SQL, nombres de tabla internos o condiciones raw
- `total`
- `Offset`
- `Limit`
- indicadores internos de `ra_anexos_respuesta`

## Datos Sensibles, Logging Y Persistencia Local

No persistir ni loguear en frontend:

- Bearer token.
- Claims completos del usuario.
- Connection strings o alias internos fuera de telemetria autorizada.
- SQL o condiciones de consulta.
- Contenido documental o bytes de documentos.
- Paths fisicos de archivos.
- Payloads completos en logs de produccion si contienen datos del radicado.

Permitido para telemetria funcional sanitizada:

- Nombre del flujo UI.
- `DocumentRelationScope`.
- `EnablePagination`.
- HTTP status.
- `meta.status`.
- Cantidad de filas recibidas.
- `requestId` si backend lo entrega.

## Evidencia E2E Relevante Para Frontend

La primera verificacion en `http://localhost:5000` no correspondia a la base funcional del caso. La evidencia valida se tomo usando el contexto historico de pruebas existente sobre `https://localhost:7101`.

Datos usados:

| Campo | Valor |
|---|---|
| `NombreGabinete` | `CORRESPO` |
| `CampoRadicado` | `ENLASE` |
| `Radicado` | `2200466700018` |

Resultados con `EnablePagination=false`:

| Scope | HTTP | `success` | `meta.total` | Filas | IDs observados |
|---|---:|---|---:|---:|---|
| `documentsOnly` | 200 | true | 5 | 5 | `9567`, `9568`, `9986`, `9987`, `9988` |
| `includeResponseAttachments` | 200 | true | 7 | 7 | `9567`, `9568`, `9606`, `9986`, `9987`, `9988`, `9989` |
| `responseAttachmentsOnly` | 200 | true | 2 | 2 | `9606`, `9989` |

Resultado con paginacion:

| Scope | Request | HTTP | `meta.total` | `data.pagination.total` | Filas |
|---|---|---:|---:|---:|---:|
| `includeResponseAttachments` | `EnablePagination=true`, `Page=1`, `PageSize=2` | 200 | 7 | 7 | 2 |

Implicacion UI: para refrescos donde debe aparecer el anexo recien almacenado, `EnablePagination=false` evita que la UI oculte la fila por estar fuera de la primera pagina.

## Compatibilidad Y Restricciones

| Tema | Decision |
|---|---|
| Breaking change | No hay breaking change. Si frontend no envia `DocumentRelationScope`, backend usa `documentsOnly`. |
| Contrato envelope | Se conserva `AppResponses<object>`. |
| Ruta API | No cambia. |
| Autenticacion | No cambia. |
| Swagger/OpenAPI | Solo debe reflejar el nuevo campo opcional si se regenera contrato. |
| Campos duplicados | No duplicar `total` en estado local si se puede derivar de `meta.total`/`pagination.total`. |
| Backend-calculated | Frontend no calcula `total`, `Limit`, `Offset` ni pertenencia a `ra_anexos_respuesta`. |
| Fallback silencioso | No cambiar scope automaticamente ante validacion. |
| Persistencia local | No guardar payload completo con radicado en localStorage/sessionStorage salvo politica existente aprobada. |

## Criterios De Aceptacion Frontend

- El consumidor envia `DocumentRelationScope` explicitamente cuando necesita anexos de respuesta.
- El refresco posterior a almacenar documentos/anexos usa `EnablePagination=false` cuando necesita lista completa.
- La tabla usa `meta.total` o `data.pagination.total` para el contador.
- Cambiar scope reinicia `Page=1`.
- Estados `loading`, `success`, `empty`, `validation`, `unauthorized`, `forbidden` y `error` tienen comportamiento definido.
- Errores de validacion se muestran al usuario sin fallback silencioso.
- No se loguean tokens, claims completos, SQL, contenido documental, bytes ni paths fisicos.
