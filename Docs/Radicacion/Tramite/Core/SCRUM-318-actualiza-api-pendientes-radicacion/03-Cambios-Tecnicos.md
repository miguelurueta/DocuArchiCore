# Cambios tecnicos

## Tabla General

| Repo | Ubicacion | Pieza | Funcion/Responsabilidad | Entradas Principales | Salida | Alcance |
|---|---|---|---|---|---|---|
| DocuArchi.Api | `Controllers/Radicacion/Tramite/TramiteController.cs` | Controller | GET compatible y POST AppTable | Claims `usuarioid`, `defaulalias`, body POST | `AppResponses<DynamicUiTableDto>` | API |
| DocuArchi.Api | `Infrastructure/DependencyInjection/RadicacionPendientesServiceCollectionExtensions.cs` | DI | Registro modular | `IServiceCollection` | Servicios registrados | Composicion |
| MiApp.DTOs | `DTOs/Radicacion/Tramite/ListaRadicadosPendientesDto.cs` | DTO | Agrega campos nuevos | Proyeccion mapeada | Fila publica | Contrato |
| MiApp.Models | `Models/Radicacion/Tramite/ListaRadicadosPendientesRow.cs` | Modelo read-only | Proyeccion de consulta | Columnas DB | Row interna | Persistencia |
| MiApp.Services | `Service/Radicacion/Tramite/ListaRadicadosPendientesService.cs` | Service | Normaliza request, arma tabla, total y acciones | Usuario, alias, request | `DynamicUiTableDto` | Orquestacion |
| MiApp.Services | `Service/Mapping/Radicacion/Tramite/ListaRadicadosPendientesMapping.cs` | Mapping | Row a DTO | `ListaRadicadosPendientesRow` | `ListaRadicadosPendientesDto` | Mapeo |
| MiApp.Repository | `Repositorio/Radicador/Tramite/ListaRadicadosPendientesRepository.cs` | Repository | Consulta filas y count | Plantilla, usuario radicador, paging, search, sort | Rows o total | DB |
| DocuArchiCore | `tests/TramiteDiasVencimiento.Tests/*` | Tests | Unit/contract coverage | Mocks y controller | Validacion automatizada | Calidad |
| DocuArchiCore | `Tools/e2e-agent/test/scrum318PendientesRadicacion.live.e2e.test.js` | E2E | Prueba API y DB reales | JWT real, API local | Evidencia JSON | Calidad |

## Controller

Nombre: `TramiteController.ApListaRadicadosPendientes`

Responsabilidad:

- Mantener GET sin body.
- Agregar POST con `DynamicUiTableQueryRequestDto`.
- Validar claims `defaulalias` y `usuarioid`.
- Delegar al service.
- Retornar errores sanitizados con `requestId`.

## Service

Nombre: `ListaRadicadosPendientesService.SolicitaListaRadicadosPendientes`

Responsabilidad:

- Resolver usuario radicador relacionado.
- Resolver plantilla default.
- Normalizar request AppTable.
- Limitar `PageSize` maximo a 100.
- Aplicar allowlist de ordenamiento.
- Construir columnas y acciones de tabla.
- Calcular `Pagination.Total` con count real para POST.

## Repository

Nombre: `ListaRadicadosPendientesRepository.SolicitaListaRadicadosPendientes`

Responsabilidad:

- Usar `DapperCrudEngine.GetAllAsync<T>`.
- Usar `QueryOptions`.
- Proyectar solo columnas requeridas.
- Unir `tipo_doc_entrante`.
- Parametrizar filtros por plantilla, usuario, estado y busqueda.
- Aplicar `Limit`, `Offset` y `OrderByFields`.

Nombre: `ListaRadicadosPendientesRepository.CuentaListaRadicadosPendientes`

Responsabilidad:

- Ejecutar `COUNT(*) AS Total` con los mismos filtros funcionales.
- Retornar total filtrado para POST.

## Persistencia

Tabla base: `ra_rad_estados_modulo_radicacion`

Join:

```sql
LEFT JOIN tipo_doc_entrante AS tde
  ON tde.id_Tipo_Doc_Entrante = ra_rad_estados_modulo_radicacion.tipo_doc_entrante_id_Tipo_Doc_Entrante
```

Filtros:

- `system_plantilla_radicado_id_Plantilla = @idPlantilla`
- `id_usuario_radicado = @idUsuarioRadicacion`
- `estado = @estado`
- busqueda parametrizada por `@search`.

## Decision Tecnica

Se usa una proyeccion read-only `ListaRadicadosPendientesRow` para evitar tocar modelos de escritura existentes que no contienen `id_tarea_workflow` ni relacion directa con tramite.

