# Documento Tecnico Frontend

## Objetivo Frontend

Consumir Consulta Previa Radicado como flujo moderno React: estructura, tabla, detalle, preparacion de copia y acciones de relacion sin depender de WebForms.

## Alcance Funcional Para UI

- Construir filtros y columnas dinamicas desde metadata de plantilla.
- Consultar radicados en AppTable con paginacion, filtros especificos y busqueda general.
- Mostrar detalle de un radicado seleccionado.
- Preparar copia de datos entre radicados compatibles.
- Ejecutar relacion o anexo a expediente solo cuando backend confirme permisos y compatibilidad.

## Seguridad Y Permisos

- Todos los endpoints requieren Bearer token por `[Authorize]`.
- Backend resuelve `defaulalias` y `usuarioid` desde claims; frontend no debe enviarlos como sustituto de seguridad.
- Las acciones `anexar-expediente` y `relacionar` dependen de permiso backend; frontend puede ocultar botones, pero la autorizacion definitiva es del API.
- El cliente debe conservar `requestId` de errores para soporte.

## Tabla De Flujo Frontend

| Paso | Endpoint | Entrada UI | Salida Backend | Uso UI |
|---|---|---|---|---|
| 1 | `GET plantillas/{idPlantilla}/estructura` | plantilla, tipo | campos fijos/dinamicos | Construir filtros y columnas. |
| 2 | `POST query` | paginacion, filtros, search | `DynamicUiTableDto` | Renderizar AppTable. |
| 3 | `GET {radicado}/detalle` | radicado, plantilla, tipo | detalle vertical | Panel de inspeccion. |
| 4 | `POST copiar-datos` | origen/destino/modo | campos copiables | Previsualizar copia. |
| 5 | `POST anexar-expediente` | origen/destino/modo/confirmar | confirmacion o aplicacion | Modal de confirmacion. |
| 6 | `POST relacionar` | origen/destino/modo/tipoRelacion/confirmar | relacion aplicada o duplicado evitado | Estado de accion. |

## Contratos Por Endpoint

| Endpoint | Request UI | Response UI |
|---|---|---|
| `GET plantillas/{idPlantilla}/estructura` | `idPlantilla`, `tipo` | campos fijos, campos dinamicos, columnas y capacidades. |
| `POST query` | `page`, `pageSize`, filtros, `search` | columnas, filas, total, pagina actual. |
| `GET {radicado}/detalle` | `radicado`, `idPlantilla`, `tipo` | detalle normalizado, campos destacados y acciones disponibles. |
| `POST copiar-datos` | radicado origen, destino, modo | campos mapeados, no mapeados, requiere confirmacion. |
| `POST anexar-expediente` | origen, expediente, confirmacion | resultado aplicado o conflicto. |
| `POST relacionar` | origen, destino, tipo relacion, modo, confirmacion | relacion aplicada o duplicado evitado. |

## Tabla General De Campos

| Campo | Tipo | Fuente | Uso UI |
|---|---|---|---|
| `idPlantilla` | number | selector/contexto | Determina metadata y campos dinamicos. |
| `tipo` | string | contexto | Distingue entrante/saliente cuando aplique. |
| `radicado` | string | fila seleccionada/busqueda | Identifica detalle y acciones. |
| `search` | string | input global | Busqueda general sobre campos configurados. |
| `filters` | object | formulario | Filtros especificos por campo fijo o dinamico. |
| `modo` | string | UI accion | `agrega` o `remplaza` segun operacion. |
| `confirmar` | boolean | modal | Evita aplicar acciones sin confirmacion explicita. |

## Relacion Entre Pasos

La estructura alimenta la tabla y define que filtros/columnas puede renderizar frontend. La tabla entrega `radicado`; ese valor alimenta detalle, copia y acciones. La preparacion de copia o relacion puede responder con confirmacion requerida; frontend debe esperar confirmacion antes de repetir la llamada aplicativa.

## Valores Que Frontend Debe Conservar

- `idPlantilla`
- `tipo`
- `radicado`
- `requestId` para soporte
- campos canonicos de estructura para mapear detalle/copia
- `modo` seleccionado por el usuario: `agrega` o `remplaza`

## Reglas De Validacion Y Negocio

- No enviar nombres de tabla, SQL, alias internos ni campos no retornados por estructura.
- No intentar relacionar sin radicado origen/destino valido.
- No aplicar accion cuando backend retorna confirmacion pendiente.
- No reintentar automaticamente ante conflicto 409.
- No depender de identificadores WebForms legacy.

## Estados UI

| Estado | Regla |
|---|---|
| Loading | Mostrar mientras el endpoint responde. |
| Empty | Tabla sin registros o detalle no encontrado. |
| Validation | Mostrar `UserMessage` y campo si `errors[].Field` existe. |
| Forbidden | Ocultar/deshabilitar acciones sin permiso; mostrar mensaje si backend retorna 403. |
| Conflict | Para duplicados, mostrar resultado controlado y no reintentar automaticamente. |
| Technical error | Mostrar mensaje generico con `requestId`; no exponer SQL ni rutas. |

## Manejo De Errores

| HTTP | Escenario | Accion UI |
|---|---|---|
| 400 | Request invalido o claim requerido ausente | Mostrar validacion y bloquear accion. |
| 401 | Token ausente/invalido | Redirigir a autenticacion o refrescar sesion. |
| 403 | Permiso insuficiente | Ocultar accion y mostrar mensaje funcional. |
| 404 | Radicado/expediente no encontrado | Mostrar estado vacio/no encontrado. |
| 409 | Duplicidad o conflicto controlado | Informar conflicto; no reintentar automaticamente. |
| 500 | Error tecnico sanitizado | Mostrar mensaje generico y `requestId`. |

## Ejemplos End To End

- Estructura real: `idPlantilla=67`, `tipo=entrante`, 17 campos.
- Query real: `total=783`, 5 filas, 18 columnas.
- Filtro dinamico y busqueda general: valor `892002`, 5 filas.
- Detalle real: `radicado=2600466700062`, `idRadicado=954`, 17 campos.
- Acciones reales: relacion entre `2500466700033` y `2500496700032`, duplicado evitado y limpieza aplicada.

## Tipos/Helpers Frontend

```ts
type AppResponse<T> = {
  success: boolean;
  message: string;
  data: T;
  errors?: Array<{ type?: string; code?: string; message?: string; userMessage?: string; field?: string }>;
  meta?: { Status?: string; RequestId?: string };
};
```

## Checklist De Integracion Y Debug

- Validar token Bearer activo.
- Confirmar `idPlantilla` y `tipo` antes de cargar estructura.
- Revisar que columnas de AppTable provengan de estructura y no de hardcode.
- Conservar `requestId` para soporte.
- Confirmar accion aplicativa solo despues de preview/confirmacion.
- Verificar que errores 409 no generen reintentos automaticos.

## Compatibilidad Y Restricciones

No consumir ni generar:

- `CheckBox_val_remplaza`
- `CheckBox_val_agrega`
- `Button_Asignar_relacionado_expediente`
- `Button_Asignar_radicado_relacionado`
- `UpdatePanel`
- `__doPostBack`
- `FindControl`

El contrato moderno es JSON tipado con `AppResponses<T>`.
