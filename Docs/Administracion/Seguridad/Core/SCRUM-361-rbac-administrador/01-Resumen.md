# SCRUM-361 - Persistencia RBAC de Administracion

Implementa las consultas internas de permisos efectivos y requisitos por menu.
No incluye CRUD administrativo ni una API HTTP publica.

SCRUM-362 completa la siguiente fase de esta misma base: consume los permisos
efectivos durante el login de Gestion Documental y los emite como claims JWT
canonicos `perm`. El detalle vigente de esa integracion esta en
`../SCRUM-362-permisos-claim-base-administracion/`.

El aislamiento se conserva mediante `QueryOptions.DefaultAlias` resuelto desde
el alias de base de datos resuelto por backend. La fuente RBAC sigue sin crear,
migrar ni reparar tablas desde la aplicacion.
