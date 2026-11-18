# SCRUM-494 — Secuencia

[Inventario](../04-Funciones.md) y [casos](../02-Modelo-De-Requerimientos.md). Scope y referencias en documentation-local.json.

```mermaid
sequenceDiagram
participant external_fachada as Fachada existente de Consulta Previa [external]
participant code_servicio as ConsultaPreviaRadicadoActionService [code]
participant code_repo as ConsultaPreviaRadicadoActionRepository [code]
participant code_errores as ConsultaPreviaRadicadoErrorResponseFactory [code]
participant external_resolvedor as Resolvedor documental compartido [external]
participant external_catalogos as Catálogos del alias [external]
external_fachada->>code_servicio: CopiarDatosAsync(request: MiApp.DTOs.DTOs.Radicacion.ConsultaPrevia.ConsultaPreviaRadicadoCopiarDatosRequestDto, defaultDbAlias: string, usuarioId: long, requestId: string, cancellationToken: System.Threading.CancellationToken): System.Threading.Tasks.Task<MiApp.DTOs.DTOs.Utilidades.AppResponses<MiApp.DTOs.DTOs.Radicacion.ConsultaPrevia.ConsultaPreviaRadicadoCopiarDatosResponseDto>>
code_servicio->>code_servicio: PrepararCopiaDatosRadicadoAsync(request: MiApp.DTOs.DTOs.Radicacion.ConsultaPrevia.ConsultaPreviaRadicadoCopiarDatosRequestDto, alias: string, usuarioId: long, requestId: string, cancellationToken: System.Threading.CancellationToken): System.Threading.Tasks.Task<MiApp.DTOs.DTOs.Utilidades.AppResponses<MiApp.DTOs.DTOs.Radicacion.ConsultaPrevia.ConsultaPreviaRadicadoCopiarDatosResponseDto>>
Note over code_servicio: [concept] Detalle y estructura existentes validan origen, destino y dirección compatible
code_servicio->>code_servicio: EnriquecerReferenciasCopiaAsync(campos: System.Collections.Generic.IReadOnlyList<MiApp.Models.Models.Radicacion.ConsultaPrevia.ConsultaPreviaRadicadoCampoCopiableModel>, origen: MiApp.DTOs.DTOs.Radicacion.ConsultaPrevia.ConsultaPreviaRadicadoDetalleDto, command: MiApp.Models.Models.Radicacion.ConsultaPrevia.ConsultaPreviaRadicadoCopiarDatosCommand, alias: string, requestId: string, cancellationToken: System.Threading.CancellationToken): System.Threading.Tasks.Task
code_servicio->>code_repo: GetReferenciasEspecialesOrigenAsync(radicado: string, idPlantilla: long, tipo: string, defaultDbAlias: string, requestId: string, cancellationToken: System.Threading.CancellationToken): System.Threading.Tasks.Task<MiApp.Models.Models.Radicacion.ConsultaPrevia.ConsultaPreviaRadicadoReferenciasEspecialesOrigenModel?>
code_repo->>code_repo: ConsultarReferenciasCopiaAsync(radicado: string, idPlantilla: long, tipo: string, alias: string, cancellationToken: System.Threading.CancellationToken): System.Threading.Tasks.Task<MiApp.Models.Models.Radicacion.ConsultaPrevia.ConsultaPreviaRadicadoReferenciasEspecialesOrigenModel?>
code_repo->>external_resolvedor: [concept] Resolver configuración, índice y fila global sin inferir modalidad
Note over code_repo: [concept] Proyectar PK, plantilla, consecutivo, textos e IDs del escritor entrante
code_servicio->>code_servicio: ValidarCoherenciaOrigenCopia(referencias: MiApp.Models.Models.Radicacion.ConsultaPrevia.ConsultaPreviaRadicadoReferenciasEspecialesOrigenModel?, origen: MiApp.DTOs.DTOs.Radicacion.ConsultaPrevia.ConsultaPreviaRadicadoDetalleDto, especiales: System.Collections.Generic.IReadOnlyList<MiApp.Models.Models.Radicacion.ConsultaPrevia.ConsultaPreviaRadicadoCampoCopiableModel>, command: MiApp.Models.Models.Radicacion.ConsultaPrevia.ConsultaPreviaRadicadoCopiarDatosCommand, alias: string): void
alt referencia acreditada
code_servicio->>code_repo: TerceroExternoExistsAsync(idTerceroExterno: long, defaultDbAlias: string, requestId: string, cancellationToken: System.Threading.CancellationToken): System.Threading.Tasks.Task<bool>
code_servicio->>external_catalogos: [concept] Interno por ID con diagnóstico y estado activo
code_servicio-->>external_fachada: [concept] copiar con par lógico y referencia compatible
else ausente o no acreditada
code_servicio-->>external_fachada: [concept] sugerir sin Referencia, sin mezclar texto nuevo con ID previo
else fallo técnico
code_servicio->>code_errores: CrearFalloCopiaConsultaPrevia<T>(codigo: string, campo: string, requestId: string?, causa: System.Exception? = null, metaOrigen: MiApp.DTOs.DTOs.Utilidades.AppMeta? = null, logger: Microsoft.Extensions.Logging.ILogger? = null, usuarioId: long? = null, duracionMs: long? = null): MiApp.DTOs.DTOs.Utilidades.AppResponses<T>
code_errores-->>external_fachada: [concept] Error compatible, causa en memoria y metadata controlada
end
```
