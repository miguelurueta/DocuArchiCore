```mermaid
classDiagram
  class EnviarRadicadoPendienteRequestDto {
    string? Motivo
  }
  class EnviarRadicadoPendienteResponseDto {
    long IdEstadoRadicado
    string? ConsecutivoRadicado
    int EstadoAnterior
    int EstadoActual
    bool TieneTramiteDocumentalActivoEstado0
    string DestinoPostRegistro
    string Mensaje
  }
  class RadicacionPendientesController {
    EnviarPendiente(long, EnviarRadicadoPendienteRequestDto?)
  }
  class IEnviarRadicadoPendienteService {
    EnviaPendiente(long, int, string, EnviarRadicadoPendienteRequestDto?, string?)
  }
  class IEnviarRadicadoPendienteRepository {
    SolicitaRegistro(long, string)
    EnviaPendiente(long, int, int, string)
  }

  RadicacionPendientesController --> IEnviarRadicadoPendienteService
  IEnviarRadicadoPendienteService --> IEnviarRadicadoPendienteRepository
  IEnviarRadicadoPendienteService --> EnviarRadicadoPendienteResponseDto
  RadicacionPendientesController --> EnviarRadicadoPendienteRequestDto
```
