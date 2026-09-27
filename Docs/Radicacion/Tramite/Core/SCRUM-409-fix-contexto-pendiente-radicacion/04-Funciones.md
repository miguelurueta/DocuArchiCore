# Funciones

| Tipo | Ruta del archivo | Clase o interfaz | Nombre exacto | Parametros y tipos | Retorno | Descripcion | Relaciones o dependencias |
|---|---|---|---|---|---|---|---|
| Endpoint | `DocuArchi.Api/Controllers/Radicacion/Tramite/RadicacionPendientesController.cs` | `RadicacionPendientesController` | `EstadoActivo` | No aplica | `Task<ActionResult<AppResponses<RadicacionPendienteEstadoActivoDto>>>` | Lee claims `defaulalias`, `usuarioid`, `defaulaliaswf` y delega al service. | `IRadicacionPendienteEstadoActivoService` |
| Interfaz | `MiApp.Services/Service/Radicacion/Tramite/RadicacionPendienteEstadoActivoService.cs` | `IRadicacionPendienteEstadoActivoService` | `SolicitaEstadoActivo` | `int idUsuarioGestion`, `string defaultDbAlias`, `string? requestId = null`, `string? workflowDbAlias = null` | `Task<AppResponses<RadicacionPendienteEstadoActivoDto>>` | Orquesta usuario, plantilla, estado activo y ruta workflow. | Repository, plantilla, usuario, workflow route lookup |
| Servicio | misma ruta | `RadicacionPendienteEstadoActivoService` | `Map` | `RadicacionPendienteEstadoActivoRow row`, `int? effectiveRoute` | `RadicacionPendienteEstadoActivoDto` | Construye el contrato publico y asigna `TipoPlantillaTramite`. | `MapTipoPlantillaTramite` |
| Servicio | misma ruta | `RadicacionPendienteEstadoActivoService` | `MapTipoPlantillaTramite` | `int? tipoPlantillaRadicado` | `string?` | Mapea `1`, `2` o `null` para valores no canonicos. | No aplica |
| Interfaz | `MiApp.Repository/Repositorio/Radicador/Tramite/RadicacionPendienteEstadoActivoRepository.cs` | `IRadicacionPendienteEstadoActivoRepository` | `SolicitaEstadoActivo` | `int idPlantilla`, `int idUsuarioRadicacion`, `string defaultDbAlias` | `Task<AppResponses<List<RadicacionPendienteEstadoActivoRow>>>` | Consulta registros activos estado 0. | `IDapperCrudEngine` |
| Repository | misma ruta | `RadicacionPendienteEstadoActivoRepository` | `BuildQueryOptions` | `int idPlantilla`, `int idUsuarioRadicacion`, `string defaultDbAlias` | `QueryOptions` | Proyecta `tipo_plantilla_radicado` y `tde.tipo_tramite`; filtra por estado, usuario y plantilla. | MySQL por DapperCrudEngine |
| DTO | `MiApp.DTOs/DTOs/Radicacion/Tramite/RadicacionPendienteEstadoActivoDto.cs` | `RadicacionPendienteContextoDocumentalDto` | `TipoPlantillaTramite` | No aplica | `string?` | Campo JSON aditivo para direccion canonica. | Service mapper |

## Codigos HTTP

| Camino | HTTP |
|---|---|
| Consulta valida con o sin activo | 200 |
| Claim `usuarioid` invalido o alias faltante | 400 |
| Error controlado de repository/service | 400 o 500 segun controller vigente |
