# SCRUM-303 - Observabilidad

## Objetivo

Permitir trazabilidad de la consulta de tipologias documentales sin exponer datos sensibles, SQL, tokens ni contenido documental.

## Correlacion

El `requestId` se toma desde `HttpContext.TraceIdentifier` en el controller y se propaga a service y repository.

Si el `requestId` llega vacio al factory, se genera un GUID sin guiones.

## Logs por capa

### Controller

| Stage | Nivel | Evento | Campos |
|---|---|---|---|
| `api.start` | Information | Request recibido | `requestId`, `contexto` |
| `api.claims` | Warning | Falta `defaulalias` | `requestId`, `field` |
| `api.result` | Warning | Service retorna error | `requestId`, `usuarioId`, `contexto`, `alias`, `metaStatus` |
| `api.result` | Information | Service retorna success | `requestId`, `usuarioId`, `contexto`, `alias`, `metaStatus`, `rows` |

### Service

| Stage | Nivel | Evento | Campos |
|---|---|---|---|
| `service.validation` | Warning | Parametro faltante | `requestId`, `usuarioId`, `contexto`, `alias`, `errorCode` |
| `service.repository` | Information | Inicio de consulta | `requestId`, `usuarioId`, `contexto`, `alias` |
| `service.result` | Information | Resultado funcional | `requestId`, `usuarioId`, `contexto`, `alias`, `durationMs`, `metaStatus`, `rows` |
| `service.exception` | Error | Falla no controlada | `requestId`, `usuarioId`, `contexto`, `alias`, `durationMs`, `errorCode` |

### Repository

| Stage | Nivel | Evento | Campos |
|---|---|---|---|
| `repository expediente query` | Information | Consulta expediente | `requestId`, `contexto`, `alias`, `found` |
| `repository query` | Information | Consulta dropdown | `requestId`, `contexto`, `alias`, `rows` |

## AppMeta

El service retorna:

```csharp
new AppMeta
{
    Status = "success" | "empty" | "error",
    RequestId = effectiveRequestId,
    Total = data.Count
}
```

## Datos permitidos en logs

- `requestId`
- `usuarioId`
- `contexto`
- `alias`
- `stage`
- `durationMs`
- `errorCode`
- `metaStatus`
- cantidad de filas

## Datos prohibidos en logs

- Tokens.
- Claims completos.
- Passwords.
- Cookies.
- Connection strings.
- SQL completo.
- Stack traces en mensajes publicos.
- Contenido documental.
- Datos personales innecesarios.

## Sanitizacion de errores publicos

`TipologiasDocumentalesErrorResponseFactory.Sanitize` remueve:

| Tipo | Tratamiento |
|---|---|
| SQL | `[sql]` |
| Ruta Windows | `[path]` |
| Stack trace | `[stacktrace]` |
| Secretos | `[secret]` |
| Mensajes largos | Trunca a 300 caracteres |

## Alertas recomendadas

| Condicion | Severidad | Accion |
|---|---|---|
| Alto volumen de `TIPDOC-VAL-CONTEXT-INVALID` | Warning | Revisar integracion frontend |
| `TIPDOC-DB-QUERY-FAILED` recurrente | Error | Revisar alias/base/tablas |
| `meta.status=empty` alto en un contexto | Warning | Revisar parametrizacion TRD |

## Brechas conocidas

- No se implemento timer dedicado tipo `StorageStageTimer`; se usa `Stopwatch` en service para `durationMs`.
- El controller no mapea aun `HttpStatus` desde catalogo para errores de infraestructura; documentado como mejora posible.
