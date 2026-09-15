# Documento tecnico Frontend

## Objetivo
Consumir `POST /api/correo/enviar` desde un cliente autorizado.

## Seguridad
Enviar Bearer valido; el alias se obtiene del claim y no se envia como campo de confianza.

## Tabla de flujo
| Estado | HTTP | Accion |
|---|---:|---|
| Exito | 200 | Mostrar confirmacion y conservar identificadores |
| Validacion/autorizacion | 400/401 | Mostrar UserMessage |
| Conflicto | 409 | Informar conflicto de idempotencia |
| Dependencia | 503 | Permitir reintento controlado |
| Tecnico | 500 | Mostrar mensaje seguro y conservar requestId |

## Request
JSON `SolicitudEnvioCorreoDto`; header opcional `x-request-id`.

## Response
`AppResponses<RespuestaEnvioCorreoDto>` con `success`, `message`, `data`, `meta` y `errors`.

## Estados UI
Idle, Enviando, Exito, Error y Reintento.

## Manejo de errores
Usar `errors[].UserMessage` y `meta.RequestId`; nunca mostrar payload o ex.Message.

## Valores que Frontend debe conservar
`requestId`, `xRequestId`, `MessageId`, `CorrelationId`, `IdEmailOutbox` e `IdempotencyKey` cuando estén disponibles.

## Checklist
Autorizacion, body valido, x-request-id correlacionable, UserMessage visible y no exposición de secretos.
