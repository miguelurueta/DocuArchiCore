# Cambios Tecnicos

| Repo | Ubicacion | Pieza | Funcion/Responsabilidad | Entradas Principales | Salida | Alcance |
|---|---|---|---|---|---|---|
| MiApp.DTOs | DTOs/Radicacion/Tramite | TomarRadicadoPendienteDtos | Contratos publicos request/response | `IdTareaWorkflow?` | `TomarRadicadoPendienteResponseDto` | API |
| MiApp.Repository | Repositorio/Radicador/Tramite | TomarRadicadoPendienteRepository | Consulta registro, activo existente y update `1 -> 0` | id estado, plantilla, usuario, tarea | rows affected | Persistencia |
| MiApp.Services | Service/Radicacion/Tramite | TomarRadicadoPendienteService | Reglas de negocio de tomar pendiente | claims resueltos, request, aliases | AppResponses | Caso de uso |
| MiApp.Services | Service/Radicacion/Tramite | TomarRadicadoPendienteWorkflowProvisioner | Resolver/crear tarea workflow antes de activar | registro pendiente, alias WF | id tarea workflow | Workflow |
| DocuArchi.Api | Controllers/Radicacion/Tramite | RadicacionPendientesController | Endpoint HTTP | route id, body opcional | 200/400/500 | API |
| DocuArchi.Api | Infrastructure/DependencyInjection | AddRadicacionPendientes | Registros DI scoped | IServiceCollection | servicios registrados | Composicion |
| DocuArchiCore | tests/TramiteDiasVencimiento.Tests | Tests focales | Controller, service, repository | mocks y QueryOptions | 22 pruebas | Validacion |
| DocuArchiCore | Tools/e2e-agent/test | E2E live | Mutacion real `0 -> 1 -> 0` | API/DB reales | summary.json | Evidencia |

## Persistencia

Tabla: `ra_rad_estados_modulo_radicacion`.

Filtros de update:

- `id_estado_radicado = @idEstadoRadicado`
- `estado = 1`
- `id_usuario_radicado = @idUsuarioRadicador`
- `system_plantilla_radicado_id_Plantilla = @idPlantilla`

Valores actualizados:

- `estado = 0`
- `id_tarea_workflow = @idTareaWorkflow`

No se agrega SQL concatenado para valores dinamicos. El repository usa `DapperCrudEngine` y `QueryOptions`.
