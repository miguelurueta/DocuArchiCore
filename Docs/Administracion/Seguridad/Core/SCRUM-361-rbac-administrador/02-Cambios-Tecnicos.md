# Cambios tecnicos

- DTOs: `MiApp.DTOs/DTOs/Administracion/Seguridad/Rbac`.
- Modelos: `MiApp.Models/Models/Administracion/Seguridad/Rbac`.
- Repositorio: `MiApp.Repository/Repositorio/Administracion/Seguridad/Rbac`.
- Servicio: `MiApp.Services/Service/Administracion/Seguridad/Rbac`.
- DI: `DocuArchi.Api/Infrastructure/DependencyInjection/AdministracionServiceCollectionExtensions.cs`.

El repositorio usa `DapperCrudEngine` y `QueryOptions`; nunca ejecuta DDL ni crea/repara tablas.

Como soporte de SCRUM-362, `ResolveEffectivePermissionsAsync(userId, defaultAlias)`
retorna internamente `EffectivePermissionsResolutionDto`. El indicador
`SourceAvailable` diferencia una consulta valida sin asignaciones de una fuente
RBAC ausente/incompatible. La lista publica compatible
`GetEffectivePermissionsAsync` se conserva y devuelve solo los permisos de la
resolucion.
