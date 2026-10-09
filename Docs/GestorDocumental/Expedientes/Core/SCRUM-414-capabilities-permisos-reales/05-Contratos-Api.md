# Contrato API

## Endpoint

### Request y claims

El request no contiene payload. Los claims `gd.exp.registrar`, `gd.exp.editar` y `gd.manager.gestion` se leen del principal autenticado.

| Verbo | Ruta completa | Autorización | Entrada | Salida |
|---|---|---|---|---|
| GET | `/api/gestion-expedientes/capabilities` | JWT mediante `[Authorize]` | Sin body, query ni parámetros de ruta | `AppResponses<ExpedienteCapabilitiesDto>` |

## Respuesta 200 — alcance restringido

```json
{
  "success": true,
  "message": "OK",
  "data": {
    "puedeConsultar": true,
    "puedeRelacionar": true,
    "puedeCrear": true,
    "puedeEditar": false,
    "puedeVerInstrumentosGlobales": false,
    "scopeInstrumentos": "AREAS_AUTORIZADAS"
  },
  "meta": {
    "Total": 1,
    "Status": "success",
    "RequestId": "..."
  },
  "errors": []
}
```

## Respuesta 200 — gestor global

```json
{
  "success": true,
  "message": "OK",
  "data": {
    "puedeConsultar": true,
    "puedeRelacionar": true,
    "puedeCrear": true,
    "puedeEditar": true,
    "puedeVerInstrumentosGlobales": true,
    "scopeInstrumentos": "GLOBAL"
  },
  "meta": {
    "Total": 1,
    "Status": "success",
    "RequestId": "..."
  },
  "errors": []
}
```

## Codigos HTTP y Codigos Funcionales

| HTTP | Código | Cuándo |
|---:|---|---|
| 400 | `EXPEDIENTE_CAPABILITIES_CONTEXT_INVALID` | No se resuelve usuario o alias |
| 401 | No aplica | El middleware rechaza una solicitud sin autenticación |
| 403 | `EXPEDIENTE_CAPABILITIES_SCOPE_UNRESOLVED` | La política no puede autorizar/resolver el scope |
| 500 | `EXPEDIENTE_CAPABILITIES_UNEXPECTED_ERROR` | Fallo no previsto, con detalle sanitizado |

La envoltura y `data` se serializan en camelCase. En la configuración real vigente, las propiedades internas de `meta` y `errors` conservan PascalCase. Esta asimetría se documenta como compatibilidad observada; no se cambia en SCRUM-414.

## Sanitizacion

La response de error conserva requestId y mensajes públicos estables, pero elimina SQL, credenciales, tokens, connection strings, stack traces y rutas físicas.

## Compatibilidad

El frontend no debe enviar alias, usuario, permisos ni scope. Si se modifica el perfil del usuario, debe renovarse la sesión/JWT antes de esperar claims distintos. Las capacidades son una guía de interfaz; cada operación sigue aplicando su autorización propia en backend.

