# SCRUM-361 - Persistencia RBAC de Administracion

Implementa las consultas internas de permisos efectivos y requisitos por menu.
No incluye CRUD administrativo ni una API HTTP publica.

El aislamiento se conserva mediante `QueryOptions.DefaultAlias` resuelto desde el claim `defaulalias`.
