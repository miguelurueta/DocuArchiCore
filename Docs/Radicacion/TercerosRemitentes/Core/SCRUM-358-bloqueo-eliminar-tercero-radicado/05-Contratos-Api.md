# Contratos API

## DELETE /api/PlantillaRadicado/terceros/{idRegistro}

El contrato HTTP no cambia frente a SCRUM-335.

Autenticacion: Bearer token.
Claim requerido: `defaulalias`.
Permiso requerido: `ra.interna.tercero.eliminar`.
Controller: `TercerosPlantillaValidacionController.Eliminar`.
Response wrapper: `AppResponses<TerceroOperacionResponseDto>`.

Request route:

```json
{
  "idRegistro": 10
}
```

Request body:

```json
{
  "idScript": 794
}
```

Response wrapper:

```text
AppResponses<TerceroOperacionResponseDto>
```

## Bloqueo Por Radicacion

Cuando una plantilla dinamica de radicacion contiene `Destinatario_Externo_id_Dest_Ext = idRegistro`, el response es funcionalmente fallido:

```json
{
  "success": false,
  "message": "No se puede eliminar el tercero/remitente porque ya esta relacionado con radicados.",
  "data": null,
  "meta": {
    "status": "TERCEROS_ELIMINAR_HAS_PLANTILLA_REFERENCES",
    "requestId": "trace-id"
  },
  "errors": [
    {
      "code": "TERCEROS_ELIMINAR_HAS_PLANTILLA_REFERENCES",
      "userMessage": "No se puede eliminar el tercero/remitente porque ya esta relacionado con radicados."
    }
  ]
}
```

## Codigos HTTP

| HTTP | Condicion | Resultado |
|---|---|---|
| 200 | Eliminacion exitosa | `success=true` con `rowTom` |
| 400 | Validacion funcional o bloqueo por referencia | `success=false` con `Code` y `UserMessage` |
| 500 | Error tecnico controlado | `success=false` sanitizado |

## Codigos Funcionales

| Codigo | Escenario |
|---|---|
| `TERCEROS_ELIMINAR_VALIDATION` | Request invalido |
| `TERCEROS_ELIMINAR_CLAIM_REQUIRED` | Falta claim `defaulalias` |
| `TERCEROS_ELIMINAR_FORBIDDEN` | Falta permiso `ra.interna.tercero.eliminar` |
| `TERCEROS_ELIMINAR_NOT_FOUND` | Registro no encontrado |
| `TERCEROS_ELIMINAR_DUPLICATED_PK` | Primary key duplicada |
| `TERCEROS_ELIMINAR_HAS_GUIAS_ENVIO` | Existe guia relacionada |
| `TERCEROS_ELIMINAR_HAS_PLANTILLA_REFERENCES` | Existe radicacion con `Destinatario_Externo_id_Dest_Ext` |
| `TERCEROS_ELIMINAR_HAS_RADICACION_RELATION` | Existe relacion en tabla puente |
| `TERCEROS_ELIMINAR_REPOSITORY_ERROR` | Error controlado de persistencia |
| `TERCEROS_ELIMINAR_UNEXPECTED` | Error inesperado sanitizado |

## Sanitizacion

El response no debe exponer SQL, rutas fisicas, connection strings, tokens, stack traces ni `ex.Message` crudo.

## Compatibilidad Frontend

`rowTom` solo se retorna en eliminacion exitosa. Si el delete queda bloqueado, el frontend debe conservar la opcion en el selector.
