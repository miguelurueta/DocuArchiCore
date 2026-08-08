# Riesgos y compatibilidad

- La validacion se hizo en desarrollo; cada ambiente debe verificar tipos, charset y datos antes del despliegue. En SCRUM-362 la evidencia del DBA/operador del ambiente objetivo es una compuerta obligatoria de publicacion.
- Un alias mal resuelto puede consultar una base equivocada; todos los accesos usan `QueryOptions.DefaultAlias` de backend.
- La emision de `ADM_*` es aditiva al claim repetible `perm`; no cambia contrato HTTP ni elimina permisos frontend/legacy. Un token ya emitido no ve una asignacion o revocacion hasta iniciar sesion de nuevo o expirar.
- La suite completa de pruebas permanece bloqueada por errores heredados ajenos a RBAC; se debe reparar antes de publicar.
