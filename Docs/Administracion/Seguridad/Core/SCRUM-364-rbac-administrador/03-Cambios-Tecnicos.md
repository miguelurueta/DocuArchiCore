# Cambios técnicos
| Repo | Ubicacion | Pieza | Funcion/Responsabilidad | Entradas Principales | Salida | Alcance |
|---|---|---|---|---|---|---|
| `DocuArchiCore` | `tests/TramiteDiasVencimiento.Tests/AdministracionMenuRbacTests.cs` | Tests | Verificar el filtrado declarativo del menú RBAC | Menú, claims y resolución RBAC simulados | Nodos visibles esperados | Nuevo test QA |
| `MiApp.Services` | `Service/Home/Menu/MenuL.cs` | Service | Filtrar nodos administrativos y preservar ancestros autorizados | Claims y requisitos por nodo | Lista de menú filtrada | Sin cambio |
| `MiApp.Repository` | `Repositorio/Administracion/Seguridad/Rbac/IRbacPermissionRepository.cs` | Repository | Resolver en lote requisitos por nodo de menú | Alias de base y asociaciones activas | Resolución RBAC | Consultado, sin cambio |
| `DocuArchi.Api` | `Controllers/Account/MenuController.cs` | Controller/API | Exponer el menú filtrado al usuario autenticado | JWT de servidor | `AppResponses` de menú | Sin cambio |
| `Tools/e2e-agent` | `test/scrum362RbacClaims.live.e2e.test.js` | E2E | Comprobar emisión de claims canónicos en un ambiente real | Credenciales de prueba | Evidencia sanitizada | Ejecución live pendiente |

## Pruebas agregadas

`AdministracionMenuRbacTests` cubre tres casos de la frontera backend:

1. Sin claim administrativo: se elimina el nodo protegido y su ancestro vacío.
2. Con `ADM_CTX_HIST_CONSULTA`: se conserva el nodo protegido y el ancestro necesario para navegar.
3. Fuente RBAC no disponible: se ocultan todos los nodos administrativos aun cuando el usuario tuviera un claim en memoria.

No se cambian rutas HTTP, DTOs, modelos, SQL, DI ni contratos públicos.
