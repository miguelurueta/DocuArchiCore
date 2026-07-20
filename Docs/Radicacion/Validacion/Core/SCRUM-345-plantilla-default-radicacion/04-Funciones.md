# Funciones

## Controller

| Funcion | Entrada | Salida | Responsabilidad |
|---|---|---|---|
| `SolicitaPlantillaDefaultRadicacion` | JWT con claim `defaulalias` | `ActionResult<AppResponses<PlantillaRadicacionDefaultDto>>` | Validar claim, delegar al service y mapear HTTP. |

### Detalle Controller

| Campo | Valor |
|---|---|
| Ruta | `GET /api/PlantillaRadicado/plantilla-default` |
| Firma | `Task<ActionResult<AppResponses<PlantillaRadicacionDefaultDto>>> SolicitaPlantillaDefaultRadicacion()` |
| Parametros | Sin body. Requiere JWT con claim `defaulalias`. |
| Retorno | HTTP 200 con DTO, HTTP 400 funcional, HTTP 500 sanitizado. |
| Dependencias | `IClaimValidationService`, `IPlantillaRadicacionDefaultService`. |
| Observabilidad | `requestId` desde `TraceIdentifier` o fallback GUID. |
| Pruebas | `Controller_CuandoClaimOk_DelegaAlService`, `Controller_CuandoFaltaClaim_RetornaBadRequest`, E2E live. |

## Service

| Funcion | Entrada | Salida | Responsabilidad |
|---|---|---|---|
| `SolicitarPlantillaDefaultAsync` | `defaultDbAlias`, `requestId` | `AppResponses<PlantillaRadicacionDefaultDto>` | Consultar fuente, mapear DTO y normalizar errores. |

### Detalle Service

| Campo | Valor |
|---|---|
| Ruta | `MiApp.Services/Service/Radicacion/PlantillaRadicado/PlantillaRadicacionDefaultService.cs` |
| Firma | `Task<AppResponses<PlantillaRadicacionDefaultDto>> SolicitarPlantillaDefaultAsync(string defaultDbAlias, string requestId)` |
| Parametros | `defaultDbAlias`: alias DB. `requestId`: correlacion HTTP. |
| Retorno | `AppResponses<PlantillaRadicacionDefaultDto>`. |
| Dependencias | `ISystemPlantillaRadicadoR`. |
| Observabilidad | `meta.Status`, `meta.RequestId`, codigo funcional. |
| Pruebas | Exito, not found, alias vacio, excepcion sanitizada. |

## Repository reutilizado

| Funcion | Entrada | Salida | Responsabilidad |
|---|---|---|---|
| `SolicitaEstructuraPlantillaRadicacionDefault` | `defaultDbAlias` | `AppResponses<SystemPlantillaRadicado>` | Consultar `system_plantilla_radicado` filtrando default. |

### Detalle Repository

| Campo | Valor |
|---|---|
| Ruta | `MiApp.Repository/Repositorio/Radicador/PlantillaRadicado/SystemPlantillaRadicadoR.cs` |
| Firma | `Task<AppResponses<SystemPlantillaRadicado>> SolicitaEstructuraPlantillaRadicacionDefault(string defaultDbAlias)` |
| Parametros | `defaultDbAlias`. |
| Retorno | Modelo repository `SystemPlantillaRadicado`. |
| Dependencias | `DapperCrudEngine`, `QueryOptions`. |
| Observabilidad | El service sanitiza cualquier error no controlado. |
| Pruebas | Cubierto por service mockeando contrato repository. |

## Codigos de error

| Codigo | Tipo | Condicion |
|---|---|---|
| `PLANTILLA_RADICACION_DEFAULT_CLAIM_REQUIRED` | Validation | Alias DB ausente o vacio. |
| `PLANTILLA_RADICACION_DEFAULT_NOT_FOUND` | NotFound | No existe plantilla default configurada. |
| `PLANTILLA_RADICACION_DEFAULT_UNEXPECTED` | Technical | Excepcion no esperada sanitizada. |
