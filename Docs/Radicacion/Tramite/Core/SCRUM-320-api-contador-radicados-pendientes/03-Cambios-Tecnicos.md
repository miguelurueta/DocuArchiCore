# Cambios Tecnicos

| Repo | Ubicacion | Pieza | Funcion/Responsabilidad | Entradas Principales | Salida | Alcance |
|---|---|---|---|---|---|---|
| DocuArchi.Api | `Controllers/Radicacion/Tramite/RadicacionPendientesController.cs` | Controller | `Contador()` expone GET contador | Claims `defaulalias`, `usuarioid` | `AppResponses<RadicacionPendientesContadorDto>` | API |
| DocuArchi.Api | `Infrastructure/DependencyInjection/RadicacionPendientesServiceCollectionExtensions.cs` | DI | Registra service/repository contador | `IServiceCollection` | Servicios scoped | Composicion |
| MiApp.DTOs | `DTOs/Radicacion/Tramite/RadicacionPendientesContadorDto.cs` | DTO | Contrato publico | n/a | `TotalPendientes` | Contrato |
| MiApp.Repository | `Repositorio/Radicador/Tramite/RadicacionPendientesContadorRepository.cs` | Repository | `SolicitaTotalPendientes` cuenta estado 1 | plantilla, usuario radicador, alias | `AppResponses<int>` | Persistencia |
| MiApp.Services | `Service/Radicacion/Tramite/RadicacionPendientesContadorService.cs` | Service | Orquesta usuario/plantilla/conteo | usuario gestion, alias, requestId | `AppResponses<RadicacionPendientesContadorDto>` | Negocio |
| DocuArchiCore | `tests/TramiteDiasVencimiento.Tests/*Contador*.cs` | Tests | Pruebas focales repository/service/controller | mocks | 15 tests pass | Calidad |
| DocuArchiCore | `Tools/e2e-agent/test/scrum320ContadorPendientesRadicacion.live.e2e.test.js` | E2E | Prueba real API + DB | JWT real | evidencia JSON | End to end |

## Persistencia

Tabla: `ra_rad_estados_modulo_radicacion`

Columnas/filtros:

- `estado = @estado`, con valor `1`.
- `id_usuario_radicado = @idUsuarioRadicacion`.
- `system_plantilla_radicado_id_Plantilla = @idPlantilla`.

Proyeccion:

```sql
COUNT(*) AS TotalPendientes
```

Mecanismo:

- `DapperCrudEngine.GetAllAsync<RadicacionPendientesContadorDto>`
- `QueryOptions.RawSelect`
- `QueryOptions.RawConditions`
- `QueryOptions.RawParameters`

No se usa `SELECT *` ni se cargan filas completas.

## Composicion DI

Registros scoped:

- `IRadicacionPendientesContadorRepository -> RadicacionPendientesContadorRepository`
- `IRadicacionPendientesContadorService -> RadicacionPendientesContadorService`

No se registran servicios individuales nuevos en `Program.cs`.
