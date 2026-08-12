# Documento técnico frontend

## Objetivo Frontend

Permitir que FE-01 presente el menú devuelto por backend y proteja la
navegación sin convertirse en una fuente de autorización.

## Estado

La prueba de frontend está bloqueada porque `DocuArchiCore.react` contiene el
prompt `PROMPT-FE-01-SHELL-MODULO-ADMINISTRADOR.md`, pero no se encontró la
implementación `src/modules/administrador/` que debe validar QA.

## Contrato para FE-01

El frontend consume el árbol existente de `POST /api/Menu/inicioMenu`; no debe
crear un segundo menú ni conceder permisos por estado local. Debe tratar el
menú como presentación y mantener guardas de ruta para mejorar UX, mientras el
backend conserva la autorización definitiva.

## Seguridad Y Permisos

El frontend no almacena ni fabrica permisos editables. El JWT y sus claims son
solo una señal de UX; la API sigue siendo la autoridad y debe devolver `403`
ante acceso no permitido.

## Tabla De Flujo

| Paso | Accion UI | Endpoint/Funcion | Entrada | Response | Estado UI |
|---|---|---|---|---|---|
| 1 | Iniciar sesión | Login existente | Credenciales | JWT con `perm` | Loading / success / error |
| 2 | Cargar navegación | `POST /api/Menu/inicioMenu` | JWT | Árbol de menú | Loading / menú / sin permiso |
| 3 | Abrir ruta administrativa | Guard de FE-01 | Ruta y menú | Vista o `403` | Success / forbidden |
| 4 | Invocar API | API administrativa | JWT y datos válidos | `AppResponses` | Success / error |

| Estado UI | Resultado esperado |
|---|---|
| Cargando menú | Muestra estado de carga sin asumir permisos. |
| Sin permiso | Oculta la opción y una URL directa muestra `403`. |
| Permiso de consulta | Permite solo rutas y acciones de consulta. |
| Perfil revocado | Tras nuevo login desaparecen opciones y las APIs se deniegan. |
| Error técnico | Muestra mensaje seguro con `requestId`; no muestra detalles técnicos. |

## Estados UI

Loading inicial, success, datos vacíos, sin permisos, error funcional
recuperable, error técnico sanitizado, reintento y cancelación.

## Manejo De Errores

| Codigo HTTP | Escenario | Mensaje UI | Accion UI |
|---|---|---|---|
| `403` | Falta permiso | No tiene permisos para esta opción. | Ocultar acción y volver a una ruta permitida. |
| `500` | Error técnico | No fue posible completar la operación. | Mostrar `requestId` y permitir reintento. |

## Valores Que Frontend Debe Conservar

Solo debe conservar el árbol de menú de la sesión actual y datos de navegación
no sensibles. No debe persistir permisos modificables, JWT en reportes ni
detalles técnicos de errores.

## Checklist De Integracion Y Debug

- [ ] FE-01 implementa `src/modules/administrador/`.
- [ ] El guard bloquea URL directa sin permiso.
- [ ] Sidebar usa el contrato de menú sin reglas hardcodeadas.
- [ ] Build, lint, Vitest y E2E real están en PASS.
- [ ] Los reportes no contienen secretos ni JWT.

La evidencia FE-01 debe incluir build, lint, Vitest, navegación protegida y
E2E real para Contexto Histórico y Homonimia.
