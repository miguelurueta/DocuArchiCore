# Modelo de requerimientos

## Actores y precondiciones

| Actor | Responsabilidad |
|---|---|
| Usuario autenticado | Inicia sesion en Gestion Documental; no suministra permisos ni alias. |
| Backend de autenticacion | Resuelve usuario y alias del modulo, compone claims y firma el JWT. |
| RBAC | Entrega permisos por asignacion, perfil y permiso activos. |
| DBA/operador | Provisiona y verifica el esquema fuera de la aplicacion. |

Precondiciones: identidad `id_Remit_Dest_Int` valida, alias del modulo resuelto en servidor y esquema RBAC previamente provisionado en el ambiente.

## Reglas de negocio

1. Cada permiso emitido es un claim individual `perm=ADM_*`.
2. Todas las relaciones de usuario-perfil, perfil y perfil-permiso, y el permiso deben estar activas.
3. Los nombres de perfil no son claims de autorizacion.
4. El usuario no puede enviar permisos ni alias por body, query, headers o almacenamiento frontend.
5. Un fallo de la fuente RBAC no concede permisos administrativos.
6. No se exige un permiso legacy adicional para una futura API administrativa salvo una transicion explicita posterior.

## Casos de uso

| Caso | Resultado esperado |
|---|---|
| Usuario sin perfil administrativo | JWT exitoso, sin `ADM_*`, claims legacy intactos. |
| Uno o varios perfiles activos | Union distinta de los `ADM_*` activos. |
| Perfil, permiso o relacion inactiva | El codigo no se emite. |
| Alias equivocado/no disponible | No cruza permisos; no se emite `ADM_*`. |
| Esquema/fuente no disponible | Login legacy exitoso, cero `ADM_*`, log sanitizado. |
| Cambio de asignacion | Solo el JWT obtenido en un login posterior refleja el cambio. |
