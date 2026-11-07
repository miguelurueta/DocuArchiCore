# 02-Secuencia — SCRUM-490

Código [code], actores [external] y estados/reglas [concept] se distinguen explícitamente.

```mermaid
sequenceDiagram
  participant external_actor as Radicador autenticado [external]
  participant code_reg as RegistrarRadicacionEntranteService [code]
  participant code_repo as RegistrarRadicacionEntranteRepository [code]
  participant code_mapper as ContextoDocumentalRadicacionMapper [code]
  external_actor->>code_reg: RegistrarRadicacionEntranteAsync(request: MiApp.DTOs.DTOs.Radicacion.Tramite.RegistrarRadicacionEntranteRequestDto, idUsuarioGestion: int, defaultDbAlias: string, ipUsuario: string, tipoModuloRadicacion: int): System.Threading.Tasks.Task<MiApp.DTOs.DTOs.Utilidades.AppResponses<MiApp.DTOs.DTOs.Radicacion.Tramite.RegistrarRadicacionEntranteResponseDto>>
  code_reg->>code_repo: RegistrarRadicacionEntranteConDiagnosticoAsync(request: MiApp.DTOs.DTOs.Radicacion.Tramite.RegistrarRadicacionEntranteRequestDto, idUsuarioRadicador: int, idUsuarioGestion: int, defaultDbAlias: string, ipUsuario: string, tipoModuloRadicacion: int, moduloRegistro: string, estructuraPlantilla: MiApp.Models.Models.Radicacion.PlantillaRadicado.SystemPlantillaRadicado, camposDinamicosPlantilla: System.Collections.Generic.IReadOnlyCollection<MiApp.Models.Models.Radicacion.PlantillaRadicado.DetallePlantillaRadicado>, parametrosBackendResult: MiApp.DTOs.DTOs.Radicacion.Tramite.ParametrosRadicadosDto, citaEstructuraTipoDoEntrante: MiApp.Models.Models.Radicacion.TipoTramite.TipoDocEntrante, diagnosticoPersistencia: MiApp.Repository.Repositorio.DataAccess.DatabaseOperationDiagnostics): System.Threading.Tasks.Task<MiApp.DTOs.DTOs.Utilidades.AppResponses<MiApp.DTOs.DTOs.Radicacion.Tramite.RegistrarRadicacionEntranteResponseDto>>
  code_repo-->>code_reg: Hechos persistidos tras commit confirmado [concept]
  alt Modalidad documental 2 o 3
    code_reg->>code_mapper: CrearContextoDocumental(idTramite: long?, direccionPersistida: int?, idGabinete: long?, nombreGabinete: string?, nombreTramite: string?, utilizaPendientes: bool, rutaEfectiva: int? = null, rutaConfigurada: int? = null): MiApp.DTOs.DTOs.Radicacion.Tramite.RadicacionPendienteContextoDocumentalDto
    code_mapper-->>code_reg: Contexto de la clave y direccion acreditadas [concept]
  else Workflow directo modalidad 1
    code_reg-->>external_actor: Continuidad existente con tarea y ruta [concept]
  end
  code_reg-->>external_actor: AppResponses compatible [concept]
```
