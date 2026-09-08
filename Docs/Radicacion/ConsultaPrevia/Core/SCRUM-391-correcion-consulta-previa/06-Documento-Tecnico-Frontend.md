# Documento técnico frontend

## Objetivo

Aplicar el preview de SCRUM-391 al borrador destino sin perder el comportamiento
de SCRUM-353.

## Seguridad

El frontend usa el token actual y no construye aliases, IDs técnicos ni SQL.

## Tabla De Flujo

| Paso | Acción UI |
|---|---|
| 1 | Solicita el preview existente. |
| 2 | Muestra campos y confirmación de sobrescritura. |
| 3 | Si existe `referencia`, conserva el objeto completo para el campo especial. |
| 4 | Aplica todo el preview al borrador de manera atómica tras confirmar. |

## Request

No cambia respecto a SCRUM-353.

## Response

`referencia` es opcional. Para `remitente` y `destinatario`, usar `rol`, `tipo`,
`id` y `nombreCampoIdDestino`; para otros campos no inferir una referencia.

## Estados UI

Cargando preview, requiere confirmación, aplicado, error de validación y no
autorizado.

## Manejo De Errores

Mantener el borrador ante `400`, informar origen no encontrado en `404` y
solicitar autenticación en `401`.

## Valores Que Frontend Debe Conservar

`valor`, mapeo existente, `referencia` completa cuando exista y decisión de
sobrescritura del usuario.

## Checklist

- No enviar ID, alias ni campo técnico.
- No reemplazar el valor visible por el ID.
- No asumir `referencia` en campos normales.
