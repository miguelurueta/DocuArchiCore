# Cambios Tecnicos

| Repo | Ubicacion | Pieza | Funcion/Responsabilidad | Entradas Principales | Salida | Alcance |
|---|---|---|---|---|---|---|
| DocuArchi.Api | Controllers/Radicacion/PlantillaRadicado | Controller | `Actualizar` expone PUT y valida claims/permisos | `idRegistro`, `TerceroActualizarRequestDto` | `AppResponses<TerceroOperacionResponseDto>` | API |
| MiApp.DTOs | DTOs/Radicacion/PlantillaValidacion | DTO | `TerceroActualizarRequestDto` define request de edicion | `IdScript`, `Campos` | JSON request | Contrato |
| MiApp.Services | Service/Radicacion/PlantillaValidacion | Service | `ActualizarAsync` orquesta metadata, existencia, validacion y update | `idRegistro`, request, alias | `AppResponses<TerceroOperacionResponseDto>` | Caso de uso |
| MiApp.Services | Service/Radicacion/PlantillaValidacion | Validacion | `ValidateCamposGuardar` centraliza reglas de campos para crear/editar | campos, metadata, primary key | campos normalizados o error | Reuso |
| MiApp.Repository | Repositorio/Radicador/PlantillaValidacion | Repository | `ActualizarRegistroAsync` ejecuta update dinamico seguro | tabla, pk, campos, metadata | `AppResponse<bool>` | Persistencia |
| DocuArchiCore | tests/TramiteDiasVencimiento.Tests | Tests | Cobertura controller/service/repository | mocks y metadata | 26 pruebas focales PASS | Calidad |

Detalles:
- El controller no accede a SQL ni repository.
- El service conserva diferencias de editar: `idRegistro`, permiso, existencia, primary key bloqueada y exclusion de duplicados.
- El repository valida identificadores dinamicos y delega actualizacion a `UpdateDynamicWithValidationAsync`.
- No se agrego DI nuevo porque el modulo ya registraba `ITercerosPlantillaValidacionService` y `ITercerosPlantillaValidacionRepository`.
