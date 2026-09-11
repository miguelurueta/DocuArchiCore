# SCRUM-395 — Contratos API

## Autenticación y claims

Ambos endpoints requieren `Authorization: Bearer`. El backend obtiene el alias mediante `ICurrentUserService` y evalúa el claim/permiso `gd.manager.gestion`; el cliente no envía claims de alcance.

## Listado

```http
GET /api/instrumentos-archivisticos?soloActivos=true
Authorization: Bearer <token>
```

Respuesta 200:

```json
{
  "success": true,
  "message": "OK",
  "data": [{
    "idInstrumento": 3,
    "nombreInstrumento": "2018",
    "idTipoInstrumento": 1,
    "tipoInstrumento": "TRD",
    "idOrganigrama": 1,
    "activo": true,
    "scopeEfectivo": "GLOBAL"
  }],
  "meta": { "status": "success", "requestId": "<request-id>" },
  "errors": []
}
```

## Detalle

```http
GET /api/instrumentos-archivisticos/3
Authorization: Bearer <token>
```

El objeto `data` contiene los campos del listado y `descripcion`.

## Response

Toda respuesta usa `AppResponses<T>` con `success`, `message`, `data`, `meta.status`, `meta.requestId` y `errors`.

## Codigos HTTP y Codigos Funcionales

| Código | HTTP | Significado |
|---|---:|---|
| `INSTRUMENTO_ID_INVALID` | 400 | Identificador no válido |
| `INSTRUMENTO_SCOPE_UNRESOLVED` | 403 | No se pudo resolver el alcance backend |
| `INSTRUMENTO_NOT_FOUND` | 404 | Inexistente o fuera del scope efectivo |
| `INSTRUMENTO_LIST_FAILED` | 500 | Fallo sanitizado del listado |
| `INSTRUMENTO_READ_FAILED` | 500 | Fallo sanitizado del detalle |

No se admiten `scope`, `organigramaId` ni alias de base de datos como entradas del contrato público.

## Compatibilidad y Sanitizacion

El contrato es aditivo. Las fallas preservan HTTP y código funcional estable; no exponen excepciones, SQL, rutas físicas, tokens, credenciales ni cadenas de conexión. `meta.requestId` permite correlación segura.
