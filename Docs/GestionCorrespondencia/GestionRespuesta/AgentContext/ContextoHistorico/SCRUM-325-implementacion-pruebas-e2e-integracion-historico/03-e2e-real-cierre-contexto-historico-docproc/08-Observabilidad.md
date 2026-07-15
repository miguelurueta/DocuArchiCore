# Observabilidad

## Correlacion

La evidencia se correlaciona por:

- `operationId`.
- `idRespuestaRadicado`.
- `usuarioId` inferido desde JWT cuando el claim existe.
- `stableSourceId`.
- `docprocJobId`.
- `ocrJobId` u `officeJobId` cuando aplique.

## Eventos

Contexto Historico registra eventos en:

```text
ra_context_history_context_events
```

Document Processing registra eventos en:

```text
ra_docproc_event
```

## Sanitizacion

La prueba imprime un resumen JSON de conteos. No imprime texto de fragmentos, rutas fisicas, connection strings ni passwords.
