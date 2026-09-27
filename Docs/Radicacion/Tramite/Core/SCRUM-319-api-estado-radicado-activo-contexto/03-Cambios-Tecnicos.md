# Cambios Tecnicos

| Repo | Ubicacion | Pieza | Funcion/Responsabilidad | Entradas Principales | Salida | Alcance |
|---|---|---|---|---|---|---|
| DocuArchi.Api | Controllers/Radicacion/Tramite | RadicacionPendientesController | Expone `GET /api/radicacion/pendientes/estado-activo` | claims `defaulalias`, `usuarioid` | `AppResponses<RadicacionPendienteEstadoActivoDto>` | API |
| DocuArchi.Api | Infrastructure/DependencyInjection | RadicacionPendientesServiceCollectionExtensions | Registra service/repository nuevos | IServiceCollection | DI scoped | Composicion |
| MiApp.DTOs | DTOs/Radicacion/Tramite | RadicacionPendienteEstadoActivoDto | Contrato publico de reentrada | n/a | DTO | Contrato |
| MiApp.Models | Models/Radicacion/Tramite | RadicacionPendienteEstadoActivoRow | Proyeccion read-only de consulta | n/a | Row interno | Persistencia |
| MiApp.Repository | Repositorio/Radicador/Tramite | RadicacionPendienteEstadoActivoRepository | Consulta estado 0 parametrizada | plantilla, usuario radicador, alias | filas estado activo | DB |
| MiApp.Services | Service/Radicacion/Tramite | RadicacionPendienteEstadoActivoService | Orquesta usuario, plantilla, consulta y mapeo | usuario gestion, alias, requestId | DTO de reentrada | Negocio |
| DocuArchiCore | tests/TramiteDiasVencimiento.Tests | Tests SCRUM-319 | Cubre service/repository/controller | mocks focales | 11 PASS | Validacion |
| DocuArchiCore | Tools/e2e-agent/test | scrum319EstadoActivoRadicacion.live.e2e.test.js | Prueba real login + endpoint | API/DB reales | evidencia JSON | E2E |

## Persistencia

Tabla principal: `ra_rad_estados_modulo_radicacion`.

Filtros:

- `estado = @estado` con valor `0`.
- `id_usuario_radicado = @idUsuarioRadicacion`.
- `system_plantilla_radicado_id_Plantilla = @idPlantilla`.

Joins:

- `tipo_doc_entrante` para tramite/gabinete.
- `system_plantilla_radicado` para `util_estado_pendiente_rad`.

La consulta usa `DapperCrudEngine.GetAllAsync<T>` con `QueryOptions.RawParameters`; no concatena valores de usuario.

## Continuidad SCRUM-365

| Repo | Pieza extendida | Cambio de contrato / responsabilidad |
|---|---|---|
| MiApp.DTOs | `RadicacionPendienteEstadoActivoDto` | Agrega `IdRutaWorkflow` nullable en la raíz de `data`. Conserva el alias legado anidado y `IdRutaWorkflowConfigurada` con semántica separada. |
| MiApp.Services | `RadicacionPendienteEstadoActivoService` | Reutiliza la ruta efectiva resuelta desde la tarea activa y la mapea a la raíz, sin modificar la consulta documental ni usar fallback configurado. |
| DocuArchi.Api | `RadicacionPendientesController` | Reenvía el claim servidor `defaulaliaswf` para la consulta Workflow; no recibe aliases del cliente. |
| DocuArchiCore | pruebas, E2E y documentación SCRUM-365 | Verifica contrato PascalCase, igualdad del alias legado, ausencia de fallback, Swagger y E2E real. |

El detalle vigente está en
[`SCRUM-365-correccion-estado-activo-ruta-workflow`](../SCRUM-365-correccion-estado-activo-ruta-workflow/03-Cambios-Tecnicos.md).

## Continuidad SCRUM-409

| Repo | Pieza extendida | Cambio de contrato / responsabilidad |
|---|---|---|
| MiApp.DTOs | `RadicacionPendienteContextoDocumentalDto` | Agrega `TipoPlantillaTramite` nullable como campo aditivo dentro de `ContextoDocumental`. |
| MiApp.Services | `RadicacionPendienteEstadoActivoService.MapTipoPlantillaTramite(int?)` | Mapea `1` a `RADICACION ENTRANTE`, `2` a `RADICACION SALIENTE` y valores no canonicos a `null`. |
| MiApp.Repository | `RadicacionPendienteEstadoActivoRepository.BuildQueryOptions` | Conserva la proyeccion `ra_rad_estados_modulo_radicacion.tipo_plantilla_radicado AS tipo_plantilla_radicado` y `tde.tipo_tramite AS id_tipo_tramite`. |
| DocuArchiCore | tests y E2E SCRUM-409 | Verifica serializacion, mapeo canonico/no canonico, fuentes SQL y certificacion read-only contra BD real cuando el E2E vivo esta habilitado. |

Fuente canonica:

- `ContextoDocumental.IdTipoTramite` sale de `tipo_doc_entrante.tipo_tramite`.
- `ContextoDocumental.TipoPlantillaTramite` sale de `ra_rad_estados_modulo_radicacion.tipo_plantilla_radicado`.
- `system_plantilla_radicado.Tipo_Plantilla` no gobierna este contrato.
