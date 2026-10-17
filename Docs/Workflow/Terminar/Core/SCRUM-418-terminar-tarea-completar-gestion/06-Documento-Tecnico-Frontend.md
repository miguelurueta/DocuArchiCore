# Documento técnico frontend

## 1. Objetivo Frontend

Consumir el preview gestionado y confirmar la terminación sin calcular el destinatario.

## 2. Alcance funcional para UI y seguridad

La UI usa Bearer y permisos existentes. Nunca persiste ni envía usuario, grupo, actividad, respuesta, alias o tabla destino.

## 3. Tabla de flujo Frontend

| Paso | Request | Response | Acción UI |
|---|---|---|---|
| Consultar | `GET .../politica-terminacion` | modo, etiqueta, versiones y token | mostrar confirmación |
| Confirmar | `POST .../terminaciones` + idempotency key | IDs de resultado | cerrar diálogo/refrescar |
| Replay | repetir POST idéntico | mismo resultado, `replayed` | tratar como éxito |

## 4. Contratos por endpoint

El GET no lleva body. El POST envía `tokenVersion` como JSON number, `policyVersion` y `managedDestinationPreviewToken`; el header `Idempotency-Key` debe conservarse durante reintentos del mismo intento. En modo manual, `tokenVersion` se copia exactamente de `GET /api/workflow/tareas/{idTarea}/transiciones`; en modo gestionado, de la política. Nunca se convierte a string ni se calcula en frontend.

## 5. Tabla general de campos

| Campo | Origen | Uso |
|---|---|---|
| `destinationLabel` | GET | texto seguro visible |
| `tokenVersion` | GET, `StateId` activo | copiar como número al POST; controla concurrencia |
| `policyVersion` | GET | copiar al POST |
| `previewToken` | GET | copiar al POST; no inspeccionar |
| `Idempotency-Key` | frontend, una por intención | header estable sólo para reintentos del mismo payload |

## 6. Relación entre pasos y valores que Frontend debe conservar

Los tres valores del preview y la misma clave idempotente se conservan sólo hasta éxito/cancelación. Ante cambio de estado o expiración, solicitar un preview nuevo.

## 7. Reglas de validación y negocio

No mezclar `connectorId` con `managedDestinationPreviewToken`. `tokenVersion`, `managedDestinationPreviewToken` e `Idempotency-Key` tienen validaciones independientes. La etiqueta no es autoritativa. El backend recalcula todo al confirmar.

## 8. Estados UI recomendados

`loading-preview`, `ready`, `confirming`, `success`, `conflict`, `expired` y `error`.

## 9. Manejo de errores

Mostrar `errors[].UserMessage`, registrar `requestId` para soporte y no mostrar `message` técnico sin sanitizar. En 409 refrescar; en token inválido/vencido solicitar preview nuevo.

## 10. Ejemplo End To End

GET devuelve “Carolina … — SECRETARIA GENERAL”; el usuario confirma; POST 200 crea la sucesora y refresca la bandeja.

## 11. Tipos/helpers, checklist de integración y debug

- Tipar ambos modos como unión discriminada.
- Generar UUID para idempotencia por intención.
- Verificar Bearer, flag, route ID, tokenVersion y requestId.
- No guardar previewToken en logs, analytics ni almacenamiento persistente.

## 12. Compatibilidad y restricciones

No hay cambio obligatorio de frontend para la rama manual. No decodificar tokens ni asumir IDs internos.
