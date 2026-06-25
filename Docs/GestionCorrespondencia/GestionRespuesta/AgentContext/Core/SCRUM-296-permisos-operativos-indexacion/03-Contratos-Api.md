# Contratos API

## Ruta Base

```text
api/GestionCorrespondencia/respuestas/contexto-historico/indexacion
```

## Seguridad Comun

Todos los endpoints requieren:

- `[Authorize]`
- Claim `defaulalias`
- Claim `usuarioid`
- Claim de permiso con tipo `perm`

No se aceptan como autorizacion final:

- `permission`
- `permissions`
- `role`
- `rol`
- `admin`
- `gd.manager.configuracion`
- `ctx-hist-index-admin`

## Matriz De Permisos

| Metodo | Endpoint | Permisos validos |
|---|---|---|
| `GET` | `/estado` | `gcor.ctxhist.index.estado` o `gcor.ctxhist.index.operar` |
| `POST` | `/reindexar` | `gcor.ctxhist.index.reindexar` o `gcor.ctxhist.index.operar` |
| `POST` | `/backfill` | `gcor.ctxhist.index.operar` |
| `POST` | `/reconciliar` | `gcor.ctxhist.index.operar` |
| `POST` | `/reintentar-fallidos` | `gcor.ctxhist.index.operar` |
| `POST` | `/extraer-documentos` | `gcor.ctxhist.index.operar` cuando el endpoint exista |

## Error De Permisos

HTTP:

```text
403 Forbidden
```

Codigo funcional:

```text
CTX_HIST_INDEX_FORBIDDEN
```

Respuesta:

```json
{
  "success": false,
  "message": "Permiso tecnico requerido",
  "data": null,
  "meta": {
    "status": "forbidden",
    "requestId": "..."
  },
  "errors": [
    {
      "type": "Authorization",
      "code": "CTX_HIST_INDEX_FORBIDDEN",
      "field": "permission",
      "message": "Permiso tecnico requerido",
      "userMessage": "No tiene permisos para operar la indexacion del contexto historico."
    }
  ]
}
```

## Renovacion De JWT

Despues de aplicar el SQL y activar una columna del perfil, el usuario debe hacer login nuevo. Un token emitido antes del cambio no contiene los claims nuevos.
