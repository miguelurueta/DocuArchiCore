# SCRUM-493 — Secuencia

[Inventario](../04-Funciones.md) y [casos](../02-Modelo-De-Requerimientos.md). Alcance definido en documentation-local.json.

```mermaid
sequenceDiagram
participant external_fachada as Fachada existente de Consulta Previa [external]
participant code_servicio as ConsultaPreviaRadicadoActionService [code]
participant code_repo as ConsultaPreviaRadicadoActionRepository [code]
participant code_errores as ConsultaPreviaRadicadoErrorResponseFactory [code]
external_fachada->>code_servicio: AnexarExpedienteAsync(request: MiApp.DTOs.DTOs.Radicacion.ConsultaPrevia.ConsultaPreviaRadicadoAnexarExpedienteRequestDto, defaultDbAlias: string, usuarioId: long, permisos: System.Collections.Generic.IReadOnlyCollection<string>, requestId: string, cancellationToken: System.Threading.CancellationToken): System.Threading.Tasks.Task<MiApp.DTOs.DTOs.Utilidades.AppResponses<MiApp.DTOs.DTOs.Radicacion.ConsultaPrevia.ConsultaPreviaRadicadoAnexarExpedienteResponseDto>>
code_servicio->>code_repo: GetRadicadoAsync(radicado: string, defaultDbAlias: string, requestId: string, cancellationToken: System.Threading.CancellationToken): System.Threading.Tasks.Task<MiApp.Models.Models.Radicacion.ConsultaPrevia.ConsultaPreviaRadicadoRelacionRadicadoModel?>
Note over code_repo: [concept] Resolución compartida global y proyección exacta de ambos extremos
code_servicio->>code_repo: AnexarExpedienteAsync(command: MiApp.Models.Models.Radicacion.ConsultaPrevia.ConsultaPreviaRadicadoAnexarExpedienteCommand, defaultDbAlias: string, requestId: string, cancellationToken: System.Threading.CancellationToken): System.Threading.Tasks.Task<MiApp.Models.Models.Radicacion.ConsultaPrevia.ConsultaPreviaRadicadoRelacionResult>
code_repo->>code_repo: EjecutarAnexoDocumentalAsync(comando: MiApp.Models.Models.Radicacion.ConsultaPrevia.ConsultaPreviaRadicadoAnexarExpedienteCommand, alias: string, cancelacion: System.Threading.CancellationToken): System.Threading.Tasks.Task<MiApp.Models.Models.Radicacion.ConsultaPrevia.ConsultaPreviaRadicadoRelacionResult>
code_repo->>code_repo: EjecutarConRecursosAccionAsync(alias: string, confirmar: bool, cancelacion: System.Threading.CancellationToken, accion: System.Func<MiApp.Repository.Repositorio.Radicador.ConsultaPrevia.Acciones.ConsultaPreviaRadicadoActionRepository.ContextoPersistenciaAccion, System.Threading.Tasks.Task<MiApp.Models.Models.Radicacion.ConsultaPrevia.ConsultaPreviaRadicadoRelacionResult>>): System.Threading.Tasks.Task<MiApp.Models.Models.Radicacion.ConsultaPrevia.ConsultaPreviaRadicadoRelacionResult>
code_repo->>code_repo: RevalidarExtremosAccionAsync(contexto: MiApp.Repository.Repositorio.Radicador.ConsultaPrevia.Acciones.ConsultaPreviaRadicadoActionRepository.ContextoPersistenciaAccion, alias: string, origen: MiApp.Models.Models.Radicacion.ResolucionDocumental.IdentidadDocumentalRadicacion, destino: MiApp.Models.Models.Radicacion.ResolucionDocumental.IdentidadDocumentalRadicacion): System.Threading.Tasks.Task<System.Collections.Generic.Dictionary<string, MiApp.Models.Models.Radicacion.ConsultaPrevia.ConsultaPreviaRadicadoRelacionRadicadoModel>>
Note over code_repo: [concept] Conexión propia, tx SERIALIZABLE sólo Confirmar=true, recursos prestados al resolvedor
alt validación y escrituras coherentes
code_repo-->>code_servicio: [concept] Resultado tras commit y liberación
else causa primaria o secundarios
code_repo-->>code_servicio: [concept] Diagnóstico interno preservado
code_servicio->>code_errores: CrearFalloAccionConsultaPrevia<T>(codigo: string, campo: string, requestId: string?, operacion: string, causa: System.Exception? = null, logger: Microsoft.Extensions.Logging.ILogger? = null, usuarioId: long? = null, duracionMs: long? = null): MiApp.DTOs.DTOs.Utilidades.AppResponses<T>
code_errores-->>code_servicio: [concept] Catálogo compatible y metadata segura
end
Note over code_servicio: [concept] Relacionar usa el mismo coordinador con el conjunto completo del hijo
```
