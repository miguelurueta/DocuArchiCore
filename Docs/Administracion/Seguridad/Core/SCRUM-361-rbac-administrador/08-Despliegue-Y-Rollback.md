# Despliegue y rollback

1. El DBA valida y ejecuta manualmente el SQL idempotente versionado en `Docs/Architecture/Administracion/Sql/01-admin-rbac-menu-base.sql`.
2. Se verifica tablas, FK, indices, charset y segunda ejecucion sin duplicados.
3. Se despliega el backend solo tras conservar la evidencia anterior.

No existe DDL desde la aplicacion. El rollback deshabilita relaciones/permisos mediante `activo=0`; no elimina asignaciones historicas ni modifica `ra_menu_principal`.
