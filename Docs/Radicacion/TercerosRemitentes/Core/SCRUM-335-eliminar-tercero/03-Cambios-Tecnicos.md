# Cambios Tecnicos

| Repo | Ubicacion | Pieza | Funcion/Responsabilidad | Entradas Principales | Salida | Alcance |
|---|---|---|---|---|---|---|
| DocuArchi.Api | Controllers/Radicacion/PlantillaRadicado | TercerosPlantillaValidacionController | Expone DELETE y valida claim/permiso | idRegistro, TerceroEliminarRequestDto | AppResponses<TerceroOperacionResponseDto> | API |
| MiApp.DTOs | DTOs/Radicacion/PlantillaValidacion | TerceroEliminarRequestDto | Contrato request | idScript | DTO | Contrato |
| MiApp.Services | Service/Radicacion/PlantillaValidacion | TercerosPlantillaValidacionService | Orquesta validacion, lookup, rowTom y delete | idRegistro, idScript, alias | AppResponses<TerceroOperacionResponseDto> | Negocio |
| MiApp.Repository | Repositorio/Radicador/PlantillaValidacion | TercerosPlantillaValidacionRepository | Ejecuta delete por primary key | tabla, pk, idRegistro, alias | AppResponse<bool> | Persistencia |
| MiApp.Services | Service/Radicacion/PlantillaValidacion/Errors | ErrorCatalog/Factory | Errores funcionales `TERCEROS_ELIMINAR_*` | code, requestId, detalle | AppResponses<T> | Errores |
| DocuArchiCore | tests/TramiteDiasVencimiento.Tests | Tests focales | Controller, service, repository | mocks | xUnit | Calidad |

## Controller

Nombre: `Eliminar`.
Ruta: `DELETE /api/PlantillaRadicado/terceros/{idRegistro}`.
Autorizacion: `[Authorize]`, claim `defaulalias`, permiso `DocuArchiRAClaims.TerceroEliminar`.
Responsabilidad: validar frontera HTTP y delegar a service.

## Service

Nombre: `EliminarAsync`.
Responsabilidad: validar request, resolver script/plantilla, cargar metadata, resolver primary key, consultar registro, construir `rowTom`, eliminar y mapear errores.

## Repository

Nombre: `EliminarRegistroAsync`.
Tabla: plantilla dinamica resuelta desde metadata.
Filtro: primary key resuelta por `IDENTI_CAMPO`.
Mecanismo: `IDapperCrudEngine.DeleteAsync<object>` con `QueryOptions`.
