# Documento técnico frontend

## Objetivo

Documentar el consumo compatible del endpoint; SCRUM-379 no requiere cambios visuales obligatorios.

## Seguridad

Frontend conserva Bearer JWT e `Idempotency-Key`. No debe enviar `tipo`, actividad final, usuario, grupo, alias, operación ni reapertura.

## Tabla de flujo

| Paso | Request | Response | Estado UI |
|---|---|---|---|
| Confirmar terminación | `tokenVersion`, `idConector` | `completed` | bloquear doble envío |
| Final completado | mismo contrato | `tipo=Final`, `idTareaSucesora=null`, `idEstadoCreado` | retirar tarea de bandeja |
| Replay | misma clave y payload | `replayed`, mismo data | tratar como éxito |
| Error | contrato de error | `Code`, `UserMessage`, `requestId` | mensaje seguro y reintento según código |

## Request

El body existente no cambia. La clave idempotente debe mantenerse durante reintentos de la misma acción.

## Response

Usar `idEstadoCreado` como identidad neutral. `idTareaSucesora` solo debe interpretarse en Normal y será nulo en Final.

## Estados UI

`loading`, `completed`, `replayed`, `configuration-error`, `conflict` y `unexpected-error`. No inferir Final antes de recibir respuesta.

## Manejo de errores

Mostrar `UserMessage`, conservar `requestId` para soporte y ramificar por `Code`; nunca presentar detalles técnicos.

## Valores que frontend debe conservar

`idTarea`, `tokenVersion`, `idConector`, `Idempotency-Key`, `requestId`, `tipo` e `idEstadoCreado`.

## Checklist

- [x] Request sin campos terminales.
- [x] `idTareaSucesora` nullable.
- [x] Replay tratado como éxito.
- [x] Errores sanitizados.
- [x] Sin cambio visual obligatorio.

