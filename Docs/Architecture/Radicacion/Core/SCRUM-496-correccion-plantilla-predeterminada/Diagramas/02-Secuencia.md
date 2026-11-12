# Secuencia SCRUM-496

Firmas extraídas de Roslyn. La revalidación sucede después de Q01 y antes de Q02/Q03 sobre la misma conexión/transacción; no es una segunda transacción.

```mermaid
sequenceDiagram
  participant external_actor as Usuario autenticado React [external]
  participant code_default as PlantillaRadicacionDefaultService [code]
  participant code_selector as SystemPlantillaRadicadoR [code]
  participant code_alta as RegistrarRadicacionEntranteService [code]
  participant code_persistencia as RegistrarRadicacionEntranteRepository [code]
  external_actor->>code_default: SolicitarPlantillaDefaultAsync(defaultDbAlias: string, requestId: string): System.Threading.Tasks.Task<MiApp.DTOs.DTOs.Utilidades.AppResponses<MiApp.DTOs.DTOs.Radicacion.PlatillaRadicado.PlantillaRadicacionDefaultDto>>
  code_default->>code_selector: ConsultarPlantillaPredeterminadaPorDireccionAsync(defaultDbAlias: string, direccion: MiApp.Models.Models.Radicacion.PlantillaRadicado.DireccionPlantillaRadicacion, diagnostico: MiApp.Repository.Repositorio.DataAccess.DatabaseOperationDiagnostics? = null): System.Threading.Tasks.Task<MiApp.DTOs.DTOs.Utilidades.AppResponses<MiApp.Models.Models.Radicacion.PlantillaRadicado.SystemPlantillaRadicado>>
  external_actor->>code_alta: RegistrarRadicacionEntranteAsync(request: MiApp.DTOs.DTOs.Radicacion.Tramite.RegistrarRadicacionEntranteRequestDto, idUsuarioGestion: int, defaultDbAlias: string, ipUsuario: string, tipoModuloRadicacion: int): System.Threading.Tasks.Task<MiApp.DTOs.DTOs.Utilidades.AppResponses<MiApp.DTOs.DTOs.Radicacion.Tramite.RegistrarRadicacionEntranteResponseDto>>
  code_alta->>code_persistencia: RegistrarRadicacionEntranteConDiagnosticoAsync(request: MiApp.DTOs.DTOs.Radicacion.Tramite.RegistrarRadicacionEntranteRequestDto, idUsuarioRadicador: int, idUsuarioGestion: int, defaultDbAlias: string, ipUsuario: string, tipoModuloRadicacion: int, moduloRegistro: string, estructuraPlantilla: MiApp.Models.Models.Radicacion.PlantillaRadicado.SystemPlantillaRadicado, camposDinamicosPlantilla: System.Collections.Generic.IReadOnlyCollection<MiApp.Models.Models.Radicacion.PlantillaRadicado.DetallePlantillaRadicado>, parametrosBackendResult: MiApp.DTOs.DTOs.Radicacion.Tramite.ParametrosRadicadosDto, citaEstructuraTipoDoEntrante: MiApp.Models.Models.Radicacion.TipoTramite.TipoDocEntrante, diagnosticoPersistencia: MiApp.Repository.Repositorio.DataAccess.DatabaseOperationDiagnostics): System.Threading.Tasks.Task<MiApp.DTOs.DTOs.Utilidades.AppResponses<MiApp.DTOs.DTOs.Radicacion.Tramite.RegistrarRadicacionEntranteResponseDto>>
  code_persistencia->>code_selector: RevalidarPlantillaPredeterminadaPorDireccionAsync(defaultDbAlias: string, direccion: MiApp.Models.Models.Radicacion.PlantillaRadicado.DireccionPlantillaRadicacion, idPlantillaEsperada: int, conexion: System.Data.IDbConnection, transaccion: System.Data.IDbTransaction, diagnostico: MiApp.Repository.Repositorio.DataAccess.DatabaseOperationDiagnostics? = null): System.Threading.Tasks.Task<MiApp.DTOs.DTOs.Utilidades.AppResponses<MiApp.Models.Models.Radicacion.PlantillaRadicado.SystemPlantillaRadicado>>
  code_persistencia-->>external_actor: Commit o rollback del alta [concept]
```
