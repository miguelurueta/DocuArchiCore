# SCRUM-411 — Contrato API

## Autenticacion

Bearer JWT obligatorio mediante `[Authorize]`; empresa exclusivamente desde `defaulalias` validado.

## Request

```http
GET /api/gestor-documental/editor/images/{imageUid}/content
Authorization: Bearer {token}
If-None-Match: "{imageUid}"
```

`imageUid` debe ser un GUID; se normaliza a 32 caracteres hexadecimales minúsculos.

## 200

Contenido binario original, nunca JSON/Base64.

```http
Content-Type: image/png | image/jpeg | image/webp
Content-Length: {longitud real}
Content-Disposition: inline
X-Content-Type-Options: nosniff
Cache-Control: private, no-cache
Content-Security-Policy: default-src 'none'; sandbox
ETag: "{imageUid}"
```

## Response

`200` contiene bytes originales; `304` no contiene cuerpo; los errores usan `AppResponses<object?>` JSON.

## Codigos HTTP

Se admiten 200, 304, 400, 401, 403, 404, 409 y 500 según la tabla siguiente.

## Codigos Funcionales

## Estados

| HTTP | Código | Uso |
|---|---|---|
| 304 | — | ETag coincide después de validar acceso/estado |
| 400 | `GD_EDITOR_IMAGE_UID_INVALID` | UID inválido |
| 400 | `GD_EDITOR_IMAGE_CLAIM_INVALID` | claim empresarial inválido |
| 401 | middleware | JWT ausente/inválido/expirado |
| 403 | política | acceso prohibido si una política aplicable lo determina |
| 404 | `GD_EDITOR_IMAGE_NOT_FOUND` | inexistente o eliminada |
| 409 | `GD_EDITOR_IMAGE_STORAGE_UNSUPPORTED` | storage distinto de DB |
| 500 | `GD_EDITOR_IMAGE_CONTENT_INVALID` | duplicidad, bytes o MIME inválidos |
| 500 | `GD_EDITOR_IMAGE_READ_FAILED` | infraestructura |

Los errores incluyen `meta.requestId`, `meta.status`, `errors[].Code` y `errors[].UserMessage` sin detalle técnico.

## Compatibilidad

Upload conserva `StorageTypeCode=db` y `PublicUrl=null`; full-save y resolve no cambian y no incorporan bytes.

## Sanitizacion

SQL, rutas, alias, tokens, passwords, secretos, connection strings, stack trace y `ex.Message` no se exponen al frontend.
