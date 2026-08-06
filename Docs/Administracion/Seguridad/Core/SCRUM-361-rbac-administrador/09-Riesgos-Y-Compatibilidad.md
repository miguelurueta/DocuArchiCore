# Riesgos y compatibilidad

- La validacion se hizo en desarrollo; cada ambiente debe verificar tipos, charset y datos antes del despliegue.
- Un alias mal resuelto puede consultar una base equivocada; todos los accesos usan `QueryOptions.DefaultAlias` de backend.
- Mientras no exista endpoint, no hay cambio de contrato HTTP ni riesgo de compatibilidad frontend.
- La suite completa de pruebas permanece bloqueada por errores heredados ajenos a RBAC; se debe reparar antes de publicar.
