# SCRUM-495 — Secuencia

[Inventario](../04-Funciones.md) y [casos](../02-Modelo-De-Requerimientos.md).

```mermaid
sequenceDiagram
participant external_usuario as Cliente autenticado [external]
participant code_controller as SugerenciasRadicadosController [code]
participant code_servicio as BusquedaRadicadosService [code]
participant code_repo as BusquedaRadicadosRepository [code]
participant code_errores as ErroresSugerenciasRadicados [code]
participant external_resolver as Resolución 491 y selector 496 [external]
participant external_motor as Motor SQL y MySQL local [external]
external_usuario->>code_controller: ConsultarSugerenciasRadicadosAsync(solicitud: MiApp.DTOs.DTOs.Radicacion.Radicados.Autocomplete.SolicitudSugerenciasRadicadosDto?, cancellationToken: System.Threading.CancellationToken): System.Threading.Tasks.Task<Microsoft.AspNetCore.Mvc.IActionResult>
code_controller->>code_servicio: BuscarSugerenciasRadicadosAsync(solicitud: MiApp.DTOs.DTOs.Radicacion.Radicados.Autocomplete.SolicitudSugerenciasRadicadosDto?, aliasDa: string, usuarioId: int, requestId: string?, cancellationToken: System.Threading.CancellationToken): System.Threading.Tasks.Task<MiApp.DTOs.DTOs.Utilidades.AppResponses<MiApp.DTOs.DTOs.Radicacion.Radicados.Autocomplete.ResultadoSugerenciasRadicadosDto>>
code_servicio->>external_resolver: [concept] Acreditar selección, tabla y única activa/default por dirección
alt configuración y request válidos
code_servicio->>code_repo: ConsultarCoincidenciasRadicadosAsync(criterios: MiApp.Models.Models.Radicacion.Radicados.Autocomplete.CriteriosBusquedaRadicados, aliasDa: string, diagnostico: MiApp.Repository.Repositorio.DataAccess.DatabaseOperationDiagnostics, cancellationToken: System.Threading.CancellationToken): System.Threading.Tasks.Task<MiApp.Models.Models.Radicacion.Radicados.Autocomplete.ResultadoBusquedaRadicados>
code_repo->>code_repo: ConsultarLoteDocumentalAsync<T>(opciones: MiApp.Repository.DataAccess.QueryOptions, conexion: System.Data.IDbConnection, diagnostico: MiApp.Repository.Repositorio.DataAccess.DatabaseOperationDiagnostics, cancellationToken: System.Threading.CancellationToken): System.Threading.Tasks.Task<System.Collections.Generic.IReadOnlyList<T>>
code_repo->>external_motor: [concept] Metadata y lote acotado con parámetros, sin BEGIN ni DML
code_servicio-->>code_controller: [concept] Items válidos y hasMore, contexto íntegro y fecha civil
else rechazo o fallo
code_servicio->>code_errores: CrearErrorSugerenciasRadicados(codigo: string, requestId: string?, diagnostico: MiApp.Repository.Repositorio.DataAccess.DatabaseOperationDiagnostics? = null, codigoTecnico: string? = null, usuarioId: int? = null, duracionMs: long = 0): MiApp.DTOs.DTOs.Utilidades.AppResponses<MiApp.DTOs.DTOs.Radicacion.Radicados.Autocomplete.ResultadoSugerenciasRadicadosDto>
code_errores-->>code_controller: [concept] Mensaje funcional y metadata segura correlacionada
end
```
