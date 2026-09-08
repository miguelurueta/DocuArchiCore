# Observabilidad

## Estado

SCRUM-349 no agrega nuevos logs, metricas ni trazas. Se conserva la observabilidad existente del servicio y del patron `AppResponses<T>`.

## Trazabilidad Conservada

Los errores funcionales mantienen:

- `requestId`
- `fase`
- `meta.Status`
- `Code`
- `UserMessage`
- metadata controlada

## Fase

La fase relevante para SCRUM-349 es `ValidateCamposGuardar`, invocada desde:

- `CrearAsync`
- `ActualizarAsync`

Si se diagnostica un error, asociar el `requestId` con la fase de validacion de metadata dinamica.

## Seguridad

No se registran:

- tokens
- passwords
- connection strings
- SQL sensible con parametros de usuario
- contenido documental sensible
- stack traces hacia cliente

## Diagnostico

Para diagnosticar un bloqueo por obligatorio visible se debe revisar:

- `meta.Status`
- `requestId`
- configuracion de metadata del campo
- `Visible_Campo`
- `Obligatorio_Campo`
- `IDENTI_CAMPO`

Un campo con `Visible_Campo != 1` y `Obligatorio_Campo == 1` ya no debe generar bloqueo por required.
