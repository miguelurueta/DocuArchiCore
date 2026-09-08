## Campos Observables

| Campo | Fuente |
|---|---|
| `requestId` | `HttpContext.TraceIdentifier` o GUID |
| `meta.Status` | Service |
| `Code` | Error funcional |
| `UserMessage` | Error funcional |
| `idEstadoRadicado` | Route |
| `estadoAnterior` | Response success |
| `estadoActual` | Response success |

## Politica De Sanitizacion

El service y repository no retornan SQL, tokens, passwords, connection strings, stack traces ni contenido documental. Los errores tecnicos se normalizan como `Error sanitizado` cuando contienen patrones sensibles.

## Operacion

Nombre funcional: `RadicacionPendientes.EnviarPendiente`.

La version actual deja evidencia en contrato `AppResponses` y tests. Si se agrega logging estructurado en una iteracion posterior, debe incluir `requestId`, `durationMs`, `errorCode`, `metaStatus`, `idEstadoRadicado`, `estadoAnterior` y `estadoActual`, sin registrar datos sensibles.
