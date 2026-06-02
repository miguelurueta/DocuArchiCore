# SCRUM-215 - Integracion Frontend Delete StorageEngine (Contrato vigente)

## Endpoint
1. Metodo: `DELETE`
2. Ruta: `/api/gestor-documental/eliminar-documento/{idAlmacen:long}`
3. Query requerido:
   - `nombreGabinete`
   - `sourceModule` (`GD_PRODUCCION`, `WORKFLOW`, `DA_CONSULTA_LIBRE`)

## Claims requeridos
1. `defaulalias`
2. `usuarioid`

## RequestId
1. Header recomendado: `X-Request-Id`.
2. Si no se envia, backend lo genera.
3. Siempre se retorna en `meta.requestId`.

## Contrato de respuesta (backward-compatible)
Se conserva la forma base:
```json
{
  "success": false,
  "message": "texto tecnico resumido",
  "data": null,
  "meta": {
    "Total": 0,
    "Page": 0,
    "PageSize": 0,
    "Status": "business",
    "RequestId": "req-123",
    "RetryAfterMs": null
  },
  "errors": [
    {
      "Type": "Business",
      "Code": "DEL-BIZ-SHARED-ACTIVE",
      "Field": "shared",
      "Message": "El documento tiene relaciones compartidas activas",
      "UserMessage": "El documento tiene relaciones compartidas activas"
    }
  ]
}
```

## Reglas de lectura frontend
1. `message` es tecnico resumido.
2. `errors[].Message` y `errors[].UserMessage` son texto usuario.
3. `errors[].Code` es identificador estable para UX/soporte.

## Mapping HTTP y meta.status
1. `validation` -> `400`
2. `forbidden` -> `403`
3. `not_found` -> `404`
4. `business` -> `409`
5. `error` -> `500`

## Causales clave de negocio
1. `DEL-BIZ-SHARED-ACTIVE`
2. `DEL-BIZ-PRODUCTION-RADICADO-ACTIVE`
3. `DELETE_FORBIDDEN_OWNER`
4. `DELETE_WORKFLOW_BLOCKED`
5. `DELETE_RADICADO_INVENTORY_BLOCKED`

### Nota para `DELETE_WORKFLOW_BLOCKED`
Este codigo puede aparecer por tres causales funcionales:

1. El documento tiene relacion real en `dat_adic_tar{nombreRuta}` y se intento eliminar desde un modulo distinto a `WORKFLOW`.
2. El documento es principal workflow y no existe sustituto valido para reemplazar `ID_IMAGEN`.
3. El documento es principal workflow con sustituto, pero el request no viene desde `sourceModule=WORKFLOW`.

Para UI, el mensaje debe venir de `errors[0].UserMessage`. No debe inferirse solo como "workflow activo".

## Causales físicas/compensación
1. `DEL-FS-COMPENSATION-PERSISTED`
2. `DEL-FS-COMPENSATION-FAILED`
3. `DEL-FS-XML-INDEX-RECONCILE` (evidencia técnica de reconciliación de índice XML)

## Política toast recomendada
1. `400 validation` y `400 business` -> warning.
2. `401` -> warning (sesión/autenticación).
3. `403` -> error.
4. `409 business` -> warning.
5. `500 error` o sin respuesta backend -> error.

## Matriz Front (Code -> Toast)

| Code | HTTP | meta.status | Toast | Mensaje a mostrar |
|---|---:|---|---|---|
| `DELETE_RUNTIME_INVALID` | 400 | `validation` | `warning` | `errors[0].UserMessage` |
| `DELETE_NOT_FOUND` | 404 | `not_found` | `error` | `errors[0].UserMessage` |
| `DELETE_ALREADY_REMOVED` | 409 | `business` | `warning` | `errors[0].UserMessage` |
| `DEL-BIZ-SHARED-ACTIVE` | 409 | `business` | `warning` | `errors[0].UserMessage` |
| `DEL-BIZ-PRODUCTION-RADICADO-ACTIVE` | 409 | `business` | `warning` | `errors[0].UserMessage` |
| `DELETE_FORBIDDEN_OWNER` | 403 | `forbidden` | `error` | `errors[0].UserMessage` |
| `DELETE_WORKFLOW_BLOCKED` | 409 | `business` | `warning` | `errors[0].UserMessage` |
| `DELETE_RADICADO_INVENTORY_BLOCKED` | 409 | `business` | `warning` | `errors[0].UserMessage` |
| `DELETE_EXPEDIENTE_BLOCKED` | 409 | `business` | `warning` | `errors[0].UserMessage` |
| `DELETE_SIGNED_DOCUMENT_BLOCKED` | 409 | `business` | `warning` | `errors[0].UserMessage` |
| `DELETE_SIGNED_VERSIONS_BLOCKED` | 409 | `business` | `warning` | `errors[0].UserMessage` |
| `DELETE_SNAPSHOT_INCONSISTENT` | 409 | `business` | `warning` | `errors[0].UserMessage` |
| `DEL-FS-COMPENSATION-PERSISTED` | 409 | `business` | `warning` | `errors[0].UserMessage` |
| `DEL-FS-COMPENSATION-FAILED` | 500 | `error` | `error` | `errors[0].UserMessage` |
| `DEL-INT-UNEXPECTED` | 500 | `error` | `error` | `message` |

## Fallback estricto recomendado
1. Si existe `errors[0].UserMessage`, usar ese valor.
2. Si no existe `UserMessage`, usar `errors[0].Message`.
3. Si no existe `errors[]`, usar `message`.
4. Nunca mostrar rutas físicas ni stacktrace aunque vengan en `message`.
