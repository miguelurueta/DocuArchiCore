# Contratos API

## Autenticación

El endpoint requiere el mecanismo `[Authorize]` existente.

## Claims

El `defaulalias` autenticado selecciona la fuente de lectura; no viene en el
Request.

## Request

Se conserva el Request de SCRUM-353: radicado origen, plantilla destino, tipo
destino, modo y campos de destino actuales. No acepta ID ni configuración de
referencias.

## Response

Cada campo copiable puede incluir de forma aditiva:

```json
{
  "referencia": {
    "rol": "remitente",
    "tipo": "tercero_externo",
    "id": 123,
    "nombreCampoIdDestino": "Destinatario_Externo_id_Dest_Ext"
  }
}
```

## Codigos HTTP

`200` preview válido; `400` request o modo inválido; `401` sin autenticación;
`404` radicado origen inexistente.

## Codigos Funcionales

Una referencia inválida no crea un error funcional: se omite de la Response.

## Compatibilidad

`referencia` es opcional, no reemplaza `valor` y se omite en campos ordinarios.

## Sanitizacion

No se publican tablas, SQL, rutas, claims, secretos ni columnas técnicas por el
contrato.
