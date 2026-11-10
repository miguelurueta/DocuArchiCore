# Secuencia de proyección

```mermaid
sequenceDiagram
  participant external_alta as Servicio de Radicacion existente [external]
  participant code_builder as RegistroSolicitudRespuestaBuilder [code]
  external_alta->>code_builder: ConstruirSolicitudRespuesta(request: MiApp.DTOs.DTOs.Radicacion.Tramite.RegistrarRadicacionEntranteRequestDto, parametrosBackendResult: MiApp.DTOs.DTOs.Radicacion.Tramite.ParametrosRadicadosDto, idUsuarioRadicador: int, idUsuarioGestion: int, idRadicadoPlantilla: int, radicadoTexto: string): MiApp.Repository.Repositorio.Radicador.Tramite.RegistroSolicitudRespuestaBuildResult
  code_builder-->>external_alta: Campos con responsable B y propietario B [concept]
  Note over external_alta: Q06 persiste y Q07 conserva a A en auditoria [external]
```
