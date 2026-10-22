# Observabilidad

## Eventos y log

`CrearExpedienteUseCase.ExecuteAsync` registra éxito con nivel Information y fallo con Error; una denegación por excepción de autorización usa Warning. El log funcional persistido usa `desc_op = CREA EXPEDIENTE`.

## Campos

| Campo | Fuente | Uso |
|---|---|---|
| `requestId` | `HttpContext.TraceIdentifier` | correlación HTTP/aplicación |
| `UsuarioId` | claim autenticado | actor, nunca cuerpo |
| `fase` / `Stage` | caso de uso | `authorize`, `scope`, `retention`, `lookup`, `transaction`, `completed` |
| `DurationMs` | `Stopwatch` | duración total observada |
| `ErrorCode` | catálogo | clasificación segura |
| `MetaStatus` | catálogo | estado estable del contrato |

## Sanitización de error

El contrato no expone excepción, SQL, rutas, stack trace, tokens ni connection strings. El contexto técnico seguro disponible se entrega en `meta.Metadata` y en el evento estructurado correlacionado. La cadena original se conserva en memoria; no se pasa al logger ni se serializa. `AppResponses` conserva código público, `UserMessage` y `RequestId`.

## Implementación relacionada: SCRUM-426

El detalle de diagnóstico seguro se documenta en su [carpeta propia](../SCRUM-426-expediente-corregir-control-error/08-Observabilidad.md).
