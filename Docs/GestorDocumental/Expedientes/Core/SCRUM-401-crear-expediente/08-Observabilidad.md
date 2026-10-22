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

## SCRUM-426 — diagnóstico seguro

| Destino | Datos observables |
|---|---|
| HTTP / `meta` | RequestId; Metadata con Stage/Operation conocidos, TechnicalCode y TechnicalDetail controlados (máximo 300). Flags de rollback/compensación solo si fallan. |
| Evento estructurado | RequestId, UsuarioId solo cuando resuelto, Stage, Operation, TechnicalCode, TechnicalDetail, DurationMs, ErrorCode, MetaStatus, RollbackFailed, CompensationFailed, CleanupFailed. |
| Memoria interna | Causa original y causas secundarias; no constituyen contenido autorizado para logs. |

El caso de uso no envía `Exception`, `ex.Message`, SQL ni rutas al logger. La proyección selecciona descripciones controladas antes del truncado; no intenta limpiar texto arbitrario mediante regex. Las pruebas verifican el argumento Exception del logger, entradas hostiles anidadas y marcadores después del carácter 300. [http-cleanup.json](evidencias/scrum426/http-cleanup.json) acredita misma correlación HTTP/log con fallo principal de commit y fallos secundarios.

Se ejecutó HTTP con Environment=Production y sin Console. No depende de stdout ni páginas de excepción. No se modificó IIS ni se reprodujo el incidente remoto histórico.
