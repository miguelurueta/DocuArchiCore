# Clases

```mermaid
classDiagram
  class TomarRadicadoPendienteRequestDto {
    long? IdTareaWorkflow
  }
  class TomarRadicadoPendienteResponseDto {
    long IdEstadoRadicado
    long? IdRadicado
    string ConsecutivoRadicado
    long IdTareaWorkflow
    int EstadoAnterior
    int EstadoActual
    string DestinoPostRegistro
  }
  class RadicacionPendientesController {
    TomarPendiente()
  }
  class ITomarRadicadoPendienteService {
    TomaPendiente()
  }
  class ITomarRadicadoPendienteRepository {
    SolicitaRegistro()
    SolicitaActivoExistente()
    TomaPendiente()
  }
  class ITomarRadicadoPendienteWorkflowProvisioner {
    ObtieneOTomaTareaWorkflow()
  }

  RadicacionPendientesController --> ITomarRadicadoPendienteService
  ITomarRadicadoPendienteService --> ITomarRadicadoPendienteRepository
  ITomarRadicadoPendienteService --> ITomarRadicadoPendienteWorkflowProvisioner
  TomarRadicadoPendienteResponseDto --> TomarRadicadoPendienteRequestDto
```
