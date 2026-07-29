# Clases

```mermaid
classDiagram
  class ConsultaPreviaRadicadoController {
    +CopiarDatosAsync(request, cancellationToken)
  }
  class IConsultaPreviaRadicadoService {
    +CopiarDatosAsync(request, defaultDbAlias, usuarioId, requestId, cancellationToken)
  }
  class ConsultaPreviaRadicadoActionService {
    +CopiarDatosAsync(request, defaultDbAlias, usuarioId, requestId, cancellationToken)
    -BuildCampoMapping(origen, destino, command)
    -DetectSobrescritura(actuales, destinoCampo, nuevoValor)
  }
  class ConsultaPreviaRadicadoCopiarDatosRequestDto
  class ConsultaPreviaRadicadoCopiarDatosResponseDto
  class ConsultaPreviaRadicadoCampoCopiableDto
  class ConsultaPreviaRadicadoCampoNoMapeadoDto
  class ConsultaPreviaRadicadoCopiarDatosCommand
  class ConsultaPreviaRadicadoCopiarDatosResult
  class IConsultaPreviaRadicadoDetalleService
  class IConsultaPreviaRadicadoEstructuraService

  ConsultaPreviaRadicadoController --> IConsultaPreviaRadicadoService
  IConsultaPreviaRadicadoService --> ConsultaPreviaRadicadoActionService
  ConsultaPreviaRadicadoActionService --> IConsultaPreviaRadicadoDetalleService
  ConsultaPreviaRadicadoActionService --> IConsultaPreviaRadicadoEstructuraService
  ConsultaPreviaRadicadoActionService --> ConsultaPreviaRadicadoCopiarDatosResult
  ConsultaPreviaRadicadoCopiarDatosResponseDto --> ConsultaPreviaRadicadoCampoCopiableDto
  ConsultaPreviaRadicadoCopiarDatosResponseDto --> ConsultaPreviaRadicadoCampoNoMapeadoDto
```

