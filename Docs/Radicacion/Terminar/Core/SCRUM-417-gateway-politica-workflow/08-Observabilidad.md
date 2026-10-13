# Observabilidad

El gateway emite log estructurado por fase para éxito, rechazo funcional y error técnico. Los
campos disponibles incluyen `requestId`, `usuarioId`, `stage` o fase, `errorCode` y `metaStatus`.

En errores técnicos sólo se conserva el tipo de excepción necesario para diagnóstico interno. Se
excluyen `ex.Message`, stack trace, SQL, alias físico, connection strings, claims completos, token
y contenido documental.

La ausencia de escrituras simplifica rollback: los logs no sustituyen auditoría funcional y nunca
se usan para afirmar que una tarea fue terminada. Para soporte, frontend debe conservar y reportar
el `requestId` del wrapper.
