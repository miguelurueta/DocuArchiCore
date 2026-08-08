# Cambios tecnicos

| Repo | Ubicacion | Pieza | Funcion/Responsabilidad | Entradas principales | Salida | Alcance |
|---|---|---|---|---|---|---|
| MiApp.DTOs | `DTOs/Administracion/Seguridad/Rbac/RbacPermissionDtos.cs` | `EffectivePermissionsResolutionDto` | Diferencia resultado vacio de fuente no disponible. | Disponibilidad y lista interna. | Resultado interno, no HTTP. | Aditivo. |
| MiApp.Repository | `Repositorio/Administracion/Seguridad/Rbac/IRbacPermissionRepository.cs` | `ResolveEffectivePermissionsAsync` | Consulta relaciones activas con `DapperCrudEngine` y `QueryOptions`. | `userId`, alias backend. | Permisos y `SourceAvailable`. | Fail closed, sin DDL. |
| MiApp.Services | `Service/Administracion/Seguridad/Rbac/IRbacPermissionService.cs` | Servicio RBAC | Propaga la resolucion interna. | `userId`, alias. | Resultado RBAC. | Sin reglas HTTP. |
| MiApp.Services | `Service/Seguridad/Autorizacion/Constructoras/AdministracionClaimsProvider.cs` | Proveedor de claims | Filtra `ADM_*`, deduplica ordinal y registra observabilidad. | Identidad interna, alias server-side. | Claims `perm`. | SRP/fail closed. |
| MiApp.Services | `.../PermissionClaimsOrchestrator.cs` | Orquestador | Une claims legacy y administrativos. | Builders legacy + proveedor ADM. | Claims JWT sin duplicados exactos. | No elimina legacy. |
| MiApp.Services | `.../InicioModuloGestorL.cs` | Login Gestor | Invoca la construccion asincrona con el usuario autenticado. | `RemitDestInterno`, alias modulo. | Lista de claims para token. | No acepta cliente. |
| MiApp.Services | `.../ServiceCollectionExtensions.cs` | DI | Registra la interfaz del proveedor en el modulo de seguridad. | Contenedor DI. | Provider scoped. | Sin registros nuevos en `Program.cs`. |
| DocuArchiCore | `tests/...` y esta carpeta | Pruebas/documentacion | Cubre composicion, autorizacion y evidencia. | Mocks/E2E real. | Evidencia reproducible. | Sin contrato API nuevo. |

No se modifica `Program.cs`: la aplicacion ya invoca `AddAdministracion` y `AddDocuArchiSecurity`, que son las fronteras de composicion establecidas.

La persistencia no usa SQL concatenado. Cada tabla se consulta con `QueryOptions.DefaultAlias` y filtros parametrizados; si una consulta requerida falla, la resolucion queda marcada no disponible.
