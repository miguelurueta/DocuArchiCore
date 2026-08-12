# Cambios técnicos
| Repo | Ubicacion | Pieza | Funcion/Responsabilidad | Entradas Principales | Salida | Alcance |
|---|---|---|---|---|---|---|
| `DocuArchiCore` | `tests/TramiteDiasVencimiento.Tests/AdministracionMenuRbacTests.cs` | Tests | Verificar el filtrado declarativo del menú RBAC | Menú, claims y resolución RBAC simulados | Nodos visibles esperados | Nuevo test QA |
| `MiApp.Services` | `Service/Home/Menu/MenuL.cs` | Service | Filtrar nodos administrativos y preservar ancestros autorizados | Claims y requisitos por nodo | Lista de menú filtrada | Sin cambio |
| `MiApp.Repository` | `Repositorio/Administracion/Seguridad/Rbac/IRbacPermissionRepository.cs` | Repository | Resolver en lote requisitos por nodo de menú | Alias de base y asociaciones activas | Resolución RBAC | Consultado, sin cambio |
| `DocuArchi.Api` | `Controllers/Account/MenuController.cs` | Controller/API | Exponer el menú filtrado al usuario autenticado | JWT de servidor | `AppResponses` de menú | Sin cambio |
| `Tools/e2e-agent` | `test/scrum364RbacContextHistory.live.e2e.test.js` | E2E | Comprobar autorización real de Contexto Histórico y ausencia de Administrador | Configuración E2E ignorada por Git y JWT recién emitido | Evidencia sanitizada | Ejecutado: dos escenarios PASS en estados de perfil separados |

## Pruebas agregadas

`AdministracionMenuRbacTests` cubre tres casos de la frontera backend:

1. Sin claim administrativo: se elimina el nodo protegido y su ancestro vacío.
2. Con `ADM_CTX_HIST_CONSULTA`: se conserva el nodo protegido y el ancestro necesario para navegar.
3. Fuente RBAC no disponible: se ocultan todos los nodos administrativos aun cuando el usuario tuviera un claim en memoria.

No se cambian rutas HTTP, DTOs, modelos, SQL, DI ni contratos públicos.

## Modelo técnico de permisos validado

La inspección del catálogo RBAC y las ejecuciones E2E distinguen dos fronteras
de autorización. No deben tratarse como nombres alternativos para el mismo
permiso.

| Familia | Módulo | Códigos | Uso y cobertura |
|---|---|---|---|
| Administrativa | Administrador | `ADM_MENU_VER` | Habilita la visibilidad base del alcance administrativo. El escenario E2E sin perfil exige que el JWT tenga cero `ADM_*` y que el menú no contenga Administrador. |
| Administrativa | Administrador → Contexto Histórico | `ADM_CTX_HIST_CONSULTA`, `ADM_CTX_HIST_CONFIG`, `ADM_CTX_HIST_AUDITORIA`, `ADM_CTX_HIST_OPERAR` | Permisos declarativos para navegar y ejecutar capacidades administrativas. La prueba unitaria cubre individualmente `ADM_CTX_HIST_CONSULTA` y la conservación de ancestros. |
| Administrativa | Administrador → Terceros / Homonimia | `ADM_TERCEROS_HOMONIMIA_CONSULTA`, `ADM_TERCEROS_HOMONIMIA_OPERAR` | Permisos de consulta y operación de Homonimia. Permanecen pendientes de E2E específica. |
| Legacy-operativa | Gestión de Correspondencia → Respuestas → Contexto Histórico → Indexación | `gcor.ctxhist.index.estado`, `gcor.ctxhist.index.operar` | La E2E real verifica `estado` presente y `operar` ausente; obtiene `200` de estado y `403` en `backfill`. |

El segundo escenario E2E no evalúa los siete permisos administrativos uno a
uno: confirma que su cantidad es cero en el JWT y que no puede elevarse por
body, query ni `X-Client-Permissions`. El primer escenario verifica que el
claim legacy de consulta no concede el claim legacy de operación. Ambos usan
login nuevo, por lo que los claims reflejan el estado de perfil vigente.
