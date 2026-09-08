# Contratos API

## Compatibilidad

No se espera cambiar el contrato publico de edicion de tercero. El payload parcial o completo existente debe seguir siendo valido.

## Request

El request de edicion conserva:

- `idScript`
- identificador del registro
- `campos`
- datos de confirmacion de homonimia si ya existen por SCRUM-359

## Autenticacion

El endpoint mantiene `[Authorize]` y validacion de usuario/claims existente.

## Claims

Claim esperado:

- permiso real de editar tercero/remitente segun `ITercerosPlantillaValidacionPermissionService`
- alias/usuario requerido por el flujo actual de Radicacion

## Response Exitosa

Cuando solo cambia un campo no participante de reglas:

- HTTP `200` segun contrato vigente de edicion exitosa
- `success = true`
- `meta.Status` de exito existente
- no debe retornar `TERCEROS_HOMONIMIA_REQUIERE_REVISION`

## Response Homonimia

Cuando cambia un campo participante de homonimia y hay candidatos:

- HTTP `409` segun contrato vigente
- `meta.Status = TERCEROS_HOMONIMIA_REQUIERE_REVISION`
- candidatos en `data.Homonimia` y/o estructura compatible vigente

## Codigos HTTP

| HTTP | Caso |
|---|---|
| 200 | Edicion exitosa |
| 400 | Request invalido o confirmacion invalida |
| 401/403 | Usuario no autenticado o sin permiso |
| 404 | Registro no encontrado si el contrato vigente lo usa |
| 409 | Duplicidad fuerte u homonimia requiere revision |
| 500 | Error tecnico sanitizado |

## Codigos Funcionales

| Codigo | Caso |
|---|---|
| `TERCEROS_HOMONIMIA_REQUIERE_REVISION` | Cambio de campo participante encontro homonimia |
| `TERCEROS_HOMONIMIA_CONFIRMACION_INVALIDA` | Confirmacion no corresponde a candidatos detectados |
| `TERCEROS_HOMONIMIA_CONFIRMADA` | Edicion permitida tras revision |
| `TERCEROS_DUPLICIDAD_DETECTADA` | Duplicidad fuerte |
| Codigo vigente de exito | Edicion de campo no participante persistida |

## Response Error

Todo error publico debe mantener:

- `AppResponses<T>`
- `requestId`
- `Code`
- `UserMessage`
- sanitizacion de mensaje tecnico

Prohibido exponer `ex.Message` crudo, SQL, rutas fisicas, tokens, passwords o connection strings.
