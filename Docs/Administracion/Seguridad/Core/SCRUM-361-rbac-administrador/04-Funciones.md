# Funciones

`GetEffectivePermissionsAsync(userId, defaultAlias)` retorna codigos de permisos concedidos solo cuando la asignacion de usuario, perfil, permiso y relacion perfil-permiso estan activos.

`GetMenuRequirementsAsync(menuId, defaultAlias)` retorna los permisos activos requeridos por un nodo de `ra_menu_principal`.

`ResolveEffectivePermissionsAsync(userId, defaultAlias)` conserva los mismos
filtros de actividad y retorna, ademas, si la fuente pudo consultarse. Ante un
fallo de engine, tabla ausente o esquema incompatible retorna
`SourceAvailable=false` y cero permisos, sin exponer SQL ni lanzar DDL.
