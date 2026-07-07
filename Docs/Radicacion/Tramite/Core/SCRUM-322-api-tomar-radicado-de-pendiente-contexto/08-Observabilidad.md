# Observabilidad

## Campos

| Campo | Fuente |
|---|---|
| `requestId` | `HttpContext.TraceIdentifier` o GUID. |
| `durationMs` | `Stopwatch` del service. |
| `metaStatus` | `ok` o `ERROR`. |
| `idEstadoRadicado` | Route y response. |
| `idTareaWorkflow` | Request, fila o workflow creado. |
| `workflowFueCreado` | Metadata operativa. |

## Sanitizacion

Los errores publicos incluyen `Code`, `UserMessage` y `requestId`. El service y repository sanitizan mensajes que contengan SQL, passwords, bearer tokens o trazas.

## No Se Registra

- JWT o Authorization.
- Passwords.
- Connection strings.
- SQL sensible.
- Contenido documental.
