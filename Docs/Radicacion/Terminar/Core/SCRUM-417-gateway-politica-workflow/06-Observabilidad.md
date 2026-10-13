# Observabilidad y riesgos

El gateway registra eventos estructurados de éxito, rechazo y error técnico con `requestId`,
`usuarioId`, `stage`, `errorCode` y `metaStatus`. En una excepción registra sólo el tipo; no incluye
`ex.Message`, stack trace, SQL, alias, claims completos ni tokens.

Riesgos residuales:

- `WorkflowManagedDestination` sigue indisponible hasta integrar una capacidad que emita un token
  opaco revalidable por el POST; falla cerrado y no degrada a conectores.
- El GET es un preview y no autoriza el comando posterior; toda ejecución futura debe revalidar.
- El E2E live está bloqueado por segundo factor y requiere un mecanismo aprobado para obtener JWT.

Rollback: deshabilitar `FeatureFlags:RADICACION_TERMINATION_POLICY` o revertir los tres satélites.
No existe migración ni estado de negocio que compensar.
