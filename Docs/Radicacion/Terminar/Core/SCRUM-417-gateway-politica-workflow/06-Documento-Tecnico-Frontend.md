# Documento técnico frontend

## Objetivo

Documentar que SCRUM-417 no exige cambios frontend y activa la resolución backend ya contratada.

## Seguridad y permisos

Frontend sólo envía el bearer token vigente y el identificador de estado en la ruta. No debe
enviar alias, propietario, usuario Workflow, plantilla, tipo documental ni permisos.

## Tabla De Flujo

| Paso | Request | Response | Acción UI |
|---|---|---|---|
| 1 | GET política con `idEstadoRadicado` | modo y siguiente acción | representar el modo recibido |
| 2 | GET de `transitionsPreviewUri` si existe | opciones Workflow | permitir selección según contrato vigente |
| 3 | comando posterior independiente | resultado propio | revalidar y mostrar resultado |

## Request

`GET /api/radicacion/estados/{idEstadoRadicado}/politica-terminacion`, sin body.

## Response

`AppResponses<RadicationCompletionPolicyDto>`. En modo conector, conservar `workflow.taskId` y usar
exactamente `workflow.transitionsPreviewUri`; no construir la URI a partir de alias.

## Valores Que Frontend Debe Conservar

Debe conservar los valores opacos y referencias entregadas por los endpoints vigentes durante el
paso correspondiente. No debe tratarlos como autorización permanente.

## Estados UI

- Cargando política.
- Selección de conector cuando el modo lo permita.
- Destino gestionado no disponible.
- Acceso denegado, conflicto o error técnico seguro.

## Manejo De Errores

Usar `Code`, `UserMessage` y `requestId`; no interpretar HTTP 200 como éxito si el wrapper indica
falla. No mostrar datos técnicos ni reconstruir permisos en navegador.

## Checklist

- No modificar rutas ni payloads existentes.
- No enviar campos autoritativos nuevos.
- Respetar la URI devuelta por backend.
- Tratar el GET como preview y no como confirmación del comando posterior.
- Reportar `requestId` en soporte.
