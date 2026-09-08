# Cambios Tecnicos

| Repo | Ubicacion | Pieza | Funcion/Responsabilidad | Entradas Principales | Salida | Alcance |
|---|---|---|---|---|---|---|
| `DocuArchi.Api` | `Controllers/Radicacion/PlantillaRadicado` | Controller | Valida permisos JWT antes de formulario, autocomplete y CRUD | Request HTTP, `defaulalias`, JWT | `AppResponses<T>` | Actualizacion |
| `DocuArchi.Api` | `Infrastructure/DependencyInjection` | DI | Registra servicio de permisos | `IServiceCollection` | registro scoped | Actualizacion |
| `MiApp.DTOs` | `DTOs/Radicacion/PlantillaValidacion` | DTO | Expone `TerceroPermisosDto` como contrato de permisos | n/a | flags booleanos | Actualizacion compatible |
| `MiApp.Services` | `Service/Radicacion/PlantillaValidacion` | Service | Calcula y valida permisos de terceros | `ICurrentUserService` | DTO o error | Nuevo |
| `MiApp.Services` | `Service/Radicacion/PlantillaValidacion/Errors` | Catalogo | Agrega codigos `TERCEROS_PERMISOS_*` | codigo funcional | descriptor | Actualizacion |
| `MiApp.Services` | `Service/Seguridad/Autorizacion/CurrentClaim` | Claims helper | Compara permisos con trim y case-insensitive | permiso requerido | bool | Actualizacion |
| `DocuArchiCore` | `tests/TramiteDiasVencimiento.Tests` | Tests | Cubre controller, service y DI | mocks | resultado xUnit | Actualizacion |

## Decisiones

- Se reutiliza el DTO existente y se formaliza como `TerceroPermisosDto`; el nombre anterior queda como alias obsoleto.
- No se modifica `RadicacionClaimsBuilder` porque ya emite los tres claims requeridos desde `PerfilarUsuarioRadicador`.
- No se agrega repository ni modelo porque la fuente de permisos ya existe en `perfilar_usuario_radicador`.

## Seguridad

Los flags `Permisos` solo orientan UI. La autorizacion real ocurre en controller mediante `ITercerosPlantillaValidacionPermissionService`.
