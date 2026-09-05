# Observabilidad
El controller registra sólo fase, `requestId` generado, identificador de tarea, usuario
Workflow y estado tipado. No registra `Idempotency-Key`, tokens, payload, SQL, cadenas de
conexión, secretos ni datos documentales.

La operación completa debe emitir fases `Resolve`, `Begin`, `CloseTask`,
`CreateSuccessor`, `UpdateRadicacion`, `Audit`, `Commit` y `Rollback`, con duración y
código estable. Mientras el resolvedor de preparación esté cerrado, sólo puede reportarse
el rechazo 503; no existe una métrica de escritura confirmada que pueda sugerir activación.
