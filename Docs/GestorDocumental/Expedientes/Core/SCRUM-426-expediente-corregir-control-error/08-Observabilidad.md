# Observabilidad — SCRUM-426

| Destino | Datos observables |
|---|---|
| HTTP / `meta` | RequestId; Metadata con Stage/Operation conocidos, TechnicalCode y TechnicalDetail controlados (máximo 300). Flags de rollback/compensación solo si fallan. |
| Evento estructurado | RequestId, UsuarioId solo cuando resuelto, Stage, Operation, TechnicalCode, TechnicalDetail, DurationMs, ErrorCode, MetaStatus, RollbackFailed, CompensationFailed, CleanupFailed. |
| Memoria interna | Causa original y causas secundarias; no constituyen contenido autorizado para logs. |

El caso de uso no envía `Exception`, `ex.Message`, SQL ni rutas al logger. La proyección selecciona descripciones controladas antes del truncado; no intenta limpiar texto arbitrario mediante regex. Las pruebas verifican el argumento Exception del logger, entradas hostiles anidadas y marcadores después del carácter 300. [http-cleanup.json](evidencias/scrum426/http-cleanup.json) acredita misma correlación HTTP/log con fallo principal de commit y fallos secundarios.

Se ejecutó HTTP con Environment=Production y sin Console. No depende de stdout ni páginas de excepción. No se modificó IIS ni se reprodujo el incidente remoto histórico.
