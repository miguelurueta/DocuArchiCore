# Cambios tecnicos

- DTOs: `MiApp.DTOs/DTOs/Administracion/Seguridad/Rbac`.
- Modelos: `MiApp.Models/Models/Administracion/Seguridad/Rbac`.
- Repositorio: `MiApp.Repository/Repositorio/Administracion/Seguridad/Rbac`.
- Servicio: `MiApp.Services/Service/Administracion/Seguridad/Rbac`.
- DI: `DocuArchi.Api/Infrastructure/DependencyInjection/AdministracionServiceCollectionExtensions.cs`.

El repositorio usa `DapperCrudEngine` y `QueryOptions`; nunca ejecuta DDL ni crea/repara tablas.
