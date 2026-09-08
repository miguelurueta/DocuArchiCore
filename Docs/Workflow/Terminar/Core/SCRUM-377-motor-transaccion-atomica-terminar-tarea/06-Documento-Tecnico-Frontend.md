# Documento técnico frontend

## Objetivo

Permitir que la interfaz confirme una transición `Normal` sin intentar decidir permisos,
rutas, destino, alias o consistencia que son responsabilidad exclusiva del servidor.

## Seguridad

Requiere Bearer válido y `IdUsuarioWorkflow` resuelto por backend. Frontend sólo envía el
token de versión y una selección permitida; no guarda `Idempotency-Key`, token de preview
ni body completo en logs o almacenamiento persistente.

## Flujo de pantalla

1. Consultar el preview SCRUM-376 para presentar conectores y reglas; no autoriza cierre.
2. Confirmar con versión observada, selección permitida y una clave por intención.
3. Deshabilitar doble envío. Tras una falla de red, reusar clave y payload para replay.
4. En 200 refrescar detalle; en 409 recargar contexto; en 503 no afirmar que terminó.

## Tabla De Flujo

| Paso | Acción UI | Request / Response | Estado UI |
|---|---|---|---|
| 1 | Consultar preview | contrato SCRUM-376 de sólo lectura | cargando / selección disponible |
| 2 | Confirmar | `POST` con `tokenVersion` y una selección | botón bloqueado |
| 3 | Reintentar red | mismo body y misma clave | reenviando |
| 4 | Procesar resultado | `AppResponses<CompleteWorkflowTaskResponseDto>` | éxito, conflicto o indisponible |

## Request

Ruta: `POST /api/workflow/tareas/{idTarea}/terminaciones`. Header obligatorio:
`Idempotency-Key`. Body manual: `{ "tokenVersion": 12, "idConector": 52 }`; body
gestionado: `{ "tokenVersion": 12, "policyVersion": "v1", "managedDestinationPreviewToken": "..." }`.
No mezclar las dos formas ni enviar campos desconocidos.

## Response

Éxito: `data.idTareaCerrada`, `data.idTareaSucesora`, `data.radicacionActualizada`,
`data.modoConsistencia` e `data.idAuditoria`; `meta.status` es `completed` o `replayed`.
Error: `success=false`, `errors[0].Code`, `errors[0].UserMessage` y `meta.requestId`.

## Estados UI

Inicial, cargando preview, selección inválida, enviando, éxito, replay, conflicto
recuperable (409), reglas no satisfechas (422), sin permiso (403), no disponible (503) y
error técnico (500). En 503 y 500 no mostrar la tarea como terminada.

## Manejo De Errores

400 corrige el formulario; 403 oculta o deshabilita la acción; 404/409 recargan el
contexto; 422 presenta requisitos; 503 permite reintento posterior; 500 ofrece el
`requestId` a soporte sin presentar detalles internos.

## Valores Que Frontend Debe Conservar

Mientras el envío o reintento esté activo: `idTarea`, `tokenVersion`, la única forma de
selección, body serializado sin cambios e `Idempotency-Key`. Debe descartarlos tras éxito
confirmado, cancelación explícita o una corrección que cambie el body.

## Checklist

- Adjuntar `Authorization` e `Idempotency-Key`.
- Deshabilitar doble clic y no generar una clave nueva para el mismo reintento.
- No enviar usuario, ruta, destino, alias, hash ni decisión de consistencia.
- Renderizar `errors[].UserMessage`, no `message` técnico como HTML.
- Refrescar la tarea sólo tras 200; en 503 conservar estado incierto.

## Límites de confianza

El cliente no construye `IdUsuarioWorkflow`, ruta, sucesora, estado DA, hash ni permisos.
Los tokens de preview se revalidan en servidor. No registrar key, token ni cuerpo completo.
