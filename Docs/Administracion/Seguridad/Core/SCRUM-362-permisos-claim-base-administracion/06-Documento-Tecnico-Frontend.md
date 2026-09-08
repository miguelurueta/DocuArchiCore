# Documento tecnico para frontend

## Integracion

Frontend no envia ni guarda una lista de permisos administrativos. Tras un login normal obtiene el JWT y puede leer su conjunto de permisos mediante el mecanismo existente de sesion/autorizacion. Las nuevas rutas administrativas deben requerir el codigo `ADM_*` especifico; ocultar un menu no reemplaza la validacion backend.

| Paso | Accion UI | Endpoint | Entrada | Salida | Estado UI |
|---|---|---|---|---|---|
| 1 | Iniciar sesion | Login existente | Credenciales y modulo | JWT con `perm` | loading/success/error |
| 2 | Resolver sesion | Helper actual de JWT | Token en memoria | Permisos | carga de permisos |
| 3 | Pintar opciones ADM | Menu/rutas futuras | `perm` existente | Visible/no visible | autorizado/sin permisos |

## Reglas y estados

- No agregar `ADM_*` al body, query, headers personalizados, local storage ni caches persistentes como fuente de autorizacion.
- Cuando el usuario reciba o pierda un perfil, solicitar nuevo login. El token anterior puede conservar el permiso hasta expirar.
- Si no existe `ADM_MENU_VER`, ocultar la opcion administrativa y bloquear la ruta con el guard existente. No mostrar errores tecnicos de RBAC.
- El contrato de login no cambia: clientes legacy siguen consumiendolo igual.

| Escenario | Mensaje UI sugerido | Accion |
|---|---|---|
| Sin permiso | No tienes permisos para acceder a esta opcion. | Mantener la pantalla protegida. |
| Permiso otorgado recientemente | Vuelve a iniciar sesion para actualizar tus permisos. | Cerrar/iniciar sesion. |
| Error tecnico de login | No fue posible iniciar sesion. | Reintentar o contactar soporte. |
