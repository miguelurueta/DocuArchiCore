# Observabilidad

No se agrega telemetría de aplicación. El workflow conserva observabilidad operativa en GitHub Actions.

| Campo | Tratamiento |
|---|---|
| `requestId` | No aplica: no hay request HTTP. |
| fase | Se refleja como `detect-plan`, `multirepo-build` y `validation-gate`. |
| error | Se publica como `failureCode` y `nextAction` sin secretos. |
| log | El resumen y los logs de Actions contienen la decisión y los checks. |
