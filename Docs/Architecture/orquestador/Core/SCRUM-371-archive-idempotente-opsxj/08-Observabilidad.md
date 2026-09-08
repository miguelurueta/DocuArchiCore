# Observabilidad enterprise

Cada fase conserva `flowRunId`, fase, `durationMs`, estado y fuente en
`flow-metrics.json`. Los logs registran requestId cuando existe contexto de
solicitud, `errorCode`, `metaStatus`, issue, cambio, PR y SHA.

No se registra error técnico sensible: tokens, passwords, connection strings,
SQL, rutas físicas y contenido documental se excluyen de log y de salida.
