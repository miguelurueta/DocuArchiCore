# Guía técnica para Frontend

## Objetivo

Pintar únicamente la acción declarada por backend, conservando la seguridad y el gate de activación.

## Seguridad

Nunca calcular destinos, rutas o permisos en cliente. Tokens y `requestId` son opacos; no se registran ni se persisten en almacenamiento local.

## Tabla De Flujo

| Estado API | Comportamiento UI |
|---|---|
| 503 policy disabled | No mostrar control y esperar habilitación. |
| 200 close | Mostrar intención y confirmación, sin ejecutar en P00. |
| 200 connector | Consumir exclusivamente preview canónico. |
| Error de negocio | Mostrar `UserMessage` y ofrecer reintento seguro. |

## Request

`GET /api/radicacion/estados/{idEstadoRadicado}/politica-terminacion`, sin body.

## Response

Consumir `success`, `data.mode`, `data.action`, `data.workflow`, `errors[0]` y `meta.requestId`.

## Estados UI

`idle`, `loading`, `disabled`, `available`, `not-available` y `error`.

## Manejo De Errores

Usar `errors[0].UserMessage`. No mostrar `message` técnico. Conservar el `requestId` para soporte.

## Valores Que Frontend Debe Conservar

Sólo el `idEstadoRadicado` de la vista y el `requestId` de la respuesta actual en memoria. No conservar tokens de preview.

## Checklist

- No inferir modo desde campos propios.
- No habilitar acciones con flag apagada.
- No construir URI Workflow.
- Invalidar la política al cambiar el estado seleccionado.

## Consumo

No renderizar controles de terminación mientras la API devuelva `RADICACION_COMPLETION_POLICY_DISABLED`. Esta es la respuesta esperada durante P00.

Cuando se habilite el piloto, la UI debe solicitar la política al seleccionar el radicado y pintar sólo `data.action`. No debe inferir el modo desde el tipo de documento ni construir rutas Workflow por cuenta propia.

## Comportamiento por modo

| Modo | UX permitida |
|---|---|
| `CloseRadication` | Mostrar confirmación. No ejecutar operación hasta que exista el endpoint de comando. |
| `WorkflowConnectorSelection` | Abrir el preview indicado en `workflow.transitionsPreviewUri`. |
| `WorkflowManagedDestination` | Mostrar sólo `workflow.managedDestinationPreview`; el token es opaco. |

No almacenar `previewToken`, no reutilizarlo tras refrescar la pantalla y no mostrar mensajes técnicos. Para cualquier fallo use `errors[0].UserMessage`; incluya `meta.requestId` en la trazabilidad de soporte.
