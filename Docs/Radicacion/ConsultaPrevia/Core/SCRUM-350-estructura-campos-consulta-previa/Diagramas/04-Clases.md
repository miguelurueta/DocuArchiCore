# Clases

```mermaid
classDiagram
  class ConsultaPreviaRadicadoController {
    +GetEstructuraAsync(long idPlantilla, string tipo, CancellationToken cancellationToken)
  }
  class IConsultaPreviaRadicadoService {
    +GetEstructuraAsync(...)
  }
  class IConsultaPreviaRadicadoEstructuraService {
    +GetEstructuraAsync(...)
  }
  class IConsultaPreviaRadicadoEstructuraRepository {
    +GetCamposEstructuraAsync(...)
  }
  class ConsultaPreviaRadicadoEstructuraDto
  class ConsultaPreviaRadicadoCampoDto
  class ConsultaPreviaRadicadoCampoMetadata
  class ConsultaPreviaRadicadoErrorResponseFactory

  ConsultaPreviaRadicadoController --> IConsultaPreviaRadicadoService
  IConsultaPreviaRadicadoService --> IConsultaPreviaRadicadoEstructuraService
  IConsultaPreviaRadicadoEstructuraService --> IConsultaPreviaRadicadoEstructuraRepository
  IConsultaPreviaRadicadoEstructuraService --> ConsultaPreviaRadicadoErrorResponseFactory
  IConsultaPreviaRadicadoEstructuraService --> ConsultaPreviaRadicadoEstructuraDto
  IConsultaPreviaRadicadoEstructuraRepository --> ConsultaPreviaRadicadoCampoMetadata
  ConsultaPreviaRadicadoEstructuraDto --> ConsultaPreviaRadicadoCampoDto
```
